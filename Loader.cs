using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using GTA;
using GTA.Native;

namespace BennysMotorworksRevamped
{
    [ScriptAttributes(NoScriptThread = true)]
    public sealed partial class Loader : Script
    {
        private const string PrimaryIpl = "lr_sc1_02_interior_0_supermod_int_milo_";
        private const int StableGameplayMs = 2500;
        private const int StreamingTimeoutMs = 10000;
        private const uint Lowriders = 0x61322A35;
        private const uint OnlineMapGroup = 0xBCC89179;
        private const uint StoryMapGroup = 0x578F99E2;
        private const uint WorkshopChangeSet = 0x4CDFC843;
        private const int DescriptorSize = 0x18;
        private const int DerivedPairSize = 8;
        private static readonly IntPtr CurrentProcess = new IntPtr(-1);
        private int? _playingSince;
        private int? _requestedAt;
        private bool _requestedWorkshop;

        public Loader()
        {
            if (!Helper.LoadBennys)
            {
                Tick += LogDisabled;
                return;
            }

            Interval = 250;
            Tick += OnTick;
        }

        private void LogDisabled(object sender, EventArgs e)
        {
            Tick -= LogDisabled;
            Logger.Log("Runtime loading disabled (LoadBennys=false).");
        }

        private void OnTick(object sender, EventArgs e)
        {
            try
            {
                Update();
            }
            catch (Exception ex)
            {
                Finish("Runtime loading failed. " + ex.Message);
            }
        }

        private void Update()
        {
            if (Function.Call<bool>(Hash.NETWORK_IS_SESSION_ACTIVE)
                || Function.Call<bool>(Hash.GET_IS_LOADING_SCREEN_ACTIVE)
                || Function.Call<bool>(Hash.IS_PLAYER_SWITCH_IN_PROGRESS)
                || !Function.Call<bool>(Hash.IS_PLAYER_PLAYING, Game.Player.Handle))
            {
                _playingSince = null;
                return;
            }

            int now = Game.GameTime;
            _playingSince = _playingSince ?? now;
            if (unchecked(now - _playingSince.Value) < StableGameplayMs)
            {
                return;
            }

            int interior = Helper.GetBennysInteriorId(out _, out _);
            if (interior != 0 && Function.Call<bool>(Hash.IS_VALID_INTERIOR, interior))
            {
                if (_requestedWorkshop)
                {
                    Function.Call(Hash.DISABLE_INTERIOR, interior, false);
                    Function.Call(Hash.SET_INTERIOR_ACTIVE, interior, true);
                    Function.Call(Hash.REFRESH_INTERIOR, interior);
                }

                Finish((_requestedWorkshop ? "Workshop interior registered by runtime loader" : "Workshop interior already registered")
                    + ". interiorId=" + interior
                    + " iplActive=" + Function.Call<bool>(Hash.IS_IPL_ACTIVE, PrimaryIpl));
                return;
            }

            if (_requestedAt.HasValue)
            {
                if (unchecked(now - _requestedAt.Value) >= StreamingTimeoutMs)
                {
                    Finish("Workshop interior has not appeared after 10 seconds. iplActive="
                        + Function.Call<bool>(Hash.IS_IPL_ACTIVE, PrimaryIpl));
                }
                return;
            }

            if (Function.Call<bool>(Hash.IS_IPL_ACTIVE, PrimaryIpl))
            {
                _requestedAt = now;
                return;
            }

            _requestedWorkshop = Helper.IsEnhancedGameBuild()
                ? EnhancedMap.ActivateLowridersWorkshop()
                : LegacyMap.ActivateLowridersWorkshop();
            if (_requestedWorkshop)
            {
                Logger.Debug("Registered the Lowriders changeset for Story Mode.");
            }
            _requestedAt = now;
        }

        private void Finish(string message)
        {
            Tick -= OnTick;
            Logger.Log(message);
        }

        private static class EnhancedMap
        {
            private const int MapStateRva = 0x029CAFC8;
            private const int BuildMapGroupRva = 0x00C26F00;

            [UnmanagedFunctionPointer(CallingConvention.Winapi)]
            private delegate IntPtr BuildMapGroup(IntPtr mapState, IntPtr pack, ref uint group);

            public static bool ActivateLowridersWorkshop()
            {
                using (Process process = Process.GetCurrentProcess())
                using (ProcessModule image = process.MainModule)
                {
                    FileVersionInfo version = image.FileVersionInfo;
                    if (version.FileMajorPart != 1 || version.FileMinorPart != 0
                        || version.FileBuildPart != 1158 || version.FilePrivatePart != 16)
                    {
                        throw new InvalidOperationException("Unsupported Enhanced executable " + version.FileVersion + ".");
                    }

                    IntPtr imageBase = image.BaseAddress;
                    VerifyCode(imageBase, 0x00C25610, 0x9A9, "4923A735381A2104C8F04C8799C99A40CA1246DDEEB6A6A5A79C1A4B7587F05D");
                    VerifyCode(imageBase, BuildMapGroupRva, 0xE1, "7F8036A791847FFDAD1F3FA964CF86400F296B4DFCB2E6FD5DF2BF885BE5CAFB");
                    VerifyCode(imageBase, 0x00C272A0, 0x204, "1D5C0FB10B6502A3CB7B3C6CE454FAC4C22483943A66B30100CFB4DDBFF00C9D");

                    IntPtr map = Pointer(Read(imageBase + MapStateRva, 8), 0);
                    IntPtr pack = FindLowridersPack(map, 0x120, 0x80);
                    int existingPairs = CountWorkshopPairs(pack);
                    if (existingPairs == 1)
                    {
                        return false;
                    }
                    if (existingPairs > 1)
                    {
                        throw new InvalidOperationException("The Lowriders workshop changeset is registered more than once.");
                    }

                    var build = Marshal.GetDelegateForFunctionPointer<BuildMapGroup>(imageBase + BuildMapGroupRva);
                    WithWorkshopDescriptor(pack + 0x98, () =>
                    {
                        uint group = StoryMapGroup;
                        build(map, pack, ref group);
                    });
                    if (CountWorkshopPairs(pack) != 1)
                    {
                        throw new InvalidOperationException("The game did not register one Lowriders workshop changeset.");
                    }
                    return true;
                }
            }

            private static int CountWorkshopPairs(IntPtr pack)
            {
                byte[] pairs = Read(pack + 0x108, 10);
                int count = BitConverter.ToUInt16(pairs, 8);
                if (count == 0 || count > 4096)
                {
                    throw new InvalidOperationException("Unexpected active Lowriders changeset count.");
                }

                int matches = 0;
                byte[] data = Read(Pointer(pairs, 0), count * DerivedPairSize);
                for (int i = 0; i < data.Length; i += DerivedPairSize)
                {
                    if (BitConverter.ToUInt32(data, i + 4) == WorkshopChangeSet)
                    {
                        matches++;
                    }
                }
                return matches;
            }

        }

        private static void WithWorkshopDescriptor(IntPtr descriptorArray, Action activate)
        {
            byte[] original = Read(descriptorArray, 10);
            int count = BitConverter.ToUInt16(original, 8);
            if (count == 0 || count >= 64)
            {
                throw new InvalidOperationException("Unexpected Lowriders map descriptor count.");
            }

            int originalSize = count * DescriptorSize;
            byte[] stockRows = Read(Pointer(original, 0), originalSize);
            VerifyWorkshopDescriptor(stockRows);

            int keyOffset = originalSize + DescriptorSize;
            IntPtr scratch = Marshal.AllocHGlobal(keyOffset + sizeof(uint));
            bool restoreRequired = false;
            try
            {
                byte[] rows = new byte[keyOffset + sizeof(uint)];
                stockRows.CopyTo(rows, 0);
                BitConverter.GetBytes(StoryMapGroup).CopyTo(rows, originalSize);
                BitConverter.GetBytes((scratch + keyOffset).ToInt64()).CopyTo(rows, originalSize + 8);
                rows[originalSize + 16] = 1;
                BitConverter.GetBytes(WorkshopChangeSet).CopyTo(rows, keyOffset);
                Marshal.Copy(rows, 0, scratch, rows.Length);

                byte[] temporary = new byte[original.Length];
                BitConverter.GetBytes(scratch.ToInt64()).CopyTo(temporary, 0);
                BitConverter.GetBytes((ushort)(count + 1)).CopyTo(temporary, 8);
                restoreRequired = true;
                Write(descriptorArray, temporary);
                activate();
            }
            finally
            {
                if (restoreRequired)
                {
                    Write(descriptorArray, original);
                }
                Marshal.FreeHGlobal(scratch);
            }
        }

        private static void VerifyWorkshopDescriptor(byte[] rows)
        {
            int workshopMatches = 0;
            for (int offset = 0; offset < rows.Length; offset += DescriptorSize)
            {
                uint group = BitConverter.ToUInt32(rows, offset);
                if (group == StoryMapGroup)
                {
                    throw new InvalidOperationException("The Lowriders pack already has a Story Mode descriptor.");
                }
                if (group != OnlineMapGroup)
                {
                    continue;
                }

                int count = BitConverter.ToUInt16(rows, offset + 16);
                if (count == 0 || count > 256)
                {
                    throw new InvalidOperationException("Unexpected Lowriders group size.");
                }

                byte[] keys = Read(Pointer(rows, offset + 8), count * sizeof(uint));
                for (int i = 0; i < keys.Length; i += sizeof(uint))
                {
                    if (BitConverter.ToUInt32(keys, i) == WorkshopChangeSet)
                    {
                        workshopMatches++;
                    }
                }
            }
            if (workshopMatches != 1)
            {
                throw new InvalidOperationException("Expected one stock Lowriders workshop descriptor.");
            }
        }

        private static IntPtr FindLowridersPack(IntPtr map, int packSize, int nameOffset)
        {
            byte[] packs = Read(map + 0x28, 10);
            IntPtr entries = Pointer(packs, 0);
            int count = BitConverter.ToUInt16(packs, 8);
            if (count == 0 || count > 4096)
            {
                throw new InvalidOperationException("Unexpected DLC map pack count.");
            }

            byte[] data = Read(entries, count * packSize);
            IntPtr found = IntPtr.Zero;
            for (int i = 0; i < count; i++)
            {
                if (BitConverter.ToUInt32(data, (i * packSize) + nameOffset) == Lowriders)
                {
                    if (found != IntPtr.Zero)
                    {
                        throw new InvalidOperationException("More than one Lowriders map pack was found.");
                    }
                    found = entries + (i * packSize);
                }
            }
            if (found == IntPtr.Zero)
            {
                throw new InvalidOperationException("The Lowriders map pack was unavailable.");
            }
            return found;
        }

        private static void VerifyCode(IntPtr imageBase, int rva, int length, string expectedHash)
        {
            using (SHA256 sha = SHA256.Create())
            {
                string hash = BitConverter.ToString(sha.ComputeHash(Read(imageBase + rva, length))).Replace("-", "");
                if (hash != expectedHash)
                {
                throw new InvalidOperationException("Map code differs from the supported build at RVA 0x"
                        + rva.ToString("X") + ".");
                }
            }
        }

        private static IntPtr Pointer(byte[] data, int offset)
        {
            return new IntPtr(BitConverter.ToInt64(data, offset));
        }

        private static byte[] Read(IntPtr address, int length)
        {
            byte[] bytes = new byte[length];
            if (!ReadProcessMemory(CurrentProcess, address, bytes, (UIntPtr)length, out UIntPtr read)
                || read.ToUInt64() != (ulong)length)
            {
                throw new InvalidOperationException("Could not read the game map state.");
            }
            return bytes;
        }

        private static void Write(IntPtr address, byte[] bytes)
        {
            if (!WriteProcessMemory(CurrentProcess, address, bytes, (UIntPtr)bytes.Length, out UIntPtr written)
                || written.ToUInt64() != (ulong)bytes.Length)
            {
                throw new InvalidOperationException("Could not update the Lowriders descriptor table.");
            }
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadProcessMemory(IntPtr process, IntPtr address, [Out] byte[] buffer,
            UIntPtr size, out UIntPtr bytesRead);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteProcessMemory(IntPtr process, IntPtr address, byte[] buffer,
            UIntPtr size, out UIntPtr bytesWritten);
    }
}
