using GTA;
using GTA.Math;
using GTA.Native;
using GTA.UI;
using LemonUI;
using LemonUI.Elements;
using LemonUI.Scaleform;
using LemonUI.Tools;
using System;
using System.Collections.Generic;
using System.Drawing;
using Font = GTA.UI.Font;
using MenuPool = LemonUI.ObjectPool;
using UIMenu = LemonUI.Menus.NativeMenu;
using VehicleMod = GTA.VehicleModType;
using VehicleToggleMod = GTA.VehicleToggleModType;

namespace BennysMotorworksRevamped
{
    internal static class Decor
    {
        internal enum eDecorType
        {
            Float = 1,
            Bool = 2,
            Int = 3,
            Time = 5,
        }

        internal static bool Registered(string name, eDecorType type)
        {
            try
            {
                return Function.Call<bool>((Hash)0x4F14F9F870D6FBC8UL, name, (int)type);
            }
            catch
            {
                return false;
            }
        }
    }

    public static partial class Helper
    {
        public static string nitroMod = "inm_nitro_active";

        public static List<Model> lowriders = new()
        {
            "banshee", "brioso2", "buccaneer", "chino", "diablous", "comet2", "faction", "faction2", "fcr", "italigtb",
            "minivan", "moonbeam", "nero", "primo", "sabregt", "sentinel3", "slamvan", "specter", "sultan", "tenf",
            "tornado", "tornado2", "tornado3", "virgo3", "voodoo2", "weevil", "elegy2", "youga2", "yosemite", "peyote",
            "manana", "glendale", "gauntlet3",
        };

        private static readonly Dictionary<Model, Tuple<Model, int>> lowriderUpgrades = new()
        {
            { new Model("banshee"), Tuple.Create(new Model("banshee2"), 565000) },
            { new Model("brioso2"), Tuple.Create(new Model("brioso3"), 585000) },
            { new Model("buccaneer"), Tuple.Create(new Model("buccaneer2"), 390000) },
            { new Model("chino"), Tuple.Create(new Model("chino2"), 180000) },
            { new Model("diablous"), Tuple.Create(new Model("diablous2"), 245000) },
            { new Model("comet2"), Tuple.Create(new Model("comet3"), 645000) },
            { new Model("faction"), Tuple.Create(new Model("faction2"), 335000) },
            { new Model("faction2"), Tuple.Create(new Model("faction3"), 695000) },
            { new Model("fcr"), Tuple.Create(new Model("fcr2"), 196000) },
            { new Model("italigtb"), Tuple.Create(new Model("italigtb2"), 495000) },
            { new Model("minivan"), Tuple.Create(new Model("minivan2"), 330000) },
            { new Model("moonbeam"), Tuple.Create(new Model("moonbeam2"), 370000) },
            { new Model("nero"), Tuple.Create(new Model("nero2"), 605000) },
            { new Model("primo"), Tuple.Create(new Model("primo2"), 400000) },
            { new Model("sabregt"), Tuple.Create(new Model("sabregt2"), 490000) },
            { new Model("sentinel3"), Tuple.Create(new Model("sentinel4"), 700000) },
            { new Model("slamvan"), Tuple.Create(new Model("slamvan3"), 415000) },
            { new Model("specter"), Tuple.Create(new Model("specter2"), 252000) },
            { new Model("sultan"), Tuple.Create(new Model("sultanrs"), 795000) },
            { new Model("tenf"), Tuple.Create(new Model("tenf2"), 575000) },
            { new Model("tornado"), Tuple.Create(new Model("tornado5"), 375000) },
            { new Model("tornado2"), Tuple.Create(new Model("tornado5"), 375000) },
            { new Model("tornado3"), Tuple.Create(new Model("tornado5"), 375000) },
            { new Model("virgo3"), Tuple.Create(new Model("virgo2"), 240000) },
            { new Model("voodoo2"), Tuple.Create(new Model("voodoo"), 420000) },
            { new Model("weevil"), Tuple.Create(new Model("weevil2"), 980000) },
            { new Model("elegy2"), Tuple.Create(new Model("elegy"), 904000) },
            { new Model("youga2"), Tuple.Create(new Model("youga3"), 1288000) },
            { new Model("yosemite"), Tuple.Create(new Model("yosemite3"), 700000) },
            { new Model("peyote"), Tuple.Create(new Model("peyote3"), 620000) },
            { new Model("manana"), Tuple.Create(new Model("manana2"), 925000) },
            { new Model("glendale"), Tuple.Create(new Model("glendale2"), 520000) },
            { new Model("gauntlet3"), Tuple.Create(new Model("gauntlet5"), 815000) },
        };

        public static List<Model> arenawar = new()
        {
            "glendale", "gargoyle", "dominator", "dominator2", "impaler", "issi3", "ratloader", "ratloader2", "slamvan", "slamvan2", "slamvan3",
        };

        public static List<Model> bennysvehicle = new()
        {
            "banshee2", "brioso3", "buccaneer2", "chino2", "diablous2", "comet3", "faction2", "faction3", "fcr2", "italigtb2",
            "minivan2", "moonbeam2", "nero2", "primo2", "sabregt2", "sentinel4", "slamvan3", "specter2", "sultanrs", "tenf2",
            "tornado5", "virgo2", "voodoo", "weevil2", "elegy", "youga3", "yosemite3", "peyote3", "manana2", "glendale2",
            "gauntlet5",
        };

        public static List<Model> arenavehicle = new()
        {
            "bruiser", "bruiser2", "bruiser3", "cerberus", "cerberus2", "cerberus3", "deathbike", "deathbike2", "deathbike3",
            "dominator4", "dominator5", "dominator6", "impaler2", "impaler3", "impaler4", "imperator", "imperator2", "imperator3",
            "issi4", "issi5", "issi6", "monster3", "monster4", "monster5", "slamvan4", "slamvan5", "slamvan6", "brutus", "brutus2",
            "brutus3", "scarab", "scarab2", "scarab3", "zr380", "zr3802", "zr3803",
        };

        public static Vehicle veh, tra;
        public static Ped ply;
        public static int fixDoor = 1;
        public static bool bypassGarageDoor = false;
        private const ulong ArePlayerStarsGreyedOutNative = 0x0A6EB355EE14A2DBUL;
        private const int NearbyPoliceSightProbeMs = 250;
        private const float NearbyPoliceSightRange = 55.0f;
        private static int _nearbyPoliceSightLastTime = -1;
        private static int _nearbyPoliceSightPlayerHandle;
        private static bool _nearbyPoliceCanSeePlayer;
        public static bool cheapRepairCost = false;
        public static bool allowOversizedVehicles = true;
        public static bool allowEmergencyVehicles = true;
        public static bool allowServiceVehicles = true;
        public static bool allowUtilityVehicles = true;
        public static int bennyIntID;
        public static bool isExiting = false;
        public static int workshopCashHudCleanupUntil;
        public static Memory lastVehMemory;
        public static Blip BennysBlip;
        public static Ped bennyPed;
        public static bool isCutscene = false;
        public static bool optLogging = true;
        public static bool optDebugLogging = true;
        public static bool optEnableMouse = false;
        internal static bool LoadBennys { get; } = ScriptSettings.Load(@"scripts\BennysMotorworksRevamped.ini")
            .GetValue("SETTINGS", "LoadBennys", true);
        private const int BennysInteriorProbeDelayMs = 1000;
        private const ulong SetVehicleInCarModShopHash = 0x9D44FCCE98450843UL;
        private static int _nextBennysInteriorProbeTime = 0;
        private static bool _bennysDlcInteriorLogged = false;
        private const int ShopInitRetryDelayMs = 125;
        private const int ShopInitTimeoutMs = 4000;
        private static bool _pendingShopInit = false;
        private static int _shopInitDelayTime = 0;
        private static int _shopInitStartedAt = 0;
        private static int _shopInitAttempts = 0;
        private static int _carModShopVehicleHandle = 0;
        private static bool _workshopPlayerControlSuppressionActive = false;
        private static bool _workshopOwnsPlayerControlSuppression = false;
        private static bool _workshopMenuMouseInputPassthroughActive = false;
        public static Camera scriptCam; // ScriptedCamera
        public static List<VehicleClass> unWelcome = new() { VehicleClass.Boats, VehicleClass.Cycles, VehicleClass.Helicopters, VehicleClass.Planes };
        public static GTA.Control fpcKey, zoutKey, zinKey;
        public static GTA.Control doorKey = GTA.Control.ParachuteBrakeLeft;
        public static GTA.Control roofKey = GTA.Control.ParachuteBrakeRight;
        public static CameraPosition lastCameraPos;

        public static InstructionalButton BtnDoor, BtnRoof, BtnZoom, BtnZoomOut, BtnFirstPerson;
        public static MenuPool _menuPool;
        public static WorkshopCamera camera;
        public static bool isRepairing = false;
        public static VehicleStats vehStats;
        public static float vehicleStatsOffsetX = 0f;
        public static float vehicleStatsOffsetY = -10f;
        public static string arenaVehImage = "brusier_apoc";

        private static bool _compatibilityProfileLogged = false;

        public static bool SupportsRoofLivery2 => IsGameBuildAtLeast(505, GameVersion.v1_0_505_2_Steam);
        public static bool SupportsColoredXenonHeadlights => IsGameBuildAtLeast(1604, GameVersion.v1_0_1604_0_Steam);
        public static bool SupportsVehicleManufacturerName => IsGameBuildAtLeast(1868, GameVersion.v1_0_1868_0_Steam);
        public static bool SupportsVehicleLightBlackoutIsolation => IsGameBuildAtLeast(2060, GameVersion.v1_0_2060_0_Steam);

        private const float MaximumWorkshopVehicleWidth = 3.0f;
        private const float MaximumWorkshopVehicleLength = 7.0f;
        private const float MaximumWorkshopVehicleHeight = 3.5f;
        private const float AbsoluteMaximumWorkshopVehicleWidth = 4.0f;
        private const float AbsoluteMaximumWorkshopVehicleLength = 8.5f;
        private const float AbsoluteMaximumWorkshopVehicleHeight = 4.25f;
        private static readonly Dictionary<int, bool> oversizedVehicleModels = new Dictionary<int, bool>();

        private static string Gxt(string key) => Game.GetLocalizedString(key);
        private static readonly Dictionary<int, bool> _gameBuildChecks = new Dictionary<int, bool>();
        private static bool? _arenaWarDlcInstalled;

        private static bool IsGameBuildAtLeast(int minimumLegacyBuild, GameVersion minimumVersion)
        {
            if (_gameBuildChecks.TryGetValue(minimumLegacyBuild, out bool isSupported))
            {
                return isSupported;
            }

            if (IsEnhancedGameBuild())
            {
                _gameBuildChecks[minimumLegacyBuild] = true;
                return true;
            }

            try
            {
                Version fileVersion = Game.FileVersion;
                if (fileVersion != null && fileVersion.Build > 0)
                {
                    isSupported = fileVersion.Build >= minimumLegacyBuild;
                    _gameBuildChecks[minimumLegacyBuild] = isSupported;
                    return isSupported;
                }
            }
            catch
            {
            }

            try
            {
#pragma warning disable 618
                GameVersion gameVersion = Game.Version;
#pragma warning restore 618
                if (gameVersion != GameVersion.Unknown)
                {
                    isSupported = (int)gameVersion >= (int)minimumVersion;
                    _gameBuildChecks[minimumLegacyBuild] = isSupported;
                    return isSupported;
                }
            }
            catch
            {
            }

            return true;
        }

        public static void LogCompatibilityProfile()
        {
            if (_compatibilityProfileLogged)
            {
                return;
            }

            _compatibilityProfileLogged = true;

            string gameVersionName = "Unknown";
            string fileVersionName = "Unknown";

            try
            {
#pragma warning disable 618
                gameVersionName = Game.Version.ToString();
#pragma warning restore 618
            }
            catch
            {
            }

            try
            {
                if (Game.FileVersion != null)
                {
                    fileVersionName = Game.FileVersion.ToString();
                }
            }
            catch
            {
            }

            Logger.Log("GTA profile: gameVersion=" + gameVersionName + ", fileVersion=" + fileVersionName + ".");

            List<string> disabledFeatures = new List<string>();
            if (!SupportsRoofLivery2)
            {
                disabledFeatures.Add("secondary/roof liveries (requires build 505+)");
            }
            if (!SupportsColoredXenonHeadlights)
            {
                disabledFeatures.Add("colored Xenon headlights (requires build 1604+)");
            }
            if (!SupportsVehicleManufacturerName)
            {
                disabledFeatures.Add("vehicle manufacturername lookup (requires build 1868+)");
            }
            if (!SupportsVehicleLightBlackoutIsolation)
            {
                disabledFeatures.Add("vehicle light blackout isolation (requires build 2060+)");
            }

            if (disabledFeatures.Count > 0)
            {
                Logger.Log("Older GTA compatibility mode active. Disabled unsupported features: " + string.Join(", ", disabledFeatures) + ".");
            }
            else
            {
                Logger.Debug("GTA profile: all optional native features enabled.");
            }
        }

        private static bool IsMissingDisplayText(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                || value.Equals("NULL", StringComparison.OrdinalIgnoreCase)
                || value.Equals("CARNOTFOUND", StringComparison.OrdinalIgnoreCase);
        }

        public static string GetVehicleMakeAndModelDisplayName(Vehicle vehicle)
        {
            if (vehicle == null)
            {
                return string.Empty;
            }

            string modelLabel = vehicle.DisplayName;
            if (IsMissingDisplayText(modelLabel))
            {
                modelLabel = vehicle.Model.ToString();
            }

            string modelName;
            try
            {
                modelName = Gxt(modelLabel);
            }
            catch
            {
                modelName = modelLabel;
            }

            if (IsMissingDisplayText(modelName))
            {
                modelName = modelLabel;
            }

            string makeName;
            try
            {
                makeName = vehicle.Brand();
            }
            catch
            {
                return modelName;
            }

            if (IsMissingDisplayText(makeName))
            {
                return modelName;
            }

            if (modelName.StartsWith(makeName + " ", StringComparison.OrdinalIgnoreCase))
            {
                return modelName;
            }

            return makeName + " " + modelName;
        }

        public static void DisplayVehicleInfoBottomRight(string vehicleName, string vehicleClass)
        {
            float safeZoneMargin = GetSafeZoneMargin();
            float rightX = 0.995f - safeZoneMargin;
            float classY = 0.928f - safeZoneMargin;
            float nameY = classY - 0.052f;

            Font titleFont = Font.ChaletComprimeCologne;
            switch (Game.Language.ToString())
            {
                case "Chinese":
                case "Korean":
                case "Japanese":
                case "ChineseSimplified":
                    titleFont = Font.ChaletLondon;
                    break;
            }

            DrawTextNormalized(vehicleName, rightX, nameY, 0.85f, titleFont, Color.White, true);
            DrawTextNormalized(vehicleClass, rightX, classY, 0.85f, Font.HouseScript, Color.DodgerBlue, true);
        }

        private static float GetSafeZoneMargin()
        {
            try
            {
                float safeZoneSize = Function.Call<float>(Hash.GET_SAFE_ZONE_SIZE);
                if (safeZoneSize <= 0f || safeZoneSize > 1f)
                {
                    return 0f;
                }

                return (1f - safeZoneSize) * 0.5f;
            }
            catch
            {
                return 0f;
            }
        }

        private static void DrawTextNormalized(string value, float x, float y, float scale, Font font, Color color, bool rightAligned = false)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            Function.Call(Hash.SET_TEXT_FONT, (int)font);
            Function.Call(Hash.SET_TEXT_SCALE, 1.0f, scale);
            Function.Call(Hash.SET_TEXT_COLOUR, color.R, color.G, color.B, color.A);
            Function.Call(Hash.SET_TEXT_DROPSHADOW, 0, 0, 0, 0, 255);
            Function.Call(Hash.SET_TEXT_EDGE, 1, 0, 0, 0, 205);
            Function.Call(Hash.SET_TEXT_OUTLINE);

            if (rightAligned)
            {
                Function.Call(Hash.SET_TEXT_JUSTIFICATION, 2);
                Function.Call(Hash.SET_TEXT_WRAP, 0.0f, x);
                Function.Call(Hash.SET_TEXT_RIGHT_JUSTIFY, true);
            }
            else
            {
                Function.Call(Hash.SET_TEXT_JUSTIFICATION, 1);
                Function.Call(Hash.SET_TEXT_WRAP, x, 1.0f);
                Function.Call(Hash.SET_TEXT_RIGHT_JUSTIFY, false);
            }

            Function.Call(Hash.BEGIN_TEXT_COMMAND_DISPLAY_TEXT, "STRING");
            Function.Call(Hash.ADD_TEXT_COMPONENT_SUBSTRING_PLAYER_NAME, value);
            Function.Call(Hash.END_TEXT_COMMAND_DISPLAY_TEXT, x, y, 0);
        }

        public static void InstallModKit(this Vehicle vehicle)
        {
            if (vehicle == null)
            {
                return;
            }

            Function.Call(Hash.SET_VEHICLE_MOD_KIT, vehicle.Handle, 0);
        }

        public static bool IsWantedAndPoliceTrackingPlayer()
        {
            if (Game.Player == null || Game.Player.Character == null
                || !Game.Player.Character.Exists())
            {
                return false;
            }

            int playerHandle = Game.Player.Handle;
            if (Function.Call<int>(Hash.GET_PLAYER_WANTED_LEVEL, playerHandle) <= 0)
            {
                _nearbyPoliceCanSeePlayer = false;
                return false;
            }

            try
            {
                if (!Function.Call<bool>((Hash)ArePlayerStarsGreyedOutNative, playerHandle))
                {
                    return true;
                }

                if (Function.Call<bool>((Hash)0xB0034A223497FFCBUL)
                    || Function.Call<bool>((Hash)0x797AC7CB535BA28FUL)
                    || Function.Call<bool>((Hash)0xB16FCE9DDC7BA182UL)
                    || Function.Call<bool>((Hash)0x5C544BC6C57AC575UL))
                {
                    return true;
                }

                return IsNearbyPoliceOfficerSeeingPlayer(Game.Player.Character);
            }
            catch
            {
                return true;
            }
        }

        private static bool IsNearbyPoliceOfficerSeeingPlayer(Ped player)
        {
            int now = Game.GameTime;
            if (_nearbyPoliceSightPlayerHandle == player.Handle
                && _nearbyPoliceSightLastTime >= 0
                && now >= _nearbyPoliceSightLastTime
                && now - _nearbyPoliceSightLastTime < NearbyPoliceSightProbeMs)
            {
                return _nearbyPoliceCanSeePlayer;
            }

            _nearbyPoliceSightPlayerHandle = player.Handle;
            _nearbyPoliceSightLastTime = now;
            _nearbyPoliceCanSeePlayer = false;

            if (player.Position.DistanceToSquared(EnterTriggerPosition) > 75.0f * 75.0f)
            {
                return false;
            }

            Vehicle playerVehicle = player.CurrentVehicle;
            int visibleTarget = playerVehicle != null && playerVehicle.Exists()
                ? playerVehicle.Handle : player.Handle;

            foreach (Ped officer in World.GetNearbyPeds(player, NearbyPoliceSightRange))
            {
                if (officer == null || !officer.Exists() || officer.Handle == player.Handle)
                {
                    continue;
                }

                int pedType = Function.Call<int>(Hash.GET_PED_TYPE, officer.Handle);
                if (pedType != 6 && pedType != 27 && pedType != 29)
                {
                    continue;
                }

                if (Function.Call<bool>(Hash.IS_PED_DEAD_OR_DYING, officer.Handle, true)
                    || !Function.Call<bool>(Hash.IS_PED_FACING_PED, officer.Handle,
                        player.Handle, 80.0f))
                {
                    continue;
                }

                if (Function.Call<bool>(Hash.HAS_ENTITY_CLEAR_LOS_TO_ENTITY,
                    officer.Handle, visibleTarget, 17))
                {
                    _nearbyPoliceCanSeePlayer = true;
                    break;
                }
            }

            return _nearbyPoliceCanSeePlayer;
        }

        public static void ClearWorkshopWantedLevelAfterRespray()
        {
            if (Game.Player != null &&
                Function.Call<int>(Hash.GET_PLAYER_WANTED_LEVEL, Game.Player.Handle) > 0)
            {
                Function.Call(Hash.CLEAR_PLAYER_WANTED_LEVEL, Game.Player.Handle);
                Logger.Debug("Wanted level cleared after a confirmed vehicle respray.");
            }
        }

        public static void MarkWorkshopVehicleAsOwned(Vehicle target)
        {
            if (target == null || !target.Exists())
            {
                return;
            }

            try
            {
                Function.Call(Hash.SET_VEHICLE_HAS_BEEN_OWNED_BY_PLAYER, target.Handle, true);
            }
            catch (Exception ex)
            {
                Logger.Debug("Could not update native vehicle ownership: " + ex.Message);
            }
        }

        public static void TransferWorkshopVehicleIdentity(Vehicle original, Vehicle replacement)
        {
            if (original == null || replacement == null || !original.Exists() || !replacement.Exists())
            {
                return;
            }

            try
            {
                replacement.IsPersistent = original.IsPersistent;
                MarkWorkshopVehicleAsOwned(replacement);
            }
            catch (Exception ex)
            {
                Logger.Debug("Could not transfer native vehicle identity: " + ex.Message);
            }
        }


        private static readonly int[] FamilyModelHashes = { new Model("issi2").Hash, new Model("sentinel2").Hash };
        private const int StoryFamilyRecordOffset = 1211;
        private static int _familyWorkshopHandle;
        private static int _familyWorkshopKind = -1;

        private static bool IsEnhancedStoryRecordLayout()
        {
            bool enhanced = IsEnhancedGameBuild();
            try
            {
                Version version = Game.FileVersion;
                if (version != null && version.Major >= 2) enhanced = true;
            }
            catch { }
            return enhanced;
        }

        private static bool IsSupportedStoryVehicleBuild(bool enhanced)
        {
            Version version = Game.FileVersion;
            return version != null && (enhanced
                ? version.Build == 1158 && version.Revision == 16
                : version.Build == 3889 && version.Revision == 0);
        }

        private static string NormalizeStoryPlate(string plate)
        {
            return (plate ?? string.Empty).Trim().ToUpperInvariant();
        }

        private static bool TryFindStoryFamilyVehicleSaveRecord(Vehicle target, int kind, out int record)
        {
            record = -1;
            if (target == null || !target.Exists() || kind < 0 || kind >= FamilyModelHashes.Length
                || target.Model.Hash != FamilyModelHashes[kind]
                || Function.Call<bool>(Hash.NETWORK_IS_GAME_IN_PROGRESS)) return false;

            bool enhanced = IsEnhancedStoryRecordLayout();
            if (!IsSupportedStoryVehicleBuild(enhanced)) return false;

            int storedRecords = enhanced ? 120306 : 120279;
            int familyRecords = storedRecords + StoryFamilyRecordOffset;
            int familyIndex = kind == 0 ? 1 : 0;
            int candidate = familyRecords + 2 + familyIndex * StoryVehicleRecordSize;
            if (!HasStoryGlobal(familyRecords) || !HasStoryGlobal(candidate + StoryVehicleRecordSize - 1)
                || ReadStoryGlobal(familyRecords) != 1
                || ReadStoryGlobal(familyRecords + 1) != FamilyModelHashes.Length
                || !MatchesStoryVehicleRecord(candidate, target.Model.Hash))
            {
                return false;
            }

            record = candidate;
            return true;
        }

        private static string ReadStoryRecordPlate(int record)
        {
            if (!HasStoryGlobal(record + 28)) return string.Empty;
            byte[] bytes = new byte[16];
            System.Runtime.InteropServices.Marshal.Copy(GlobalVariable.Get(record + 27).MemoryAddress,
                bytes, 0, bytes.Length);
            int length = Array.IndexOf(bytes, (byte)0);
            if (length < 0) length = bytes.Length;
            return NormalizeStoryPlate(System.Text.Encoding.ASCII.GetString(bytes, 0, length));
        }

        private static int GetStoryFamilyVehicleKind(Vehicle target)
        {
            if (target == null || !target.Exists()) return -1;
            string plate = NormalizeStoryPlate(target.Mods.LicensePlate);
            if (string.IsNullOrEmpty(plate)) return -1;
            for (int kind = 0; kind < FamilyModelHashes.Length; kind++)
            {
                if (target.Model.Hash != FamilyModelHashes[kind]) continue;
                int record;
                if (TryFindStoryFamilyVehicleSaveRecord(target, kind, out record)
                    && plate == ReadStoryRecordPlate(record)) return kind;
            }
            return -1;
        }

        public static void RememberStoryFamilyVehicleOnWorkshopEntry(Vehicle target)
        {
            _familyWorkshopHandle = 0;
            _familyWorkshopKind = -1;
            if (Function.Call<bool>(Hash.NETWORK_IS_GAME_IN_PROGRESS)) return;
            int kind = GetStoryFamilyVehicleKind(target);
            if (kind < 0) return;
            _familyWorkshopHandle = target.Handle;
            _familyWorkshopKind = kind;
        }

        private static bool TryCommitStoryFamilyVehicle(Vehicle target, StoryVehicleChanges changes)
        {
            int kind = target != null && target.Exists() && target.Handle == _familyWorkshopHandle
                ? _familyWorkshopKind : -1;
            _familyWorkshopHandle = 0;
            _familyWorkshopKind = -1;
            if (kind < 0) return false;

            int record;
            if (!TryFindStoryFamilyVehicleSaveRecord(target, kind, out record))
            {
                Logger.Debug("Family-vehicle native save skipped: Rockstar save record not verified.");
                return true;
            }

            if (target.Handle != _storyWorkshopVehicleHandle || target.Model.Hash != _storyWorkshopVehicleModel
                || Game.Player.Character.CurrentVehicle?.Handle != target.Handle
                || string.IsNullOrEmpty(_storyWorkshopEntryPlate)
                || ReadStoryRecordPlate(record) != _storyWorkshopEntryPlate)
            {
                Logger.Debug("Family-vehicle save skipped: the workshop car no longer matches its Story Mode record.");
                return true;
            }

            if (!SaveStoryVehicleChanges(target, changes, record, -1)) return true;

            Logger.Debug("Committed family-vehicle upgrades to Rockstar Story Mode record: "
                + (kind == 0 ? "Tracey's Issi" : "Amanda's Sentinel") + ".");
            return true;
        }

        private const int StoryVehicleRecordSize = 98;
        private const int StoryVehicleSlotSize = 295;
        private const int StoryVehicleOwnerCount = 3;
        private const int StoryTrackedVehicleCount = 9;
        private static readonly int[] StoryPlayerModels =
        {
            new Model("player_zero").Hash,
            new Model("player_one").Hash,
            new Model("player_two").Hash
        };
        private static int _storyWorkshopVehicleHandle;
        private static int _storyWorkshopVehicleModel;
        private static string _storyWorkshopEntryPlate;

        private static void RememberStoryVehicleOnWorkshopEntry(Vehicle target)
        {
            _storyWorkshopBaseline = null;
            _storyWorkshopVehicleHandle = 0;
            _storyWorkshopVehicleModel = 0;
            _storyWorkshopEntryPlate = null;
            if (Function.Call<bool>(Hash.NETWORK_IS_GAME_IN_PROGRESS)
                || !IsSupportedStoryVehicleBuild(IsEnhancedStoryRecordLayout()))
            {
                return;
            }

            _storyWorkshopVehicleHandle = target.Handle;
            _storyWorkshopVehicleModel = target.Model.Hash;
            _storyWorkshopEntryPlate = NormalizeStoryPlate(target.Mods.LicensePlate);
        }

        private static int ReadStoryGlobal(int index)
        {
            return GlobalVariable.Get(index).Read<int>();
        }

        private static bool HasStoryGlobal(int index)
        {
            return GlobalVariable.Get(index).MemoryAddress != IntPtr.Zero;
        }

        private static bool MatchesStoryVehicleRecord(int record, int model)
        {
            return ReadStoryGlobal(record) == model
                && ReadStoryGlobal(record + 11) == 12
                && ReadStoryGlobal(record + 31) == 49
                && ReadStoryGlobal(record + 81) == 2;
        }

        private static bool TryFindPersonalVehicleSaveRecords(Vehicle target, out int storedRecord, out int activeRecord)
        {
            storedRecord = -1;
            activeRecord = -1;
            if (target == null || !target.Exists() || Game.Player?.Character == null
                || Game.Player.Character.CurrentVehicle?.Handle != target.Handle
                || Function.Call<bool>(Hash.NETWORK_IS_GAME_IN_PROGRESS))
            {
                return false;
            }

            bool enhanced = IsEnhancedStoryRecordLayout();
            if (!IsSupportedStoryVehicleBuild(enhanced))
            {
                Logger.Debug("Personal-vehicle save skipped: unsupported game build.");
                return false;
            }

            if (target.Handle != _storyWorkshopVehicleHandle || target.Model.Hash != _storyWorkshopVehicleModel
                || string.IsNullOrEmpty(_storyWorkshopEntryPlate))
            {
                Logger.Debug("Personal-vehicle save skipped: workshop vehicle identity changed.");
                return false;
            }

            int trackedHandles = enhanced ? 99817 : 99792;
            int trackedOwners = enhanced ? 99827 : 99802;
            int currentRecords = enhanced ? 101915 : 101890;
            int currentHandles = enhanced ? 102214 : 102189;
            int storedRecords = enhanced ? 120306 : 120279;

            if (!HasStoryGlobal(trackedHandles + StoryTrackedVehicleCount)
                || !HasStoryGlobal(trackedOwners + StoryTrackedVehicleCount)
                || !HasStoryGlobal(currentRecords + StoryVehicleOwnerCount * StoryVehicleRecordSize)
                || !HasStoryGlobal(currentHandles + StoryVehicleOwnerCount)
                || !HasStoryGlobal(storedRecords))
            {
                Logger.Debug("Personal-vehicle save skipped: native "
                    + (enhanced ? "Enhanced" : "Legacy") + " Story Mode globals not verified.");
                return false;
            }

            int recordCount = ReadStoryGlobal(storedRecords);
            if (recordCount != 3 && recordCount != 4)
            {
                Logger.Debug("Personal-vehicle save skipped: native Story Mode record layout not verified.");
                return false;
            }

            if (ReadStoryGlobal(trackedHandles) != StoryTrackedVehicleCount
                || ReadStoryGlobal(trackedOwners) != StoryTrackedVehicleCount
                || ReadStoryGlobal(currentRecords) != StoryVehicleOwnerCount
                || ReadStoryGlobal(currentHandles) != StoryVehicleOwnerCount)
            {
                Logger.Debug("Personal-vehicle save skipped: vehicle arrays did not match the expected layout.");
                return false;
            }

            int owner = -1;
            for (int i = 0; i < StoryTrackedVehicleCount; i++)
            {
                if (ReadStoryGlobal(trackedHandles + 1 + i) == target.Handle)
                {
                    int trackedOwner = ReadStoryGlobal(trackedOwners + 1 + i);
                    if (trackedOwner >= 0 && trackedOwner < StoryVehicleOwnerCount)
                    {
                        owner = trackedOwner;
                        break;
                    }
                }
            }

            bool matchedCurrentVehicle = false;
            if (owner < 0)
            {
                int player = Array.IndexOf(StoryPlayerModels, Game.Player.Character.Model.Hash);
                if (player >= 0 && ReadStoryGlobal(currentHandles + 1 + player) == target.Handle)
                {
                    owner = player;
                    matchedCurrentVehicle = true;
                }
            }

            if (owner < 0)
            {
                Logger.Debug("Personal-vehicle save skipped: car is not in Rockstar's tracked-vehicle list.");
                return false;
            }

            int preferredSlot = Function.Call<bool>(Hash.IS_THIS_MODEL_A_BIKE, target.Model.Hash) ? 1 : 0;
            int matchedSlot = -1;
            for (int slot = 0; slot < recordCount; slot++)
            {
                int slotBase = storedRecords + 1 + slot * StoryVehicleSlotSize;
                int candidate = slotBase + 1 + owner * StoryVehicleRecordSize;
                if (!HasStoryGlobal(candidate + 97)
                    || ReadStoryGlobal(slotBase) != StoryVehicleOwnerCount
                    || !MatchesStoryVehicleRecord(candidate, target.Model.Hash)
                    || ReadStoryRecordPlate(candidate) != _storyWorkshopEntryPlate)
                {
                    continue;
                }

                if (slot == preferredSlot)
                {
                    matchedSlot = slot;
                    storedRecord = candidate;
                    break;
                }

                if (matchedSlot >= 0)
                {
                    Logger.Debug("Personal-vehicle save skipped: multiple Rockstar records match this vehicle model.");
                    return false;
                }

                matchedSlot = slot;
                storedRecord = candidate;
            }

            if (storedRecord < 0)
            {
                Logger.Debug("Personal-vehicle save skipped: no Rockstar save record matches this tracked vehicle."
                    + " profile=" + (enhanced ? "Enhanced" : "Legacy")
                    + " owner=" + owner + " model=" + target.Model.Hash);
                return false;
            }

            int candidateActive = currentRecords + 1 + owner * StoryVehicleRecordSize;
            if (ReadStoryGlobal(currentHandles + 1 + owner) == target.Handle
                && MatchesStoryVehicleRecord(candidateActive, target.Model.Hash)
                && ReadStoryRecordPlate(candidateActive) == _storyWorkshopEntryPlate)
            {
                activeRecord = candidateActive;
            }

            Logger.Debug("Personal-vehicle Rockstar record matched: owner=" + owner
                + " slot=" + matchedSlot + (matchedCurrentVehicle ? " (current Story Mode vehicle)." : "."));
            return true;
        }

        private static StoryVehicleState ReadStoryVehicleState(Vehicle target)
        {
            int handle = target.Handle;
            var fields = new Dictionary<int, int>();
            OutputArgument primary = new OutputArgument();
            OutputArgument secondary = new OutputArgument();
            OutputArgument pearl = new OutputArgument();
            OutputArgument rim = new OutputArgument();
            Function.Call(Hash.GET_VEHICLE_COLOURS, handle, primary, secondary);
            Function.Call(Hash.GET_VEHICLE_EXTRA_COLOURS, handle, pearl, rim);
            fields.Add(5, primary.GetResult<int>());
            fields.Add(6, secondary.GetResult<int>());
            fields.Add(7, pearl.GetResult<int>());
            fields.Add(8, rim.GetResult<int>());

            for (int extra = 1; extra <= 12; extra++)
            {
                fields.Add(11 + extra,
                    Function.Call<bool>(Hash.IS_VEHICLE_EXTRA_TURNED_ON, handle, extra) ? 1 : 0);
            }

            fields.Add(26, Function.Call<int>(Hash.GET_VEHICLE_NUMBER_PLATE_TEXT_INDEX, handle));
            string plate = target.Mods.LicensePlate ?? string.Empty;

            for (int mod = 0; mod < 49; mod++)
            {
                int stored;
                if (mod >= 17 && mod <= 21)
                {
                    stored = Function.Call<bool>(Hash.IS_TOGGLE_MOD_ON, handle, mod) ? 1 : 0;
                }
                else if (mod == 22)
                {
                    if (!Function.Call<bool>(Hash.IS_TOGGLE_MOD_ON, handle, mod)) stored = 0;
                    else
                    {
                        int xenon = Function.Call<int>(Hash.GET_VEHICLE_XENON_LIGHT_COLOR_INDEX, handle);
                        stored = xenon == 255 ? 1 : xenon + 2;
                    }
                }
                else stored = Function.Call<int>(Hash.GET_VEHICLE_MOD, handle, mod) + 1;
                fields.Add(32 + mod, stored);
            }
            fields.Add(82, Function.Call<bool>(Hash.GET_VEHICLE_MOD_VARIATION, handle, 23) ? 1 : 0);
            fields.Add(83, Function.Call<bool>(Hash.GET_VEHICLE_MOD_VARIATION, handle, 24) ? 1 : 0);

            OutputArgument smokeR = new OutputArgument();
            OutputArgument smokeG = new OutputArgument();
            OutputArgument smokeB = new OutputArgument();
            Function.Call(Hash.GET_VEHICLE_TYRE_SMOKE_COLOR, handle, smokeR, smokeG, smokeB);
            fields.Add(84, smokeR.GetResult<int>());
            fields.Add(85, smokeG.GetResult<int>());
            fields.Add(86, smokeB.GetResult<int>());
            fields.Add(87, Function.Call<int>(Hash.GET_VEHICLE_WINDOW_TINT, handle));
            fields.Add(88, Function.Call<bool>(Hash.GET_VEHICLE_TYRES_CAN_BURST, handle) ? 1 : 0);
            fields.Add(89, Function.Call<int>(Hash.GET_VEHICLE_LIVERY, handle));
            fields.Add(90, Function.Call<int>(Hash.GET_VEHICLE_WHEEL_TYPE, handle));

            int neonFlags = 0;
            for (int side = 0; side < 4; side++)
            {
                int bit = side == 0 ? 30 : side == 1 ? 31 : side == 2 ? 28 : 29;
                if (Function.Call<bool>(Hash.GET_VEHICLE_NEON_ENABLED, handle, side)) neonFlags |= 1 << bit;
            }
            fields.Add(StoryNeonField, neonFlags);
            OutputArgument neonR = new OutputArgument();
            OutputArgument neonG = new OutputArgument();
            OutputArgument neonB = new OutputArgument();
            Function.Call(Hash.GET_VEHICLE_NEON_COLOUR, handle, neonR, neonG, neonB);
            fields.Add(93, neonR.GetResult<int>());
            fields.Add(94, neonG.GetResult<int>());
            fields.Add(95, neonB.GetResult<int>());
            return new StoryVehicleState(fields, plate);
        }

        public static void CommitStoryPersonalVehicleOnWorkshopExit()
        {
            try
            {
                int stored, active;
                if (veh == null || !veh.Exists()) return;
                if (Function.Call<bool>(Hash.NETWORK_IS_GAME_IN_PROGRESS)) return;

                if (_storyWorkshopBaseline == null || veh.Handle != _storyWorkshopVehicleHandle
                    || veh.Model.Hash != _storyWorkshopVehicleModel)
                {
                    return;
                }

                StoryVehicleChanges changes = _storyWorkshopBaseline.ChangesTo(ReadStoryVehicleState(veh));
                if (changes.IsEmpty)
                {
                    Logger.Debug("No changes to save for the Story Mode vehicle.");
                    return;
                }

                if (TryCommitStoryFamilyVehicle(veh, changes)) return;
                if (!TryFindPersonalVehicleSaveRecords(veh, out stored, out active)) return;
                if (!SaveStoryVehicleChanges(veh, changes, stored, active)) return;
                Logger.Debug("Committed personal-vehicle upgrades to Rockstar Story Mode records: "
                    + "stored=" + stored + ", active=" + (active >= 0 ? active.ToString() : "not tracked") + ".");
            }
            catch (Exception ex)
            {
                Logger.Debug("Personal-vehicle native save skipped: " + ex.Message);
            }
            finally
            {
                _storyWorkshopVehicleHandle = 0;
                _storyWorkshopVehicleModel = 0;
                _storyWorkshopEntryPlate = null;
                _storyWorkshopBaseline = null;
                _familyWorkshopHandle = 0;
                _familyWorkshopKind = -1;
            }
        }

        public static int GetMod(this Vehicle vehicle, VehicleMod modType)
        {
            try
            {
                if (vehicle == null)
                {
                    return -1;
                }

                return Function.Call<int>(Hash.GET_VEHICLE_MOD, vehicle.Handle, (int)modType);
            }
            catch
            {
                return -1;
            }
        }

        public static int GetModCount(this Vehicle vehicle, VehicleMod modType)
        {
            try
            {
                if (vehicle == null)
                {
                    return 0;
                }

                return Function.Call<int>(Hash.GET_NUM_VEHICLE_MODS, vehicle.Handle, (int)modType);
            }
            catch
            {
                return 0;
            }
        }

        public static void ToggleMod(this Vehicle vehicle, VehicleToggleMod modType, bool enabled)
        {
            try
            {
                if (vehicle != null)
                {
                    vehicle.Mods[modType].IsInstalled = enabled;
                }
            }
            catch
            {
            }
        }

        public static bool IsToggleModOn(this Vehicle vehicle, VehicleToggleMod modType)
        {
            try
            {
                return vehicle != null && vehicle.Mods[modType].IsInstalled;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsNeonLightsOn(this Vehicle vehicle, VehicleNeonLight light)
        {
            if (vehicle == null)
            {
                return false;
            }

            return Function.Call<bool>(Hash.GET_VEHICLE_NEON_ENABLED, vehicle.Handle, (int)light);
        }

        public static void OpenDoor(this Vehicle vehicle, int doorIndex, bool loose, bool instantly)
        {
            if (vehicle == null)
            {
                return;
            }

            Function.Call(Hash.SET_VEHICLE_DOOR_OPEN, vehicle.Handle, doorIndex, loose, instantly);
        }

        public static void OpenDoor(this Vehicle vehicle, VehicleDoorIndex doorIndex, bool loose, bool instantly)
        {
            OpenDoor(vehicle, (int)doorIndex, loose, instantly);
        }

        public static void CloseDoor(this Vehicle vehicle, int doorIndex, bool instantly)
        {
            if (vehicle == null)
            {
                return;
            }

            Function.Call(Hash.SET_VEHICLE_DOOR_SHUT, vehicle.Handle, doorIndex, instantly);
        }

        public static void CloseDoor(this Vehicle vehicle, VehicleDoorIndex doorIndex, bool instantly)
        {
            CloseDoor(vehicle, (int)doorIndex, instantly);
        }

        public static Vehicle CreateVehicle(string VehicleModel, int VehicleHash, Vector3 Position, float Heading = 0)
        {
            Vehicle Result = null;
            if (VehicleModel == "")
            {
                var model = new Model(VehicleHash);
                model.Request(250);
                if (model.IsInCdImage && model.IsValid)
                {
                    while (!model.IsLoaded)
                    {
                        Script.Wait(50);
                    }
                    Result = WorldCreateVehicle(model, Position, Heading);
                }
                model.MarkAsNoLongerNeeded();
            }
            else
            {
                var model = new Model(VehicleModel);
                model.Request(250);
                if (model.IsInCdImage && model.IsValid)
                {
                    while (!model.IsLoaded)
                    {
                        Script.Wait(50);
                    }
                    Result = WorldCreateVehicle(model, Position, Heading);
                }
                model.MarkAsNoLongerNeeded();
            }
            return Result;
        }

        public static Vehicle WorldCreateVehicle(Model model, Vector3 position, float heading = 0F)
        {
            if (!model.IsVehicle || !model.Request(1000))
            {
                return null;
            }

            return World.CreateVehicle(model, position, heading);
        }

        private static bool? _isEnhancedGameBuild;

        internal static bool IsEnhancedGameBuild()
        {
            if (_isEnhancedGameBuild.HasValue)
            {
                return _isEnhancedGameBuild.Value;
            }

            try
            {
                bool isEnhanced = System.Diagnostics.Process.GetCurrentProcess().ProcessName.IndexOf("Enhanced", StringComparison.OrdinalIgnoreCase) >= 0;
                _isEnhancedGameBuild = isEnhanced;
                return isEnhanced;
            }
            catch
            {
                return false;
            }
        }

        internal static int GetBennysInteriorId(out int referenceProbeInteriorId, out int workshopInteriorId)
        {
            referenceProbeInteriorId = GetInteriorID(new Vector3(-205.8687f, -1314.41f, 30.47519f));
            workshopInteriorId = GetInteriorID(new Vector3(-211.798f, -1324.292f, 30.37535f));
            return referenceProbeInteriorId != 0 ? referenceProbeInteriorId : workshopInteriorId;
        }

        private static void ProbeBennysDlcInterior()
        {
            if (Game.GameTime < _nextBennysInteriorProbeTime)
            {
                return;
            }

            _nextBennysInteriorProbeTime = Game.GameTime + BennysInteriorProbeDelayMs;

            try
            {
                int referenceInteriorId;
                int workshopInteriorId;
                int externalInteriorId = GetBennysInteriorId(out referenceInteriorId, out workshopInteriorId);

                if (externalInteriorId == 0
                    || !Function.Call<bool>(Hash.IS_VALID_INTERIOR, externalInteriorId))
                {
                    return;
                }

                bennyIntID = externalInteriorId;

                if (!_bennysDlcInteriorLogged && (!IsEnhancedGameBuild() || !LoadBennys))
                {
                    _bennysDlcInteriorLogged = true;
                    Logger.Log("Benny's workshop interior detected. interiorId=" + externalInteriorId);
                }
            }
            catch (Exception ex)
            {
                Logger.Debug("Benny's workshop interior probe failed. " + ex.Message);
            }
        }

        public static void LoadMPDLCMap()
        {
            Function.Call(Hash.REQUEST_COLLISION_AT_COORD, -211.798f, -1324.292f, 30.37535f);
            Function.Call(Hash.REQUEST_ADDITIONAL_COLLISION_AT_COORD, -211.798f, -1324.292f, 30.37535f);
            Function.Call(Hash.REQUEST_COLLISION_AT_COORD, -205.8687f, -1314.41f, 30.47519f);
            Function.Call(Hash.REQUEST_ADDITIONAL_COLLISION_AT_COORD, -205.8687f, -1314.41f, 30.47519f);
            ProbeBennysDlcInterior();
        }

        internal static void UpdateBennysDlcInterior()
        {
            ProbeBennysDlcInterior();
        }

        public static void LoadMPDLCMapMissingObjects()
        {
            int TID2 = Function.Call<int>(Hash.GET_INTERIOR_AT_COORDS, -1155.31005, -1518.5699, 10.6300001); //Floyd Apartment
            int MID = Function.Call<int>(Hash.GET_INTERIOR_AT_COORDS, -802.31097, 175.05599, 72.84459); //Michael House
            int FID1 = Function.Call<int>(Hash.GET_INTERIOR_AT_COORDS, -9.96562, -1438.54003, 31.101499); //Franklin Aunt House
            int FID2 = Function.Call<int>(Hash.GET_INTERIOR_AT_COORDS, 0.91675, 528.48498, 174.628005); //Franklin House

            int WODID = Function.Call<int>(Hash.GET_INTERIOR_AT_COORDS, -172.983001, 494.032989, 137.654006); //3655 Wild Oats
            int NCAID1 = Function.Call<int>(Hash.GET_INTERIOR_AT_COORDS, 340.941009, 437.17999, 149.389999); //2044 North Conker
            int NCAID2 = Function.Call<int>(Hash.GET_INTERIOR_AT_COORDS, 373.0230102, 416.1050109, 145.70100402); //2045 North Conker
            int HCAID1 = Function.Call<int>(Hash.GET_INTERIOR_AT_COORDS, -676.1270141, 588.6119995, 145.16999816); //2862 Hillcrest Avenue
            int HCAID2 = Function.Call<int>(Hash.GET_INTERIOR_AT_COORDS, -763.10699462, 615.90600585, 144.139999); //2868 Hillcrest Avenue
            int HCAID3 = Function.Call<int>(Hash.GET_INTERIOR_AT_COORDS, -857.79797363, 682.56298828, 152.6529998); //2874 Hillcrest Avenue
            int MRID = Function.Call<int>(Hash.GET_INTERIOR_AT_COORDS, -572.60998535, 653.13000488, 145.63000488); //2117 Milton Road
            int WMDID = Function.Call<int>(Hash.GET_INTERIOR_AT_COORDS, 120.5, 549.952026367, 184.09700012207); //3677 Whispymound Drive
            int MWTDID = Function.Call<int>(Hash.GET_INTERIOR_AT_COORDS, -1288, 440.74798583, 97.694602966); //2113 Mad Wayne Thunder Drive

            ActivateAndRefreshInteriorEntitySets(FID1, "V_57_FranklinStuff");
            ActivateAndRefreshInteriorEntitySets(TID2, "swap_clean_apt", "layer_whiskey", "layer_sextoys_a", "swap_mrJam_A", "swap_sofa_A");
            ActivateAndRefreshInteriorEntitySets(MID, "V_Michael_bed_tidy", "V_Michael_L_Items", "V_Michael_S_Items", "V_Michael_D_Items", "V_Michael_M_Items", "Michael_premier", "V_Michael_plane_ticket");
            ActivateAndRefreshInteriorEntitySets(FID2, "franklin_settled", "franklin_unpacking", "bong_and_wine", "progress_flyer", "progress_tshirt", "progress_tux", "unlocked");
            ActivateAndRefreshInteriorEntitySets(WODID, "Stilts_Kitchen_Window");
            ActivateAndRefreshInteriorEntitySets(NCAID1, "Stilts_Kitchen_Window");
            ActivateAndRefreshInteriorEntitySets(NCAID2, "Stilts_Kitchen_Window");
            ActivateAndRefreshInteriorEntitySets(HCAID1, "Stilts_Kitchen_Window");
            ActivateAndRefreshInteriorEntitySets(HCAID2, "Stilts_Kitchen_Window");
            ActivateAndRefreshInteriorEntitySets(HCAID3, "Stilts_Kitchen_Window");
            ActivateAndRefreshInteriorEntitySets(MRID, "Stilts_Kitchen_Window");
            ActivateAndRefreshInteriorEntitySets(WMDID, "Stilts_Kitchen_Window");
            ActivateAndRefreshInteriorEntitySets(MWTDID, "Stilts_Kitchen_Window");
        }

        private static void ActivateAndRefreshInteriorEntitySets(int interiorId, params string[] entitySets)
        {
            if (interiorId == 0 || !Function.Call<bool>(Hash.IS_VALID_INTERIOR, interiorId))
            {
                return;
            }

            foreach (string entitySet in entitySets)
            {
                Function.Call(Hash.ACTIVATE_INTERIOR_ENTITY_SET, interiorId, entitySet);
            }

            Function.Call(Hash.REFRESH_INTERIOR, interiorId);
        }

        public static void DisplayHelpTextThisFrame(string helpText, int Shape = -1)
        {
            Function.Call(Hash.BEGIN_TEXT_COMMAND_DISPLAY_HELP, "CELL_EMAIL_BCON");
            const int maxStringLength = 99;

            int i = 0;
            while (i < helpText.Length)
            {
                Function.Call(Hash.ADD_TEXT_COMPONENT_SUBSTRING_PLAYER_NAME, helpText.Substring(i, System.Math.Min(maxStringLength, helpText.Length - i)));
                i += maxStringLength;
            }
            Function.Call(Hash.END_TEXT_COMMAND_DISPLAY_HELP, 0, false, true, Shape);
        }

        public static int GetInteriorID(Vector3 interior)
        {
            return Function.Call<int>(Hash.GET_INTERIOR_AT_COORDS, interior.X, interior.Y, interior.Z);
        }

        public static Model LowriderUpgrade(Model model)
        {
            if (lowriderUpgrades.TryGetValue(model, out Tuple<Model, int> upgrade))
            {
                return upgrade.Item1;
            }

            return model;
        }

        public static bool TryGetLowriderBaseModel(Model upgradedModel, out Model baseModel)
        {
            foreach (Model candidate in lowriders)
            {
                if (LowriderUpgrade(candidate) == upgradedModel)
                {
                    baseModel = candidate;
                    return true;
                }
            }

            baseModel = upgradedModel;
            return false;
        }

        public enum ScreenEffect
        {
            SwitchHudIn,
            SwitchHudOut,
            FocusIn,
            FocusOut,
            MinigameEndNeutral,
            MinigameEndTrevor,
            MinigameEndFranklin,
            MinigameEndMichael,
            MinigameTransitionOut,
            MinigameTransitionIn,
            SwitchShortNeutralIn,
            SwitchShortFranklinIn,
            SwitchShortTrevorIn,
            SwitchShortMichaelIn,
            SwitchOpenMichaelIn,
            SwitchOpenFranklinIn,
            SwitchOpenTrevorIn,
            SwitchHudMichaelOut,
            SwitchHudFranklinOut,
            SwitchHudTrevorOut,
            SwitchShortFranklinMid,
            SwitchShortMichaelMid,
            SwitchShortTrevorMid,
            DeathFailOut,
            CamPushInNeutral,
            CamPushInFranklin,
            CamPushInMichael,
            CamPushInTrevor,
            SwitchSceneFranklin,
            SwitchSceneTrevor,
            SwitchSceneMichael,
            SwitchSceneNeutral,
            MpCelebWin,
            MpCelebWinOut,
            MpCelebLose,
            MpCelebLoseOut,
            DeathFailNeutralIn,
            DeathFailMpDark,
            DeathFailMpIn,
            MpCelebPreloadFade,
            PeyoteEndOut,
            PeyoteEndIn,
            PeyoteIn,
            PeyoteOut,
            MpRaceCrash,
            SuccessFranklin,
            SuccessTrevor,
            SuccessMichael,
            DrugsMichaelAliensFightIn,
            DrugsMichaelAliensFight,
            DrugsMichaelAliensFightOut,
            DrugsTrevorClownsFightIn,
            DrugsTrevorClownsFight,
            DrugsTrevorClownsFightOut,
            HeistCelebPass,
            HeistCelebPassBw,
            HeistCelebEnd,
            HeistCelebToast,
            MenuMgHeistIn,
            MenuMgTournamentIn,
            MenuMgSelectionIn,
            ChopVision,
            DmtFlightIntro,
            DmtFlight,
            DrugsDrivingIn,
            DrugsDrivingOut,
            SwitchOpenNeutralFib5,
            HeistLocate,
            MpJobLoad,
            RaceTurbo,
            MpIntroLogo,
            HeistTripSkipFade,
            MenuMgHeistOut,
            MpCoronaSwitch,
            MenuMgSelectionTint,
            SuccessNeutral,
            ExplosionJosh3,
            SniperOverlay,
            RampageOut,
            Rampage,
            DontTazemeBro,
        }

        public static void ScreenEffectStart(ScreenEffect effectName, int duration = 0, bool looped = false)
        {
            Function.Call((Hash)0x2206BF9A37B7F724UL, Enum.GetName(typeof(ScreenEffect), effectName), duration, looped);
        }

        public static string LocalizedModTypeName(VehicleMod modType)
        {
            if (!Function.Call<bool>(Hash.HAS_THIS_ADDITIONAL_TEXT_LOADED, "mod_mnu", 10))
            {
                Function.Call(Hash.CLEAR_ADDITIONAL_TEXT, 10, true);
                Function.Call(Hash.REQUEST_ADDITIONAL_TEXT, "mod_mnu", 10);
            }
            string cur = null;
            switch (modType)
            {
                case VehicleMod.FrontBumper:
                    cur = Gxt("CMOD_MOD_BUMF");
                    break;
                case VehicleMod.RearBumper:
                    cur = Gxt("CMOD_MOD_BUMR");
                    break;
                case VehicleMod.SideSkirt:
                    cur = Gxt("CMOD_MOD_SKI");
                    break;
                case VehicleMod.Armor:
                    cur = Gxt("CMOD_MOD_ARM");
                    break;
                case VehicleMod.Brakes:
                    cur = Gxt("CMOD_MOD_BRA");
                    break;
                case VehicleMod.Engine:
                    cur = Gxt("CMOD_MOD_ENG");
                    break;
                case VehicleMod.Suspension:
                    cur = Gxt("CMOD_MOD_SUS");
                    break;
                case VehicleMod.Transmission:
                    cur = Gxt("CMOD_MOD_TRN");
                    break;
                case VehicleMod.Horns:
                    cur = Gxt("CMOD_MOD_HRN");
                    break;
                case VehicleMod.FrontWheel:
                    if (!veh.Model.IsBike && veh.Model.IsBicycle)
                    {
                        cur = Gxt("CMOD_MOD_WHEM");
                        if (cur == "")
                        {
                            return "Wheels";
                        }
                    }
                    else
                    {
                        cur = Gxt("CMOD_WHE0_0");
                    }
                    break;
                case VehicleMod.RearWheel:
                    cur = Gxt("CMOD_WHE0_1");
                    break; //Bennys
                case VehicleMod.PlateHolder:
                    cur = Gxt("CMM_MOD_S0");
                    break;
                case VehicleMod.VanityPlates:
                    if (veh.Model == "elegy")
                    {
                        cur = Gxt("CMM_MOD_S40");
                    }
                    else if (arenavehicle.Contains(veh.Model))
                    {
                        cur = Gxt("collision_yzkcrh").ToLower().UppercaseFirstLetter(); //Rear Wibbles
                    }
                    else
                    {
                        cur = Gxt("CMM_MOD_S1");
                    }
                    break;
                case VehicleMod.TrimDesign:
                    if (veh.Model == "sultanrs")
                    {
                        cur = Gxt("CMM_MOD_S2b");
                    }
                    else
                    {
                        cur = Gxt("CMM_MOD_S2");
                    }
                    break;
                case VehicleMod.Ornaments:
                    if (arenavehicle.Contains(veh.Model))
                    {
                        cur = Gxt("CMM_MOD_S27");
                    }
                    else
                    {
                        cur = Gxt("CMM_MOD_S3");
                    }
                    break;
                case VehicleMod.Dashboard:
                    cur = Gxt("CMM_MOD_S4");
                    break;
                case VehicleMod.DialDesign:
                    cur = Gxt("CMM_MOD_S5");
                    break;
                case VehicleMod.DoorSpeakers:
                    cur = Gxt("CMM_MOD_S6");
                    break;
                case VehicleMod.Seats:
                    cur = Gxt("CMM_MOD_S7");
                    break;
                case VehicleMod.SteeringWheels:
                    cur = Gxt("CMM_MOD_S8");
                    break;
                case VehicleMod.ColumnShifterLevers:
                    cur = Gxt("CMM_MOD_S9");
                    break;
                case VehicleMod.Plaques:
                    if (arenavehicle.Contains(veh.Model))
                    {
                        cur = Gxt("collision_8itszix").ToLower().UppercaseFirstLetter(); //Decorations
                    }
                    else
                    {
                        cur = Gxt("CMM_MOD_S10");
                    }
                    break;
                case VehicleMod.Speakers:
                    if (arenavehicle.Contains(veh.Model))
                    {
                        cur = Gxt("MNU_WBAR"); //Wheelie Bar
                    }
                    else
                    {
                        cur = Gxt("CMM_MOD_S11");
                    }
                    break;
                case VehicleMod.Trunk:
                    cur = Gxt("CMM_MOD_S12");
                    break;
                case VehicleMod.Hydraulics:
                    cur = Gxt("CMM_MOD_S13");
                    break;
                case VehicleMod.EngineBlock:
                    cur = Gxt("CMM_MOD_S14");
                    break;
                case VehicleMod.AirFilter:
                    if (arenavehicle.Contains(veh.Model))
                    {
                        cur = Gxt("WT_BOOST");
                    }
                    else
                    {
                        switch (veh.Model.ToString().ToLowerInvariant())
                        {
                            case "sultanrs":
                            case "elegy":
                                cur = Gxt("CMM_MOD_S15b");
                                break;
                            default:
                                cur = Gxt("CMM_MOD_S15");
                                break;
                        }
                    }
                    break;
                case VehicleMod.Struts:
                    if (arenavehicle.Contains(veh.Model))
                    {
                        cur = Gxt("collision_64bkrs4"); //vertical jump
                    }
                    else
                    {
                        switch (veh.Model.ToString().ToLowerInvariant())
                        {
                            case "sultanrs":
                            case "banshee2":
                                cur = Gxt("CMM_MOD_S16b");
                                break;
                            default:
                                cur = Gxt("CMM_MOD_S16");
                                break;
                        }
                    }
                    break;
                case VehicleMod.ArchCover:
                    if (veh.Model == "sultanrs")
                    {
                        cur = Gxt("CMM_MOD_S17b");
                    }
                    else if (arenavehicle.Contains(veh.Model))
                    {
                        cur = Gxt("collision_h1pzbg").ToLower().UppercaseFirstLetter();
                    }
                    else
                    {
                        cur = Gxt("CMM_MOD_S17");
                    }
                    break;
                case VehicleMod.Aerials:
                    if (veh.Model == "sultanrs")
                    {
                        cur = Gxt("CMM_MOD_S18b");
                    }
                    else if (veh.Model == "btype3")
                    {
                        cur = Gxt("CMM_MOD_S18c");
                    }
                    else if (arenavehicle.Contains(veh.Model))
                    {
                        cur = Gxt("BLIP_320"); //spikes
                    }
                    else
                    {
                        cur = Gxt("CMM_MOD_S18");
                    }
                    break;
                case VehicleMod.Trim:
                    if (veh.Model == "sultanrs")
                    {
                        cur = Gxt("CMM_MOD_S19b");
                    }
                    else if (veh.Model == "btype3")
                    {
                        cur = Gxt("CMM_MOD_S19c");
                    }
                    else if (veh.Model == "virgo2")
                    {
                        cur = Gxt("CMM_MOD_S19d");
                    }
                    else if (arenavehicle.Contains(veh.Model))
                    {
                        cur = Gxt("collision_84p91l0").ToLower().UppercaseFirstLetter(); //blades
                    }
                    else
                    {
                        cur = Gxt("CMM_MOD_S19");
                    }
                    break;
                case VehicleMod.Tank:
                    if (veh.Model == "slamvan3")
                    {
                        cur = Gxt("CMM_MOD_S27");
                    }
                    else if (arenavehicle.Contains(veh.Model))
                    {
                        cur = Gxt("collision_6w0cd59");
                    }
                    else
                    {
                        cur = Gxt("CMM_MOD_S20");
                    }
                    break;
                case VehicleMod.Windows:
                    if (veh.Model == "btype3")
                    {
                        cur = Gxt("CMM_MOD_S21b");
                    }
                    else
                    {
                        cur = Gxt("CMM_MOD_S21");
                    }
                    break;
                case (VehicleMod)47:
                    if (veh.Model == "slamvan3")
                    {
                        cur = Gxt("SLVAN3_RDOOR");
                    }
                    else
                    {
                        cur = Gxt("CMM_MOD_S22");
                    }
                    break;
                case VehicleMod.Livery:
                    cur = Gxt("CMM_MOD_S23");
                    break; //I'm Not MentaL
                case VehicleMod.Fender:
                    if (veh.ClassType == VehicleClass.Motorcycles)
                    {
                        cur = Gxt("CMOD_SHIFTER_0");
                    }
                    else
                    {
                        cur = Gxt("CMOD_MOD_FEN");
                    }
                    break;
                case VehicleMod.Spoilers:
                    if (veh.ClassType == VehicleClass.Motorcycles)
                    {
                        if (veh.Model == "faggio3")
                        {
                            cur = Gxt("TOP_ANTENNA");
                        }
                        else
                        {
                            cur = Gxt("CMOD_MOD_BLT");
                        }
                    }
                    else
                    {
                        if (veh.Model == "btype3")
                        {
                            cur = Gxt("BT_SPARE2");
                        }
                        else
                        {
                            cur = Gxt("CMOD_MOD_SPO");
                        }
                    }
                    break;
                case VehicleMod.Frame:
                    if (veh.ClassType == VehicleClass.Motorcycles)
                    {
                        if (arenavehicle.Contains(veh.Model))
                        {
                            cur = Gxt("CMOD_ARMPL_N"); //Armor Plating
                        }
                        else
                        {
                            cur = Gxt("CMM_MOD_S14");
                        }
                    }
                    else if (arenavehicle.Contains(veh.Model))
                    {
                        cur = Gxt("CMOD_ARMPL_N"); //Armor Plating
                    }
                    else
                    {
                        if (veh.Model == "sultanrs")
                        {
                            cur = Gxt("TOP_CAGE");
                        }
                        else
                        {
                            cur = Gxt("CMOD_MOD_CHA");
                        }
                    }
                    break;
                case VehicleMod.Exhaust:
                    cur = Gxt("CMOD_MOD_MUF");
                    break;
                case VehicleMod.Grille:
                    switch (veh.Model.ToString().ToLowerInvariant())
                    {
                        case "avarus":
                            cur = Gxt("TOP_OIL");
                            break;
                        case "zr3802":
                            cur = Gxt("collision_832uimd"); //rear windshield
                            break;
                        default:
                            cur = Gxt("CMOD_MOD_GRL");
                            break;
                    }

                    break;
                case VehicleMod.Hood:
                    if (veh.ClassType == VehicleClass.Motorcycles)
                    {
                        cur = Gxt("CMM_MOD_S7");
                    }
                    else
                    {
                        cur = Gxt("CMOD_MOD_HOD");
                    }
                    break;
                case VehicleMod.Roof:
                    if (veh.ClassType == VehicleClass.Motorcycles)
                    {
                        if (veh.Model == "faggio3")
                        {
                            cur = Gxt("TOP_ANTENNAR");
                        }
                        else
                        {
                            cur = Gxt("CMOD_MOD_TNK");
                        }
                    }
                    else
                    {
                        if (veh.Model == "penetrator")
                        {
                            cur = Gxt("CMM_MOD_S43");
                        }
                        else if (veh.Model == "blazer4")
                        {
                            cur = Gxt("CMM_MOD_S17");
                        }
                        else if (arenavehicle.Contains(veh.Model))
                        {
                            cur = Gxt("CMOD_SEWEAP_N");
                        }
                        else
                        {
                            cur = Gxt("CMOD_MOD_ROF");
                        }
                    }
                    break;
                default:
                    cur = Function.Call<string>(Hash.GET_MOD_SLOT_NAME, veh.Handle, (int)modType);
                    if (DoesGXTEntryExist(cur))
                    {
                        cur = Gxt(cur);
                    }
                    break;
            }
            if (cur == "")
            {
                cur = $"*{Enum.GetName(typeof(VehicleMod), modType)}";
            }

            return cur;
        }

        public enum GroupName
        {
            NeonKits,
            NeonLayout,
            NeonColor,
            Headlights,
            Lights,
            Bumpers,
            Respray,
            Extras,
            Plate,
            License,
            Tires,
            WheelColor,
            WheelType,
            Turbo,
            Wheels,
            Windows,
            Upgrade,
            Upgrade2,
            Door,
            Bodyworks,
            Interior,
            Plates,
            Engine,
            PrimaryColor,
            SecondaryColor,
            LightColor,
            TertiaryColor,
            TrimColor,
            AccentColor,
            Repair,
            Livery,
            Weapons,
        }

        public static string LocalizedModGroupName(GroupName groupName)
        {
            if (!Function.Call<bool>(Hash.HAS_THIS_ADDITIONAL_TEXT_LOADED, "mod_mnu", 10))
            {
                Function.Call(Hash.CLEAR_ADDITIONAL_TEXT, 10, true);
                Function.Call(Hash.REQUEST_ADDITIONAL_TEXT, "mod_mnu", 10);
            }
            string cur = null;
            switch (groupName)
            {
                case GroupName.NeonKits:
                    cur = Gxt("CMOD_MOD_LGT_N");
                    break;
                case GroupName.Headlights:
                    cur = Gxt("CMOD_MOD_LGT_H");
                    break;
                case GroupName.Lights:
                    cur = Gxt("CMOD_MOD_LGT");
                    break;
                case GroupName.Bumpers:
                    if (veh.Model == "blazer4")
                    {
                        cur = Gxt("TOP_MUDFR");
                    }
                    else
                    {
                        cur = Gxt("CMOD_MOD_BUM");
                    }
                    break;
                case GroupName.Respray:
                    cur = Gxt("CMOD_MOD_COL");
                    break;
                case GroupName.Extras:
                    cur = Gxt("CMOD_MOD_GLD2");
                    break;
                case GroupName.Plate:
                    cur = Gxt("CMOD_MOD_PLA");
                    break;
                case GroupName.License:
                    cur = Gxt("CMOD_MOD_PLA2");
                    break;
                case GroupName.Tires:
                    cur = Gxt("CMOD_MOD_TYR");
                    break;
                case GroupName.WheelColor:
                    cur = Gxt("CMOD_MOD_WCL");
                    break;
                case GroupName.Turbo:
                    cur = Gxt("CMOD_MOD_TUR");
                    break;
                case GroupName.Wheels:
                    cur = Gxt("CMOD_MOD_WHEM");
                    break;
                case GroupName.Windows:
                    cur = Gxt("CMOD_MOD_WIN");
                    break;
                case GroupName.Upgrade:
                    cur = Gxt("CMM_MOD_LOW");
                    break;
                case GroupName.Upgrade2:
                    cur = Gxt("collision_85z9vzf");
                    break;
                case GroupName.Door:
                    cur = Gxt("CMM_MOD_S21");
                    break;
                case GroupName.NeonLayout:
                    cur = Gxt("CMOD_NEON_0");
                    break;
                case GroupName.NeonColor:
                    cur = Gxt("CMOD_NEON_1");
                    break;
                case GroupName.Bodyworks:
                    cur = Gxt("CMM_MOD_BODY_W");
                    break;
                case GroupName.Interior:
                    cur = Gxt("CMM_MOD_G1");
                    break;
                case GroupName.Plates:
                    cur = Gxt("CMM_MOD_G2");
                    break;
                case GroupName.Engine:
                    cur = Gxt("CMM_MOD_G3");
                    break;
                case GroupName.PrimaryColor:
                    cur = Gxt("CMOD_COL0_0");
                    break;
                case GroupName.SecondaryColor:
                    cur = Gxt("CMOD_COL0_1");
                    break;
                case GroupName.LightColor:
                    cur = Gxt("CMM_MOD_S26");
                    break;
                case GroupName.Repair:
                    cur = Gxt("CMOD_MOD_MNT");
                    break;
                case GroupName.TertiaryColor:
                    cur = Gxt("CMOD_COL0_5");
                    break;
                case GroupName.TrimColor:
                    cur = Gxt("CMOD_MOD_TRIM2");
                    break;
                case GroupName.AccentColor:
                    cur = Gxt("CMOD_MOD_TRIM3");
                    break;
                case GroupName.WheelType:
                    cur = Gxt("CMOD_MOD_WHE");
                    break;
                case GroupName.Livery:
                    cur = Gxt("CMM_MOD_S23");
                    break;
                case GroupName.Weapons:
                    cur = Gxt("PM_INF_WEPT");
                    break;
            }

            return cur;
        }

        public enum ColorType
        {
            Chrome,
            Classic,
            Utility,
            Worn,
            SpecialSolid,
            Chameleon,
            Metallic,
            Metals,
            Matte,
            Pearlescent,
            Crew,
        }

        public static string LocalizedColorGroupName(ColorType colorTypeName)
        {
            if (!Function.Call<bool>(Hash.HAS_THIS_ADDITIONAL_TEXT_LOADED, "mod_mnu", 10))
            {
                Function.Call(Hash.CLEAR_ADDITIONAL_TEXT, 10, true);
                Function.Call(Hash.REQUEST_ADDITIONAL_TEXT, "mod_mnu", 10);
            }
            string cur = null;
            switch (colorTypeName)
            {
                case ColorType.Chrome:
                    cur = Gxt("CMOD_COL1_0");
                    break;
                case ColorType.Classic:
                    cur = Gxt("CMOD_COL1_1");
                    break;
                case ColorType.Utility:
                    cur = "Utility";
                    break;
                case ColorType.Worn:
                    cur = "Worn";
                    break;
                case ColorType.SpecialSolid:
                    cur = "Special Solid";
                    break;
                case ColorType.Chameleon:
                    cur = Gxt("CMOD_COL1_7");
                    if (string.IsNullOrWhiteSpace(cur) || cur.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                    {
                        cur = "Chameleon";
                    }
                    break;
                case ColorType.Crew:
                    cur = Gxt("CMOD_COL1_2");
                    break;
                case ColorType.Metallic:
                    cur = Gxt("CMOD_COL1_3");
                    break;
                case ColorType.Metals:
                    cur = Gxt("CMOD_COL1_4");
                    break;
                case ColorType.Matte:
                    cur = Gxt("CMOD_COL1_5");
                    break;
                case ColorType.Pearlescent:
                    cur = Gxt("CMOD_COL1_6");
                    break;
            }
            return cur;
        }
        public static string LocalizedModTypeName(VehicleToggleMod toggleModType, bool stock = false)
        {
            string result = null;
            if (stock == true)
            {
                result = Gxt("CMOD_ARM_0");
            }
            else
            {
                //result = Function.Call(Of String)(Hash.GET_MOD_SLOT_NAME, veh.Handle, toggleModType)
                switch (toggleModType)
                {
                    case VehicleToggleMod.Turbo:
                        result = Gxt("CMOD_MOD_TUR");
                        break;
                    case VehicleToggleMod.XenonHeadlights:
                        result = Gxt("CMOD_LGT_1");
                        break;
                    case VehicleToggleMod.TireSmoke:
                        result = Gxt("CMOD_MOD_TYR3");
                        break;
                }
                if (result == "")
                {
                    result = Enum.GetName(typeof(VehicleToggleMod), toggleModType);
                }
            }
            return result;
        }

        public static bool DoesGXTEntryExist(string entry)
        {
            return Function.Call<bool>(Hash.DOES_TEXT_LABEL_EXIST, entry);
        }

        public static string GetLocalizedModName(int index, int modCount, VehicleMod modType)
        {
            if (modCount == 0)
            {
                return "";
            }
            if (index < -1 || index >= modCount)
            {
                return "";
            }
            if (!Function.Call<bool>(Hash.HAS_THIS_ADDITIONAL_TEXT_LOADED, "mod_mnu", 10))
            {
                Function.Call(Hash.CLEAR_ADDITIONAL_TEXT, 10, true);
                Function.Call(Hash.REQUEST_ADDITIONAL_TEXT, "mod_mnu", 10);
            }
            string cur;
            if (modType == VehicleMod.Horns)
            {
                if (_hornNames.ContainsKey(index))
                {
                    if (DoesGXTEntryExist(_hornNames[index].Item1))
                    {
                        return Gxt(_hornNames[index].Item1);
                    }
                    return _hornNames[index].Item2;
                }
                return LocalizedModTypeName(modType) + " " + (index + 1).ToString();
            }
            if (modType == VehicleMod.FrontWheel || modType == VehicleMod.RearWheel)
            {
                if (index == -1)
                {
                    if (!veh.Model.IsBike && veh.Model.IsBicycle)
                    {
                        return Gxt("CMOD_WHE_0");
                    }
                    else
                    {
                        return Gxt("CMOD_WHE_B_0");
                    }
                }

                VehicleMod labelModType = veh.Model.IsBike && modType == VehicleMod.RearWheel
                    ? VehicleMod.FrontWheel
                    : modType;

                string wheelLabel = Function.Call<string>(Hash.GET_MOD_TEXT_LABEL, veh.Handle, (int)labelModType, index);
                if (!string.IsNullOrWhiteSpace(wheelLabel) && DoesGXTEntryExist(wheelLabel))
                {
                    string localizedWheelName = Gxt(wheelLabel);
                    if (!string.IsNullOrWhiteSpace(localizedWheelName) && !localizedWheelName.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                    {
                        return localizedWheelName;
                    }
                }

                string wheelTypeName = LocalizedModTypeName(labelModType);
                if (string.IsNullOrWhiteSpace(wheelTypeName) || wheelTypeName.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                {
                    wheelTypeName = "Wheel";
                }

                return wheelTypeName + " " + (index + 1).ToString();
            }

            switch (modType)
            {
                case VehicleMod.Armor:
                    return Gxt("CMOD_ARM_" + (index + 1).ToString());
                case VehicleMod.Brakes:
                    return Gxt("CMOD_BRA_" + (index + 1).ToString());
                case VehicleMod.Engine:
                    if (index == -1)
                    {
                        return Gxt("CMOD_ARM_0");
                    }
                    return Gxt("CMOD_ENG_" + (index + 2).ToString());
                case VehicleMod.Suspension:
                    return Gxt("CMOD_SUS_" + (index + 1).ToString());
                case VehicleMod.Transmission:
                    return Gxt("CMOD_GBX_" + (index + 1).ToString());
            }
            if (index > -1)
            {
                cur = Function.Call<string>(Hash.GET_MOD_TEXT_LABEL, veh.Handle, (int)modType, index);
                if (DoesGXTEntryExist(cur))
                {
                    cur = Gxt(cur);
                    if (cur == "" || cur == "NULL")
                    {
                        return LocalizedModTypeName(modType) + " " + (index + 1).ToString();
                    }
                    return cur;
                }
                return LocalizedModTypeName(modType) + " " + (index + 1).ToString();
            }
            else
            {
                switch (modType)
                {
                    case VehicleMod.AirFilter:
                        if (veh.Model == VehicleHash.Tornado)
                        {
                        }
                        break;
                    case VehicleMod.Struts:
                        if (veh.Model == VehicleHash.Banshee || veh.Model == VehicleHash.Banshee2 || veh.Model == VehicleHash.SultanRS)
                        {
                            return Gxt("CMOD_COL5_41");
                        }
                        break;

                }
                return Gxt("CMOD_DEF_0");
            }
        }

        public static string LocalizedLicensePlate(int plateType)
        {
            string result;
            string fallback;

            switch (plateType)
            {
                case 0:
                    result = Gxt("CMOD_PLA_0");
                    fallback = "Blue on White 2";
                    break;
                case 3:
                    result = Gxt("CMOD_PLA_1");
                    fallback = "Blue on White 1";
                    break;
                case 4:
                    result = Gxt("CMOD_PLA_2");
                    fallback = "Blue on White 3";
                    break;
                case 5:
                    result = Gxt("CMOD_MOD_GLD2");
                    fallback = "North Yankton";
                    break;
                case 1:
                    result = Gxt("CMOD_PLA_4");
                    fallback = "Yellow on Black";
                    break;
                case 2:
                    result = Gxt("CMOD_PLA_3");
                    fallback = "Yellow on Blue";
                    break;
                case 6:
                    result = Gxt("CMOD_PLA_6");
                    fallback = "eCola";
                    break;
                case 7:
                    result = Gxt("CMOD_PLA_7");
                    fallback = "Las Venturas";
                    break;
                case 8:
                    result = Gxt("CMOD_PLA_8");
                    fallback = "Liberty City";
                    break;
                case 9:
                    result = Gxt("CMOD_PLA_9");
                    fallback = "LS Car Meet";
                    break;
                case 10:
                    result = Gxt("CMOD_PLA_10");
                    fallback = "LS Panic";
                    break;
                case 11:
                    result = Gxt("CMOD_PLA_11");
                    fallback = "LS Pounders";
                    break;
                case 12:
                    result = Gxt("CMOD_PLA_12");
                    fallback = "Sprunk";
                    break;
                default:
                    result = null;
                    fallback = "License Plate " + plateType.ToString();
                    break;
            }

            return string.IsNullOrWhiteSpace(result) || result.Equals("NULL", StringComparison.OrdinalIgnoreCase)
                ? fallback
                : result;
        }

        public static string LocalizedT5RoofName(int roofID)
        {
            return Gxt("T5_ROOF" + roofID);
        }

        public static string LocalizedWindowsTint(GTA.VehicleWindowTint tint)
        {
            string result = null;

            switch (tint)
            {
                case VehicleWindowTint.DarkSmoke:
                    result = Gxt("CMOD_WIN_2");
                    break;
                case VehicleWindowTint.Green:
                    result = Gxt("GREEN");
                    break;
                case VehicleWindowTint.LightSmoke:
                    result = Gxt("CMOD_WIN_1");
                    break;
                case VehicleWindowTint.Limo:
                    result = Gxt("CMOD_WIN_3");
                    break;
                case VehicleWindowTint.None:
                    result = Gxt("CMOD_WIN_0");
                    break;
                case VehicleWindowTint.PureBlack:
                    result = Gxt("CMOD_WIN_5");
                    break;
                case VehicleWindowTint.Stock:
                    result = Gxt("CMOD_WIN_4");
                    break;
            }

            return result;
        }

        public static string GetLocalizedWheelTypeName(VehicleWheelType wheelType)
        {
            if (wheelType == (VehicleWheelType)10)
            {
                return "Race";
            }

            if (wheelType == (VehicleWheelType)12)
            {
                return "Track";
            }

            if (!Function.Call<bool>(Hash.HAS_THIS_ADDITIONAL_TEXT_LOADED, "mod_mnu", 10))
            {
                Function.Call(Hash.CLEAR_ADDITIONAL_TEXT, 10, true);
                Function.Call(Hash.REQUEST_ADDITIONAL_TEXT, "mod_mnu", 10);
            }

            if (_wheelNames.ContainsKey(wheelType))
            {
                if (DoesGXTEntryExist(_wheelNames[wheelType].Item1))
                {
                    return Gxt(_wheelNames[wheelType].Item1);
                }

                return _wheelNames[wheelType].Item2;
            }

            throw new ArgumentException("Wheel Type == undefined", nameof(wheelType));
        }

        public static string GetLocalizedColorName(VehicleColor vehColor)
        {
            if (!Function.Call<bool>(Hash.HAS_THIS_ADDITIONAL_TEXT_LOADED, "mod_mnu", 10))
            {
                Function.Call(Hash.CLEAR_ADDITIONAL_TEXT, 10, true);
                Function.Call(Hash.REQUEST_ADDITIONAL_TEXT, "mod_mnu", 10);
            }

            if (_colorNames.TryGetValue(vehColor, out Tuple<string, string> colorName))
            {
                if (DoesGXTEntryExist(colorName.Item1))
                {
                    return Gxt(colorName.Item1);
                }

                return System.Text.RegularExpressions.Regex.Replace(colorName.Item2, "[A-Z]", " $0").Trim();
            }

            if (_chameleonColorNames.TryGetValue(vehColor, out string chameleonName))
            {
                return chameleonName;
            }

            return GetSpChameleonColorName(vehColor) ?? ("Color " + ((int)vehColor).ToString());
        }

        internal static string GetColorSortName(VehicleColor vehColor)
        {
            if (_colorNames.TryGetValue(vehColor, out Tuple<string, string> colorName))
            {
                return colorName.Item2 ?? string.Empty;
            }

            if (_chameleonColorNames.TryGetValue(vehColor, out string chameleonName))
            {
                return chameleonName ?? string.Empty;
            }

            return GetSpChameleonColorName(vehColor) ?? vehColor.ToString();
        }

        public static readonly List<VehicleColor> ClassicColor = CreateClassicColors();
        public static readonly List<VehicleColor> UtilityColor = CreateUtilityColors();
        public static readonly List<VehicleColor> WornColor = CreateWornColors();
        public static readonly List<VehicleColor> SpecialSolidColor = CreateSpecialSolidColors();
        public static readonly List<VehicleColor> MetallicColor = CreateMetallicColors();
        public static readonly List<VehicleColor> MatteColor = CreateMatteColors();
        public static readonly List<VehicleColor> MetalColor = CreateMetalColors();

        public static readonly List<VehicleColor> ChromeColor = new List<VehicleColor>
        {
            (VehicleColor)120
        };

        public static readonly List<VehicleColor> PearlescentColor = CreatePearlescentColors();

        public static readonly List<VehicleColor> ChameleonColor = CreateVehicleColorRange(161, 222);
        public static readonly List<VehicleColor> AllVehicleColors = CreateAllVehicleColors();

        private static bool IsMetallicColorName(string name)
        {
            return name.StartsWith("Metallic", StringComparison.OrdinalIgnoreCase)
                || name.StartsWith("Mettalic", StringComparison.OrdinalIgnoreCase)
                || name.StartsWith("Metaillic", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsMatteColorName(string name)
        {
            return name.StartsWith("Matte", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsMetalColorName(string name)
        {
            return string.Equals(name, "BrushedSteel", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "BrushedBlackSteel", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "BrushedAluminium", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "DefaultAlloyColor", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "PureGold", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "BrushedGold", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "MP100GoldSpecular", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "SecretGold", StringComparison.OrdinalIgnoreCase);
        }

        private static List<VehicleColor> CreateColorList(params int[] colorIds)
        {
            List<VehicleColor> colors = new List<VehicleColor>();
            foreach (int colorId in colorIds)
            {
                VehicleColor color = (VehicleColor)colorId;
                if (!colors.Contains(color))
                {
                    colors.Add(color);
                }
            }
            return colors;
        }

        private static List<VehicleColor> CreateClassicColors()
        {
            return CreateColorList(
                0, 147, 1, 11, 2, 3, 4, 5, 6, 7, 8, 9, 10,
                27, 28, 29, 150, 30, 31, 32, 33, 34, 143, 35,
                135, 137, 136, 36, 38, 138, 99, 90, 88, 89, 91,
                49, 50, 51, 52, 53, 54, 92, 141, 61, 62, 63, 64,
                65, 66, 67, 68, 69, 73, 70, 74, 96, 101, 95, 94,
                97, 103, 104, 98, 100, 102, 105, 106, 71, 72, 142,
                145, 107, 111, 112);
        }

        private static List<VehicleColor> CreateUtilityColors()
        {
            return CreateColorList(
                15, 16, 17, 18, 19, 20,
                43, 44, 45,
                56, 57,
                75, 76, 77, 78, 79, 80, 81,
                108, 109, 110, 122, 127, 134);
        }

        private static List<VehicleColor> CreateWornColors()
        {
            return CreateColorList(
                21, 22, 23, 24, 25, 26,
                46, 47, 48,
                58, 59, 60,
                85, 86, 87,
                113, 114, 115, 116,
                121, 123, 124, 126, 130, 132, 133);
        }

        private static List<VehicleColor> CreateSpecialSolidColors()
        {
            return CreateColorList(139, 140, 144, 157);
        }

        private static List<VehicleColor> CreateMetallicColors()
        {
            List<VehicleColor> colors = new List<VehicleColor>();
            foreach (VehicleColor color in Enum.GetValues(typeof(VehicleColor)))
            {
                if ((int)color < 0 || (int)color > 160)
                {
                    continue;
                }

                if (IsMetallicColorName(color.ToString()) && !colors.Contains(color))
                {
                    colors.Add(color);
                }
            }
            return colors;
        }

        private static List<VehicleColor> CreateMatteColors()
        {
            List<VehicleColor> colors = new List<VehicleColor>();
            foreach (VehicleColor color in Enum.GetValues(typeof(VehicleColor)))
            {
                if ((int)color < 0 || (int)color > 160)
                {
                    continue;
                }

                if (IsMatteColorName(color.ToString()) && !colors.Contains(color))
                {
                    colors.Add(color);
                }
            }
            return colors;
        }

        private static List<VehicleColor> CreateMetalColors()
        {
            List<VehicleColor> colors = new List<VehicleColor>();
            foreach (VehicleColor color in Enum.GetValues(typeof(VehicleColor)))
            {
                if ((int)color < 0 || (int)color > 160)
                {
                    continue;
                }

                if (IsMetalColorName(color.ToString()) && !colors.Contains(color))
                {
                    colors.Add(color);
                }
            }
            return colors;
        }

        private static List<VehicleColor> CreatePearlescentColors()
        {
            List<VehicleColor> colors = new List<VehicleColor>();
            List<VehicleColor>[] colorGroups =
            {
                ClassicColor,
                UtilityColor,
                WornColor,
                SpecialSolidColor,
                MetalColor,
            };

            foreach (List<VehicleColor> colorGroup in colorGroups)
            {
                foreach (VehicleColor color in colorGroup)
                {
                    if (!colors.Contains(color))
                    {
                        colors.Add(color);
                    }
                }
            }

            return colors;
        }

        private static List<VehicleColor> CreateVehicleColorRange(int first, int last)
        {
            List<VehicleColor> colors = new List<VehicleColor>();
            for (int colorIndex = first; colorIndex <= last; colorIndex++)
            {
                colors.Add((VehicleColor)colorIndex);
            }
            return colors;
        }

        private static List<VehicleColor> CreateAllVehicleColors()
        {
            List<VehicleColor> colors = new List<VehicleColor>();
            foreach (VehicleColor color in Enum.GetValues(typeof(VehicleColor)))
            {
                if (!colors.Contains(color))
                {
                    colors.Add(color);
                }
            }

            foreach (VehicleColor color in ChameleonColor)
            {
                if (!colors.Contains(color))
                {
                    colors.Add(color);
                }
            }

            return colors;
        }

        private static readonly Dictionary<VehicleColor, Tuple<string, string>> _colorNames =
            new Dictionary<VehicleColor, Tuple<string, string>>
            {
                [(VehicleColor)0] = Tuple.Create("BLACK", "MetallicBlack"),
                [(VehicleColor)1] = Tuple.Create("GRAPHITE", "MetallicGraphiteBlack"),
                [(VehicleColor)2] = Tuple.Create("BLACK_STEEL", "MetallicBlackSteel"),
                [(VehicleColor)3] = Tuple.Create("DARK_SILVER", "MetallicDarkSilver"),
                [(VehicleColor)4] = Tuple.Create("SILVER", "MetallicSilver"),
                [(VehicleColor)5] = Tuple.Create("BLUE_SILVER", "MetallicBlueSilver"),
                [(VehicleColor)6] = Tuple.Create("ROLLED_STEEL", "MetallicSteelGray"),
                [(VehicleColor)7] = Tuple.Create("SHADOW_SILVER", "MetallicShadowSilver"),
                [(VehicleColor)8] = Tuple.Create("STONE_SILVER", "MetallicStoneSilver"),
                [(VehicleColor)9] = Tuple.Create("MIDNIGHT_SILVER", "MetallicMidnightSilver"),
                [(VehicleColor)10] = Tuple.Create("CAST_IRON_SIL", "MetallicGunMetal"),
                [(VehicleColor)11] = Tuple.Create("ANTHR_BLACK", "MetallicAnthraciteGray"),
                [(VehicleColor)12] = Tuple.Create("BLACK", "MatteBlack"),
                [(VehicleColor)13] = Tuple.Create("GREY", "MatteGray"),
                [(VehicleColor)14] = Tuple.Create("LIGHT_GREY", "MatteLightGray"),
                [(VehicleColor)15] = Tuple.Create("BLACK", "UtilBlack"),
                [(VehicleColor)16] = Tuple.Create("BLACK", "UtilBlackPoly"),
                [(VehicleColor)17] = Tuple.Create("DARK_SILVER", "UtilDarksilver"),
                [(VehicleColor)18] = Tuple.Create("SILVER", "UtilSilver"),
                [(VehicleColor)19] = Tuple.Create("CAST_IRON_SIL", "UtilGunMetal"),
                [(VehicleColor)20] = Tuple.Create("SHADOW_SILVER", "UtilShadowSilver"),
                [(VehicleColor)21] = Tuple.Create("BLACK", "WornBlack"),
                [(VehicleColor)22] = Tuple.Create("GRAPHITE", "WornGraphite"),
                [(VehicleColor)23] = Tuple.Create("ROLLED_STEEL", "WornSilverGray"),
                [(VehicleColor)24] = Tuple.Create("SILVER", "WornSilver"),
                [(VehicleColor)25] = Tuple.Create("BLUE_SILVER", "WornBlueSilver"),
                [(VehicleColor)26] = Tuple.Create("SHADOW_SILVER", "WornShadowSilver"),
                [(VehicleColor)27] = Tuple.Create("RED", "MetallicRed"),
                [(VehicleColor)28] = Tuple.Create("TORINO_RED", "MetallicTorinoRed"),
                [(VehicleColor)29] = Tuple.Create("FORMULA_RED", "MetallicFormulaRed"),
                [(VehicleColor)30] = Tuple.Create("BLAZE_RED", "MetallicBlazeRed"),
                [(VehicleColor)31] = Tuple.Create("GRACE_RED", "MetallicGracefulRed"),
                [(VehicleColor)32] = Tuple.Create("GARNET_RED", "MetallicGarnetRed"),
                [(VehicleColor)33] = Tuple.Create("SUNSET_RED", "MetallicDesertRed"),
                [(VehicleColor)34] = Tuple.Create("CABERNET_RED", "MetallicCabernetRed"),
                [(VehicleColor)35] = Tuple.Create("CANDY_RED", "MetallicCandyRed"),
                [(VehicleColor)36] = Tuple.Create("SUNRISE_ORANGE", "MetallicSunriseOrange"),
                [(VehicleColor)37] = Tuple.Create("GOLD", "MetallicClassicGold"),
                [(VehicleColor)38] = Tuple.Create("ORANGE", "MetallicOrange"),
                [(VehicleColor)39] = Tuple.Create("RED", "MatteRed"),
                [(VehicleColor)40] = Tuple.Create("DARK_RED", "MatteDarkRed"),
                [(VehicleColor)41] = Tuple.Create("ORANGE", "MatteOrange"),
                [(VehicleColor)42] = Tuple.Create("YELLOW", "MatteYellow"),
                [(VehicleColor)43] = Tuple.Create("RED", "UtilRed"),
                [(VehicleColor)44] = Tuple.Create("NULL", "UtilBrightRed"),
                [(VehicleColor)45] = Tuple.Create("GARNET_RED", "UtilGarnetRed"),
                [(VehicleColor)46] = Tuple.Create("RED", "WornRed"),
                [(VehicleColor)47] = Tuple.Create("NULL", "WornGoldenRed"),
                [(VehicleColor)48] = Tuple.Create("DARK_RED", "WornDarkRed"),
                [(VehicleColor)49] = Tuple.Create("DARK_GREEN", "MetallicDarkGreen"),
                [(VehicleColor)50] = Tuple.Create("RACING_GREEN", "MetallicRacingGreen"),
                [(VehicleColor)51] = Tuple.Create("SEA_GREEN", "MetallicSeaGreen"),
                [(VehicleColor)52] = Tuple.Create("OLIVE_GREEN", "MetallicOliveGreen"),
                [(VehicleColor)53] = Tuple.Create("BRIGHT_GREEN", "MetallicGreen"),
                [(VehicleColor)54] = Tuple.Create("PETROL_GREEN", "MetallicGasolineBlueGreen"),
                [(VehicleColor)55] = Tuple.Create("LIME_GREEN", "MatteLimeGreen"),
                [(VehicleColor)56] = Tuple.Create("DARK_GREEN", "UtilDarkGreen"),
                [(VehicleColor)57] = Tuple.Create("GREEN", "UtilGreen"),
                [(VehicleColor)58] = Tuple.Create("DARK_GREEN", "WornDarkGreen"),
                [(VehicleColor)59] = Tuple.Create("GREEN", "WornGreen"),
                [(VehicleColor)60] = Tuple.Create("NULL", "WornSeaWash"),
                [(VehicleColor)61] = Tuple.Create("GALAXY_BLUE", "MetallicMidnightBlue"),
                [(VehicleColor)62] = Tuple.Create("DARK_BLUE", "MetallicDarkBlue"),
                [(VehicleColor)63] = Tuple.Create("SAXON_BLUE", "MetallicSaxonyBlue"),
                [(VehicleColor)64] = Tuple.Create("BLUE", "MetallicBlue"),
                [(VehicleColor)65] = Tuple.Create("MARINER_BLUE", "MetallicMarinerBlue"),
                [(VehicleColor)66] = Tuple.Create("HARBOR_BLUE", "MetallicHarborBlue"),
                [(VehicleColor)67] = Tuple.Create("DIAMOND_BLUE", "MetallicDiamondBlue"),
                [(VehicleColor)68] = Tuple.Create("SURF_BLUE", "MetallicSurfBlue"),
                [(VehicleColor)69] = Tuple.Create("NAUTICAL_BLUE", "MetallicNauticalBlue"),
                [(VehicleColor)70] = Tuple.Create("ULTRA_BLUE", "MetallicBrightBlue"),
                [(VehicleColor)71] = Tuple.Create("PURPLE", "MetallicPurpleBlue"),
                [(VehicleColor)72] = Tuple.Create("SPIN_PURPLE", "MetallicSpinnakerBlue"),
                [(VehicleColor)73] = Tuple.Create("RACING_BLUE", "MetallicUltraBlue"),
                [(VehicleColor)74] = Tuple.Create("LIGHT_BLUE", "MetallicLightBlue"),
                [(VehicleColor)75] = Tuple.Create("DARK_BLUE", "UtilDarkBlue"),
                [(VehicleColor)76] = Tuple.Create("MIDNIGHT_BLUE", "UtilMidnightBlue"),
                [(VehicleColor)77] = Tuple.Create("BLUE", "UtilBlue"),
                [(VehicleColor)78] = Tuple.Create("NULL", "UtilSeaFoamBlue"),
                [(VehicleColor)79] = Tuple.Create("LIGHT_BLUE", "UtilLightningBlue"),
                [(VehicleColor)80] = Tuple.Create("NULL", "UtilMauiBluePoly"),
                [(VehicleColor)81] = Tuple.Create("NULL", "UtilBrightBlue"),
                [(VehicleColor)82] = Tuple.Create("DARK_BLUE", "MatteDarkBlue"),
                [(VehicleColor)83] = Tuple.Create("BLUE", "MatteBlue"),
                [(VehicleColor)84] = Tuple.Create("MIDNIGHT_BLUE", "MatteMidnightBlue"),
                [(VehicleColor)85] = Tuple.Create("DARK_BLUE", "WornDarkBlue"),
                [(VehicleColor)86] = Tuple.Create("BLUE", "WornBlue"),
                [(VehicleColor)87] = Tuple.Create("LIGHT_BLUE", "WornLightBlue"),
                [(VehicleColor)88] = Tuple.Create("YELLOW", "MetallicTaxiYellow"),
                [(VehicleColor)89] = Tuple.Create("RACE_YELLOW", "MetallicRaceYellow"),
                [(VehicleColor)90] = Tuple.Create("BRONZE", "MetallicBronze"),
                [(VehicleColor)91] = Tuple.Create("FLUR_YELLOW", "MetallicYellowBird"),
                [(VehicleColor)92] = Tuple.Create("LIME_GREEN", "MetallicLime"),
                [(VehicleColor)93] = Tuple.Create("NULL", "MetallicChampagne"),
                [(VehicleColor)94] = Tuple.Create("UMBER_BROWN", "MetallicPuebloBeige"),
                [(VehicleColor)95] = Tuple.Create("CREEK_BROWN", "MetallicDarkIvory"),
                [(VehicleColor)96] = Tuple.Create("CHOCOLATE_BROWN", "MetallicChocoBrown"),
                [(VehicleColor)97] = Tuple.Create("MAPLE_BROWN", "MetallicGoldenBrown"),
                [(VehicleColor)98] = Tuple.Create("SADDLE_BROWN", "MetallicLightBrown"),
                [(VehicleColor)99] = Tuple.Create("STRAW_BROWN", "MetallicStrawBeige"),
                [(VehicleColor)100] = Tuple.Create("MOSS_BROWN", "MetallicMossBrown"),
                [(VehicleColor)101] = Tuple.Create("BISON_BROWN", "MetallicBistonBrown"),
                [(VehicleColor)102] = Tuple.Create("WOODBEECH_BROWN", "MetallicBeechwood"),
                [(VehicleColor)103] = Tuple.Create("NULL", "MetallicDarkBeechwood"),
                [(VehicleColor)104] = Tuple.Create("SIENNA_BROWN", "MetallicChocoOrange"),
                [(VehicleColor)105] = Tuple.Create("SANDY_BROWN", "MetallicBeachSand"),
                [(VehicleColor)106] = Tuple.Create("BLEECHED_BROWN", "MetallicSunBleechedSand"),
                [(VehicleColor)107] = Tuple.Create("CREAM", "MetallicCream"),
                [(VehicleColor)108] = Tuple.Create("BROWN", "UtilBrown"),
                [(VehicleColor)109] = Tuple.Create("NULL", "UtilMediumBrown"),
                [(VehicleColor)110] = Tuple.Create("NULL", "UtilLightBrown"),
                [(VehicleColor)111] = Tuple.Create("WHITE", "MetallicWhite"),
                [(VehicleColor)112] = Tuple.Create("FROST_WHITE", "MetallicFrostWhite"),
                [(VehicleColor)113] = Tuple.Create("NULL", "WornHoneyBeige"),
                [(VehicleColor)114] = Tuple.Create("BROWN", "WornBrown"),
                [(VehicleColor)115] = Tuple.Create("DARK_BROWN", "WornDarkBrown"),
                [(VehicleColor)116] = Tuple.Create("STRAW_BROWN", "WornStrawBeige"),
                [(VehicleColor)117] = Tuple.Create("BR_STEEL", "BrushedSteel"),
                [(VehicleColor)118] = Tuple.Create("BR BLACK_STEEL", "BrushedBlackSteel"),
                [(VehicleColor)119] = Tuple.Create("BR_ALUMINIUM", "BrushedAluminium"),
                [(VehicleColor)120] = Tuple.Create("CHROME", "Chrome"),
                [(VehicleColor)121] = Tuple.Create("NULL", "WornOffWhite"),
                [(VehicleColor)122] = Tuple.Create("NULL", "UtilOffWhite"),
                [(VehicleColor)123] = Tuple.Create("ORANGE", "WornOrange"),
                [(VehicleColor)124] = Tuple.Create("NULL", "WornLightOrange"),
                [(VehicleColor)125] = Tuple.Create("NULL", "MetallicSecuricorGreen"),
                [(VehicleColor)126] = Tuple.Create("YELLOW", "WornTaxiYellow"),
                [(VehicleColor)127] = Tuple.Create("NULL", "PoliceCarBlue"),
                [(VehicleColor)128] = Tuple.Create("GREEN", "MatteGreen"),
                [(VehicleColor)129] = Tuple.Create("BROWN", "MatteBrown"),
                [(VehicleColor)130] = Tuple.Create("NULL", "WornPaleOrange"),
                [(VehicleColor)131] = Tuple.Create("WHITE", "MatteWhite"),
                [(VehicleColor)132] = Tuple.Create("WHITE", "WornWhite"),
                [(VehicleColor)133] = Tuple.Create("OLIVE_GREEN", "WornOliveArmyGreen"),
                [(VehicleColor)134] = Tuple.Create("WHITE", "PureWhite"),
                [(VehicleColor)135] = Tuple.Create("HOT PINK", "HotPink"),
                [(VehicleColor)136] = Tuple.Create("SALMON_PINK", "Salmonpink"),
                [(VehicleColor)137] = Tuple.Create("PINK", "MetallicVermillionPink"),
                [(VehicleColor)138] = Tuple.Create("BRIGHT_ORANGE", "Orange"),
                [(VehicleColor)139] = Tuple.Create("GREEN", "Green"),
                [(VehicleColor)140] = Tuple.Create("BLUE", "Blue"),
                [(VehicleColor)141] = Tuple.Create("MIDNIGHT_BLUE", "MettalicBlackBlue"),
                [(VehicleColor)142] = Tuple.Create("MIGHT_PURPLE", "MetallicBlackPurple"),
                [(VehicleColor)143] = Tuple.Create("WINE_RED", "MetallicBlackRed"),
                [(VehicleColor)144] = Tuple.Create("NULL", "HunterGreen"),
                [(VehicleColor)145] = Tuple.Create("BRIGHT_PURPLE", "MetallicPurple"),
                [(VehicleColor)146] = Tuple.Create("MIGHT_PURPLE", "MetaillicVDarkBlue"),
                [(VehicleColor)147] = Tuple.Create("BLACK_GRAPHITE", "ModshopBlack1"),
                [(VehicleColor)148] = Tuple.Create("PURPLE", "MattePurple"),
                [(VehicleColor)149] = Tuple.Create("MIGHT_PURPLE", "MatteDarkPurple"),
                [(VehicleColor)150] = Tuple.Create("LAVA_RED", "MetallicLavaRed"),
                [(VehicleColor)151] = Tuple.Create("MATTE_FOR", "MatteForestGreen"),
                [(VehicleColor)152] = Tuple.Create("MATTE_OD", "MatteOliveDrab"),
                [(VehicleColor)153] = Tuple.Create("MATTE_DIRT", "MatteDesertBrown"),
                [(VehicleColor)154] = Tuple.Create("MATTE_DESERT", "MatteDesertTan"),
                [(VehicleColor)155] = Tuple.Create("MATTE_FOIL", "MatteFoliageGreen"),
                [(VehicleColor)156] = Tuple.Create("NULL", "DefaultAlloyColor"),
                [(VehicleColor)157] = Tuple.Create("NULL", "EpsilonBlue"),
                [(VehicleColor)158] = Tuple.Create("GOLD_P", "PureGold"),
                [(VehicleColor)159] = Tuple.Create("GOLD_S", "BrushedGold"),
                [(VehicleColor)160] = Tuple.Create("NULL", "SecretGold")
            };

        private static readonly Dictionary<VehicleColor, string> _chameleonColorNames =
            new Dictionary<VehicleColor, string>
            {
                [(VehicleColor)161] = "Anodized Red Pearl",
                [(VehicleColor)162] = "Anodized Wine Pearl",
                [(VehicleColor)163] = "Anodized Purple Pearl",
                [(VehicleColor)164] = "Anodized Blue Pearl",
                [(VehicleColor)165] = "Anodized Green Pearl",
                [(VehicleColor)166] = "Anodized Lime Pearl",
                [(VehicleColor)167] = "Anodized Copper Pearl",
                [(VehicleColor)168] = "Anodized Bronze Pearl",
                [(VehicleColor)169] = "Anodized Champagne Pearl",
                [(VehicleColor)170] = "Anodized Gold Pearl",
                [(VehicleColor)171] = "Green/Blue Flip",
                [(VehicleColor)172] = "Green/Red Flip",
                [(VehicleColor)173] = "Green/Brown Flip",
                [(VehicleColor)174] = "Green/Turquoise Flip",
                [(VehicleColor)175] = "Green/Purple Flip",
                [(VehicleColor)176] = "Teal/Purple Flip",
                [(VehicleColor)177] = "Turquoise/Red Flip",
                [(VehicleColor)178] = "Turquoise/Purple Flip",
                [(VehicleColor)179] = "Cyan/Purple Flip",
                [(VehicleColor)180] = "Blue/Pink Flip",
                [(VehicleColor)181] = "Blue/Green Flip",
                [(VehicleColor)182] = "Purple/Red Flip",
                [(VehicleColor)183] = "Purple/Green Flip",
                [(VehicleColor)184] = "Magenta/Green Flip",
                [(VehicleColor)185] = "Magenta/Yellow Flip",
                [(VehicleColor)186] = "Burgundy/Green Flip",
                [(VehicleColor)187] = "Magenta/Cyan Flip",
                [(VehicleColor)188] = "Copper/Purple Flip",
                [(VehicleColor)189] = "Magenta/Orange Flip",
                [(VehicleColor)190] = "Red/Orange Flip",
                [(VehicleColor)191] = "Orange/Purple Flip",
                [(VehicleColor)192] = "Orange/Blue Flip",
                [(VehicleColor)193] = "White/Purple Flip",
                [(VehicleColor)194] = "Red/Rainbow Flip",
                [(VehicleColor)195] = "Blue/Rainbow Flip",
                [(VehicleColor)196] = "Dark Green Pearl",
                [(VehicleColor)197] = "Dark Teal Pearl",
                [(VehicleColor)198] = "Dark Blue Pearl",
                [(VehicleColor)199] = "Dark Purple Pearl",
                [(VehicleColor)200] = "Oil Slick Pearl",
                [(VehicleColor)201] = "Light Green Pearl",
                [(VehicleColor)202] = "Light Blue Pearl",
                [(VehicleColor)203] = "Light Purple Pearl",
                [(VehicleColor)204] = "Light Pink Pearl",
                [(VehicleColor)205] = "Off White Pearl",
                [(VehicleColor)206] = "Cute Pink Pearl",
                [(VehicleColor)207] = "Baby Yellow Pearl",
                [(VehicleColor)208] = "Baby Green Pearl",
                [(VehicleColor)209] = "Baby Blue Pearl",
                [(VehicleColor)210] = "Cream Pearl",
                [(VehicleColor)211] = "White Prismatic Pearl",
                [(VehicleColor)212] = "Graphite Prismatic Pearl",
                [(VehicleColor)213] = "Blue Prismatic Pearl",
                [(VehicleColor)214] = "Purple Prismatic Pearl",
                [(VehicleColor)215] = "Hot Pink Prismatic Pearl",
                [(VehicleColor)216] = "Red Prismatic Pearl",
                [(VehicleColor)217] = "Green Prismatic Pearl",
                [(VehicleColor)218] = "Black Prismatic Pearl",
                [(VehicleColor)219] = "Oil Spill Prismatic Pearl",
                [(VehicleColor)220] = "Rainbow Prismatic Pearl",
                [(VehicleColor)221] = "Black Holographic Pearl",
                [(VehicleColor)222] = "White Holographic Pearl"
            };

        private static readonly Dictionary<int, Tuple<string, string>> _hornNames =
            new Dictionary<int, Tuple<string, string>>
            {
                [-1] = Tuple.Create("CMOD_HRN_0", "Stock Horn"),
                [0] = Tuple.Create("CMOD_HRN_TRK", "Truck Horn"),
                [1] = Tuple.Create("CMOD_HRN_COP", "Cop Horn"),
                [2] = Tuple.Create("CMOD_HRN_CLO", "Clown Horn"),
                [3] = Tuple.Create("CMOD_HRN_MUS1", "Musical Horn 1"),
                [4] = Tuple.Create("CMOD_HRN_MUS2", "Musical Horn 2"),
                [5] = Tuple.Create("CMOD_HRN_MUS3", "Musical Horn 3"),
                [6] = Tuple.Create("CMOD_HRN_MUS4", "Musical Horn 4"),
                [7] = Tuple.Create("CMOD_HRN_MUS5", "Musical Horn 5"),
                [8] = Tuple.Create("CMOD_HRN_SAD", "Sad Trombone"),
                [9] = Tuple.Create("HORN_CLAS1", "Classical Horn 1"),
                [10] = Tuple.Create("HORN_CLAS2", "Classical Horn 2"),
                [11] = Tuple.Create("HORN_CLAS3", "Classical Horn 3"),
                [12] = Tuple.Create("HORN_CLAS4", "Classical Horn 4"),
                [13] = Tuple.Create("HORN_CLAS5", "Classical Horn 5"),
                [14] = Tuple.Create("HORN_CLAS6", "Classical Horn 6"),
                [15] = Tuple.Create("HORN_CLAS7", "Classical Horn 7"),
                [16] = Tuple.Create("HORN_CNOTE_C0", "Scale Do"),
                [17] = Tuple.Create("HORN_CNOTE_D0", "Scale Re"),
                [18] = Tuple.Create("HORN_CNOTE_E0", "Scale Mi"),
                [19] = Tuple.Create("HORN_CNOTE_F0", "Scale Fa"),
                [20] = Tuple.Create("HORN_CNOTE_G0", "Scale Sol"),
                [21] = Tuple.Create("HORN_CNOTE_A0", "Scale La"),
                [22] = Tuple.Create("HORN_CNOTE_B0", "Scale Ti"),
                [23] = Tuple.Create("HORN_CNOTE_C1", "Scale Do (High)"),
                [24] = Tuple.Create("HORN_HIPS1", "Jazz Horn 1"),
                [25] = Tuple.Create("HORN_HIPS2", "Jazz Horn 2"),
                [26] = Tuple.Create("HORN_HIPS3", "Jazz Horn 3"),
                [27] = Tuple.Create("HORN_HIPS4", "Jazz Horn Loop"),
                [28] = Tuple.Create("HORN_INDI_1", "Star Spangled Banner 1"),
                [29] = Tuple.Create("HORN_INDI_2", "Star Spangled Banner 2"),
                [30] = Tuple.Create("HORN_INDI_3", "Star Spangled Banner 3"),
                [31] = Tuple.Create("HORN_INDI_4", "Star Spangled Banner 4"),
                [32] = Tuple.Create("HORN_LUXE2", "Classical Horn Loop 1"),
                [33] = Tuple.Create("HORN_LUXE1", "Classical Horn 8"),
                [34] = Tuple.Create("HORN_LUXE3", "Classical Horn Loop 2"),
                [35] = Tuple.Create("HORN_LUXE2", "Classical Horn Loop 1"),
                [36] = Tuple.Create("HORN_LUXE1", "Classical Horn 8"),
                [37] = Tuple.Create("HORN_LUXE3", "Classical Horn Loop 2"),
                [38] = Tuple.Create("HORN_HWEEN1", "Halloween Loop 1"),
                [39] = Tuple.Create("HORN_HWEEN1", "Halloween Loop 1"),
                [40] = Tuple.Create("HORN_HWEEN2", "Halloween Loop 2"),
                [41] = Tuple.Create("HORN_HWEEN2", "Halloween Loop 2"),
                [42] = Tuple.Create("HORN_LOWRDER1", "San Andreas Loop"),
                [43] = Tuple.Create("HORN_LOWRDER1", "San Andreas Loop"),
                [44] = Tuple.Create("HORN_LOWRDER2", "Liberty City Loop"),
                [45] = Tuple.Create("HORN_LOWRDER2", "Liberty City Loop"),
                [46] = Tuple.Create("HORN_XM15_1", "Festive Loop 1"),
                [47] = Tuple.Create("HORN_XM15_1", "Festive Loop 1"),
                [48] = Tuple.Create("HORN_XM15_2", "Festive Loop 2"),
                [49] = Tuple.Create("HORN_XM15_2", "Festive Loop 2"),
                [50] = Tuple.Create("HORN_XM15_3", "Festive Loop 3"),
                [51] = Tuple.Create("HORN_XM15_3", "Festive Loop 3"),
                [52] = Tuple.Create("CMOD_AIRHORN_01", "Airhorn 1"),
                [53] = Tuple.Create("CMOD_AIRHORN_01", "Airhorn 1"),
                [54] = Tuple.Create("CMOD_AIRHORN_02", "Airhorn 2"),
                [55] = Tuple.Create("CMOD_AIRHORN_02", "Airhorn 2"),
                [56] = Tuple.Create("CMOD_AIRHORN_03", "Airhorn 3"),
                [57] = Tuple.Create("CMOD_AIRHORN_03", "Airhorn 3")
            };

        private static readonly Dictionary<VehicleWheelType, Tuple<string, string>> _wheelNames =
            new Dictionary<VehicleWheelType, Tuple<string, string>>
            {
                [VehicleWheelType.BikeWheels] = Tuple.Create("CMOD_WHE1_0", "Bike"),
                [VehicleWheelType.HighEnd] = Tuple.Create("CMOD_WHE1_1", "High End"),
                [VehicleWheelType.Lowrider] = Tuple.Create("CMOD_WHE1_2", "Lowrider"),
                [VehicleWheelType.Muscle] = Tuple.Create("CMOD_WHE1_3", "Muscle"),
                [VehicleWheelType.Offroad] = Tuple.Create("CMOD_WHE1_4", "Offroad"),
                [VehicleWheelType.Sport] = Tuple.Create("CMOD_WHE1_5", "Sport"),
                [VehicleWheelType.SUV] = Tuple.Create("CMOD_WHE1_6", "SUV"),
                [VehicleWheelType.Tuner] = Tuple.Create("CMOD_WHE1_7", "Tuner"),
                [(VehicleWheelType)8] = Tuple.Create("CMOD_WHE1_8", "Benny's Originals"),
                [(VehicleWheelType)9] = Tuple.Create("CMOD_WHE1_9", "Benny's Bespoke"),
                [(VehicleWheelType)10] = Tuple.Create("CMOD_WHE1_10", "Race"),
                [(VehicleWheelType)11] = Tuple.Create("CMOD_WHE1_11", "Street"),
                [(VehicleWheelType)12] = Tuple.Create("CMOD_WHE1_12", "Track")
            };

        public static bool IsCustomWheels()
        {
            return Function.Call<bool>(Hash.GET_VEHICLE_MOD_VARIATION, veh, VehicleMod.FrontWheel);
        }

        internal enum EnumTypes
        {
            NumberPlateType,
            VehicleColorPrimary,
            VehicleColorSecondary,
            VehicleColorTrim,
            VehicleColorDashboard,
            VehicleColorRim,
            VehicleColorAccent,
            vehicleColorPearlescent,
            VehicleWindowTint
        }

        public enum NeonLayouts
        {
            None,
            Sides = 3,
            Front,
            FrontAndSides = 7,
            Back,
            BackAndSides = 11,
            FrontAndBack,
            FrontBackAndSides = 15
        }

        public static NeonLayouts NeonLayout()
        {
            Vehicle v = veh;
            bool back = v.IsNeonLightsOn(VehicleNeonLight.Back);
            bool front = v.IsNeonLightsOn(VehicleNeonLight.Front);
            bool left = v.IsNeonLightsOn(VehicleNeonLight.Left);
            bool right = v.IsNeonLightsOn(VehicleNeonLight.Right);
            NeonLayouts result = NeonLayouts.None;

            if (!back && !front && !left && !right)
            {
                result = NeonLayouts.None;
            }
            else if (!back && front && !left && !right)
            {
                result = NeonLayouts.Front;
            }
            else if (back && !front && !left && !right)
            {
                result = NeonLayouts.Back;
            }
            else if (!back && !front && left && right)
            {
                result = NeonLayouts.Sides;
            }
            else if (back && front && !left && !right)
            {
                result = NeonLayouts.FrontAndBack;
            }
            else if (!back && front && left && right)
            {
                result = NeonLayouts.FrontAndSides;
            }
            else if (back && !front && left && right)
            {
                result = NeonLayouts.BackAndSides;
            }
            else if (back && front && left && right)
            {
                result = NeonLayouts.FrontBackAndSides;
            }

            return result;
        }

        public static string GetClassDisplayName(VehicleClass vehicleClass)
        {
            return Gxt("VEH_CLASS_" + Convert.ToInt32(vehicleClass));
        }

        public static bool IsUpgradeModExist(this string vehDispName)
        {
            ScriptSettings config = ScriptSettings.Load("scripts\\BennysMotorworksRevamped.ini");
            string v = config.GetValue<string>("UPGRADE", vehDispName.ToLower() + "_Model", null);
            return v != null;
        }

        public static Tuple<string, int> GetUpgradeModVehicleInfo(this string vehDispName)
        {
            ScriptSettings config = ScriptSettings.Load("scripts\\BennysMotorworksRevamped.ini");
            string newModel = config.GetValue<string>("UPGRADE", vehDispName.ToLower() + "_Model", null);
            int newPrice = config.GetValue<int>("UPGRADE", vehDispName.ToLower() + "_Price", 0);
            return Tuple.Create(newModel, newPrice);
        }

        public static int GetRepairPrice(this Vehicle vehicle)
        {
            if (cheapRepairCost)
            {
                return 1;
            }

            int price = (int)Math.Round((double)(vehicle.MaxHealth - vehicle.Health)) * 10;
            if (price == 0)
            {
                price = 1;
            }
            return price;
        }

        public static int GetUpgradePrice(this Model vehicleModel)
        {
            if (lowriderUpgrades.TryGetValue(vehicleModel, out Tuple<Model, int> upgrade))
            {
                return upgrade.Item2;
            }

            return 0;
        }

        public static void PlaySpeech(string speechName)
        {
            if (string.IsNullOrEmpty(speechName))
            {
                speechName = "LR_UPGRADE_GENERIC";
            }
            Function.Call((Hash)0x3523634255FC3318UL, bennyPed, speechName, "BENNY", "SPEECH_PARAMS_FORCE_SHOUTED", 0);
        }

        public static void SetLivery2(this Vehicle veh, int liv)
        {
            if (veh == null || !SupportsRoofLivery2)
            {
                return;
            }

            Function.Call((Hash)0xA6D3A8750DC73270UL, veh.Handle, liv);
        }

        public static int GetLivery2(this Vehicle veh)
        {
            if (veh == null || !SupportsRoofLivery2)
            {
                return -1;
            }

            return Function.Call<int>((Hash)0x60190048C0764A26UL, veh.Handle);
        }

        public static int Livery2Count(this Vehicle veh)
        {
            if (veh == null || !SupportsRoofLivery2)
            {
                return 0;
            }

            return Function.Call<int>((Hash)0x5ECB40269053C0D4UL, veh.Handle);
        }

        public static bool UsesModSlotLivery(this Vehicle vehicle)
        {
            if (vehicle == null || !vehicle.Exists())
            {
                return false;
            }

            try
            {
                return vehicle.GetModCount(VehicleMod.Livery) > 0;
            }
            catch
            {
                return false;
            }
        }

        public static int GetPrimaryLiveryCount(this Vehicle vehicle)
        {
            if (vehicle == null || !vehicle.Exists())
            {
                return 0;
            }

            try
            {
                int modSlotCount = vehicle.GetModCount(VehicleMod.Livery);
                if (modSlotCount > 0)
                {
                    return modSlotCount;
                }

                return Math.Max(0, Function.Call<int>(Hash.GET_VEHICLE_LIVERY_COUNT, vehicle.Handle));
            }
            catch
            {
                return 0;
            }
        }

        public static int GetPrimaryLivery(this Vehicle vehicle)
        {
            if (vehicle == null || !vehicle.Exists())
            {
                return -1;
            }

            try
            {
                if (vehicle.UsesModSlotLivery())
                {
                    return vehicle.GetMod(VehicleMod.Livery);
                }

                if (Function.Call<int>(Hash.GET_VEHICLE_LIVERY_COUNT, vehicle.Handle) > 0)
                {
                    return Function.Call<int>(Hash.GET_VEHICLE_LIVERY, vehicle.Handle);
                }
            }
            catch
            {
            }

            return -1;
        }

        public static void SetPrimaryLivery(this Vehicle vehicle, int livery)
        {
            if (vehicle == null || !vehicle.Exists())
            {
                return;
            }

            try
            {
                if (vehicle.UsesModSlotLivery())
                {
                    vehicle.SetMod(VehicleMod.Livery, livery, false);
                    return;
                }

                if (Function.Call<int>(Hash.GET_VEHICLE_LIVERY_COUNT, vehicle.Handle) > 0)
                {
                    Function.Call(Hash.SET_VEHICLE_LIVERY, vehicle.Handle, livery);
                }
            }
            catch
            {
            }
        }

        public static int GetBennysOriginalRim(int curRim)
        {
            int totalWheelsCount = veh.GetModCount(VehicleMod.FrontWheel);
            int howMany = totalWheelsCount / 7;
            if (howMany <= 0)
            {
                return curRim;
            }

            return curRim < howMany ? curRim : curRim % howMany;
        }

        public static bool CanEnterBennysMotorwork(Vehicle veh)
        {
            return Function.Call<bool>((Hash)0x8D474C8FAEFF6CDEUL, veh);
        }

        public static bool IsVehicleAttachedToTrailer(this Vehicle veh)
        {
            return Function.Call<bool>(Hash.IS_VEHICLE_ATTACHED_TO_TRAILER, veh);
        }

        public static Vehicle GetVehicleTrailerVehicle(this Vehicle veh)
        {
            OutputArgument arg = new OutputArgument();
            Function.Call(Hash.GET_VEHICLE_TRAILER_VEHICLE, veh, arg);
            return arg.GetResult<Vehicle>();
        }

        public enum EngineLoc
        {
            front,
            rear,
            unk,
        }

        public static bool HasBone(this Vehicle veh, string boneName)
        {
            return Function.Call<int>(Hash.GET_ENTITY_BONE_INDEX_BY_NAME, veh.Handle, boneName) != -1;
        }

        public static Vector3 GetBoneCoord(this Vehicle veh, string boneName)
        {
            int boneIndex = Function.Call<int>(Hash.GET_ENTITY_BONE_INDEX_BY_NAME, veh.Handle, boneName);
            if (boneIndex == -1)
            {
                return veh.Position;
            }
            return Function.Call<Vector3>(Hash.GET_WORLD_POSITION_OF_ENTITY_BONE, veh.Handle, boneIndex);
        }

        public static float GetVehicleEnginePositionSingle(Vehicle veh)
        {
            Vector3 lfwheel = veh.GetBoneCoord("wheel_lf");
            Vector3 engine = veh.GetBoneCoord("engine");
            return Vector3.Distance(lfwheel, engine);
        }

        public static float GetVehicleHoodPositionSingle(Vehicle veh)
        {
            Vector3 lfwheel = veh.GetBoneCoord("wheel_lf");
            Vector3 bonnet = veh.GetBoneCoord("bonnet");
            return Vector3.Distance(lfwheel, bonnet);
        }

        public static float GetVehicleTrunkPositionSingle(Vehicle veh)
        {
            Vector3 lfwheel = veh.GetBoneCoord("wheel_lf");
            Vector3 boot = veh.GetBoneCoord("boot");
            return Vector3.Distance(lfwheel, boot);
        }

        public static EngineLoc GetVehEnginePos(this Vehicle veh)
        {
            float dist = Vector3.Distance(veh.GetBoneCoord("wheel_lf"), veh.GetBoneCoord("engine"));
            if (dist >= 0.0f && dist <= 1.9f)
            {
                return EngineLoc.front;
            }
            if (dist >= 2.0f && dist <= 5.0f)
            {
                return EngineLoc.rear;
            }
            return EngineLoc.unk;
        }

        public static EngineLoc GetVehHoodPos(this Vehicle veh)
        {
            float dist = Vector3.Distance(veh.GetBoneCoord("bonnet"), veh.GetBoneCoord("wheel_lf"));
            if (dist >= 0.0f && dist <= 1.69f)
            {
                return EngineLoc.front;
            }
            if (dist >= 1.7f && dist <= 5.0f)
            {
                return EngineLoc.rear;
            }
            return EngineLoc.unk;
        }

        public static EngineLoc GetVehTrunkPos(this Vehicle veh)
        {
            float dist = Vector3.Distance(veh.GetBoneCoord("boot"), veh.GetBoneCoord("wheel_lf"));
            if (dist >= 0.0f && dist <= 1.99f)
            {
                return EngineLoc.front;
            }
            if (dist >= 2.0f && dist <= 5.0f)
            {
                return EngineLoc.rear;
            }
            return EngineLoc.unk;
        }

        public static VehicleStats GetVehicleStats(Vehicle veh)
        {
            VehicleStats stats = new VehicleStats();
            stats.TopSpeed = ((Function.Call<float>((Hash)0x53AF99BAA671CA47UL, veh) * 3600f) / 1609.344f) * 1.9f;
            stats.Braking = Function.Call<float>(Hash.GET_VEHICLE_MAX_BRAKING, veh) * 70f;
            stats.Acceleration = (Function.Call<float>(Hash.GET_VEHICLE_ACCELERATION, veh) * 100f) * 4.4f;
            stats.Traction = Function.Call<float>(Hash.GET_VEHICLE_MAX_TRACTION, veh) * 6.5f;
            if (stats.TopSpeed >= 200f) stats.TopSpeed = 200f;
            if (stats.Braking >= 200f) stats.Braking = 200f;
            if (stats.Acceleration >= 200f) stats.Acceleration = 200f;
            if (stats.Traction >= 200f) stats.Traction = 200f;
            return stats;
        }

        public static void SetXenonHeadlightsColor(this Vehicle veh, int colorID, bool toggleXenon)
        {
            if (veh == null)
            {
                return;
            }

            if (toggleXenon)
            {
                veh.ToggleMod(VehicleToggleMod.XenonHeadlights, true);
            }

            if (!SupportsColoredXenonHeadlights)
            {
                return;
            }

            Function.Call((Hash)0xE41033B25D003A07UL, veh.Handle, colorID);
        }

        public static int GetXenonHeadlightsColor(this Vehicle veh)
        {
            if (veh == null || !SupportsColoredXenonHeadlights)
            {
                return 255;
            }

            return Function.Call<int>((Hash)0x3DFF319A831E0CDBUL, veh.Handle);
        }

        public static string Brand(this Vehicle veh)
        {
            if (veh == null || !SupportsVehicleManufacturerName)
            {
                return string.Empty;
            }

            return Gxt(Function.Call<string>((Hash)0xF7AF4F159FF99F97UL, veh.Model.Hash));
        }

        public static int GetHashKey(this string str)
        {
            return Function.Call<int>(Hash.GET_HASH_KEY, str);
        }

        public static bool IsArenaWarDLCInstalled()
        {
            if (!_arenaWarDlcInstalled.HasValue)
            {
                _arenaWarDlcInstalled = Function.Call<bool>(Hash.IS_DLC_PRESENT, "mpchristmas2018".GetHashKey());
            }

            return _arenaWarDlcInstalled.Value;
        }

        public static void UpdateTitleCaption(this object menu, string newCaption, bool upper = false)
        {
            if (menu == null)
            {
                return;
            }
        }

        public static void UpdateTitleCaption(this object menu, VehicleWheelType wheeltype, bool upper = false)
        {
            if (menu == null)
            {
                return;
            }
        }

        public static Point GetUIMenuOffset(this UIMenu menu)
        {
            return Point.Empty;
        }

        public static string UppercaseFirstLetter(this string val)
        {
            if (string.IsNullOrEmpty(val))
            {
                return val;
            }
            char[] array = val.ToCharArray();
            array[0] = char.ToUpper(array[0]);
            return new string(array);
        }

        public static void HoodCamera()
        {
            if (veh.HasBone("bonnet") && veh.HasBone("boot"))
            {
                if (veh.GetVehEnginePos() == EngineLoc.front)
                {
                    if (veh.GetVehHoodPos() == EngineLoc.front)
                    {
                        camera.MainCameraPosition = CameraPosition.Hood;
                    }
                    else if (veh.GetVehHoodPos() == EngineLoc.rear)
                    {
                        camera.MainCameraPosition = CameraPosition.RearHood;
                    }
                }
                else if (veh.GetVehEnginePos() == EngineLoc.rear)
                {
                    if (veh.GetVehHoodPos() == EngineLoc.front)
                    {
                        camera.MainCameraPosition = CameraPosition.Hood;
                    }
                    else if (veh.GetVehHoodPos() == EngineLoc.rear)
                    {
                        if (veh.GetVehTrunkPos() == EngineLoc.front)
                        {
                            camera.MainCameraPosition = CameraPosition.FrontTrunk;
                        }
                        else
                        {
                            camera.MainCameraPosition = CameraPosition.FrontBumper;
                        }
                    }
                }
            }
            else if (veh.HasBone("bonnet"))
            {
                if (veh.GetVehEnginePos() == EngineLoc.front)
                {
                    if (veh.GetVehHoodPos() == EngineLoc.front)
                    {
                        camera.MainCameraPosition = CameraPosition.Hood;
                    }
                    else if (veh.GetVehHoodPos() == EngineLoc.rear)
                    {
                        camera.MainCameraPosition = CameraPosition.RearHood;
                    }
                }
                else if (veh.GetVehEnginePos() == EngineLoc.rear)
                {
                    if (veh.GetVehHoodPos() == EngineLoc.front)
                    {
                        camera.MainCameraPosition = CameraPosition.Hood;
                    }
                    else if (veh.GetVehHoodPos() == EngineLoc.rear)
                    {
                        camera.MainCameraPosition = CameraPosition.FrontBumper;
                    }
                }
            }
            else if (veh.HasBone("boot"))
            {
                if (veh.GetVehEnginePos() == EngineLoc.front)
                {
                    if (veh.GetVehTrunkPos() == EngineLoc.front)
                    {
                        camera.MainCameraPosition = CameraPosition.FrontTrunk;
                    }
                    else if (veh.GetVehTrunkPos() == EngineLoc.rear)
                    {
                        camera.MainCameraPosition = CameraPosition.FrontBumper;
                    }
                }
                else if (veh.GetVehEnginePos() == EngineLoc.rear)
                {
                    if (veh.GetVehTrunkPos() == EngineLoc.front)
                    {
                        camera.MainCameraPosition = CameraPosition.FrontTrunk;
                    }
                    else if (veh.GetVehTrunkPos() == EngineLoc.rear)
                    {
                        camera.MainCameraPosition = CameraPosition.FrontBumper;
                    }
                }
            }
            else
            {
                if (veh.GetVehEnginePos() == EngineLoc.rear)
                {
                    camera.MainCameraPosition = CameraPosition.FrontBumper;
                }
                else if (veh.GetVehEnginePos() == EngineLoc.front)
                {
                    camera.MainCameraPosition = CameraPosition.Engine;
                }
            }
        }

        public static void HoodCamera(bool opendoor)
        {
            switch (veh.Model.ToString().ToLowerInvariant())
            {
                case "monster3":
                case "monster4":
                case "monster5":
                    camera.MainCameraPosition = CameraPosition.Car;
                    return;
                default:
                    if (!opendoor)
                    {
                        HoodCamera();
                        return;
                    }
                    break;
            }

            if (veh.HasBone("bonnet") && veh.HasBone("boot"))
            {
                if (veh.GetVehEnginePos() == EngineLoc.front)
                {
                    if (opendoor) veh.OpenDoor(4, false, false);
                    if (veh.GetVehHoodPos() == EngineLoc.front)
                    {
                        camera.MainCameraPosition = CameraPosition.Hood;
                    }
                    else if (veh.GetVehHoodPos() == EngineLoc.rear)
                    {
                        camera.MainCameraPosition = CameraPosition.RearHood;
                    }
                }
                else if (veh.GetVehEnginePos() == EngineLoc.rear)
                {
                    if (opendoor) veh.OpenDoor(4, false, false);
                    if (veh.GetVehHoodPos() == EngineLoc.front)
                    {
                        camera.MainCameraPosition = CameraPosition.Hood;
                    }
                    else if (veh.GetVehHoodPos() == EngineLoc.rear)
                    {
                        if (veh.GetVehTrunkPos() == EngineLoc.front)
                        {
                            camera.MainCameraPosition = CameraPosition.FrontTrunk;
                        }
                        else
                        {
                            camera.MainCameraPosition = CameraPosition.FrontBumper;
                        }
                    }
                }
            }
            else if (veh.HasBone("bonnet"))
            {
                if (opendoor) veh.OpenDoor(4, false, false);
                if (veh.GetVehEnginePos() == EngineLoc.front)
                {
                    if (veh.GetVehHoodPos() == EngineLoc.front)
                    {
                        camera.MainCameraPosition = CameraPosition.Hood;
                    }
                    else if (veh.GetVehHoodPos() == EngineLoc.rear)
                    {
                        camera.MainCameraPosition = CameraPosition.RearHood;
                    }
                }
                else if (veh.GetVehEnginePos() == EngineLoc.rear)
                {
                    if (veh.GetVehHoodPos() == EngineLoc.front)
                    {
                        camera.MainCameraPosition = CameraPosition.Hood;
                    }
                    else if (veh.GetVehHoodPos() == EngineLoc.rear)
                    {
                        camera.MainCameraPosition = CameraPosition.FrontBumper;
                    }
                }
            }
            else if (veh.HasBone("boot"))
            {
                if (opendoor) veh.OpenDoor(5, false, false);
                if (veh.GetVehEnginePos() == EngineLoc.front)
                {
                    if (veh.GetVehTrunkPos() == EngineLoc.front)
                    {
                        camera.MainCameraPosition = CameraPosition.FrontTrunk;
                    }
                    else if (veh.GetVehTrunkPos() == EngineLoc.rear)
                    {
                        camera.MainCameraPosition = CameraPosition.FrontBumper;
                    }
                }
                else if (veh.GetVehEnginePos() == EngineLoc.rear)
                {
                    if (veh.GetVehTrunkPos() == EngineLoc.front)
                    {
                        camera.MainCameraPosition = CameraPosition.FrontTrunk;
                    }
                    else if (veh.GetVehTrunkPos() == EngineLoc.rear)
                    {
                        camera.MainCameraPosition = CameraPosition.FrontBumper;
                    }
                }
            }
            else
            {
                if (veh.GetVehEnginePos() == EngineLoc.rear)
                {
                    camera.MainCameraPosition = CameraPosition.FrontBumper;
                }
                else if (veh.GetVehEnginePos() == EngineLoc.front)
                {
                    camera.MainCameraPosition = CameraPosition.Engine;
                }
            }
        }

        public enum GlobalValue
        {
            b1_0_757_4 = 0x271803,
            b1_0_791_2 = 0x272A34,
            b1_0_877_1 = 0x2750BD,
            b1_0_944_2 = 0x279476,
            b1_0_1032_1 = 2593970,
            b1_0_1103_2 = 2599337,
            b1_0_1180_2 = 2606794,
            b1_0_1365_1 = 4265719,
            b1_0_1493_1 = 4266042,
            b1_0_1604_1 = 4266905,
            b1_0_1737_0 = 4267883,
            b1_0_1868_0 = 4268190,
            b1_0_2060_0 = 4268340,
        }

        public static GlobalValue GetGlobalValue()
        {
            return GlobalValue.b1_0_2060_0;
        }

        public static void SetWorkshopCarModShopState(bool enabled)
        {
            try
            {
                int targetHandle = enabled && veh != null && veh.Exists() ? veh.Handle : 0;

                if (_carModShopVehicleHandle != 0 && _carModShopVehicleHandle != targetHandle)
                {
                    if (Function.Call<bool>(Hash.DOES_ENTITY_EXIST, _carModShopVehicleHandle))
                    {
                        Function.Call((Hash)SetVehicleInCarModShopHash, _carModShopVehicleHandle, false);
                    }

                    _carModShopVehicleHandle = 0;
                }

                if (targetHandle != 0 && _carModShopVehicleHandle != targetHandle)
                {
                    Function.Call((Hash)SetVehicleInCarModShopHash, targetHandle, true);
                    _carModShopVehicleHandle = targetHandle;
                }
            }
            catch (Exception ex)
            {
                Logger.Log("Unable to update car mod shop vehicle state: " + ex.Message);
            }
        }

        public static void EnableWorkshopMenuMouseControls()
        {
            try
            {
                Function.Call(Hash.ENABLE_CONTROL_ACTION, 0, (int)Control.Attack, true);
                Function.Call(Hash.ENABLE_CONTROL_ACTION, 0, (int)Control.LookLeftRight, true);
                Function.Call(Hash.ENABLE_CONTROL_ACTION, 0, (int)Control.LookUpDown, true);
                Function.Call(Hash.ENABLE_CONTROL_ACTION, 0, (int)Control.CursorAccept, true);
                Function.Call(Hash.ENABLE_CONTROL_ACTION, 0, (int)Control.CursorCancel, true);
                Function.Call(Hash.ENABLE_CONTROL_ACTION, 0, (int)Control.CursorX, true);
                Function.Call(Hash.ENABLE_CONTROL_ACTION, 0, (int)Control.CursorY, true);
                Function.Call(Hash.ENABLE_CONTROL_ACTION, 0, (int)Control.CursorScrollUp, true);
                Function.Call(Hash.ENABLE_CONTROL_ACTION, 0, (int)Control.CursorScrollDown, true);
            }
            catch (Exception ex)
            {
                Logger.Log("Unable to restore workshop mouse controls: " + ex.Message);
            }
        }

        public static void SetWorkshopPlayerControlSuppressed(bool enabled)
        {
            try
            {
                Player player = Game.Player;
                if (player == null)
                {
                    return;
                }

                if (enabled)
                {
                    if (_workshopPlayerControlSuppressionActive)
                    {
                        if (_workshopMenuMouseInputPassthroughActive)
                        {
                            SetWorkshopMenuMouseInputPassthrough(false);
                        }
                        return;
                    }

                    _workshopPlayerControlSuppressionActive = true;
                    _workshopOwnsPlayerControlSuppression = Function.Call<bool>(Hash.IS_PLAYER_CONTROL_ON, player.Handle);
                    if (_workshopOwnsPlayerControlSuppression)
                    {
                        Function.Call(Hash.SET_PLAYER_CONTROL, player.Handle, false, 256);
                    }
                    return;
                }

                if (!_workshopPlayerControlSuppressionActive)
                {
                    return;
                }

                if (_workshopOwnsPlayerControlSuppression)
                {
                    Function.Call(Hash.SET_PLAYER_CONTROL, player.Handle, true, 0);
                }

                _workshopMenuMouseInputPassthroughActive = false;
                _workshopPlayerControlSuppressionActive = false;
                _workshopOwnsPlayerControlSuppression = false;
            }
            catch (Exception ex)
            {
                Logger.Log("Unable to update workshop player-control suppression: " + ex.Message);
            }
        }

        public static void SetWorkshopMenuMouseInputPassthrough(bool enabled)
        {
            try
            {
                if (!_workshopPlayerControlSuppressionActive || !_workshopOwnsPlayerControlSuppression)
                {
                    _workshopMenuMouseInputPassthroughActive = false;
                    return;
                }

                if (_workshopMenuMouseInputPassthroughActive == enabled)
                {
                    return;
                }

                Player player = Game.Player;
                if (player == null)
                {
                    return;
                }

                Function.Call(Hash.SET_PLAYER_CONTROL, player.Handle, enabled, enabled ? 0 : 256);
                _workshopMenuMouseInputPassthroughActive = enabled;
            }
            catch (Exception ex)
            {
                Logger.Log("Unable to update workshop menu mouse input passthrough: " + ex.Message);
            }
        }

        public static void SuspendKeys()
        {
            Game.DisableControlThisFrame(Control.MoveUpDown);
            Game.DisableControlThisFrame(Control.MoveLeftRight);
            Game.DisableControlThisFrame(Control.MoveDown);
            Game.DisableControlThisFrame(Control.MoveDownOnly);
            Game.DisableControlThisFrame(Control.MoveLeft);
            Game.DisableControlThisFrame(Control.MoveLeftOnly);
            Game.DisableControlThisFrame(Control.MoveRight);
            Game.DisableControlThisFrame(Control.MoveRightOnly);
            Game.DisableControlThisFrame(Control.MoveUp);
            Game.DisableControlThisFrame(Control.MoveUpOnly);
            Game.DisableControlThisFrame(Control.Jump);
            Game.DisableControlThisFrame(Control.Cover);
            Game.DisableControlThisFrame(Control.Context);
            Game.DisableControlThisFrame(Control.Phone);
            Game.DisableControlThisFrame(Control.CharacterWheel);
            Game.DisableControlThisFrame(Control.MultiplayerInfo);
            Game.DisableControlThisFrame(Control.SelectWeapon);
            Game.DisableControlThisFrame(Control.SelectNextWeapon);
            Game.DisableControlThisFrame(Control.SelectPrevWeapon);
            Game.DisableControlThisFrame(Control.WeaponWheelNext);
            Game.DisableControlThisFrame(Control.WeaponWheelPrev);
            Game.DisableControlThisFrame(Control.InteractionMenu);
            Game.DisableControlThisFrame(Control.VehicleNextRadio);
            Game.DisableControlThisFrame(Control.VehiclePrevRadio);
            Game.DisableControlThisFrame(Control.VehicleNextRadioTrack);
            Game.DisableControlThisFrame(Control.VehiclePrevRadioTrack);
            Game.DisableControlThisFrame(Control.VehicleRadioWheel);
            Game.DisableControlThisFrame(Control.VehicleAccelerate);
            Game.DisableControlThisFrame(Control.Aim);
            Game.DisableControlThisFrame(Control.VehicleAim);
            Game.DisableControlThisFrame(Control.VehicleAttack);
            Game.DisableControlThisFrame(Control.VehicleAttack2);
            Game.DisableControlThisFrame(Control.VehicleBrake);
            Game.DisableControlThisFrame(Control.VehicleCinCam);
            Game.DisableControlThisFrame(Control.VehicleDuck);
            Game.DisableControlThisFrame(Control.VehicleExit);
            Game.DisableControlThisFrame(Control.VehicleHeadlight);
            Game.DisableControlThisFrame(Control.VehicleHorn);
            Game.DisableControlThisFrame(Control.VehicleMoveLeftOnly);
            Game.DisableControlThisFrame(Control.VehicleMoveRightOnly);
            Game.DisableControlThisFrame(Control.VehicleMoveLeft);
            Game.DisableControlThisFrame(Control.VehicleMoveRight);
            Game.DisableControlThisFrame(Control.VehicleSubTurnLeftRight);
            Game.DisableControlThisFrame(Control.VehicleSubTurnLeftOnly);
            Game.DisableControlThisFrame(Control.VehicleSubTurnRightOnly);
            Game.DisableControlThisFrame(Control.VehicleSubTurnHardLeft);
            Game.DisableControlThisFrame(Control.VehicleSubTurnHardRight);
            Game.DisableControlThisFrame(Control.VehicleMoveLeftRight);
            Game.DisableControlThisFrame(Control.VehicleLookLeft);
            Game.DisableControlThisFrame(Control.VehicleLookRight);
            Game.DisableControlThisFrame(Control.VehicleHotwireLeft);
            Game.DisableControlThisFrame(Control.VehicleHotwireRight);
            Game.DisableControlThisFrame(Control.VehicleGunLeftRight);
            Game.DisableControlThisFrame(Control.VehicleGunLeft);
            Game.DisableControlThisFrame(Control.VehicleGunRight);
            Game.DisableControlThisFrame(Control.VehicleCinematicLeftRight);
            Game.DisableControlThisFrame(Control.NextCamera);
            Game.DisableControlThisFrame(roofKey);
            Game.DisableControlThisFrame(Control.VehicleRocketBoost);
            Game.DisableControlThisFrame(Control.VehicleJump);
            Game.DisableControlThisFrame(Control.VehicleCarJump);
        }

        public static void PlayerVehicleHalt(float distance = 1.0f)
        {
            if (Game.Player?.LastVehicle != null)
            {
                Game.Player.LastVehicle.Speed = 0f;
            }
        }

        public static bool IsNitroModInstalled()
        {
            return Decor.Registered(nitroMod, Decor.eDecorType.Int);
        }

        public static bool HasRam(this Vehicle v) => false;
        public static bool HasScoop(this Vehicle v) => false;
        public static bool HasSpike(this Vehicle v) => false;

        public static int GetInt(this Vehicle v, string decorName)
        {
            try
            {
                return Function.Call<int>((Hash)0xA06C969B02A97298UL, v.Handle, decorName);
            }
            catch
            {
                return 0;
            }
        }

        public static bool CanInstallNitroMod(this Vehicle v)
        {
            bool result = true;
            if (v.HasRocketBoost) result = false;
            if (v.HasRam()) result = false;
            if (v.HasScoop()) result = false;
            if (v.HasSpike()) result = false;
            if (v.GetModCount(VehicleMod.AirFilter) >= 2 && !bennysvehicle.Contains(v.Model)) result = false;
            if (!IsNitroModInstalled()) result = false;
            return result;
        }

        public static void UpdateTitleName()
        {
            if (MenuHelper.MainMenu == null)
            {
                return;
            }
        }

        public static void LoadSettings()
        {
            ScriptSettings config = ScriptSettings.Load("scripts\\BennysMotorworksRevamped.ini");
            optLogging = config.GetValue("SETTINGS", "LOGGING", true);
            optDebugLogging = config.GetValue("SETTINGS", "DEBUGLOGGING", true);
            optEnableMouse = config.GetValue("SETTINGS", "EnableMouse", false);
            fixDoor = config.GetValue<int>("SETTINGS", "FixDoor", 1);
            bypassGarageDoor = config.GetValue("SETTINGS", "BypassGarageDoor", false);
            cheapRepairCost = config.GetValue("SETTINGS", "CheapRepairCost", false);
            allowOversizedVehicles = config.GetValue("SETTINGS", "AllowOversizedVehicles", true);
            allowEmergencyVehicles = config.GetValue("SETTINGS", "AllowEmergencyVehicles", true);
            allowServiceVehicles = config.GetValue("SETTINGS", "AllowServiceVehicles", true);
            allowUtilityVehicles = config.GetValue("SETTINGS", "AllowUtilityVehicles", true);
            vehicleStatsOffsetX = config.GetValue<float>("VEHICLE_STATS", "OffsetX", 0f);
            vehicleStatsOffsetY = config.GetValue<float>("VEHICLE_STATS", "OffsetY", -10f);
            fpcKey = config.GetValue<GTA.Control>("CONTROLS", "FirstPerson", GTA.Control.NextCamera);
            zoutKey = config.GetValue<GTA.Control>("CONTROLS", "ZoomOut", GTA.Control.FrontendLt);
            zinKey = config.GetValue<GTA.Control>("CONTROLS", "ZoomIn", GTA.Control.FrontendRt);
            doorKey = config.GetValue<GTA.Control>("CONTROLS", "Door", GTA.Control.ParachuteBrakeLeft);
            roofKey = config.GetValue<GTA.Control>("CONTROLS", "Roof", GTA.Control.ParachuteBrakeRight);
            _nextBennysInteriorProbeTime = 0;
            _bennysDlcInteriorLogged = false;
        }

        public static void CreateBlip()
        {
            BennysBlip = World.CreateBlip(new Vector3(-205.5417f, -1307.118f, 30.26981f));
            BennysBlip.Sprite = BlipSprite.DollarSignSquared | BlipSprite.ArrowDownOutlined;
            BennysBlip.Color = BlipColor.Yellow;
            BennysBlip.IsShortRange = true;
            BennysBlip.Name = Gxt("S_MO_09");
        }

        private static bool IsOversizedWorkshopVehicle(Vehicle vehicle)
        {
            if (vehicle == null || !vehicle.Exists())
            {
                return false;
            }

            if (IsVehicleAttachedToTrailer(vehicle))
            {
                return true;
            }

            int modelHash = vehicle.Model.Hash;
            if (oversizedVehicleModels.TryGetValue(modelHash, out bool isOversized))
            {
                return isOversized;
            }

            try
            {
                Vector3 minimum;
                Vector3 maximum;
                vehicle.Model.GetDimensions(out minimum, out maximum);

                float width = Math.Abs(maximum.X - minimum.X);
                float length = Math.Abs(maximum.Y - minimum.Y);
                float height = Math.Abs(maximum.Z - minimum.Z);

                if (float.IsNaN(width) || float.IsInfinity(width)
                    || float.IsNaN(length) || float.IsInfinity(length)
                    || float.IsNaN(height) || float.IsInfinity(height)
                    || width <= 0.0f || length <= 0.0f || height <= 0.0f)
                {
                    return false;
                }

                int exceededWorkshopDimensions = 0;
                if (width > MaximumWorkshopVehicleWidth) exceededWorkshopDimensions++;
                if (length > MaximumWorkshopVehicleLength) exceededWorkshopDimensions++;
                if (height > MaximumWorkshopVehicleHeight) exceededWorkshopDimensions++;

                isOversized = width > AbsoluteMaximumWorkshopVehicleWidth
                    || length > AbsoluteMaximumWorkshopVehicleLength
                    || height > AbsoluteMaximumWorkshopVehicleHeight
                    || exceededWorkshopDimensions >= 2;
                oversizedVehicleModels[modelHash] = isOversized;
                return isOversized;
            }
            catch (Exception ex)
            {
                Logger.Log("Unable to read vehicle dimensions: " + ex.Message);
                return false;
            }
        }

        public static string GetWorkshopVehicleDenialMessage(Vehicle vehicle)
        {
            if (vehicle == null || !vehicle.Exists())
            {
                return null;
            }

            if (!allowEmergencyVehicles && vehicle.ClassType == VehicleClass.Emergency)
            {
                return "Emergency Vehicles Not Allowed";
            }

            if (!allowServiceVehicles && vehicle.ClassType == VehicleClass.Service)
            {
                return "Service Vehicles Not Allowed";
            }

            if (!allowUtilityVehicles && vehicle.ClassType == VehicleClass.Utility)
            {
                return "Utility Vehicles Not Allowed";
            }

            if (!allowOversizedVehicles && IsOversizedWorkshopVehicle(vehicle))
            {
                return "Oversized Vehicles Not Allowed";
            }

            return null;
        }

        public static bool IsWorkshopVehicleAllowed(Vehicle vehicle)
        {
            return vehicle != null
                && vehicle.Exists()
                && !unWelcome.Contains(vehicle.ClassType)
                && GetWorkshopVehicleDenialMessage(vehicle) == null;
        }


        private enum WorkshopCutsceneType
        {
            None,
            Enter,
            Exit,
        }

        private static readonly Vector3 EnterTriggerPosition = new Vector3(-205.553f, -1316.169f, 30.890f);
        private static readonly Vector3 EnterCutsceneStartPosition = new Vector3(-205.698f, -1312.353f, 31.203f);
        private static readonly Vector3 EnterCutsceneWaypointA = new Vector3(-205.7440f, -1320.521f, 30.8904f);
        private static readonly Vector3 EnterCutsceneWaypointADriveThroughTarget = new Vector3(-205.7510f, -1321.7764f, 30.71885f);
        private static readonly Vector3 ShopVehiclePosition = new Vector3(-211.801f, -1324.290f, 30.37535f);
        private static readonly Vector3 EnterCutsceneShopDriveThroughTarget = new Vector3(-213.4947f, -1325.3439f, 30.23133f);
        private static readonly Vector3 ExitCutsceneLanePosition = new Vector3(-205.8678f, -1321.805f, 30.41191f);
        private static readonly Vector3 ExitCutsceneWaypointA = new Vector3(-205.714f, -1309.399f, 31.249f);
        private static readonly Vector3 ExitCutsceneWaypointADriveThroughTarget = new Vector3(-205.6892f, -1307.3992f, 31.3840f);
        private static readonly Vector3 ExitCutsceneWaypointB = new Vector3(-200.2561f, -1303.021f, 30.66544f);
        private static readonly Vector3 EnterCutsceneCameraPosition = new Vector3(-200.7804f, -1316.474f, 32.08001f);
        private static readonly Vector3 ExitCutsceneCameraPosition = new Vector3(-197.5533f, -1297.754f, 32.29234f);
        private static Vector3 exitCutsceneCameraFocus = ExitCutsceneLanePosition;
        private static int exitCutsceneCameraFocusUpdatedAt;
        private const float EnterCutsceneZoomDegrees = 5.5f;
        private const int EnterCutsceneZoomDurationMs = 2600;
        private const float ExitCutsceneZoomDegrees = 2.0f;
        private const int ExitCutsceneZoomOutDurationMs = 1700;
        private const int ExitCutsceneZoomReturnDurationMs = 1800;
        private static int workshopCutsceneCameraStartedAt = -1;
        private static float workshopCutsceneCameraBaseFov;
        private static float workshopCutsceneCameraLastFov;
        private static WorkshopCutsceneType activeWorkshopCutscene = WorkshopCutsceneType.None;
        private static int activeWorkshopCutsceneStage = -1;
        private static int activeWorkshopCutsceneStageStartedAt;
        private static int activeWorkshopCutsceneLastDriveTaskAt;
        private static int activeWorkshopCutsceneLastProgressAt;
        private static Vector3 activeWorkshopCutsceneTarget;
        private static Vector3 activeWorkshopCutsceneDriveTarget;
        private static float activeWorkshopCutsceneTargetRadius;
        private static float activeWorkshopCutsceneTargetSpeed;
        private static float activeWorkshopCutsceneLastDistanceSq;
        private static Vector3 activeWorkshopCutsceneLegStart = Vector3.Zero;
        private const float MinimumCutsceneWaypointRadius = 2.0f;
        private const float EnterCutsceneStallRecoveryRadius = 5.5f;
        private const float EnterCutsceneStallRecoverySpeed = 1.25f;
        private const float ExitCutsceneRolloverRecoveryAngle = 32.0f;
        private static int enterCutsceneBlockedUntil;
        private static Vector3 lastGarageTriggerSamplePosition = Vector3.Zero;
        private static bool hasGarageTriggerSample;

        private static Camera CreateScriptCamera(Vector3 position, Vector3 rotation, float fieldOfView)
        {
            int handle = Function.Call<int>(Hash.CREATE_CAM_WITH_PARAMS,
                "DEFAULT_SCRIPTED_CAMERA",
                position.X, position.Y, position.Z,
                rotation.X, rotation.Y, rotation.Z,
                fieldOfView, true, 2);

            return new Camera(handle);
        }

        private static void EnsurePlayerInVehicleForCutscene()
        {
            if (ply == null || veh == null) return;

            if (ply.CurrentVehicle != veh)
            {
                Logger.Debug("EnsurePlayerInVehicle: warping player into vehicle");
                Function.Call(Hash.SET_PED_INTO_VEHICLE, ply.Handle, veh.Handle, (int)VehicleSeat.Driver);
            }
        }

        private static void StartWorkshopAudioScene()
        {
            if (!Function.Call<bool>(Hash.IS_AUDIO_SCENE_ACTIVE, "CAR_MOD_RADIO_MUTE_SCENE"))
            {
                Function.Call(Hash.START_AUDIO_SCENE, "CAR_MOD_RADIO_MUTE_SCENE");
            }
        }

        private static void StopWorkshopAudioScene()
        {
            if (Function.Call<bool>(Hash.IS_AUDIO_SCENE_ACTIVE, "CAR_MOD_RADIO_MUTE_SCENE"))
            {
                Function.Call(Hash.STOP_AUDIO_SCENE, "CAR_MOD_RADIO_MUTE_SCENE");
            }
        }

        private static void ResetWorkshopCutsceneCamera()
        {
            workshopCutsceneCameraStartedAt = -1;
            try
            {
                Function.Call(Hash.TRIGGER_SCREENBLUR_FADE_OUT, 0.0f);
            }
            catch
            {
            }

            try
            {
                Function.Call(Hash.RENDER_SCRIPT_CAMS, false, false, 0, true, false, 0);
            }
            catch
            {
            }

            if (scriptCam != null)
            {
                try
                {
                    scriptCam.IsActive = false;
                }
                catch
                {
                }

                try
                {
                    scriptCam.Delete();
                }
                catch
                {
                }

                scriptCam = null;
            }
        }
        private static void CleanupEnterCutsceneWithoutCameraReset()
        {
            try
            {
                if (ply != null)
                    Function.Call(Hash.CLEAR_PED_TASKS, ply.Handle);
            }
            catch { }

            try
            {
                if (veh != null)
                {
                    Function.Call(Hash.SET_ENTITY_VELOCITY, veh.Handle, 0.0f, 0.0f, 0.0f);
                    Function.Call(Hash.SET_VEHICLE_FORWARD_SPEED, veh.Handle, 0.0f);
                }
            }
            catch { }

            StopWorkshopAudioScene();

            activeWorkshopCutscene = WorkshopCutsceneType.None;
            activeWorkshopCutsceneStage = -1;
            activeWorkshopCutsceneLastDriveTaskAt = 0;
            activeWorkshopCutsceneLastProgressAt = 0;
            activeWorkshopCutsceneLastDistanceSq = float.MaxValue;
            activeWorkshopCutsceneTarget = Vector3.Zero;
            activeWorkshopCutsceneDriveTarget = Vector3.Zero;
            activeWorkshopCutsceneTargetRadius = 0.0f;
            activeWorkshopCutsceneTargetSpeed = 0.0f;
            activeWorkshopCutsceneLegStart = Vector3.Zero;
            isExiting = false;
            isCutscene = false;
        }

        private static void StartWorkshopCutsceneCamera(Vector3 position, bool enableBlur = true, Vector3? initialFocus = null, bool enableShake = true)
        {
            ResetWorkshopCutsceneCamera();
            workshopCutsceneCameraBaseFov = GameplayCamera.FieldOfView;
            scriptCam = CreateScriptCamera(position, Vector3.Zero, workshopCutsceneCameraBaseFov);
            workshopCutsceneCameraLastFov = workshopCutsceneCameraBaseFov;
            workshopCutsceneCameraStartedAt = Game.GameTime;
            if (initialFocus.HasValue)
                scriptCam.PointAt(initialFocus.Value);
            else
                scriptCam.PointAt(veh);
            if (enableShake)
                scriptCam.Shake(CameraShake.Hand, 0.3f);
            Function.Call(Hash.SET_CAM_MOTION_BLUR_STRENGTH, scriptCam.Handle, enableBlur ? 1.0f : 0.0f);
            scriptCam.IsActive = true;
            Function.Call(Hash.RENDER_SCRIPT_CAMS, true, false, 0, true, false, 0);

            if (enableBlur)
            {
                Function.Call(Hash.TRIGGER_SCREENBLUR_FADE_IN, 0.0f);
            }
            else
            {
                Function.Call(Hash.TRIGGER_SCREENBLUR_FADE_OUT, 0.0f);
            }
        }

        private static float EaseWorkshopCutsceneZoom(float progress)
        {
            float t = Math.Max(0.0f, Math.Min(1.0f, progress));
            return t * t * (3.0f - 2.0f * t);
        }

        private static void UpdateWorkshopCutsceneZoom()
        {
            if (scriptCam == null || workshopCutsceneCameraStartedAt < 0
                || activeWorkshopCutscene == WorkshopCutsceneType.None)
                return;

            int elapsed = Game.GameTime - workshopCutsceneCameraStartedAt;
            if (elapsed < 0)
                return;

            float zoomOffset;
            if (activeWorkshopCutscene == WorkshopCutsceneType.Enter)
            {
                zoomOffset = -EnterCutsceneZoomDegrees * EaseWorkshopCutsceneZoom(
                    (float)elapsed / EnterCutsceneZoomDurationMs);
            }
            else
            {
                if (elapsed < ExitCutsceneZoomOutDurationMs)
                {
                    zoomOffset = ExitCutsceneZoomDegrees * EaseWorkshopCutsceneZoom(
                        (float)elapsed / ExitCutsceneZoomOutDurationMs);
                }
                else
                {
                    zoomOffset = ExitCutsceneZoomDegrees * (1.0f - EaseWorkshopCutsceneZoom(
                        (float)(elapsed - ExitCutsceneZoomOutDurationMs) / ExitCutsceneZoomReturnDurationMs));
                }
            }

            float fov = workshopCutsceneCameraBaseFov + zoomOffset;
            if (Math.Abs(fov - workshopCutsceneCameraLastFov) >= 0.01f)
            {
                Function.Call(Hash.SET_CAM_FOV, scriptCam.Handle, fov);
                workshopCutsceneCameraLastFov = fov;
            }
        }

        private static void UpdateExitCutsceneCameraFocus()
        {
            if (scriptCam == null || veh == null || !veh.Exists())
                return;

            int now = Game.GameTime;
            int elapsed = now - exitCutsceneCameraFocusUpdatedAt;
            exitCutsceneCameraFocusUpdatedAt = now;
            if (elapsed <= 0)
                return;

            float blend = 1.0f - (float)Math.Exp(-Math.Min(elapsed, 75) / 300.0f);
            exitCutsceneCameraFocus += (veh.Position - exitCutsceneCameraFocus) * blend;
            scriptCam.PointAt(exitCutsceneCameraFocus);
        }

        private static void ReduceWorkshopCutsceneBlur()
        {
            if (scriptCam != null)
            {
                Function.Call(Hash.SET_CAM_MOTION_BLUR_STRENGTH, scriptCam.Handle, 0.35f);
            }

            Function.Call(Hash.TRIGGER_SCREENBLUR_FADE_OUT, 1250.0f);
        }

        private static void SetEnterCutsceneCooldown(int milliseconds = 6500)
        {
            int until = Game.GameTime + milliseconds;
            if (until > enterCutsceneBlockedUntil)
            {
                enterCutsceneBlockedUntil = until;
            }
        }

        private static void AdvanceWorkshopCutsceneStage(int nextStage)
        {
            activeWorkshopCutsceneStage = nextStage;
            activeWorkshopCutsceneStageStartedAt = Game.GameTime;
            activeWorkshopCutsceneLastProgressAt = Game.GameTime;
            activeWorkshopCutsceneLastDistanceSq = float.MaxValue;
        }

        private static bool IsWorkshopCutsceneStageTimedOut(int milliseconds)
        {
            return Game.GameTime - activeWorkshopCutsceneStageStartedAt >= milliseconds;
        }

        private static bool IsNear(Vector3 position, Vector3 target, float radius)
        {
            return position.DistanceToSquared(target) <= radius * radius;
        }

        private static bool HasReachedActiveCutsceneTarget()
        {
            if (veh == null || activeWorkshopCutsceneTarget.Length() <= 0.001f)
            {
                return false;
            }

            float reachRadius = Math.Max(activeWorkshopCutsceneTargetRadius + 0.5f, MinimumCutsceneWaypointRadius);
            return IsNear(veh.Position, activeWorkshopCutsceneTarget, reachRadius);
        }

        private static bool HasStalledNearEnterCutsceneWaypoint()
        {
            return veh != null
                && IsNear(veh.Position, EnterCutsceneWaypointA, EnterCutsceneStallRecoveryRadius)
                && veh.Speed < EnterCutsceneStallRecoverySpeed;
        }

        private static bool HasPassedActiveCutsceneTarget(float corridorRadius)
        {
            if (veh == null || activeWorkshopCutsceneTarget.Length() <= 0.001f || activeWorkshopCutsceneLegStart.Length() <= 0.001f)
            {
                return false;
            }

            Vector3 route3D = activeWorkshopCutsceneTarget - activeWorkshopCutsceneLegStart;
            Vector3 route = new Vector3(route3D.X, route3D.Y, 0.0f);
            float routeLengthSq = Dot(route, route);
            if (routeLengthSq <= 0.01f)
            {
                return false;
            }

            Vector3 travelled3D = veh.Position - activeWorkshopCutsceneLegStart;
            Vector3 travelled = new Vector3(travelled3D.X, travelled3D.Y, 0.0f);
            float progress = Dot(travelled, route) / routeLengthSq;
            if (progress < 1.0f)
            {
                return false;
            }

            Vector3 projected = activeWorkshopCutsceneLegStart + (route * progress);
            Vector3 lateralOffset3D = veh.Position - projected;
            Vector3 lateralOffset = new Vector3(lateralOffset3D.X, lateralOffset3D.Y, 0.0f);
            return lateralOffset.Length() <= corridorRadius;
        }

        private static float Dot(Vector3 left, Vector3 right)
        {
            return (left.X * right.X) + (left.Y * right.Y) + (left.Z * right.Z);
        }

        private static Vector3 NormalizeOrZero(Vector3 value)
        {
            if (value.Length() <= 0.001f)
            {
                return Vector3.Zero;
            }

            value.Normalize();
            return value;
        }

        private static float GetHeadingToward(Vector3 position, Vector3 target, float fallbackHeading)
        {
            Vector3 direction = target - position;
            if (direction.Length() <= 0.001f)
            {
                return fallbackHeading;
            }

            return (float)(Math.Atan2(direction.X, direction.Y) * 180.0 / Math.PI);
        }

        private static void SetCutsceneVehicleTransform(Vector3 position, float heading)
        {
            if (veh == null) return;
            Function.Call(Hash.SET_ENTITY_COORDS_NO_OFFSET, veh.Handle, position.X, position.Y, position.Z, false, false, false);
            veh.Heading = heading;
            Function.Call(Hash.SET_ENTITY_VELOCITY, veh.Handle, 0.0f, 0.0f, 0.0f);
            Function.Call(Hash.SET_VEHICLE_FORWARD_SPEED, veh.Handle, 0.0f);
            Function.Call(Hash.SET_VEHICLE_ON_GROUND_PROPERLY, veh.Handle);
            Function.Call(Hash.FREEZE_ENTITY_POSITION, veh.Handle, true);
            Script.Wait(50);
            Function.Call(Hash.FREEZE_ENTITY_POSITION, veh.Handle, false);
        }

        private static void QueueCutsceneDrive(Vector3 target, float radius, float speed)
        {
            QueueCutsceneDrive(target, radius, speed, target);
        }

        private static void QueueCutsceneDrive(Vector3 target, float radius, float speed, Vector3 driveTarget)
        {
            if (ply == null || veh == null)
            {
                Logger.Debug("QueueCutsceneDrive: ply or veh is null");
                return;
            }

            Logger.Debug($"QueueCutsceneDrive: target={target}, driveTarget={driveTarget}, radius={radius}, speed={speed}");

            if (activeWorkshopCutsceneTarget.Length() <= 0.001f || activeWorkshopCutsceneTarget.DistanceToSquared(target) > 0.01f)
            {
                activeWorkshopCutsceneLegStart = veh.Position;
            }

            activeWorkshopCutsceneTarget = target;
            activeWorkshopCutsceneDriveTarget = driveTarget;
            activeWorkshopCutsceneTargetRadius = radius;
            activeWorkshopCutsceneTargetSpeed = speed;
            activeWorkshopCutsceneLastDriveTaskAt = Game.GameTime;
            activeWorkshopCutsceneLastProgressAt = Game.GameTime;
            activeWorkshopCutsceneLastDistanceSq = veh.Position.DistanceToSquared(target);

            EnsurePlayerInVehicleForCutscene();

            Function.Call(Hash.SET_VEHICLE_ENGINE_ON, veh.Handle, true, true, false);
            Function.Call(Hash.SET_VEHICLE_HANDBRAKE, veh.Handle, false);
            Function.Call(Hash.SET_DRIVER_ABILITY, ply.Handle, 1.0f);
            Function.Call(Hash.SET_DRIVER_AGGRESSIVENESS, ply.Handle, 0.0f);

            uint drivingStyle = 786603;
            float stopRange = driveTarget.DistanceToSquared(target) > 0.01f
                ? 0.5f
                : Math.Max(radius, MinimumCutsceneWaypointRadius - 0.5f);

            Logger.Debug($"Issuing TASK_VEHICLE_DRIVE_TO_COORD_LONGRANGE with style {drivingStyle:X}");

            Function.Call(Hash.TASK_VEHICLE_DRIVE_TO_COORD_LONGRANGE,
                ply.Handle,
                veh.Handle,
                driveTarget.X, driveTarget.Y, driveTarget.Z,
                speed,
                drivingStyle,
                stopRange);

            if (veh.Speed < 0.5f)
            {
                Function.Call(Hash.SET_VEHICLE_FORWARD_SPEED, veh.Handle, Math.Min(speed, 1.25f));
            }
        }

        private static bool UpdateCutsceneProgress()
        {
            if (veh == null || activeWorkshopCutsceneTarget.Length() <= 0.001f)
            {
                return false;
            }

            float distanceSq = veh.Position.DistanceToSquared(activeWorkshopCutsceneTarget);
            if (distanceSq + 0.5f < activeWorkshopCutsceneLastDistanceSq)
            {
                activeWorkshopCutsceneLastDistanceSq = distanceSq;
                activeWorkshopCutsceneLastProgressAt = Game.GameTime;
                return true;
            }

            return false;
        }

        private static void RefreshCutsceneDriveTaskIfNeeded()
        {
            if (activeWorkshopCutscene == WorkshopCutsceneType.None || ply == null || veh == null)
                return;

            if (activeWorkshopCutsceneTarget.Length() <= 0.001f)
                return;

            if (HasReachedActiveCutsceneTarget())
                return;

            UpdateCutsceneProgress();

            int now = Game.GameTime;

            if (now - activeWorkshopCutsceneLastDriveTaskAt < 1500)
                return;

            bool isStuck = veh.Speed < 0.5f && (now - activeWorkshopCutsceneLastProgressAt) > 2000;
            bool noProgress = (now - activeWorkshopCutsceneLastProgressAt) > 4000;

            if (isStuck || noProgress)
            {
                Logger.Debug($"Refresh: re-issuing drive, stuck={isStuck}, noProgress={noProgress}");
                float boostedSpeed = Math.Min(activeWorkshopCutsceneTargetSpeed * 1.2f, 8.0f);
                Vector3 driveTarget = activeWorkshopCutsceneDriveTarget.Length() > 0.001f
                    ? activeWorkshopCutsceneDriveTarget
                    : activeWorkshopCutsceneTarget;
                QueueCutsceneDrive(activeWorkshopCutsceneTarget, activeWorkshopCutsceneTargetRadius, boostedSpeed, driveTarget);
            }
        }

        private static void StabilizeExitCutsceneVehicle()
        {
            if (veh == null || !veh.Exists())
            {
                return;
            }

            float roll = Function.Call<float>(Hash.GET_ENTITY_ROLL, veh.Handle);
            if (Math.Abs(roll) < ExitCutsceneRolloverRecoveryAngle)
            {
                return;
            }

            Logger.Debug($"Exit cutscene rollover recovery: roll={roll:0.0}");

            Function.Call(Hash.SET_ENTITY_VELOCITY, veh.Handle, 0.0f, 0.0f, 0.0f);
            Function.Call(Hash.SET_VEHICLE_FORWARD_SPEED, veh.Handle, 0.0f);
            Function.Call(Hash.SET_ENTITY_ROTATION, veh.Handle, 0.0f, 0.0f, veh.Heading, 2, true);
            Function.Call(Hash.SET_VEHICLE_ON_GROUND_PROPERLY, veh.Handle);

            if (activeWorkshopCutsceneTarget.Length() > 0.001f)
            {
                Vector3 driveTarget = activeWorkshopCutsceneDriveTarget.Length() > 0.001f
                    ? activeWorkshopCutsceneDriveTarget
                    : activeWorkshopCutsceneTarget;
                QueueCutsceneDrive(activeWorkshopCutsceneTarget, activeWorkshopCutsceneTargetRadius, activeWorkshopCutsceneTargetSpeed, driveTarget);
            }
        }

        private static void EnsureWorkshopGreeter()
        {
            if (bennyPed != null)
            {
                try
                {
                    bennyPed.Delete();
                }
                catch
                {
                }
            }

            bennyPed = World.CreatePed(PedHash.Benny, new Vector3(-216.0945f, -1319.185f, 30.89038f), 219.5891f);
            if (bennyPed != null)
            {
                bennyPed.Task.LookAt(veh);
                bennyPed.KeepTaskWhenMarkedAsNoLongerNeeded = true;
            }
        }

        private static void AbortWorkshopCutscene(bool stopAudioScene)
        {
            try
            {
                if (ply != null)
                {
                    Function.Call(Hash.CLEAR_PED_TASKS, ply.Handle);
                }
            }
            catch
            {
            }

            try
            {
                if (veh != null)
                {
                    Function.Call(Hash.SET_ENTITY_VELOCITY, veh.Handle, 0.0f, 0.0f, 0.0f);
                    Function.Call(Hash.SET_VEHICLE_FORWARD_SPEED, veh.Handle, 0.0f);
                }
            }
            catch
            {
            }

            ResetWorkshopCutsceneCamera();
            activeWorkshopCutscene = WorkshopCutsceneType.None;
            activeWorkshopCutsceneStage = -1;
            activeWorkshopCutsceneLastDriveTaskAt = 0;
            activeWorkshopCutsceneLastProgressAt = 0;
            activeWorkshopCutsceneLastDistanceSq = float.MaxValue;
            activeWorkshopCutsceneTarget = Vector3.Zero;
            activeWorkshopCutsceneDriveTarget = Vector3.Zero;
            activeWorkshopCutsceneTargetRadius = 0.0f;
            activeWorkshopCutsceneTargetSpeed = 0.0f;
            activeWorkshopCutsceneLegStart = Vector3.Zero;
            isExiting = false;
            isCutscene = false;

            if (stopAudioScene)
            {
                StopWorkshopAudioScene();
            }
        }

        private static void CompleteEnterCutscene()
        {
            EnsurePlayerInVehicleForCutscene();
            PlayerVehicleHalt();
            CleanupEnterCutsceneWithoutCameraReset();
            PutVehIntoShop();
        }

        private static void CompleteExitCutscene()
        {
            EnsurePlayerInVehicleForCutscene();
            PlayerVehicleHalt();

            if (veh != null)
            {
                if (IsNear(veh.Position, ExitCutsceneWaypointB, 3.5f))
                {
                    veh.Heading = 312.8701f;
                }
                else if (veh.Position.DistanceToSquared(ExitCutsceneWaypointB) <= 20.25f)
                {
                    SetCutsceneVehicleTransform(ExitCutsceneWaypointB, 312.8701f);
                }
            }

            SetEnterCutsceneCooldown(12000);
            AbortWorkshopCutscene(true);
            workshopCashHudCleanupUntil = Game.GameTime + 2500;
        }

        private static void ProcessEnterCutscene()
        {
            switch (activeWorkshopCutsceneStage)
            {
                case 0:
                    StartWorkshopAudioScene();
                    EnsureWorkshopGreeter();
                    EnsurePlayerInVehicleForCutscene();
                    Function.Call(Hash.SET_ENTITY_ALPHA, Game.Player.Character.Handle, 255, false);
                    camera?.Stop();
                    StartWorkshopCutsceneCamera(EnterCutsceneCameraPosition);
                    SetCutsceneVehicleTransform(EnterCutsceneStartPosition, 180.3224f);
                    QueueCutsceneDrive(EnterCutsceneWaypointA, 1.5f, 8.5f, EnterCutsceneWaypointADriveThroughTarget);
                    PlaySpeech("SHOP_NICE_VEHICLE");
                    AdvanceWorkshopCutsceneStage(1);
                    break;

                case 1:
                    RefreshCutsceneDriveTaskIfNeeded();
                    if (IsNear(veh.Position, EnterCutsceneWaypointA, 5.0f) || HasPassedActiveCutsceneTarget(2.0f))
                    {
                        ReduceWorkshopCutsceneBlur();
                        QueueCutsceneDrive(ShopVehiclePosition, 0.5f, 6.0f, EnterCutsceneShopDriveThroughTarget);
                        if (veh.Speed < EnterCutsceneStallRecoverySpeed)
                        {
                            Function.Call(Hash.SET_VEHICLE_FORWARD_SPEED, veh.Handle, EnterCutsceneStallRecoverySpeed);
                        }
                        AdvanceWorkshopCutsceneStage(2);
                    }
                    else if (HasStalledNearEnterCutsceneWaypoint())
                    {
                        Function.Call(Hash.SET_VEHICLE_FORWARD_SPEED, veh.Handle, EnterCutsceneStallRecoverySpeed);
                    }
                    else if (IsWorkshopCutsceneStageTimedOut(10000))
                    {
                        SetCutsceneVehicleTransform(EnterCutsceneWaypointA, 180.3224f);
                        ReduceWorkshopCutsceneBlur();
                        QueueCutsceneDrive(ShopVehiclePosition, 0.5f, 6.0f, EnterCutsceneShopDriveThroughTarget);
                        AdvanceWorkshopCutsceneStage(2);
                    }
                    break;

                case 2:
                    RefreshCutsceneDriveTaskIfNeeded();
                    if (IsNear(veh.Position, ShopVehiclePosition, 0.75f) || HasPassedActiveCutsceneTarget(1.5f))
                    {
                        CompleteEnterCutscene();
                    }
                    else if (IsWorkshopCutsceneStageTimedOut(6000))
                    {
                        CompleteEnterCutscene();
                    }
                    break;
            }
        }

        private static void ProcessExitCutscene()
        {
            StabilizeExitCutsceneVehicle();
            if (activeWorkshopCutsceneStage >= 2)
                UpdateExitCutsceneCameraFocus();

            switch (activeWorkshopCutsceneStage)
            {
                case 0:
                    StartWorkshopAudioScene();
                    EnsurePlayerInVehicleForCutscene();
                    Function.Call(Hash.SET_ENTITY_ALPHA, Game.Player.Character.Handle, 255, false);
                    camera?.Stop();
                    exitCutsceneCameraFocus = ExitCutsceneLanePosition;
                    exitCutsceneCameraFocusUpdatedAt = Game.GameTime;
                    StartWorkshopCutsceneCamera(ExitCutsceneCameraPosition, false, ExitCutsceneLanePosition, false);
                    AdvanceWorkshopCutsceneStage(-1);
                    break;

                case -1:
                    if (IsWorkshopCutsceneStageTimedOut(150))
                    {
                        SetCutsceneVehicleTransform(ExitCutsceneLanePosition, GetHeadingToward(ExitCutsceneLanePosition, ExitCutsceneWaypointA, 190.3224f));
                        exitCutsceneCameraFocusUpdatedAt = Game.GameTime;
                        QueueCutsceneDrive(ExitCutsceneWaypointA, 0.5f, 6.0f, ExitCutsceneWaypointADriveThroughTarget);
                        PlaySpeech("SHOP_GOODBYE");
                        AdvanceWorkshopCutsceneStage(2);
                    }
                    break;

                case 1:
                    RefreshCutsceneDriveTaskIfNeeded();
                    if (HasReachedActiveCutsceneTarget() || HasPassedActiveCutsceneTarget(4.0f))
                    {
                        ReduceWorkshopCutsceneBlur();
                        if (veh.Speed < 1.5f)
                        {
                            veh.Heading = GetHeadingToward(veh.Position, ExitCutsceneWaypointA, veh.Heading);
                        }
                        QueueCutsceneDrive(ExitCutsceneWaypointA, 0.5f, 6.0f, ExitCutsceneWaypointADriveThroughTarget);
                        AdvanceWorkshopCutsceneStage(2);
                    }
                    else if (IsWorkshopCutsceneStageTimedOut(10000))
                    {
                        ReduceWorkshopCutsceneBlur();
                        veh.Heading = GetHeadingToward(veh.Position, ExitCutsceneWaypointA, veh.Heading);
                        QueueCutsceneDrive(ExitCutsceneWaypointA, 0.5f, 6.0f, ExitCutsceneWaypointADriveThroughTarget);
                        AdvanceWorkshopCutsceneStage(2);
                    }
                    break;

                case 2:
                    RefreshCutsceneDriveTaskIfNeeded();
                    if (IsNear(veh.Position, ExitCutsceneWaypointA, 0.75f) || HasPassedActiveCutsceneTarget(4.0f))
                    {
                        if (veh.Speed < 1.5f)
                        {
                            veh.Heading = GetHeadingToward(veh.Position, ExitCutsceneWaypointB, veh.Heading);
                        }
                        QueueCutsceneDrive(ExitCutsceneWaypointB, 1.5f, 5.5f);
                        AdvanceWorkshopCutsceneStage(3);
                    }
                    else if (IsWorkshopCutsceneStageTimedOut(10000))
                    {
                        veh.Heading = GetHeadingToward(veh.Position, ExitCutsceneWaypointB, veh.Heading);
                        QueueCutsceneDrive(ExitCutsceneWaypointB, 2.0f, 5.5f);
                        AdvanceWorkshopCutsceneStage(3);
                    }
                    break;

                case 3:
                    RefreshCutsceneDriveTaskIfNeeded();
                    if (HasReachedActiveCutsceneTarget() || HasPassedActiveCutsceneTarget(4.5f))
                    {
                        CompleteExitCutscene();
                    }
                    else if (IsWorkshopCutsceneStageTimedOut(10000))
                    {
                        veh.Heading = GetHeadingToward(veh.Position, ExitCutsceneWaypointB, veh.Heading);
                        QueueCutsceneDrive(ExitCutsceneWaypointB, 2.5f, 5.5f);
                        AdvanceWorkshopCutsceneStage(4);
                    }
                    break;

                case 4:
                    RefreshCutsceneDriveTaskIfNeeded();
                    if (HasReachedActiveCutsceneTarget() || HasPassedActiveCutsceneTarget(5.0f))
                    {
                        CompleteExitCutscene();
                    }
                    else if (IsWorkshopCutsceneStageTimedOut(6000))
                    {
                        if (veh.Position.DistanceToSquared(ShopVehiclePosition) > 64.0f)
                        {
                            CompleteExitCutscene();
                        }
                        else
                        {
                            SetCutsceneVehicleTransform(ExitCutsceneWaypointB, 312.8701f);
                            CompleteExitCutscene();
                        }
                    }
                    break;
            }
        }

        public static void ProcessWorkshopCutscene()
        {
            try
            {
                if (_pendingShopInit && Game.GameTime >= _shopInitDelayTime)
                {
                    FinishShopInit();
                }

                if (activeWorkshopCutscene == WorkshopCutsceneType.None)
                {
                    return;
                }

                if (ply == null || veh == null || !veh.Exists() || !ply.Exists())
                {
                    AbortWorkshopCutscene(true);
                    return;
                }

                EnsurePlayerInVehicleForCutscene();
                UpdateWorkshopCutsceneZoom();

                switch (activeWorkshopCutscene)
                {
                    case WorkshopCutsceneType.Enter:
                        ProcessEnterCutscene();
                        break;
                    case WorkshopCutsceneType.Exit:
                        ProcessExitCutscene();
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
                AbortWorkshopCutscene(true);
            }
        }
        public static bool CanTriggerEnterCutscene()
        {
            if (veh == null || ply == null)
            {
                return false;
            }

            if (!IsWorkshopVehicleAllowed(veh))
            {
                return false;
            }

            if (!MenuHelper.IsMenuSystemReady)
            {
                return false;
            }

            Vector3 garageApproachDirection = Vector3.Zero;
            if (hasGarageTriggerSample)
            {
                garageApproachDirection = NormalizeOrZero(veh.Position - lastGarageTriggerSamplePosition);
            }

            lastGarageTriggerSamplePosition = veh.Position;
            hasGarageTriggerSample = true;

            if (activeWorkshopCutscene != WorkshopCutsceneType.None || isExiting || isCutscene)
            {
                return false;
            }

            if (Game.GameTime < enterCutsceneBlockedUntil)
            {
                return false;
            }

            if (ply.CurrentVehicle != veh)
            {
                return false;
            }

            if (!IsNear(veh.Position, EnterTriggerPosition, 5.0f))
            {
                return false;
            }

            if (IsWantedAndPoliceTrackingPlayer())
            {
                return false;
            }

            if (veh.Speed < 0.8f)
            {
                return false;
            }

            Vector3 inwardDirection = NormalizeOrZero(EnterCutsceneWaypointA - veh.Position);
            Vector3 approachDirection = garageApproachDirection.Length() > 0.001f
                ? garageApproachDirection
                : NormalizeOrZero(veh.Velocity);

            if (approachDirection.Length() <= 0.001f)
            {
                approachDirection = NormalizeOrZero(veh.ForwardVector);
            }

            if (veh.Position.DistanceToSquared(ShopVehiclePosition) <= 36.0f)
            {
                return false;
            }

            return inwardDirection.Length() > 0.001f && approachDirection.Length() > 0.001f && Dot(approachDirection, inwardDirection) > 0.55f;
        }

        public static void PlayEnterCutScene()
        {
            try
            {
                if (veh == null || ply == null || !IsWorkshopVehicleAllowed(veh) || activeWorkshopCutscene != WorkshopCutsceneType.None || isCutscene
                    || IsWantedAndPoliceTrackingPlayer())
                {
                    return;
                }

                RememberStoryFamilyVehicleOnWorkshopEntry(veh);
                RememberStoryVehicleOnWorkshopEntry(veh);
                SetEnterCutsceneCooldown(9000);
                isExiting = true;
                isCutscene = true;
                activeWorkshopCutscene = WorkshopCutsceneType.Enter;
                AdvanceWorkshopCutsceneStage(0);
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void PlayExitCutScene()
        {
            try
            {
                if (veh == null || ply == null || activeWorkshopCutscene != WorkshopCutsceneType.None)
                {
                    return;
                }

                SetEnterCutsceneCooldown(9000);
                isExiting = true;
                isCutscene = true;
                activeWorkshopCutscene = WorkshopCutsceneType.Exit;
                AdvanceWorkshopCutsceneStage(0);
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        private static void FailPendingShopInit(string reason)
        {
            _pendingShopInit = false;
            _shopInitDelayTime = 0;
            _shopInitStartedAt = 0;
            _shopInitAttempts = 0;

            try
            {
                camera?.Stop();
            }
            catch
            {
            }

            SetWorkshopPlayerControlSuppressed(false);
            SetWorkshopCarModShopState(false);
            SetEnterCutsceneCooldown(3000);
            Logger.Log("Workshop menu initialization failed safely; workshop camera was released. " + reason);
        }

        public static void PutVehIntoShop()
        {
            try
            {
                if (!MenuHelper.IsMenuSystemReady)
                {
                    FailPendingShopInit("PutVehIntoShop was reached before LemonUI menu initialization completed.");
                    return;
                }

                Function.Call(Hash.SET_ENTITY_COORDS_NO_OFFSET, veh.Handle, ShopVehiclePosition.X, ShopVehiclePosition.Y, ShopVehiclePosition.Z, false, false, false);
                veh.Heading = 150.2801f;
                Function.Call(Hash.SET_ENTITY_VELOCITY, veh.Handle, 0.0f, 0.0f, 0.0f);
                Function.Call(Hash.SET_VEHICLE_FORWARD_SPEED, veh.Handle, 0.0f);
                Function.Call(Hash.SET_VEHICLE_ON_GROUND_PROPERLY, veh.Handle);

                ResetWorkshopCutsceneCamera();
                camera.RepositionFor(veh);
                _pendingShopInit = true;
                _shopInitDelayTime = Game.GameTime;
                _shopInitStartedAt = Game.GameTime;
                _shopInitAttempts = 0;
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        internal static VehicleColor GetCapturedVehiclePaintColor(Vehicle target, bool primary)
        {
            VehicleColor standardColor = primary ? target.Mods.PrimaryColor : target.Mods.SecondaryColor;
            if (!IsEnhancedGameBuild())
            {
                return standardColor;
            }

            try
            {
                OutputArgument paintType = new OutputArgument();
                OutputArgument paintIndex = new OutputArgument();
                if (primary)
                {
                    OutputArgument pearl = new OutputArgument();
                    Function.Call(Hash.GET_VEHICLE_MOD_COLOR_1, target.Handle, paintType, paintIndex, pearl);
                }
                else
                {
                    Function.Call(Hash.GET_VEHICLE_MOD_COLOR_2, target.Handle, paintType, paintIndex);
                }

                int colorIndex = paintIndex.GetResult<int>();
                if (paintType.GetResult<int>() == 6 && colorIndex >= 0 && colorIndex <= 61)
                {
                    return (VehicleColor)(colorIndex + 161);
                }
            }
            catch
            {
            }
            return standardColor;
        }

        public static Memory CaptureWorkshopVehicleMemory()
        {
            if (veh == null || !veh.Exists())
            {
                return null;
            }

            VehicleWindowTint currentWindowTint = veh.Mods.WindowTint;
            if (currentWindowTint == VehicleWindowTint.Invalid)
            {
                currentWindowTint = VehicleWindowTint.None;
            }
            return new Memory
            {
                Aerials = veh.GetMod(VehicleMod.Aerials),
                Trim = veh.GetMod(VehicleMod.Trim),
                FrontBumper = veh.GetMod(VehicleMod.FrontBumper),
                RearBumper = veh.GetMod(VehicleMod.RearBumper),
                SideSkirt = veh.GetMod(VehicleMod.SideSkirt),
                ColumnShifterLevers = veh.GetMod(VehicleMod.ColumnShifterLevers),
                Dashboard = veh.GetMod(VehicleMod.Dashboard),
                DialDesign = veh.GetMod(VehicleMod.DialDesign),
                Ornaments = veh.GetMod(VehicleMod.Ornaments),
                Seats = veh.GetMod(VehicleMod.Seats),
                SteeringWheels = veh.GetMod(VehicleMod.SteeringWheels),
                TrimDesign = veh.GetMod(VehicleMod.TrimDesign),
                LightsColor = veh.Mods.DashboardColor,
                TrimColor = veh.Mods.TrimColor,
                WheelType = Function.Call<VehicleWheelType>(Hash.GET_VEHICLE_WHEEL_TYPE, veh.Handle),
                AirFilter = veh.GetMod(VehicleMod.AirFilter),
                EngineBlock = veh.GetMod(VehicleMod.EngineBlock),
                Struts = veh.GetMod(VehicleMod.Struts),
                NumberPlate = (LicensePlateStyle)Function.Call<int>(Hash.GET_VEHICLE_NUMBER_PLATE_TEXT_INDEX, veh.Handle),
                PlateHolder = veh.GetMod(VehicleMod.PlateHolder),
                VanityPlates = veh.GetMod(VehicleMod.VanityPlates),
                Armor = veh.GetMod(VehicleMod.Armor),
                Brakes = veh.GetMod(VehicleMod.Brakes),
                Engine = veh.GetMod(VehicleMod.Engine),
                Transmission = veh.GetMod(VehicleMod.Transmission),
                BackNeon = veh.IsNeonLightsOn(VehicleNeonLight.Back),
                FrontNeon = veh.IsNeonLightsOn(VehicleNeonLight.Front),
                LeftNeon = veh.IsNeonLightsOn(VehicleNeonLight.Left),
                RightNeon = veh.IsNeonLightsOn(VehicleNeonLight.Right),
                BackWheels = veh.GetMod(VehicleMod.RearWheel),
                FrontWheels = veh.GetMod(VehicleMod.FrontWheel),
                Headlights = veh.IsToggleModOn(VehicleToggleMod.XenonHeadlights),
                WheelsVariation = IsCustomWheels(),
                ArchCover = veh.GetMod(VehicleMod.ArchCover),
                Exhaust = veh.GetMod(VehicleMod.Exhaust),
                Fender = veh.GetMod(VehicleMod.Fender),
                RightFender = veh.GetMod(VehicleMod.RightFender),
                DoorSpeakers = veh.GetMod(VehicleMod.DoorSpeakers),
                Frame = veh.GetMod(VehicleMod.Frame),
                Grille = veh.GetMod(VehicleMod.Grille),
                Hood = veh.GetMod(VehicleMod.Hood),
                Horns = veh.GetMod(VehicleMod.Horns),
                Hydraulics = veh.GetMod(VehicleMod.Hydraulics),
                Livery = veh.GetPrimaryLivery(),
                Livery2 = veh.GetLivery2(),
                Plaques = veh.GetMod(VehicleMod.Plaques),
                Roof = veh.GetMod(VehicleMod.Roof),
                Speakers = veh.GetMod(VehicleMod.Speakers),
                Spoilers = veh.GetMod(VehicleMod.Spoilers),
                Tank = veh.GetMod(VehicleMod.Tank),
                Trunk = veh.GetMod(VehicleMod.Trunk),
                Turbo = veh.IsToggleModOn(VehicleToggleMod.Turbo),
                Windows = veh.GetMod(VehicleMod.Windows),
                AdditionalBodywork = veh.GetMod((VehicleMod)47),
                Tint = currentWindowTint,
                PearlescentColor = veh.Mods.PearlescentColor,
                PrimaryColor = GetCapturedVehiclePaintColor(veh, true),
                RimColor = veh.Mods.RimColor,
                SecondaryColor = GetCapturedVehiclePaintColor(veh, false),
                CustomPrimaryColor = veh.Mods.CustomPrimaryColor,
                CustomSecondaryColor = veh.Mods.CustomSecondaryColor,
                IsPrimaryColorCustom = veh.Mods.IsPrimaryColorCustom,
                IsSecondaryColorCustom = veh.Mods.IsSecondaryColorCustom,
                TireSmokeColor = veh.Mods.TireSmokeColor,
                TireSmokeEnabled = veh.IsToggleModOn(VehicleToggleMod.TireSmoke),
                NeonLightsColor = veh.Mods.NeonLightsColor,
                PlateNumbers = veh.Mods.LicensePlate,
                HeadlightsColor = veh.GetXenonHeadlightsColor(),
                Suspension = veh.GetMod(VehicleMod.Suspension),
                Nitro = Helper.GetInt(veh, nitroMod),
                BulletProofTires = veh.CanTiresBurst,
            };
        }

        private static void FinishShopInit()
        {
            string initStage = "menu readiness";

            try
            {
                if (!_pendingShopInit)
                {
                    return;
                }

                if (!MenuHelper.IsMenuSystemReady)
                {
                    throw new InvalidOperationException("LemonUI menu system is not ready.");
                }

                if (veh == null || !veh.Exists())
                {
                    throw new InvalidOperationException("Workshop vehicle is no longer valid.");
                }

                initStage = "InstallModKit";
                veh.InstallModKit();

                initStage = "RefreshMenus";
                MenuHelper.RefreshMenus();

                initStage = "capture vehicle state";
                lastVehMemory = CaptureWorkshopVehicleMemory();
                CaptureStoryVehicleBaseline(veh);

                initStage = "show MainMenu";
                if (MenuHelper.MainMenu == null)
                {
                    throw new InvalidOperationException("MainMenu was null after RefreshMenus.");
                }

                MenuHelper.MainMenu.Visible = true;
                if (!MenuHelper.MainMenu.Visible)
                {
                    throw new InvalidOperationException("MainMenu rejected the visibility change.");
                }

                _pendingShopInit = false;
                _shopInitDelayTime = 0;
                _shopInitStartedAt = 0;
                _shopInitAttempts = 0;

                StartWorkshopAudioScene();
                Logger.Debug("Workshop menu initialization completed successfully.");
            }
            catch (Exception ex)
            {
                _shopInitAttempts++;
                int elapsed = _shopInitStartedAt > 0 ? Game.GameTime - _shopInitStartedAt : ShopInitTimeoutMs;

                if (_pendingShopInit && elapsed < ShopInitTimeoutMs)
                {
                    _shopInitDelayTime = Game.GameTime + ShopInitRetryDelayMs;
                    Logger.Debug("Workshop init retry " + _shopInitAttempts
                        + " at stage '" + initStage + "': " + ex.Message);
                    return;
                }

                FailPendingShopInit("stage='" + initStage
                    + "', attempts=" + _shopInitAttempts
                    + ", error=" + ex.Message
                    + " " + ex.StackTrace);
            }
        }

    }
}
