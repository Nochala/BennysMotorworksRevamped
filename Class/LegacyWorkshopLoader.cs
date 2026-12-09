using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;

namespace BennysMotorworksRevamped
{
    public sealed partial class Loader
    {
        private static class LegacyMap
        {
            private const int MapStateRva = 0x01EC1EB0;
            private const int DispatchGroupRva = 0x0092AA40;
            private const int AllocatorTlsIndexRva = 0x02FC27B0;
            private const uint WorkshopOverlay = 0xF9904BBC;

            [UnmanagedFunctionPointer(CallingConvention.Winapi)]
            private delegate void DispatchGroup(IntPtr map, IntPtr pack, ref uint group);

            public static bool ActivateLowridersWorkshop()
            {
                using (Process process = Process.GetCurrentProcess())
                using (ProcessModule image = process.MainModule)
                {
                    FileVersionInfo version = image.FileVersionInfo;
                    if (version.FileMajorPart != 1 || version.FileMinorPart != 0
                        || version.FileBuildPart != 3889 || version.FilePrivatePart != 0)
                    {
                        throw new InvalidOperationException("Unsupported Legacy executable " + version.FileVersion + ".");
                    }

                    IntPtr imageBase = image.BaseAddress;
                    VerifyCode(imageBase, DispatchGroupRva, 0xBE, "DB3F880121AD08C622E621A1A00D3FDF651267DF0D5030F3DF75B860A72012F6");
                    VerifyCode(imageBase, 0x0092AB00, 0xFE, "C01B8EE969CBED08FE858D8684ED342504104A8299B5C727FD63B1FDF3FF2E10");
                    VerifyCode(imageBase, 0x0092A4B8, 0x4F4, "EBA60087A4DAB77B431E30C6374CAD5A1D3476B700FE6F507496947CF39F167D");
                    VerifyCode(imageBase, 0x0095443C, 0xEA, "C5C2D505517DC934FD656C9B2EB615F21F01E73A6F4864C0208FEC4A69218A49");

                    IntPtr map = Pointer(Read(imageBase + MapStateRva, 8), 0);
                    IntPtr pack = FindLowridersPack(map, 0xF0, 0x60);
                    IntPtr overlay = FindWorkshopOverlay(map);
                    uint overlayState = BitConverter.ToUInt32(Read(overlay + 0x10, 4), 0);
                    byte[] pairs = GetPairs(pack);
                    if (HasWorkshopPair(pairs) && overlayState == 2)
                    {
                        return false;
                    }

                    byte[] expectedPairs = new byte[3 * DerivedPairSize];
                    uint[] stockPairs = { 0x5BF6578F, 0xA0DF2C6F, 0x5BF6578F, 0x37B569AA };
                    Buffer.BlockCopy(stockPairs, 0, expectedPairs, 0, stockPairs.Length * sizeof(uint));
                    byte[] mapMode = Read(map + 0x17C, 6);
                    if (overlayState != 1 || mapMode[5] != 1 || BitConverter.ToUInt32(mapMode, 0) != 0
                        || !SamePairs(pairs, expectedPairs, 2))
                    {
                        throw new InvalidOperationException("Unexpected Legacy map state or Lowriders changesets.");
                    }

                    IntPtr scriptAllocator = GetAllocator(imageBase);
                    RunWithGameAllocator(() =>
                    {
                        IntPtr allocator = GetAllocator(imageBase);
                        if (allocator == IntPtr.Zero || Pointer(Read(allocator, 8), 0) == IntPtr.Zero)
                        {
                            throw new InvalidOperationException("The Legacy game-thread allocator is unavailable.");
                        }

                        Logger.Debug("Legacy map allocator before task=" + (scriptAllocator != IntPtr.Zero)
                            + ", inside task=True, changed=" + (scriptAllocator != allocator) + ".");
                        Logger.Log("Registering the Lowriders workshop changeset for Legacy Story Mode.");

                        var dispatch = Marshal.GetDelegateForFunctionPointer<DispatchGroup>(imageBase + DispatchGroupRva);
                        WithWorkshopDescriptor(pack + 0x78, () =>
                        {
                            uint group = StoryMapGroup;
                            dispatch(map, pack, ref group);
                        });
                    });

                    BitConverter.GetBytes(OnlineMapGroup).CopyTo(expectedPairs, 16);
                    BitConverter.GetBytes(WorkshopChangeSet).CopyTo(expectedPairs, 20);
                    if (!SamePairs(GetPairs(pack), expectedPairs, 3)
                        || BitConverter.ToUInt32(Read(overlay + 0x10, 4), 0) != 2)
                    {
                        throw new InvalidOperationException("Legacy did not register the expected Lowriders workshop changeset.");
                    }
                    return true;
                }
            }

            private static IntPtr GetAllocator(IntPtr imageBase)
            {
                byte[] thread = new byte[48];
                if (NtQueryInformationThread(new IntPtr(-2), 0, thread, thread.Length, IntPtr.Zero) != 0)
                {
                    throw new InvalidOperationException("Could not inspect the Legacy map thread.");
                }

                int index = BitConverter.ToInt32(Read(imageBase + AllocatorTlsIndexRva, 4), 0);
                if (index < 0 || index >= 1088)
                {
                    throw new InvalidOperationException("Unexpected Legacy allocator TLS index.");
                }

                IntPtr tls = Pointer(Read(Pointer(thread, 8) + 0x58, 8), 0);
                IntPtr slot = tls == IntPtr.Zero ? IntPtr.Zero : Pointer(Read(tls + index * 8, 8), 0);
                return slot == IntPtr.Zero ? IntPtr.Zero : Pointer(Read(slot + 0x22B8, 8), 0);
            }

            private static void RunWithGameAllocator(Action action)
            {
                Assembly host = AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(assembly => assembly.GetName().Name == "ScriptHookVDotNet");
                Type domainType = host?.GetType("SHVDN.ScriptDomain");
                Type taskType = host?.GetType("SHVDN.IScriptTask");
                object domain = domainType?.GetProperty("CurrentDomain")?.GetValue(null);
                if (domain == null || taskType == null)
                {
                    throw new InvalidOperationException("ScriptHookVDotNet game-thread tasks are unavailable.");
                }

                MethodInfo taskMethod = domainType.GetMethod("ExecuteTaskWithGameThreadTlsContext",
                    new[] { taskType, typeof(bool) });
                MethodInfo initialized = domainType.GetMethod("IsTlsStuffInitialized",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                if (taskMethod == null || !Equals(initialized?.Invoke(domain, null), true))
                {
                    throw new InvalidOperationException("ScriptHookVDotNet game-thread context is unavailable.");
                }

                var task = new GameThreadTask(taskType, action);
                try
                {
                    taskMethod.Invoke(domain, new[] { task.GetTransparentProxy(), (object)true });
                }
                catch (TargetInvocationException ex) when (ex.InnerException != null)
                {
                    throw new InvalidOperationException(ex.InnerException.Message, ex.InnerException);
                }
            }

            private sealed class GameThreadTask : RealProxy
            {
                private readonly Action _action;

                public GameThreadTask(Type taskType, Action action) : base(taskType)
                {
                    _action = action;
                }

                public override IMessage Invoke(IMessage message)
                {
                    var call = (IMethodCallMessage)message;
                    try
                    {
                        _action();
                        return new ReturnMessage(null, null, 0, call.LogicalCallContext, call);
                    }
                    catch (Exception ex)
                    {
                        return new ReturnMessage(ex, call);
                    }
                }
            }

            [DllImport("ntdll.dll")]
            private static extern int NtQueryInformationThread(IntPtr thread, int informationClass,
                [Out] byte[] information, int length, IntPtr returnLength);

            private static IntPtr FindWorkshopOverlay(IntPtr map)
            {
                byte[] registry = Read(map + 8, 12);
                int count = BitConverter.ToUInt16(registry, 8);
                if (count == 0 || count > 1024 || count > BitConverter.ToUInt16(registry, 10))
                {
                    throw new InvalidOperationException("Unexpected Legacy overlay registry size.");
                }

                byte[] entries = Read(Pointer(registry, 0), count * 8);
                IntPtr found = IntPtr.Zero;
                IntPtr preferred = IntPtr.Zero;
                int priority = int.MinValue;
                bool tied = false;
                for (int i = 0; i < count; i++)
                {
                    IntPtr entry = Pointer(entries, i * 8);
                    byte[] row = Read(entry, 21);
                    uint overlay = BitConverter.ToUInt32(row, 4);
                    if (overlay == WorkshopOverlay)
                    {
                        int rowPriority = unchecked((sbyte)row[20]);
                        if (rowPriority > priority)
                        {
                            preferred = entry;
                            priority = rowPriority;
                            tied = false;
                        }
                        else if (rowPriority == priority)
                        {
                            tied = true;
                        }
                    }
                    if (BitConverter.ToUInt32(row, 8) != WorkshopChangeSet)
                    {
                        continue;
                    }
                    if (found != IntPtr.Zero || BitConverter.ToUInt32(row, 0) != Lowriders
                        || overlay != WorkshopOverlay
                        || BitConverter.ToUInt32(row, 12) != OnlineMapGroup)
                    {
                        throw new InvalidOperationException("Unexpected Legacy workshop overlay registration.");
                    }
                    found = entry;
                }
                if (found == IntPtr.Zero || preferred != found || tied)
                {
                    throw new InvalidOperationException("The Legacy workshop overlay could not be resolved uniquely.");
                }
                return found;
            }

            private static byte[] GetPairs(IntPtr pack)
            {
                byte[] info = Read(pack + 0xD8, 12);
                int count = BitConverter.ToUInt16(info, 8);
                if (count < 2 || count > 32 || count > BitConverter.ToUInt16(info, 10))
                {
                    throw new InvalidOperationException("Unexpected Legacy Lowriders changeset count.");
                }
                return Read(Pointer(info, 0), count * DerivedPairSize);
            }

            private static bool HasWorkshopPair(byte[] pairs)
            {
                for (int i = 0; i < pairs.Length; i += DerivedPairSize)
                {
                    if (BitConverter.ToUInt32(pairs, i) == OnlineMapGroup
                        && BitConverter.ToUInt32(pairs, i + 4) == WorkshopChangeSet)
                    {
                        return true;
                    }
                }
                return false;
            }

            private static bool SamePairs(byte[] pairs, byte[] expected, int count)
            {
                if (pairs.Length != count * DerivedPairSize)
                {
                    return false;
                }
                for (int i = 0; i < pairs.Length; i++)
                {
                    if (pairs[i] != expected[i])
                    {
                        return false;
                    }
                }
                return true;
            }
        }
    }
}
