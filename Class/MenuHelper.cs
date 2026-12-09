using System.Drawing;
using GTA;
using GTA.Native;
using LemonUI.Elements;
using System;
using System.Collections.Generic;
using System.Linq;
using Reflection = System.Reflection;
using RegularExpressions = System.Text.RegularExpressions;
using VehicleMod = GTA.VehicleModType;
using VehicleToggleMod = GTA.VehicleToggleModType;
using static BennysMotorworksRevamped.Helper;
using BennysMotorworksRevamped.Compat;

namespace BennysMotorworksRevamped
{
    internal static class MenuHelper
    {
        static MenuHelper()
        {
            iSecondaryPearlescentColor = null;
            iWheels = null;
            iTuner = null;
            gmTrailer = null;
            iLights = null;
            iSport = null;
            iPrimaryCol = null;
            iSecondaryCol = null;
            giTrailer = null;
            iBikeWheels = null;
            iPlate = null;
            iLowrider = null;
            iHighEnd = null;
            iMuscle = null;
            iOffroad = null;
            iSUV = null;
            iRollcage = null;
            iRespray = null;
        }

        public static UIMenu QuitMenu, MainMenu, gmSpecialUpgrades, gmBodywork, gmBodyworkArena, gmEngine, gmInterior, gmPlate, gmLights, gmRespray, gmWheels, gmBumper, gmWheelType, gmMotorcycleWheelPosition, mMotorcycleFrontWheel, mMotorcycleRearWheel, gmTires, gmNeonKits, gmWeapon;
        public static UIMenu mAdditionalBodywork, mAerials, mSuspension, mArmor, mBrakes, mEngine, mTransmission, mFBumper, mRBumper, mSSkirt, mTrim, mEngineBlock, mAirFilter, mStruts, mColumnShifterLevers, mDashboard, mDialDesign, mOrnaments, mSeats, mSteeringWheels, mTrimDesign, mPlateHolder, mVanityPlates, mNumberPlate, gmBikeWheels, gmHighEnd, gmLowrider, gmMuscle, gmOffroad, gmSport, gmSUV, gmTuner, mBennysOriginals, mBespoke, mRacing, mStreet, mTrack, mTires, mTireEnhancements, mHeadlights, mNeon, mNeonColor, mArchCover, mExhaust, mFender, mRFender, mDoor, mFrame, mGrille, mHood, mHorn, mHornStandard, mHornMusical, mHornLoop, mHydraulics, mLivery, mPlaques, mRoof, mSpeakers, mSpoilers, mTank, mTrunk, mWindow, mTurbo, mTint, mLightsColor, mTrimColor, mRimColor, mPrimaryClassicColor, mPrimaryUtilityColor, mPrimaryWornColor, mPrimarySpecialSolidColor, mPrimaryChromeColor, mPrimaryChameleonColor, mPrimaryMetallicColor, mPrimaryMetalsColor, mPrimaryMatteColor, mPrimaryPearlescentColor, mPrimaryColor, mCustomPrimaryColor, mSecondaryColor, mCustomSecondaryColor, mSecondaryClassicColor, mSecondaryUtilityColor, mSecondaryWornColor, mSecondarySpecialSolidColor, mSecondaryChromeColor, mSecondaryChameleonColor, mSecondaryMetallicColor, mSecondaryMetalsColor, mSecondaryMatteColor, mTireSmoke, mTornadoC, mSBikeWheels, mCBikeWheels, mSHighEnd, mCHighEnd, mSLowrider, mCLowrider, mSMuscle, mCMuscle, mSOffroad, mCOffroad, mSSport, mCSport, mSSUV, mCSUV, mSTuner, mCTuner, mUpgradeAW, mNitro;
        public static UIMenuItem iAdditionalBodywork, iRepair, iHorn, iHornStandard, iHornMusical, iHornLoop, iArmor, iBrakes, iFBumper, iExhaust, iFender, iRollcage, iRoof, iTransmission, iEngine, iPlate, iLights, iTint, iTurbo, iRespray, iWheels, iSuspension, iEngineBlock, iAerials, iAirFilter, iArchCover, iDoor, iFrame, iGrille, iHood, iHydraulics, iLivery, iPlaques, iRFender, iSpeaker, iSpoilers, iTank, iTrunk, iWindows, iTrim, iUpgrade, iRemoveUpgrade, iUpgradeMod, iUpgradeAW, iUpgradeAWV, iStruts, iTrimColor, iColumnShifterLevers, iDashboard, iDialDesign, iOrnaments, iSeats, iSteeringWheels, iTrimDesign, iRBumper, iSideSkirt, iRimColor, iPlateHolder, iVanityPlates, iHeadlights, iDashboardColor, iNumberPlate, iBikeWheels, iHighEnd, iLowrider, iMuscle, iOffroad, iSport, iSUV, iTuner, iBennys, iBespoke, iRacing, iStreet, iTrack, iTires, iStandardTires, iBPTires, iNeon, iTireSmoke, iNeonColor, iLightsColor, iPrimaryCol, iSecondaryCol, iCustomPrimaryColor, iCustomSecondaryColor, iPrimaryChromeColor, iPrimaryClassicColor, iPrimaryUtilityColor, iPrimaryWornColor, iPrimarySpecialSolidColor, iPrimaryChameleonColor, iPrimaryMetallicColor, iPrimaryMetalsColor, iPrimaryMatteColor, iPrimaryPearlescentColor, iSecondaryChromeColor, iSecondaryClassicColor, iSecondaryUtilityColor, iSecondaryWornColor, iSecondarySpecialSolidColor, iSecondaryChameleonColor, iSecondaryMetallicColor, iSecondaryMetalsColor, iSecondaryMatteColor, iSecondaryPearlescentColor, iTornadoC, iNitro;
        public static UIMenuItem giSpecialUpgrades, giBodywork, giBodyworkArena, giEngine, giInterior, giPlate, giLights, giRespray, giWheels, giBumper, giWheelType, giMotorcycleFrontWheel, giMotorcycleRearWheel, giTires, giTireDesign, giTireEnhancements, giNeonKits, giPrimaryCol, giSecondaryCol, giCustomPrimaryCol, giCustomSecondaryCol, giBikeWheels, giHighEndWheels, giDoor, giLowriderWheels, giMuscleWheels, giOffroadWheels, giSportWheels, giSUVWheels, giTunerWheels, giBennysWheels, giBespokeWheels, giRacingWheels, giStreetWheels, giTrackWheels, giFBumper, giRBumper, giSSkirt, giNumberPlate, giVanityPlate, giPlateHolder, giExhaust, giBrakes, giGrille, giHood, giHydraulics, giPlaques, giSpoilers, giTank, giTrunk, giStruts, iSBikeWheels, iCBikeWheels, iSHighEnd, iCHighEnd, iSLowrider, iCLowrider, iSMuscle, iCMuscle, iSOffroad, iCOffroad, iSSport, iCSport, iSSUV, iCSUV, iSTuner, iCTuner, giTrailer, giWeapon, giArchCover, giRoof, giAirfilter, giOrnaments;
        public static UIMenuItem iShifter, iFMudguard, iBSeat, iOilTank, iRMudguard, iFuelTank, iBeltDriveCovers, iBEngineBlock, iBAirFilter, iBTank, iBackrests, iWindshields, iMotorcycleSeats, iSaddleBags;
        public static UIMenuItem giShifter, giFMudguard, giOilTank, giRMudguard, giFuelTank, giBeltDriveCovers, giBEngineBlock, giBAirFilter, giBTank, giBackrests, giWindshields, giMotorcycleSeats, giSaddleBags;
        public static UIMenu mShifter, mFMudguard, mBSeat, mOilTank, mRMudguard, mFuelTank, mBeltDriveCovers, mBEngineBlock, mBAirFilter, mBTank, mBackrests, mWindshields, mMotorcycleSeats, mSaddleBags, gmTrailer;
        public static LemonUI.ObjectPool _menuPool;
        private static bool _suppressMenuRestoreOnClose;
        private static bool _roofSlotIsFrontPlate;
        private static UIMenu gmRoofSelection;
        private static readonly string[] TornadoCustomRoofNames = { "Leopard Roof", "Tiger Roof", "Zebra Roof", "Croc Roof", "Camo Roof", "Digital Camo Roof" };
        private static UIMenuItem _frontPlateRoofMenuItem;
        private static bool _lightColorPreviewBlackoutActive;
        private static int _lightColorPreviewHeadlightVehicleHandle;
        private static int _lightColorManagedVehicleHandle;
        private static bool _lightColorOriginalHeadlightsOn;
        private static bool _lightColorOriginalHighBeamsOn;
        private const float LightPreviewHeadlightMultiplier = 1.5f;
        private static readonly List<UIMenu> _registeredMenus = new List<UIMenu>();
        private static bool _instructionalButtonsApplied;
        private static bool _lastInstructionalRoofVisible;
        private static int _roofConvertibleCheckedAt = -1;
        private static int _roofConvertibleVehicleHandle;
        private static bool _roofConvertibleCached;
        private const int RoofConvertibleRefreshMs = 250;
        private static int _lastInstructionalButtonMenuCount = -1;
        private static bool? _lastAppliedMouseDisabled;
        private static int _lastMouseBehaviorMenuCount = -1;
        private static bool _menuMouseApiResolved;
        private static Reflection.PropertyInfo _menuMouseProperty;
        private static object _menuMouseEnabledValue;
        private static object _menuMouseDisabledValue;
        private static bool _menuSystemReady;
        private static int _menuCreationFailures;
        public static bool IsMenuSystemReady => _menuSystemReady && _menuPool != null && MainMenu != null && QuitMenu != null;
        private static VehicleWheelType _motorcycleWheelType = VehicleWheelType.BikeWheels;
        private static VehicleMod? _motorcycleBackrestModType;
        private static VehicleMod? _motorcycleWindshieldModType;
        private static VehicleMod? _motorcycleSeatModType;
        private static VehicleMod? _motorcycleFuelTankModType;
        private static VehicleMod? _motorcycleSaddleBagModType;
        public static bool PerformanceStatsPreviewActive { get; private set; }
        public static VehicleStats PerformanceStatsBaseline { get; private set; }

        private static bool UsesEnhancedChameleonPaint(VehicleColor color)
        {
            int index = (int)color;
            return index >= 161 && index <= 222 && IsEnhancedGameBuild();
        }

        private static void ApplyPrimaryPaint(Vehicle target, VehicleColor color, VehicleColor pearl)
        {
            if (target == null || !target.Exists()) return;
            target.Mods.ClearCustomPrimaryColor();
            if (UsesEnhancedChameleonPaint(color))
            {
                Function.Call(Hash.SET_VEHICLE_MOD_COLOR_1, target.Handle, 6, (int)color - 161, (int)pearl);
            }
            else
            {
                target.Mods.PrimaryColor = color;
            }
        }

        private static void ApplySecondaryPaint(Vehicle target, VehicleColor color)
        {
            if (target == null || !target.Exists()) return;
            target.Mods.ClearCustomSecondaryColor();
            if (UsesEnhancedChameleonPaint(color))
            {
                Function.Call(Hash.SET_VEHICLE_MOD_COLOR_2, target.Handle, 6, (int)color - 161);
            }
            else
            {
                target.Mods.SecondaryColor = color;
            }
        }

        private static void ApplyPrimaryPaintPreview(Vehicle target, VehicleColor color)
        {
            if (target == null || !target.Exists()) return;
            VehicleColor pearl = lastVehMemory != null ? lastVehMemory.PearlescentColor : target.Mods.PearlescentColor;
            ApplyPrimaryPaint(target, color, pearl);
            target.Mods.PearlescentColor = pearl;
        }

        private static void ApplySecondaryPaintPreview(Vehicle target, VehicleColor color)
        {
            if (target == null || !target.Exists()) return;
            ApplySecondaryPaint(target, color);
            if (lastVehMemory != null)
            {
                target.Mods.PearlescentColor = lastVehMemory.PearlescentColor;
            }
        }

        private static void ApplySavedCustomPaintState(Vehicle target, Memory memory)
        {
            if (target == null || !target.Exists() || memory == null)
            {
                return;
            }

            if (memory.IsPrimaryColorCustom)
            {
                target.Mods.PrimaryColor = VehicleColor.MetallicBlack;
                target.Mods.CustomPrimaryColor = memory.CustomPrimaryColor;
            }

            if (memory.IsSecondaryColorCustom)
            {
                target.Mods.SecondaryColor = VehicleColor.MetallicBlack;
                target.Mods.CustomSecondaryColor = memory.CustomSecondaryColor;
            }
        }

        private static void ApplySavedVehiclePaint(Vehicle target, Memory memory)
        {
            if (target == null || !target.Exists() || memory == null)
            {
                return;
            }

            bool primaryChameleon = !memory.IsPrimaryColorCustom && UsesEnhancedChameleonPaint(memory.PrimaryColor);
            bool secondaryChameleon = !memory.IsSecondaryColorCustom && UsesEnhancedChameleonPaint(memory.SecondaryColor);
            if (!memory.IsPrimaryColorCustom && !primaryChameleon)
            {
                ApplyPrimaryPaint(target, memory.PrimaryColor, memory.PearlescentColor);
            }
            if (!memory.IsSecondaryColorCustom && !secondaryChameleon)
            {
                ApplySecondaryPaint(target, memory.SecondaryColor);
            }
            ApplySavedCustomPaintState(target, memory);
            if (primaryChameleon)
            {
                ApplyPrimaryPaint(target, memory.PrimaryColor, memory.PearlescentColor);
            }
            if (secondaryChameleon)
            {
                ApplySecondaryPaint(target, memory.SecondaryColor);
            }
        }

        public static bool IsPerformanceStatsPreviewMenu(UIMenu menu)
        {
            return menu == mSuspension
                || menu == mArmor
                || menu == mBrakes
                || menu == mTransmission
                || menu == mEngine
                || menu == mTurbo
                || menu == mNitro;
        }

        public static void ClearPerformanceStatsPreview()
        {
            PerformanceStatsPreviewActive = false;
            PerformanceStatsBaseline = new VehicleStats();
        }

        private static void PreparePerformanceStatsPreview(UIMenu sender, UIMenuItem selectedItem)
        {
            ClearPerformanceStatsPreview();

            if (!IsPerformanceStatsPreviewMenu(sender)
                || selectedItem == null
                || !sender.Visible
                || veh == null
                || !veh.Exists()
                || lastVehMemory == null)
            {
                return;
            }

            if (sender == mSuspension)
            {
                veh.SetMod(VehicleMod.Suspension, lastVehMemory.Suspension, false);
            }
            else if (sender == mArmor)
            {
                veh.SetMod(VehicleMod.Armor, lastVehMemory.Armor, false);
            }
            else if (sender == mBrakes)
            {
                veh.SetMod(VehicleMod.Brakes, lastVehMemory.Brakes, false);
            }
            else if (sender == mTransmission)
            {
                veh.SetMod(VehicleMod.Transmission, lastVehMemory.Transmission, false);
            }
            else if (sender == mEngine)
            {
                veh.SetMod(VehicleMod.Engine, lastVehMemory.Engine, false);
            }
            else if (sender == mTurbo)
            {
                veh.ToggleMod(VehicleToggleMod.Turbo, lastVehMemory.Turbo);
            }
            else if (sender == mNitro && IsNitroModInstalled())
            {
                veh.SetInt(nitroMod, lastVehMemory.Nitro);
            }

            PerformanceStatsBaseline = GetVehicleStats(veh);
            PerformanceStatsPreviewActive = selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car;
        }

        private static readonly VehicleMod[] MotorcycleSpecialSlotCandidates =
        {
            VehicleMod.Spoilers,
            VehicleMod.SideSkirt,
            VehicleMod.Frame,
            VehicleMod.Grille,
            VehicleMod.Fender,
            VehicleMod.RightFender,
            VehicleMod.Roof,
            VehicleMod.PlateHolder,
            VehicleMod.VanityPlates,
            VehicleMod.TrimDesign,
            VehicleMod.Ornaments,
            VehicleMod.Dashboard,
            VehicleMod.DialDesign,
            VehicleMod.DoorSpeakers,
            VehicleMod.Seats,
            VehicleMod.SteeringWheels,
            VehicleMod.ColumnShifterLevers,
            VehicleMod.Plaques,
            VehicleMod.Speakers,
            VehicleMod.Trunk,
            VehicleMod.Hydraulics,
            VehicleMod.EngineBlock,
            VehicleMod.AirFilter,
            VehicleMod.Struts,
            VehicleMod.ArchCover,
            VehicleMod.Aerials,
            VehicleMod.Trim,
            VehicleMod.Tank,
            VehicleMod.Windows,
            VehicleMod.Livery,
        };

        private static string GetNativeMotorcycleSlotText(VehicleMod modType)
        {
            if (veh == null || !veh.Exists())
            {
                return string.Empty;
            }

            try
            {
                string slotName = Function.Call<string>(Hash.GET_MOD_SLOT_NAME, veh.Handle, (int)modType);
                if (string.IsNullOrWhiteSpace(slotName) || slotName.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                {
                    return string.Empty;
                }

                string localized = DoesGXTEntryExist(slotName)
                    ? Game.GetLocalizedString(slotName)
                    : slotName;

                return (slotName + " " + (localized ?? string.Empty)).Trim();
            }
            catch
            {
                return string.Empty;
            }
        }

        private static bool MotorcycleSlotContains(VehicleMod modType, params string[] terms)
        {
            if (veh == null || !veh.Exists() || veh.GetModCount(modType) <= 0)
            {
                return false;
            }

            string slotText = GetNativeMotorcycleSlotText(modType);
            if (string.IsNullOrWhiteSpace(slotText))
            {
                return false;
            }

            foreach (string term in terms)
            {
                if (slotText.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        private static VehicleMod? FindMotorcycleSpecialSlot(params string[] terms)
        {
            foreach (VehicleMod modType in MotorcycleSpecialSlotCandidates)
            {
                if (_motorcycleSaddleBagModType != modType && MotorcycleSlotContains(modType, terms))
                {
                    return modType;
                }
            }

            return null;
        }

        private static bool IsMotorcycleSaddleBagSlot(VehicleMod modType)
        {
            if (veh.GetModCount(modType) <= 0)
            {
                return false;
            }

            if (MotorcycleSlotContains(modType, "saddle bag", "saddlebag", "pannier"))
            {
                return true;
            }

            int named = 0;
            int matching = 0;
            int count = Math.Min(veh.GetModCount(modType), 12);
            for (int i = 0; i < count; i++)
            {
                string label = Function.Call<string>(Hash.GET_MOD_TEXT_LABEL, veh.Handle, (int)modType, i);
                if (string.IsNullOrWhiteSpace(label) || !DoesGXTEntryExist(label))
                {
                    continue;
                }

                string name = Game.GetLocalizedString(label);
                if (string.IsNullOrWhiteSpace(name) || name.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                named++;
                if (CategoryContains(name, "saddle bag", "saddlebag", "pannier"))
                {
                    matching++;
                }
            }

            return matching > 0 && matching * 2 > named;
        }

        private static bool CanUseMotorcycleSeatFallback(VehicleMod modType)
        {
            string nativeName = GetNativeMotorcycleSlotText(modType);
            return (string.IsNullOrWhiteSpace(nativeName) || CategoryContains(nativeName, "seat"))
                && _motorcycleSaddleBagModType != modType;
        }

        private static void ResolveMotorcycleSpecialCategories()
        {
            _motorcycleBackrestModType = null;
            _motorcycleWindshieldModType = null;
            _motorcycleSeatModType = null;
            _motorcycleFuelTankModType = null;
            _motorcycleSaddleBagModType = null;

            if (veh == null || !veh.Exists() || veh.ClassType != VehicleClass.Motorcycles)
            {
                return;
            }

            _motorcycleBackrestModType = FindMotorcycleSpecialSlot("backrest", "back rest", "sissy bar");
            _motorcycleWindshieldModType = FindMotorcycleSpecialSlot("windshield", "windscreen");
            _motorcycleSaddleBagModType = FindMotorcycleSpecialSlot("saddle bag", "saddlebag", "pannier");
            if (!_motorcycleSaddleBagModType.HasValue)
            {
                VehicleMod[] possibleSaddleBagSlots = { VehicleMod.Hood, VehicleMod.Roof, VehicleMod.Seats, VehicleMod.Trunk };
                foreach (VehicleMod slot in possibleSaddleBagSlots)
                {
                    if (IsMotorcycleSaddleBagSlot(slot))
                    {
                        _motorcycleSaddleBagModType = slot;
                        break;
                    }
                }
            }
            _motorcycleSeatModType = FindMotorcycleSpecialSlot("seat");
            _motorcycleFuelTankModType = FindMotorcycleSpecialSlot("fuel tank", "fuel", "gas tank", "petrol tank");

            if (_motorcycleSeatModType == _motorcycleSaddleBagModType)
            {
                _motorcycleSeatModType = null;
            }
            if (_motorcycleFuelTankModType == _motorcycleSaddleBagModType)
            {
                _motorcycleFuelTankModType = null;
            }

            if (!_motorcycleSeatModType.HasValue && veh.GetModCount(VehicleMod.Seats) > 0
                && CanUseMotorcycleSeatFallback(VehicleMod.Seats))
            {
                _motorcycleSeatModType = VehicleMod.Seats;
            }

            if (!_motorcycleSeatModType.HasValue)
            {
                if (veh.GetModCount(VehicleMod.Hood) > 0
                    && CanUseMotorcycleSeatFallback(VehicleMod.Hood)
                    && _motorcycleFuelTankModType != VehicleMod.Hood
                    && _motorcycleBackrestModType != VehicleMod.Hood
                    && _motorcycleWindshieldModType != VehicleMod.Hood)
                {
                    _motorcycleSeatModType = VehicleMod.Hood;
                }
                else if (veh.GetModCount(VehicleMod.Roof) > 0
                    && CanUseMotorcycleSeatFallback(VehicleMod.Roof)
                    && _motorcycleFuelTankModType != VehicleMod.Roof
                    && _motorcycleBackrestModType != VehicleMod.Roof
                    && _motorcycleWindshieldModType != VehicleMod.Roof)
                {
                    _motorcycleSeatModType = VehicleMod.Roof;
                }
            }

            if (!_motorcycleFuelTankModType.HasValue)
            {
                if (veh.GetModCount(VehicleMod.Roof) > 0
                    && _motorcycleSaddleBagModType != VehicleMod.Roof
                    && _motorcycleSeatModType != VehicleMod.Roof
                    && _motorcycleBackrestModType != VehicleMod.Roof
                    && _motorcycleWindshieldModType != VehicleMod.Roof)
                {
                    _motorcycleFuelTankModType = VehicleMod.Roof;
                }
                else if (veh.GetModCount(VehicleMod.Hood) > 0
                    && _motorcycleSaddleBagModType != VehicleMod.Hood
                    && _motorcycleSeatModType != VehicleMod.Hood
                    && _motorcycleBackrestModType != VehicleMod.Hood
                    && _motorcycleWindshieldModType != VehicleMod.Hood)
                {
                    _motorcycleFuelTankModType = VehicleMod.Hood;
                }
            }
        }

        private static bool IsPromotedMotorcycleSlot(VehicleMod modType)
        {
            return veh != null
                && veh.Exists()
                && veh.ClassType == VehicleClass.Motorcycles
                && ((_motorcycleBackrestModType.HasValue && _motorcycleBackrestModType.Value == modType)
                    || (_motorcycleWindshieldModType.HasValue && _motorcycleWindshieldModType.Value == modType)
                    || (_motorcycleSeatModType.HasValue && _motorcycleSeatModType.Value == modType)
                    || (_motorcycleFuelTankModType.HasValue && _motorcycleFuelTankModType.Value == modType)
                    || (_motorcycleSaddleBagModType.HasValue && _motorcycleSaddleBagModType.Value == modType)
                    || modType == VehicleMod.FrontBumper
                    || modType == VehicleMod.RearBumper);
        }

        private static bool HasMotorcycleBodyworkItems()
        {
            if (veh == null || !veh.Exists())
            {
                return false;
            }

            if (_motorcycleFuelTankModType.HasValue && veh.GetModCount(_motorcycleFuelTankModType.Value) > 0)
            {
                return true;
            }

            VehicleMod[] bodyworkSlots =
            {
                VehicleMod.Fender,
                VehicleMod.FrontBumper,
                VehicleMod.Hood,
                VehicleMod.Grille,
                VehicleMod.RearBumper,
                VehicleMod.Roof,
                VehicleMod.Spoilers,
                VehicleMod.RightFender,
                VehicleMod.Tank,
            };

            foreach (VehicleMod modType in bodyworkSlots)
            {
                if (veh.GetModCount(modType) > 0 && !IsPromotedMotorcycleSlot(modType))
                {
                    return true;
                }
            }

            return false;
        }

        private static void RefreshMotorcycleSpecialCategoryMenus()
        {
            mBackrests.MenuItems.Clear();
            mWindshields.MenuItems.Clear();
            mMotorcycleSeats.MenuItems.Clear();
            mSaddleBags.MenuItems.Clear();

            if (veh == null || !veh.Exists() || veh.ClassType != VehicleClass.Motorcycles)
            {
                return;
            }

            if (_motorcycleBackrestModType.HasValue)
            {
                VehicleMod modType = _motorcycleBackrestModType.Value;
                RefreshModMenuFor(ref mBackrests, ref iBackrests, modType);
            }

            if (_motorcycleWindshieldModType.HasValue)
            {
                VehicleMod modType = _motorcycleWindshieldModType.Value;
                RefreshModMenuFor(ref mWindshields, ref iWindshields, modType);
            }

            if (_motorcycleSeatModType.HasValue)
            {
                VehicleMod modType = _motorcycleSeatModType.Value;
                RefreshModMenuFor(ref mMotorcycleSeats, ref iMotorcycleSeats, modType);
                mMotorcycleSeats.NativeMenu.Name = "Seats";
            }

            if (_motorcycleSaddleBagModType.HasValue)
            {
                RefreshModMenuFor(ref mSaddleBags, ref iSaddleBags, _motorcycleSaddleBagModType.Value);
                mSaddleBags.NativeMenu.Name = "Saddle Bags";
            }
        }

        private static void AddMotorcycleSpecialCategoriesToMainMenu()
        {
            if (veh == null || !veh.Exists() || veh.ClassType != VehicleClass.Motorcycles)
            {
                return;
            }

            if (_motorcycleBackrestModType.HasValue && mBackrests.MenuItems.Count > 0)
            {
                giBackrests = new UIMenuItem("Backrests", Game.GetLocalizedString("CMOD_MOD_51_D"));
                MainMenu.AddItem(giBackrests);
                MainMenu.BindMenuToItem(mBackrests, giBackrests);
            }

            if (veh.GetModCount(VehicleMod.FrontBumper) > 0)
            {
                giFMudguard = new UIMenuItem("Front Mudguards", Game.GetLocalizedString("CMOD_MOD_43_D"));
                MainMenu.AddItem(giFMudguard);
                MainMenu.BindMenuToItem(mFMudguard, giFMudguard);
            }

            if (veh.GetModCount(VehicleMod.RearBumper) > 0)
            {
                giRMudguard = new UIMenuItem("Rear Mudguards", Game.GetLocalizedString("CMOD_MOD_52_D"));
                MainMenu.AddItem(giRMudguard);
                MainMenu.BindMenuToItem(mRMudguard, giRMudguard);
            }

            if (_motorcycleSeatModType.HasValue && mMotorcycleSeats.MenuItems.Count > 0)
            {
                giMotorcycleSeats = new UIMenuItem("Seats", Game.GetLocalizedString("CMOD_MOD_44_D"));
                MainMenu.AddItem(giMotorcycleSeats);
                MainMenu.BindMenuToItem(mMotorcycleSeats, giMotorcycleSeats);
            }

            if (_motorcycleSaddleBagModType.HasValue && mSaddleBags.MenuItems.Count > 0)
            {
                giSaddleBags = new UIMenuItem("Saddle Bags", "Customize your motorcycle saddlebags.");
                MainMenu.AddItem(giSaddleBags);
                MainMenu.BindMenuToItem(mSaddleBags, giSaddleBags);
            }

            if (_motorcycleWindshieldModType.HasValue && mWindshields.MenuItems.Count > 0)
            {
                giWindshields = new UIMenuItem("Windshields", "Customize your motorcycle windshield.");
                MainMenu.AddItem(giWindshields);
                MainMenu.BindMenuToItem(mWindshields, giWindshields);
            }
        }

        private static void UpdateLastVehicleModMemory(VehicleMod modType, int modIndex)
        {
            switch (modType)
            {
                case VehicleMod.Aerials: lastVehMemory.Aerials = modIndex; break;
                case VehicleMod.AirFilter: lastVehMemory.AirFilter = modIndex; break;
                case VehicleMod.ArchCover: lastVehMemory.ArchCover = modIndex; break;
                case VehicleMod.ColumnShifterLevers: lastVehMemory.ColumnShifterLevers = modIndex; break;
                case VehicleMod.Dashboard: lastVehMemory.Dashboard = modIndex; break;
                case VehicleMod.DialDesign: lastVehMemory.DialDesign = modIndex; break;
                case VehicleMod.DoorSpeakers: lastVehMemory.DoorSpeakers = modIndex; break;
                case VehicleMod.EngineBlock: lastVehMemory.EngineBlock = modIndex; break;
                case VehicleMod.Fender: lastVehMemory.Fender = modIndex; break;
                case VehicleMod.Frame: lastVehMemory.Frame = modIndex; break;
                case VehicleMod.Grille: lastVehMemory.Grille = modIndex; break;
                case VehicleMod.Hood: lastVehMemory.Hood = modIndex; break;
                case VehicleMod.Hydraulics: lastVehMemory.Hydraulics = modIndex; break;
                case VehicleMod.Livery: lastVehMemory.Livery = modIndex; break;
                case VehicleMod.Ornaments: lastVehMemory.Ornaments = modIndex; break;
                case VehicleMod.Plaques: lastVehMemory.Plaques = modIndex; break;
                case VehicleMod.PlateHolder: lastVehMemory.PlateHolder = modIndex; break;
                case VehicleMod.RightFender: lastVehMemory.RightFender = modIndex; break;
                case VehicleMod.Roof: lastVehMemory.Roof = modIndex; break;
                case VehicleMod.Seats: lastVehMemory.Seats = modIndex; break;
                case VehicleMod.SideSkirt: lastVehMemory.SideSkirt = modIndex; break;
                case VehicleMod.Speakers: lastVehMemory.Speakers = modIndex; break;
                case VehicleMod.Spoilers: lastVehMemory.Spoilers = modIndex; break;
                case VehicleMod.SteeringWheels: lastVehMemory.SteeringWheels = modIndex; break;
                case VehicleMod.Struts: lastVehMemory.Struts = modIndex; break;
                case VehicleMod.Tank: lastVehMemory.Tank = modIndex; break;
                case VehicleMod.Trim: lastVehMemory.Trim = modIndex; break;
                case VehicleMod.TrimDesign: lastVehMemory.TrimDesign = modIndex; break;
                case VehicleMod.Trunk: lastVehMemory.Trunk = modIndex; break;
                case VehicleMod.VanityPlates: lastVehMemory.VanityPlates = modIndex; break;
                case VehicleMod.Windows: lastVehMemory.Windows = modIndex; break;
            }
        }

        private static bool TryPurchaseMotorcycleSpecialMod(UIMenu sender, UIMenuItem selectedItem)
        {
            VehicleMod? modType = null;

            if (sender == mBackrests)
            {
                modType = _motorcycleBackrestModType;
            }
            else if (sender == mWindshields)
            {
                modType = _motorcycleWindshieldModType;
            }
            else if (sender == mMotorcycleSeats)
            {
                modType = _motorcycleSeatModType;
            }
            else if (sender == mSaddleBags)
            {
                modType = _motorcycleSaddleBagModType;
            }

            if (!modType.HasValue)
            {
                return false;
            }

            if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
            {
                ModClass mc = (ModClass)selectedItem.Tag;
                veh.SetMod(modType.Value, mc.ModID, false);
                selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                selectedItem.SetRightLabel(null);
                Game.Player.Money = (Game.Player.Money - mc.Price);
                selectedItem.Tag = new ModClass(mc.ModID, 0);
                UpdateLastVehicleModMemory(modType.Value, mc.ModID);
                PlaySpeech("");
            }

            return true;
        }

        private static void SetHornPreviewMode(bool enabled)
        {
            if (enabled)
            {
                Helper.SetWorkshopCarModShopState(true);
            }
        }

        private static void RestoreLightPreviewHeadlights()
        {
            int handle = _lightColorManagedVehicleHandle;
            bool headlightsOn = _lightColorOriginalHeadlightsOn;
            bool highBeamsOn = _lightColorOriginalHighBeamsOn;
            _lightColorManagedVehicleHandle = 0;
            _lightColorPreviewHeadlightVehicleHandle = 0;
            _lightColorOriginalHeadlightsOn = false;
            _lightColorOriginalHighBeamsOn = false;
            if (handle != 0 && Function.Call<bool>(Hash.DOES_ENTITY_EXIST, handle))
            {
                Function.Call(Hash.SET_VEHICLE_LIGHT_MULTIPLIER, handle, 1.0f);
                Function.Call(Hash.SET_VEHICLE_LIGHTS, handle, headlightsOn ? 3 : 0);
                if (headlightsOn)
                {
                    Function.Call(Hash.SET_VEHICLE_FULLBEAM, handle, highBeamsOn);
                }
            }
        }

        public static void UpdateLightColorPreviewLighting()
        {
            UIMenu visibleMenu = UIMenu.GetVisibleMenu();
            int desiredVehicleHandle = visibleMenu != null && Helper.veh != null && Helper.veh.Exists()
                ? Helper.veh.Handle : 0;
            bool headlightPreview = desiredVehicleHandle != 0 && visibleMenu == mHeadlights;
            if (_lightColorManagedVehicleHandle != desiredVehicleHandle)
            {
                RestoreLightPreviewHeadlights();
                if (desiredVehicleHandle != 0)
                {
                    OutputArgument headlightsOn = new OutputArgument();
                    OutputArgument highBeamsOn = new OutputArgument();
                    if (Function.Call<bool>(Hash.GET_VEHICLE_LIGHTS_STATE, desiredVehicleHandle, headlightsOn, highBeamsOn))
                    {
                        _lightColorOriginalHeadlightsOn = headlightsOn.GetResult<int>() != 0;
                        _lightColorOriginalHighBeamsOn = highBeamsOn.GetResult<int>() != 0;
                    }
                    _lightColorManagedVehicleHandle = desiredVehicleHandle;
                    Function.Call(Hash.SET_VEHICLE_LIGHTS, desiredVehicleHandle, headlightPreview ? 2 : 1);
                    if (headlightPreview)
                    {
                        Function.Call(Hash.SET_VEHICLE_LIGHT_MULTIPLIER, desiredVehicleHandle, LightPreviewHeadlightMultiplier);
                        _lightColorPreviewHeadlightVehicleHandle = desiredVehicleHandle;
                    }
                }
            }
            else if (desiredVehicleHandle != 0 && (_lightColorPreviewHeadlightVehicleHandle != 0) != headlightPreview)
            {
                Function.Call(Hash.SET_VEHICLE_LIGHTS, desiredVehicleHandle, headlightPreview ? 2 : 1);
                Function.Call(Hash.SET_VEHICLE_LIGHT_MULTIPLIER, desiredVehicleHandle,
                    headlightPreview ? LightPreviewHeadlightMultiplier : 1.0f);
                _lightColorPreviewHeadlightVehicleHandle = headlightPreview ? desiredVehicleHandle : 0;
            }

            if (!Helper.SupportsVehicleLightBlackoutIsolation)
            {
                _lightColorPreviewBlackoutActive = false;
                return;
            }

            bool shouldBlackout = visibleMenu == mHeadlights || visibleMenu == mNeon || visibleMenu == mNeonColor;
            if (shouldBlackout == _lightColorPreviewBlackoutActive)
            {
                return;
            }

            if (shouldBlackout)
            {
                Function.Call((Hash)0xE2B187C0939B3D32UL, false);
                Function.Call((Hash)0x1268615ACE24D504UL, true);
            }
            else
            {
                Function.Call((Hash)0x1268615ACE24D504UL, false);
                Function.Call((Hash)0xE2B187C0939B3D32UL, true);
            }

            _lightColorPreviewBlackoutActive = shouldBlackout;
        }

        public static void RestoreLightColorPreviewLighting()
        {
            RestoreLightPreviewHeadlights();

            if (!Helper.SupportsVehicleLightBlackoutIsolation)
            {
                _lightColorPreviewBlackoutActive = false;
                return;
            }

            if (!_lightColorPreviewBlackoutActive)
            {
                return;
            }

            Function.Call((Hash)0x1268615ACE24D504UL, false);
            Function.Call((Hash)0xE2B187C0939B3D32UL, true);
            _lightColorPreviewBlackoutActive = false;
        }

        public static void HideAllMenus()
        {
            SetHornPreviewMode(false);
            RestoreLightColorPreviewLighting();
            _suppressMenuRestoreOnClose = true;
            try
            {
                UIMenu.HideAll();
            }
            finally
            {
                _suppressMenuRestoreOnClose = false;
            }
        }

        public static bool IsWorkshopVehicleConvertible()
        {
            if (veh == null || !veh.Exists())
            {
                return false;
            }

            try
            {
                return Function.Call<bool>((Hash)0x52F357A30698BCCEuL, veh, false);
            }
            catch
            {
                return false;
            }
        }

        private static bool ShouldShowRoofInstructionalButton()
        {
            if (UIMenu.GetVisibleMenu() == null || veh == null)
            {
                _roofConvertibleVehicleHandle = 0;
                _roofConvertibleCheckedAt = -1;
                return false;
            }

            int vehicleHandle = veh.Handle;
            int gameTime = Game.GameTime;
            if (vehicleHandle != _roofConvertibleVehicleHandle || _roofConvertibleCheckedAt < 0
                || gameTime < _roofConvertibleCheckedAt
                || gameTime - _roofConvertibleCheckedAt >= RoofConvertibleRefreshMs)
            {
                _roofConvertibleCached = IsWorkshopVehicleConvertible();
                _roofConvertibleVehicleHandle = vehicleHandle;
                _roofConvertibleCheckedAt = gameTime;
            }

            return _roofConvertibleCached;
        }

        public static void RefreshInstructionalButtons()
        {
            bool showRoofButton = ShouldShowRoofInstructionalButton();
            int menuCount = _registeredMenus.Count;
            if (_instructionalButtonsApplied
                && _lastInstructionalRoofVisible == showRoofButton
                && _lastInstructionalButtonMenuCount == menuCount)
            {
                return;
            }

            bool allMenusUpdated = true;
            foreach (UIMenu registeredMenu in _registeredMenus)
            {
                if (registeredMenu == null)
                {
                    continue;
                }

                try
                {
                    registeredMenu.NativeMenu.Buttons.Clear();
                    registeredMenu.NativeMenu.Buttons.Add(BtnDoor);
                    if (showRoofButton)
                    {
                        registeredMenu.NativeMenu.Buttons.Add(BtnRoof);
                    }
                    registeredMenu.NativeMenu.Buttons.Add(BtnFirstPerson);
                    registeredMenu.NativeMenu.Buttons.Add(BtnZoom);
                    registeredMenu.NativeMenu.Buttons.Add(BtnZoomOut);
                }
                catch (Exception ex)
                {
                    allMenusUpdated = false;
                    Logger.Log("Unable to refresh instructional buttons: " + ex.Message);
                }
            }

            _instructionalButtonsApplied = allMenusUpdated;
            _lastInstructionalRoofVisible = showRoofButton;
            _lastInstructionalButtonMenuCount = menuCount;
        }

        private static void ResolveMenuMouseApi()
        {
            if (_menuMouseApiResolved)
            {
                return;
            }

            UIMenu menu = _registeredMenus.FirstOrDefault(m => m != null && m.NativeMenu != null);
            if (menu == null)
            {
                return;
            }

            _menuMouseApiResolved = true;
            Type nativeMenuType = menu.NativeMenu.GetType();

            try
            {
                Reflection.PropertyInfo property = nativeMenuType.Assembly.GetType("LemonUI.Menus.MenuMouseBehavior", false) != null
                    ? nativeMenuType.GetProperty("MouseBehavior") : null;
                if (property != null && property.CanRead && property.CanWrite && property.PropertyType.IsEnum)
                {
                    object enabled = Enum.Parse(property.PropertyType, "Movement");
                    object disabled = Enum.Parse(property.PropertyType, "Disabled");
                    _menuMouseProperty = property;
                    _menuMouseEnabledValue = enabled;
                    _menuMouseDisabledValue = disabled;
                    return;
                }
            }
            catch (Exception)
            {
            }

            try
            {
                Reflection.PropertyInfo property = nativeMenuType.GetProperty("UseMouse");
                if (property != null && property.CanRead && property.CanWrite && property.PropertyType == typeof(bool))
                {
                    _menuMouseProperty = property;
                    _menuMouseEnabledValue = true;
                    _menuMouseDisabledValue = false;
                    return;
                }
            }
            catch (Exception)
            {
            }

            Logger.Log("LemonUI mouse input API could not be resolved.");
        }

        private static bool IsMenuMouseState(UIMenu menu, object expectedValue)
        {
            if (_menuMouseProperty == null || menu == null || menu.NativeMenu == null)
            {
                return false;
            }

            try
            {
                return Equals(_menuMouseProperty.GetValue(menu.NativeMenu, null), expectedValue);
            }
            catch (Exception ex)
            {
                _menuMouseProperty = null;
                Logger.Log("Unable to read LemonUI mouse input state: " + ex.Message);
                return false;
            }
        }

        public static void RefreshMenuMouseBehavior()
        {
            ResolveMenuMouseApi();
            if (_menuMouseProperty == null)
            {
                return;
            }

            bool leftClickOutsideMenu = false;

            if (optEnableMouse && _menuPool != null && _menuPool.AreAnyVisible && camera != null)
            {
                bool leftClickPressed = Game.IsControlPressed(Control.Attack)
                    || Function.Call<bool>(Hash.IS_DISABLED_CONTROL_PRESSED, 0, (int)Control.Attack);
                leftClickOutsideMenu = leftClickPressed && !camera.IsMouseInMenu();
            }

            bool mouseDisabled = !optEnableMouse || (camera != null && (camera.IsDragging || leftClickOutsideMenu));
            int menuCount = _registeredMenus.Count;
            object mouseBehavior = mouseDisabled ? _menuMouseDisabledValue : _menuMouseEnabledValue;

            if (_lastAppliedMouseDisabled == mouseDisabled && _lastMouseBehaviorMenuCount == menuCount)
            {
                UIMenu visibleMenu = UIMenu.GetVisibleMenu();
                if (visibleMenu == null || IsMenuMouseState(visibleMenu, mouseBehavior))
                {
                    return;
                }
            }

            if (_menuMouseProperty == null)
            {
                return;
            }

            foreach (UIMenu registeredMenu in _registeredMenus)
            {
                if (registeredMenu != null && registeredMenu.NativeMenu != null)
                {
                    try
                    {
                        _menuMouseProperty.SetValue(registeredMenu.NativeMenu, mouseBehavior, null);
                    }
                    catch (Exception ex)
                    {
                        _menuMouseProperty = null;
                        Logger.Log("Unable to set LemonUI mouse input state: " + ex.Message);
                        return;
                    }
                }
            }

            _lastAppliedMouseDisabled = mouseDisabled;
            _lastMouseBehaviorMenuCount = menuCount;
        }

        public static void ProcessMenuMouseWheelScrolling()
        {
            if (!optEnableMouse || _menuPool == null || !_menuPool.AreAnyVisible)
            {
                return;
            }

            UIMenu visibleMenu = UIMenu.GetVisibleMenu();
            if (visibleMenu == null || visibleMenu.NativeMenu == null || visibleMenu.MenuItems.Count == 0
                || !IsMenuMouseState(visibleMenu, _menuMouseEnabledValue))
            {
                return;
            }

            bool scrollUp = Game.IsControlJustPressed(Control.CursorScrollUp)
                || Function.Call<bool>(Hash.IS_DISABLED_CONTROL_JUST_PRESSED, 0, (int)Control.CursorScrollUp);
            bool scrollDown = Game.IsControlJustPressed(Control.CursorScrollDown)
                || Function.Call<bool>(Hash.IS_DISABLED_CONTROL_JUST_PRESSED, 0, (int)Control.CursorScrollDown);

            if (scrollUp == scrollDown)
            {
                return;
            }

            if (scrollUp)
            {
                visibleMenu.NativeMenu.Previous();
            }
            else
            {
                visibleMenu.NativeMenu.Next();
            }
        }

        private static bool IsEnginePreviewMenu(UIMenu menu)
        {
            return menu == mEngine || menu == mNitro || menu == mEngineBlock || menu == mAirFilter
                || menu == mStruts || menu == mBEngineBlock || menu == mBAirFilter;
        }

        private static bool IsSpecialEngineBayVehicle(Model model)
        {
            return model == "banshee" || model == "banshee2" || model == "banshee3" || model == "mamba"
                || model.ToString().StartsWith("banshee", StringComparison.OrdinalIgnoreCase);
        }

        internal static bool TryGetSpecializedCameraForVisibleMenu(UIMenu menu, out CameraPosition position)
        {
            position = CameraPosition.Car;
            if (menu == null || veh == null || !veh.Exists())
            {
                return false;
            }

            if (menu == mFrame && !arenavehicle.Contains(veh.Model))
            {
                position = veh.Model == "slamvan3" ? CameraPosition.Spoiler : CameraPosition.RollCage;
                return true;
            }

            if (IsSpecialEngineBayVehicle(veh.Model)
                && veh.GetVehEnginePos() != EngineLoc.rear
                && (menu == gmEngine || IsEnginePreviewMenu(menu)))
            {
                position = CameraPosition.EngineBaySide;
                return true;
            }

            return false;
        }

        internal static void ApplySpecializedCameraForVisibleMenu(UIMenu menu)
        {
            if (camera == null || !TryGetSpecializedCameraForVisibleMenu(menu, out CameraPosition position))
            {
                return;
            }

            if (position == CameraPosition.EngineBaySide && veh.HasBone("bonnet"))
            {
                veh.OpenDoor(VehicleDoorIndex.Hood, false, false);
            }

            if (camera.MainCameraPosition != position)
            {
                camera.MainCameraPosition = position;
            }
        }

        private static void ApplyEnginePreviewCamera(bool openCover)
        {
            if (camera == null || veh == null || !veh.Exists())
            {
                return;
            }

            if (veh.GetVehEnginePos() != EngineLoc.rear)
            {
                if (IsSpecialEngineBayVehicle(veh.Model))
                {
                    if (openCover && veh.HasBone("bonnet"))
                    {
                        veh.OpenDoor(VehicleDoorIndex.Hood, false, false);
                    }
                    camera.MainCameraPosition = CameraPosition.EngineBaySide;
                }
                else
                {
                    HoodCamera(openCover);
                }
                return;
            }

            if (openCover)
            {
                GTA.Math.Vector3 enginePosition = veh.GetBoneCoord("engine");
                bool hasHood = veh.HasBone("bonnet");
                bool hasTrunk = veh.HasBone("boot");

                if (hasHood || hasTrunk)
                {
                    float hoodDistance = hasHood ? GTA.Math.Vector3.Distance(enginePosition, veh.GetBoneCoord("bonnet")) : float.MaxValue;
                    float trunkDistance = hasTrunk ? GTA.Math.Vector3.Distance(enginePosition, veh.GetBoneCoord("boot")) : float.MaxValue;

                    if (trunkDistance < hoodDistance)
                    {
                        veh.OpenDoor(VehicleDoorIndex.Trunk, false, false);
                    }
                    else
                    {
                        veh.OpenDoor(VehicleDoorIndex.Hood, false, false);
                    }
                }
            }

            camera.MainCameraPosition = CameraPosition.RearEngine;
        }

        private static bool IsFrontFacingSideSkirtItem(UIMenuItem item)
        {
            string itemName = item?.Text ?? string.Empty;
            return itemName.IndexOf("canard", StringComparison.OrdinalIgnoreCase) >= 0
                || itemName.IndexOf("splitter", StringComparison.OrdinalIgnoreCase) >= 0
                || itemName.IndexOf("front lip", StringComparison.OrdinalIgnoreCase) >= 0
                || itemName.IndexOf("air dam", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static UIMenuItem GetCurrentMenuItem(UIMenu menu)
        {
            if (menu == null || menu.NativeMenu == null)
            {
                return null;
            }

            int selectedIndex = menu.NativeMenu.SelectedIndex;
            return selectedIndex >= 0 && selectedIndex < menu.MenuItems.Count
                ? menu.MenuItems[selectedIndex]
                : null;
        }

        private static void UpdateSideSkirtCamera(UIMenuItem item)
        {
            if (camera == null || veh == null || !veh.Exists())
            {
                return;
            }

            CameraPosition desiredCameraPosition;
            if (veh.Model.ToString().Equals("barrage", StringComparison.OrdinalIgnoreCase))
            {
                desiredCameraPosition = CameraPosition.Car;
            }
            else if (IsFrontFacingSideSkirtItem(item))
            {
                desiredCameraPosition = CameraPosition.FrontBumper;
            }
            else
            {
                desiredCameraPosition = CameraPosition.Wheels;
            }


            if (camera.MainCameraPosition != desiredCameraPosition)
            {
                camera.MainCameraPosition = desiredCameraPosition;
            }
        }

        private static CameraPosition GetRoofCameraPosition(UIMenuItem item)
        {
            if (_roofSlotIsFrontPlate)
            {
                return CameraPosition.FrontPlate;
            }

            string upgradeName = item?.Text ?? string.Empty;
            if (CategoryContains(upgradeName, "rear", "back", "aft", "roof spoiler", "tail"))
            {
                return CameraPosition.RearRoof;
            }
            if (CategoryContains(upgradeName, "front", "forward", "visor", "windscreen", "windshield", "sunstrip", "sun strip"))
            {
                return CameraPosition.FrontRoof;
            }
            return CameraPosition.Roof;
        }

        private static void UpdateRoofCamera(UIMenuItem item)
        {
            if (camera == null || veh == null || !veh.Exists())
            {
                return;
            }

            CameraPosition position = GetRoofCameraPosition(item);
            if (camera.MainCameraPosition != position)
            {
                camera.MainCameraPosition = position;
            }
        }

        #region Refresh Menus
        private static int GetIndexedModPrice(int index, int priceStep)
        {
            return priceStep * Math.Max(1, index + 1);
        }

        private static readonly int[] SuspensionPrices = { 500, 1000, 2000, 3400, 4400, 4600 };
        private static readonly string[] SuspensionNames = { "Stock Suspension", "Lowered Suspension", "Street Suspension", "Sport Suspension", "Competition Suspension", "Race Suspension" };
        private static readonly int[] EnginePrices = { 1000, 9000, 12500, 18000, 33500 };
        private static readonly int[] ArmorPrices = { 1000, 7500, 12000, 20000, 35000, 50000 };
        private static readonly int[] BrakePrices = { 1000, 20000, 27000, 35000 };
        private static readonly int[] TransmissionPrices = { 1000, 29500, 32500, 40000 };

        private static readonly List<Model> FactoryTrimColorModels = new()
        {
            "schafter3", "schafter4", "schafter5", "schafter6", "cog55", "cog552",
            "cognoscenti", "cognoscenti2", "baller3", "baller4", "baller5", "baller6",
        };

        private static readonly List<Model> WheelColorExcludedModels = new()
        {
            "sanchez", "sanchez2", "faggio2", "dune", "bfinjection", "enduro",
            "innovation", "chimera", "dune4", "dune5", "trailerlarge", "halftrack",
            "trailersmall2", "phantom3", "hauler2", "vigilante", "riot2", "chernobog",
            "mule4", "pounder2", "oppressor2", "slamvan4", "slamvan5", "slamvan6",
            "deathbike2", "scarab", "scarab2", "cerberus", "cerberus2", "cerberus3",
            "rrocket", "zhaba", "stryder", "minitank", "veto", "veto2",
        };

        private static bool SupportsWheelColor()
        {
            if (veh == null || !veh.Exists())
            {
                return false;
            }

            int wheelIndex = veh.GetMod(VehicleMod.FrontWheel);
            if (wheelIndex < 0 || WheelColorExcludedModels.Contains(veh.Model))
            {
                return false;
            }

            VehicleWheelType wheelType = veh.GetWheelType();
            int wheelTypeIndex = (int)wheelType;

            if (wheelTypeIndex >= 8 && wheelTypeIndex <= 12)
            {
                return true;
            }

            int wheelCount = veh.GetModCount(VehicleMod.FrontWheel);
            if (wheelCount <= 0)
            {
                return false;
            }

            if (wheelType == VehicleWheelType.BikeWheels)
            {

                return (wheelIndex >= 0 && wheelIndex <= 12)
                    || (wheelIndex >= 26 && wheelIndex <= 48);
            }

            return wheelIndex < (wheelCount / 2);
        }

        private static string GetModSlotNameSafely(VehicleMod modType)
        {
            try
            {
                if (veh == null || !veh.Exists())
                {
                    return string.Empty;
                }

                string slotName = Function.Call<string>(Hash.GET_MOD_SLOT_NAME, veh.Handle, (int)modType);
                return string.IsNullOrWhiteSpace(slotName) || slotName.Equals("NULL", StringComparison.OrdinalIgnoreCase)
                    ? string.Empty
                    : slotName;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static bool HasNativeModSlot(VehicleMod modType)
        {
            return veh != null
                && veh.Exists()
                && (veh.GetModCount(modType) > 0 || !string.IsNullOrWhiteSpace(GetModSlotNameSafely(modType)));
        }

        private static bool IsCustomModSlot(VehicleMod modType)
        {
            int slot = (int)modType;
            return modType == VehicleMod.Grille
                || (slot >= (int)VehicleMod.PlateHolder && slot <= (int)VehicleMod.Livery);
        }

        private static string GetNativeModCategoryName(VehicleMod modType)
        {
            try
            {
                string slotName = GetModSlotNameSafely(modType);
                if (string.IsNullOrWhiteSpace(slotName))
                {
                    return string.Empty;
                }

                string localized = DoesGXTEntryExist(slotName)
                    ? Game.GetLocalizedString(slotName)
                    : slotName;

                return string.IsNullOrWhiteSpace(localized) || localized.Equals("NULL", StringComparison.OrdinalIgnoreCase)
                    ? string.Empty
                    : localized;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static bool IsDecalModSlot()
        {
            if (veh == null || !veh.Exists() || veh.GetModCount(VehicleMod.Livery) <= 0)
            {
                return false;
            }

            string nativeName = GetNativeModCategoryName(VehicleMod.Livery);
            if (CategoryContains(nativeName, "decal"))
            {
                return true;
            }

            return GetLivery2CountSafely() > 0;
        }

        private static void AddRoofCategoriesToMainMenu()
        {
            bool hasRoofMods = !_roofSlotIsFrontPlate && veh.GetModCount(VehicleMod.Roof) > 0;
            bool hasRoofPatterns = GetLivery2CountSafely() > 0;
            if (!hasRoofMods && !hasRoofPatterns)
            {
                return;
            }

            iRoof = new UIMenuItem("Roof", Game.GetLocalizedString("CMOD_MOD_73_D"));
            MainMenu.AddItem(iRoof);
            if (hasRoofMods && hasRoofPatterns)
            {
                gmRoofSelection.MenuItems.Clear();
                UIMenuItem roofOptions = new UIMenuItem("Roof Upgrades", Game.GetLocalizedString("CMOD_MOD_73_D"));
                gmRoofSelection.AddItem(roofOptions);
                gmRoofSelection.BindMenuToItem(mRoof, roofOptions);
                UIMenuItem roofPatterns = new UIMenuItem("Roof Patterns", Game.GetLocalizedString("CMOD_MOD_73_D"));
                gmRoofSelection.AddItem(roofPatterns);
                gmRoofSelection.BindMenuToItem(mTornadoC, roofPatterns);
                gmRoofSelection.RefreshIndex();
                MainMenu.BindMenuToItem(gmRoofSelection, iRoof);
            }
            else
            {
                MainMenu.BindMenuToItem(hasRoofMods ? mRoof : mTornadoC, iRoof);
            }
        }

        private static string GetModCategoryName(VehicleMod modType)
        {
            if (modType == VehicleMod.Livery && IsDecalModSlot())
            {
                return "Decals";
            }

            string fallback = LocalizedModTypeName(modType);
            if (!IsCustomModSlot(modType)
                || veh == null
                || !veh.Exists()
                || veh.ClassType == VehicleClass.Motorcycles
                || veh.Model.ToString().Equals("blazer4", StringComparison.OrdinalIgnoreCase)
                || arenavehicle.Contains(veh.Model))
            {
                return fallback;
            }

            string nativeName = GetNativeModCategoryName(modType);
            return string.IsNullOrWhiteSpace(nativeName) ? fallback : nativeName;
        }

        private static bool IsFrontPlateRoofSlot()
        {
            if (veh == null || !veh.Exists()
                || veh.ClassType == VehicleClass.Motorcycles
                || veh.Model.ToString().Equals("blazer4", StringComparison.OrdinalIgnoreCase)
                || arenavehicle.Contains(veh.Model))
            {
                return false;
            }

            int modCount = veh.GetModCount(VehicleMod.Roof);
            if (modCount <= 0)
            {
                return false;
            }

            if (IsFrontPlateLabel(GetNativeModCategoryName(VehicleMod.Roof)))
            {
                return true;
            }

            bool foundFrontPlate = false;
            for (int index = 0; index < modCount; index++)
            {
                string name = GetLocalizedModName(index, modCount, VehicleMod.Roof);
                if (IsFrontPlateLabel(name))
                {
                    foundFrontPlate = true;
                }
                else if (CategoryContains(name, "roof", "sunstrip", "sun strip", "sun visor", "windscreen visor"))
                {
                    return false;
                }
            }

            return foundFrontPlate;
        }

        private static bool IsFrontPlateLabel(string name)
        {
            return CategoryContains(name, "front plate", "frontplate", "front license plate", "front licence plate", "front number plate", "front tag", "plate front");
        }

        private static string NormalizeModCategoryName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return new string(value.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
        }

        private static bool IsRepurposedCustomModSlot(VehicleMod modType)
        {
            if (veh == null || !veh.Exists()
                || veh.GetModCount(modType) <= 0
                || !IsCustomModSlot(modType)
                || veh.ClassType == VehicleClass.Motorcycles
                || veh.Model.ToString().Equals("blazer4", StringComparison.OrdinalIgnoreCase)
                || arenavehicle.Contains(veh.Model))
            {
                return false;
            }

            string expectedName = NormalizeModCategoryName(LocalizedModTypeName(modType));
            string nativeName = NormalizeModCategoryName(GetNativeModCategoryName(modType));

            if (string.IsNullOrEmpty(nativeName) || string.IsNullOrEmpty(expectedName))
            {
                return false;
            }

            return !nativeName.Equals(expectedName, StringComparison.OrdinalIgnoreCase)
                && nativeName.IndexOf(expectedName, StringComparison.OrdinalIgnoreCase) < 0
                && expectedName.IndexOf(nativeName, StringComparison.OrdinalIgnoreCase) < 0;
        }

        private static bool HasGroupedModSlot(VehicleMod modType)
        {
            return veh != null && veh.Exists() && veh.GetModCount(modType) > 0 && !IsRepurposedCustomModSlot(modType);
        }

        private static void AddRepurposedModCategoryToMainMenu(ref UIMenuItem item, UIMenu menu, VehicleMod modType)
        {
            if (!IsRepurposedCustomModSlot(modType) || menu == null)
            {
                return;
            }

            string categoryName = GetModCategoryName(modType);
            item = new UIMenuItem(categoryName, "Customize " + categoryName + ".");
            MainMenu.AddItem(item);
            MainMenu.BindMenuToItem(menu, item);
        }

        private static void AddRepurposedCustomModCategoriesToMainMenu()
        {
            AddRepurposedModCategoryToMainMenu(ref giPlateHolder, mPlateHolder, VehicleMod.PlateHolder);
            AddRepurposedModCategoryToMainMenu(ref giVanityPlate, mVanityPlates, VehicleMod.VanityPlates);
            AddRepurposedModCategoryToMainMenu(ref iTrimDesign, mTrimDesign, VehicleMod.TrimDesign);
            AddRepurposedModCategoryToMainMenu(ref iOrnaments, mOrnaments, VehicleMod.Ornaments);
            AddRepurposedModCategoryToMainMenu(ref iDashboard, mDashboard, VehicleMod.Dashboard);
            AddRepurposedModCategoryToMainMenu(ref iDialDesign, mDialDesign, VehicleMod.DialDesign);
            AddRepurposedModCategoryToMainMenu(ref giDoor, mDoor, VehicleMod.DoorSpeakers);
            AddRepurposedModCategoryToMainMenu(ref iSeats, mSeats, VehicleMod.Seats);
            AddRepurposedModCategoryToMainMenu(ref iSteeringWheels, mSteeringWheels, VehicleMod.SteeringWheels);
            AddRepurposedModCategoryToMainMenu(ref iColumnShifterLevers, mColumnShifterLevers, VehicleMod.ColumnShifterLevers);
            AddRepurposedModCategoryToMainMenu(ref iSpeaker, mSpeakers, VehicleMod.Speakers);
            AddRepurposedModCategoryToMainMenu(ref iEngineBlock, mEngineBlock, VehicleMod.EngineBlock);
            AddRepurposedModCategoryToMainMenu(ref giAirfilter, mAirFilter, VehicleMod.AirFilter);
            AddRepurposedModCategoryToMainMenu(ref giStruts, mStruts, VehicleMod.Struts);
            AddRepurposedModCategoryToMainMenu(ref iArchCover, mArchCover, VehicleMod.ArchCover);
            AddRepurposedModCategoryToMainMenu(ref iAerials, mAerials, VehicleMod.Aerials);
            AddRepurposedModCategoryToMainMenu(ref iTrim, mTrim, VehicleMod.Trim);
            AddRepurposedModCategoryToMainMenu(ref iWindows, mWindow, VehicleMod.Windows);
        }

        private static bool TryGetMainMenuModType(UIMenuItem selectedItem, out VehicleMod modType)
        {
            if (selectedItem == giGrille) { modType = VehicleMod.Grille; return true; }
            if (selectedItem == giPlateHolder) { modType = VehicleMod.PlateHolder; return true; }
            if (selectedItem == giVanityPlate) { modType = VehicleMod.VanityPlates; return true; }
            if (selectedItem == iTrimDesign) { modType = VehicleMod.TrimDesign; return true; }
            if (selectedItem == iOrnaments) { modType = VehicleMod.Ornaments; return true; }
            if (selectedItem == iDashboard) { modType = VehicleMod.Dashboard; return true; }
            if (selectedItem == iDialDesign) { modType = VehicleMod.DialDesign; return true; }
            if (selectedItem == giDoor) { modType = VehicleMod.DoorSpeakers; return true; }
            if (selectedItem == iSeats) { modType = VehicleMod.Seats; return true; }
            if (selectedItem == iSteeringWheels) { modType = VehicleMod.SteeringWheels; return true; }
            if (selectedItem == iColumnShifterLevers) { modType = VehicleMod.ColumnShifterLevers; return true; }
            if (selectedItem == giPlaques) { modType = VehicleMod.Plaques; return true; }
            if (selectedItem == iSpeaker) { modType = VehicleMod.Speakers; return true; }
            if (selectedItem == giTrunk) { modType = VehicleMod.Trunk; return true; }
            if (selectedItem == giHydraulics) { modType = VehicleMod.Hydraulics; return true; }
            if (selectedItem == iEngineBlock) { modType = VehicleMod.EngineBlock; return true; }
            if (selectedItem == giAirfilter) { modType = VehicleMod.AirFilter; return true; }
            if (selectedItem == giStruts) { modType = VehicleMod.Struts; return true; }
            if (selectedItem == iArchCover) { modType = VehicleMod.ArchCover; return true; }
            if (selectedItem == iAerials) { modType = VehicleMod.Aerials; return true; }
            if (selectedItem == iTrim) { modType = VehicleMod.Trim; return true; }
            if (selectedItem == giTank) { modType = VehicleMod.Tank; return true; }
            if (selectedItem == iWindows) { modType = VehicleMod.Windows; return true; }
            if (selectedItem == iLivery) { modType = VehicleMod.Livery; return true; }

            modType = default(VehicleMod);
            return false;
        }

        private static bool IsPromotedCustomModMenu(UIMenu menu)
        {
            return menu != null
                && menu.ParentMenu == MainMenu
                && (menu == mPlateHolder
                    || menu == mVanityPlates
                    || menu == mTrimDesign
                    || menu == mOrnaments
                    || menu == mDashboard
                    || menu == mDialDesign
                    || menu == mDoor
                    || menu == mSeats
                    || menu == mSteeringWheels
                    || menu == mColumnShifterLevers
                    || menu == mSpeakers
                    || menu == mEngineBlock
                    || menu == mAirFilter
                    || menu == mStruts
                    || menu == mArchCover
                    || menu == mAerials
                    || menu == mTrim
                    || menu == mWindow);
        }

        private static bool CategoryContains(string categoryName, params string[] terms)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                return false;
            }

            foreach (string term in terms)
            {
                if (categoryName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool TryApplyRepurposedModCamera(UIMenuItem selectedItem)
        {
            if (!TryGetMainMenuModType(selectedItem, out VehicleMod modType) || !IsRepurposedCustomModSlot(modType))
            {
                return false;
            }

            string categoryName = GetNativeModCategoryName(modType);

            if (CategoryContains(categoryName, "rear diffuser", "rear splitter", "rear bumper"))
            {
                camera.MainCameraPosition = CameraPosition.RearBumper;
            }
            else if (CategoryContains(categoryName, "front splitter", "splitter", "front lip", "canard", "front bumper"))
            {
                camera.MainCameraPosition = CameraPosition.FrontBumper;
            }
            else if (CategoryContains(categoryName, "windshield", "windscreen", "wind screen", "windshield decal", "window banner", "sunstrip", "sun strip"))
            {
                camera.MainCameraPosition = CameraPosition.BikeWindshield;
            }
            else if (CategoryContains(categoryName, "grille", "grill"))
            {
                camera.MainCameraPosition = CameraPosition.Grille;
            }
            else if (CategoryContains(categoryName, "hood", "bonnet"))
            {
                HoodCamera(false);
            }
            else if (CategoryContains(categoryName, "trunk", "boot"))
            {
                veh.OpenDoor(VehicleDoorIndex.Trunk, false, false);
                camera.MainCameraPosition = CameraPosition.Trunk;
            }
            else if (CategoryContains(categoryName, "exhaust"))
            {
                camera.MainCameraPosition = CameraPosition.Exhaust;
            }
            else if (CategoryContains(categoryName, "side skirt", "skirt", "fender", "mudguard", "wheel arch", "widebody"))
            {
                camera.MainCameraPosition = CameraPosition.Wheels;
            }
            else if (CategoryContains(categoryName, "front plate"))
            {
                camera.MainCameraPosition = CameraPosition.FrontPlate;
            }
            else if (CategoryContains(categoryName, "plate"))
            {
                camera.MainCameraPosition = CameraPosition.BackPlate;
            }
            else if (CategoryContains(categoryName, "dashboard", "dash", "dial", "gauge", "cluster"))
            {
                veh.OpenDoor(VehicleDoorIndex.FrontLeftDoor, false, false);
                veh.OpenDoor(VehicleDoorIndex.FrontRightDoor, false, false);
                camera.MainCameraPosition = CameraPosition.Interior;
                camera.FocusInteriorComponent(InteriorCameraFocus.Dashboard);
            }
            else if (CategoryContains(categoryName, "steering"))
            {
                veh.OpenDoor(VehicleDoorIndex.FrontLeftDoor, false, false);
                veh.OpenDoor(VehicleDoorIndex.FrontRightDoor, false, false);
                camera.MainCameraPosition = CameraPosition.Interior;
                camera.FocusInteriorComponent(InteriorCameraFocus.SteeringWheel);
            }
            else if (CategoryContains(categoryName, "seat"))
            {
                veh.OpenDoor(VehicleDoorIndex.FrontLeftDoor, false, false);
                veh.OpenDoor(VehicleDoorIndex.FrontRightDoor, false, false);
                camera.MainCameraPosition = CameraPosition.Interior;
                camera.FocusInteriorComponent(InteriorCameraFocus.Seats);
            }
            else if (CategoryContains(categoryName, "ornament"))
            {
                veh.OpenDoor(VehicleDoorIndex.FrontLeftDoor, false, false);
                veh.OpenDoor(VehicleDoorIndex.FrontRightDoor, false, false);
                camera.MainCameraPosition = CameraPosition.Interior;
                camera.FocusInteriorComponent(InteriorCameraFocus.Ornaments);
            }
            else if (CategoryContains(categoryName, "door speaker"))
            {
                veh.OpenDoor(VehicleDoorIndex.FrontLeftDoor, false, false);
                veh.OpenDoor(VehicleDoorIndex.FrontRightDoor, false, false);
                camera.MainCameraPosition = CameraPosition.Interior;
                camera.FocusInteriorComponent(InteriorCameraFocus.DoorSpeaker);
            }
            else if (CategoryContains(categoryName, "speaker", "audio", "subwoofer"))
            {
                camera.MainCameraPosition = CameraPosition.Interior;
                camera.FocusInteriorComponent(InteriorCameraFocus.RearSpeakers);
            }
            else if (CategoryContains(categoryName, "interior", "trim", "shifter", "lever", "console"))
            {
                veh.OpenDoor(VehicleDoorIndex.FrontLeftDoor, false, false);
                veh.OpenDoor(VehicleDoorIndex.FrontRightDoor, false, false);
                camera.MainCameraPosition = CameraPosition.Interior;
            }
            else if (CategoryContains(categoryName, "engine", "air filter", "filter", "intake", "strut", "brace"))
            {
                ApplyEnginePreviewCamera(true);
            }
            else if (CategoryContains(categoryName, "tank"))
            {
                camera.MainCameraPosition = CameraPosition.Tank;
            }
            else if (CategoryContains(categoryName, "roof", "visor", "sunstrip", "sun strip"))
            {
                UpdateRoofCamera(selectedItem);
            }
            else if (CategoryContains(categoryName, "spoiler", "wing", "diffuser"))
            {
                camera.MainCameraPosition = CameraPosition.Spoiler;
            }
            else
            {
                camera.MainCameraPosition = CameraPosition.Car;
            }

            return true;
        }

        private static bool SupportsResprayAccentColor()
        {
            return veh != null
                && veh.Exists()
                && !bennysvehicle.Contains(veh.Model);
        }

        private static bool SupportsResprayTrimColor()
        {
            return veh != null
                && veh.Exists()
                && !bennysvehicle.Contains(veh.Model);
        }

        private static string GetLocalizedMenuText(string gxt, string fallback)
        {
            string localized = Game.GetLocalizedString(gxt);
            return string.IsNullOrWhiteSpace(localized) || localized.Equals("NULL", StringComparison.OrdinalIgnoreCase)
                ? fallback
                : localized;
        }

        private static int GetPrimaryLiveryCountSafely()
        {
            try
            {
                return veh == null || !veh.Exists() ? 0 : veh.GetPrimaryLiveryCount();
            }
            catch
            {
                return 0;
            }
        }

        private static string GetPrimaryLiveryNameSafely(int index, int count)
        {
            if (index < 0)
            {
                string stock = Game.GetLocalizedString("CMOD_ARM_0");
                return string.IsNullOrWhiteSpace(stock) || stock.Equals("NULL", StringComparison.OrdinalIgnoreCase)
                    ? "Stock"
                    : stock;
            }

            try
            {
                if (veh == null || !veh.Exists())
                {
                    return "Livery " + (index + 1).ToString();
                }

                if (veh.UsesModSlotLivery())
                {
                    string modName = GetLocalizedModName(index, count, VehicleMod.Livery);
                    if (!string.IsNullOrWhiteSpace(modName) && !modName.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                    {
                        return modName;
                    }
                }
                else
                {
                    string label = Function.Call<string>(Hash.GET_LIVERY_NAME, veh.Handle, index);
                    if (!string.IsNullOrWhiteSpace(label) && !label.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                    {
                        if (DoesGXTEntryExist(label))
                        {
                            string localized = Game.GetLocalizedString(label);
                            if (!string.IsNullOrWhiteSpace(localized) && !localized.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                            {
                                return localized;
                            }
                        }

                        return label;
                    }
                }
            }
            catch
            {
            }

            return "Livery " + (index + 1).ToString();
        }

        private static int GetLivery2CountSafely()
        {
            try
            {
                if (veh == null || !veh.Exists())
                {
                    return 0;
                }

                return Math.Max(0, veh.Livery2Count());
            }
            catch
            {
                return 0;
            }
        }

        private static string GetLivery2NameSafely(int index, int count)
        {
            if (veh != null && veh.Exists() && veh.Model == "tornado5" && index >= 0 && index < count)
            {
                if (count == TornadoCustomRoofNames.Length + 1)
                {
                    return index == 0 ? "Stock Roof" : TornadoCustomRoofNames[index - 1];
                }
                if (count == TornadoCustomRoofNames.Length)
                {
                    return TornadoCustomRoofNames[index];
                }
            }
            try
            {
                if (veh == null || !veh.Exists())
                {
                    return "Livery " + (index + 1).ToString();
                }

                string label = Function.Call<string>((Hash)0xB4C7A93837C91A1FUL, veh.Handle, index);
                if (!string.IsNullOrWhiteSpace(label) && !label.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                {
                    if (DoesGXTEntryExist(label))
                    {
                        string localized = Game.GetLocalizedString(label);
                        if (!string.IsNullOrWhiteSpace(localized) && !localized.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                        {
                            return localized;
                        }
                    }

                    return label;
                }
            }
            catch
            {
            }

            return "Roof Pattern " + (index + 1).ToString();
        }

        private static int GetPerformanceModPrice(VehicleMod modType, int index)
        {
            int[] prices;

            switch (modType)
            {
                case VehicleMod.Suspension:
                    prices = SuspensionPrices;
                    break;
                case VehicleMod.Engine:
                    prices = EnginePrices;
                    break;
                case VehicleMod.Armor:
                    prices = ArmorPrices;
                    break;
                case VehicleMod.Brakes:
                    prices = BrakePrices;
                    break;
                case VehicleMod.Transmission:
                    prices = TransmissionPrices;
                    break;
                default:
                    return GetIndexedModPrice(index, 2000);
            }

            int priceIndex = index + 1;
            if (priceIndex < 0)
            {
                return prices[0];
            }
            if (priceIndex < prices.Length)
            {
                return prices[priceIndex];
            }

            int highestTierIndex = prices.Length - 1;
            int priceIncrease = Math.Max(prices[highestTierIndex] - prices[highestTierIndex - 1],
                Math.Max(500, prices[highestTierIndex] / 5));
            long extendedPrice = (long)prices[highestTierIndex] + (long)(priceIndex - highestTierIndex) * priceIncrease;
            return (int)Math.Min(extendedPrice, int.MaxValue);
        }


        private static int GetTurboPrice()
        {
            const int baseTurboPrice = 2500;

            try
            {
                if (veh == null || !veh.Exists())
                {
                    return baseTurboPrice;
                }

                int modKitType = Function.Call<int>((Hash)0xFC058F5121E54C32UL, veh.Handle);
                switch (modKitType)
                {
                    case 3:
                        return 12500;
                    case 1:
                        return 8125;
                    case 2:
                        return 6250;
                    case 0:
                    default:
                        return baseTurboPrice;
                }
            }
            catch
            {
                return baseTurboPrice;
            }
        }

        private static int GetPurchasePrice(UIMenuItem item)
        {
            if (item == null || item.Tag == null)
            {
                return 0;
            }

            if (item.Tag is ModClass mod)
            {
                return mod.Price;
            }
            if (item.Tag is ToggleModClass toggleMod)
            {
                return toggleMod.Price;
            }
            if (item.Tag is RGBModClass rgbMod)
            {
                return rgbMod.Price;
            }
            if (item.Tag is ArenaWarVehicle arenaVehicle)
            {
                return arenaVehicle.Price;
            }
            if (item.Tag is int price)
            {
                return price;
            }

            return 0;
        }

        private static bool CanAffordPurchase(int price)
        {
            if (price <= 0 || Game.Player.Money >= price)
            {
                return true;
            }

            DisplayInsufficientFundsNotification();
            return false;
        }

        private static void DisplayInsufficientFundsNotification()
        {
            string sender;
            string icon;

            switch ((uint)Game.Player.Character.Model.Hash)
            {
                case (uint)PedHash.Franklin:
                    sender = Game.GetLocalizedString("EMSTR_55");
                    icon = "CHAR_BANK_FLEECA";
                    break;
                case (uint)PedHash.Trevor:
                    sender = Game.GetLocalizedString("EMSTR_58");
                    icon = "CHAR_BANK_BOL";
                    break;
                default:
                    sender = Game.GetLocalizedString("EMSTR_52");
                    icon = "CHAR_BANK_MAZE";
                    break;
            }

            Function.Call(Hash.BEGIN_TEXT_COMMAND_THEFEED_POST, "STRING");
            Function.Call(Hash.ADD_TEXT_COMPONENT_SUBSTRING_PLAYER_NAME, Game.GetLocalizedString("PI_BIK_HX8"));
            Function.Call(Hash.END_TEXT_COMMAND_THEFEED_POST_MESSAGETEXT, icon, icon, true, 7, sender, string.Empty);
            Function.Call(Hash.END_TEXT_COMMAND_THEFEED_POST_TICKER, false, true);
        }

        public static void RefreshMenus()
        {
            ClearPerformanceStatsPreview();
            List<VehicleColor> chameleonColors = GetAvailableChameleonColors();
            ResolveMotorcycleSpecialCategories();
            _roofSlotIsFrontPlate = IsFrontPlateRoofSlot();

            if (arenavehicle.Contains(veh.Model))
            {
                RefreshBodyworkArenaMenu();
                RefreshWeaponMenu();
            }
            else
            {
                RefreshBodyworkMenu();
            }
            if (arenawar.Contains(veh.Model))
            {
                RefreshArenaWarMenu();
            }
            else
            {
                mUpgradeAW.MenuItems.Clear();
            }
            RefreshModMenuFor(ref mAerials, ref iAerials, VehicleMod.Aerials);
            RefreshModMenuFor(ref mTrim, ref iTrim, VehicleMod.Trim);
            RefreshModMenuFor(ref mWindow, ref iWindows, VehicleMod.Windows);
            RefreshModMenuFor(ref mAdditionalBodywork, ref iAdditionalBodywork, (VehicleMod)47);
            RefreshModMenuFor(ref mArchCover, ref iArchCover, VehicleMod.ArchCover);
            RefreshEngineMenu();
            RefreshPerformanceMenuFor(ref mEngine, ref iEngine, VehicleMod.Engine, "CMOD_ENG_");
            RefreshNitroMenu();
            RefreshModMenuFor(ref mEngineBlock, ref iEngineBlock, VehicleMod.EngineBlock);
            RefreshModMenuFor(ref mAirFilter, ref iAirFilter, VehicleMod.AirFilter);
            RefreshModMenuFor(ref mStruts, ref iStruts, VehicleMod.Struts);
            RefreshModMenuFor(ref mColumnShifterLevers, ref iColumnShifterLevers, VehicleMod.ColumnShifterLevers);
            RefreshModMenuFor(ref mDashboard, ref iDashboard, VehicleMod.Dashboard);
            RefreshEnumModMenuFor(ref mLightsColor, ref iLightsColor, EnumTypes.VehicleColorDashboard);
            RefreshModMenuFor(ref mDialDesign, ref iDialDesign, VehicleMod.DialDesign);
            RefreshModMenuFor(ref mOrnaments, ref iOrnaments, VehicleMod.Ornaments);
            RefreshModMenuFor(ref mSeats, ref iSeats, VehicleMod.Seats);
            RefreshModMenuFor(ref mSteeringWheels, ref iSteeringWheels, VehicleMod.SteeringWheels);
            RefreshModMenuFor(ref mTrimDesign, ref iTrimDesign, VehicleMod.TrimDesign);
            RefreshEnumModMenuFor(ref mTrimColor, ref iTrimColor, EnumTypes.VehicleColorTrim);
            RefreshModMenuFor(ref mDoor, ref iDoor, VehicleMod.DoorSpeakers);
            RefreshBumperMenu();
            RefreshModMenuFor(ref mFBumper, ref iFBumper, VehicleMod.FrontBumper);
            RefreshModMenuFor(ref mRBumper, ref iRBumper, VehicleMod.RearBumper);
            RefreshModMenuFor(ref mSSkirt, ref iSideSkirt, VehicleMod.SideSkirt);
            RefreshWheelsMenu();
            RefreshWheelTypeMenu();
            RefreshMotorcycleWheelPositionMenu();
            if (veh.ClassType == VehicleClass.Motorcycles)
            {
                veh.SetWheelType(_motorcycleWheelType);
                RefreshMotorcycleWheelModMenuFor(ref mMotorcycleFrontWheel, VehicleMod.FrontWheel);
                RefreshMotorcycleWheelModMenuFor(ref mMotorcycleRearWheel, VehicleMod.RearWheel);
            }

            RefreshWheelRimMenu(ref gmBikeWheels, ref mSBikeWheels, ref mCBikeWheels, ref iSBikeWheels, ref iCBikeWheels);
            RefreshBikeWheelsModMenuFor(ref mSBikeWheels, ref iSBikeWheels, VehicleMod.RearWheel, false);
            RefreshBikeWheelsModMenuFor(ref mCBikeWheels, ref iCBikeWheels, VehicleMod.RearWheel, true);

            RefreshWheelRimMenu(ref gmHighEnd, ref mSHighEnd, ref mCHighEnd, ref iSHighEnd, ref iCHighEnd);
            RefreshStockWheelsModMenuFor(ref mSHighEnd, ref iSHighEnd, VehicleMod.FrontWheel);
            RefreshChromeWheelsModMenuFor(ref mCHighEnd, ref iCHighEnd, VehicleMod.FrontWheel);
            RefreshWheelRimMenu(ref gmLowrider, ref mSLowrider, ref mCLowrider, ref iSLowrider, ref iCLowrider);
            RefreshStockWheelsModMenuFor(ref mSLowrider, ref iSLowrider, VehicleMod.FrontWheel);
            RefreshChromeWheelsModMenuFor(ref mCLowrider, ref iCLowrider, VehicleMod.FrontWheel);
            RefreshWheelRimMenu(ref gmMuscle, ref mSMuscle, ref mCMuscle, ref iSMuscle, ref iCMuscle);
            RefreshStockWheelsModMenuFor(ref mSMuscle, ref iSMuscle, VehicleMod.FrontWheel);
            RefreshChromeWheelsModMenuFor(ref mCMuscle, ref iCMuscle, VehicleMod.FrontWheel);
            RefreshWheelRimMenu(ref gmOffroad, ref mSOffroad, ref mCOffroad, ref iSOffroad, ref iCOffroad);
            RefreshStockWheelsModMenuFor(ref mSOffroad, ref iSOffroad, VehicleMod.FrontWheel);
            RefreshChromeWheelsModMenuFor(ref mCOffroad, ref iCOffroad, VehicleMod.FrontWheel);
            RefreshWheelRimMenu(ref gmSport, ref mSSport, ref mCSport, ref iSSport, ref iCSport);
            RefreshStockWheelsModMenuFor(ref mSSport, ref iSSport, VehicleMod.FrontWheel);
            RefreshChromeWheelsModMenuFor(ref mCSport, ref iCSport, VehicleMod.FrontWheel);
            RefreshWheelRimMenu(ref gmSUV, ref mSSUV, ref mCSUV, ref iSSUV, ref iCSUV);
            RefreshStockWheelsModMenuFor(ref mSSUV, ref iSSUV, VehicleMod.FrontWheel);
            RefreshChromeWheelsModMenuFor(ref mCSUV, ref iCSUV, VehicleMod.FrontWheel);
            RefreshWheelRimMenu(ref gmTuner, ref mSTuner, ref mCTuner, ref iSTuner, ref iCTuner);
            RefreshStockWheelsModMenuFor(ref mSTuner, ref iSTuner, VehicleMod.FrontWheel);
            RefreshChromeWheelsModMenuFor(ref mCTuner, ref iCTuner, VehicleMod.FrontWheel);
            RefreshLowriderDLCWheelsModMenuFor(ref mBennysOriginals, ref iBennys, VehicleMod.FrontWheel);
            RefreshLowriderDLCWheelsModMenuFor(ref mBespoke, ref iBespoke, VehicleMod.FrontWheel);
            RefreshLowriderDLCWheelsModMenuFor(ref mRacing, ref iRacing, VehicleMod.FrontWheel);
            RefreshLowriderDLCWheelsModMenuFor(ref mStreet, ref iStreet, VehicleMod.FrontWheel);
            RefreshLowriderDLCWheelsModMenuFor(ref mTrack, ref iTrack, VehicleMod.FrontWheel);
            RefreshEnumModMenuFor(ref mRimColor, ref iRimColor, EnumTypes.VehicleColorRim);
            RefreshTiresGroupMenu();
            RefreshTireEnhancementsMenu();
            RefreshTyresMenu();
            RefreshRGBColorMenuFor(ref mTireSmoke, ref iTireSmoke, "Smoke");
            RefreshPlateMenu();
            RefreshModMenuFor(ref mPlateHolder, ref iPlateHolder, VehicleMod.PlateHolder);
            RefreshModMenuFor(ref mVanityPlates, ref iVanityPlates, VehicleMod.VanityPlates);
            RefreshEnumModMenuFor(ref mNumberPlate, ref iNumberPlate, EnumTypes.NumberPlateType);
            RefreshLightsMenu();
            RefreshModMenuForHeadlightsColor(ref mHeadlights, ref iHeadlights);
            RefreshNeonKitsMenu();
            RefreshNeonMenu();
            RefreshRGBColorMenuFor(ref mNeonColor, ref iNeonColor, "Neon");
            RefreshResprayMenu();
            RefreshRGBColorMenuFor(ref mCustomPrimaryColor, ref iCustomPrimaryColor, "Primary");
            RefreshRGBColorMenuFor(ref mCustomSecondaryColor, ref iCustomSecondaryColor, "Secondary");
            RefreshPrimaryColorMenu();
            RefreshColorMenuFor(ref mPrimaryChromeColor, ref iPrimaryChromeColor, ChromeColor, "Primary");
            RefreshColorMenuFor(ref mPrimaryClassicColor, ref iPrimaryClassicColor, ClassicColor, "Primary");
            RefreshColorMenuFor(ref mPrimaryUtilityColor, ref iPrimaryUtilityColor, UtilityColor, "Primary");
            RefreshColorMenuFor(ref mPrimaryWornColor, ref iPrimaryWornColor, WornColor, "Primary");
            RefreshColorMenuFor(ref mPrimarySpecialSolidColor, ref iPrimarySpecialSolidColor, SpecialSolidColor, "Primary");
            RefreshColorMenuFor(ref mPrimaryMetallicColor, ref iPrimaryMetallicColor, MetallicColor, "Primary");
            RefreshColorMenuFor(ref mPrimaryMetalsColor, ref iPrimaryMetalsColor, MetalColor, "Primary");
            RefreshColorMenuFor(ref mPrimaryMatteColor, ref iPrimaryMatteColor, MatteColor, "Primary");
            RefreshColorMenuFor(ref mPrimaryPearlescentColor, ref iPrimaryPearlescentColor, PearlescentColor, "Pearlescent");
            if (chameleonColors != null)
            {
                RefreshColorMenuFor(ref mPrimaryChameleonColor, ref iPrimaryChameleonColor, chameleonColors, "Primary");
            }
            else
            {
                mPrimaryChameleonColor.MenuItems.Clear();
            }
            RefreshSecondaryColorMenu();
            RefreshColorMenuFor(ref mSecondaryChromeColor, ref iSecondaryChromeColor, ChromeColor, "Secondary");
            RefreshColorMenuFor(ref mSecondaryClassicColor, ref iSecondaryClassicColor, ClassicColor, "Secondary");
            RefreshColorMenuFor(ref mSecondaryUtilityColor, ref iSecondaryUtilityColor, UtilityColor, "Secondary");
            RefreshColorMenuFor(ref mSecondaryWornColor, ref iSecondaryWornColor, WornColor, "Secondary");
            RefreshColorMenuFor(ref mSecondarySpecialSolidColor, ref iSecondarySpecialSolidColor, SpecialSolidColor, "Secondary");
            RefreshColorMenuFor(ref mSecondaryMetallicColor, ref iSecondaryMetallicColor, MetallicColor, "Secondary");
            RefreshColorMenuFor(ref mSecondaryMetalsColor, ref iSecondaryMetalsColor, MetalColor, "Secondary");
            RefreshColorMenuFor(ref mSecondaryMatteColor, ref iSecondaryMatteColor, MatteColor, "Secondary");
            if (chameleonColors != null)
            {
                RefreshColorMenuFor(ref mSecondaryChameleonColor, ref iSecondaryChameleonColor, chameleonColors, "Secondary");
            }
            else
            {
                mSecondaryChameleonColor.MenuItems.Clear();
            }
            RefreshModMenuFor(ref mExhaust, ref iExhaust, VehicleMod.Exhaust);
            RefreshModMenuFor(ref mFender, ref iFender, VehicleMod.Fender);
            RefreshModMenuFor(ref mRFender, ref iRFender, VehicleMod.RightFender);
            RefreshModMenuFor(ref mFrame, ref iFrame, VehicleMod.Frame);
            RefreshModMenuFor(ref mGrille, ref iGrille, VehicleMod.Grille);
            RefreshModMenuFor(ref mHood, ref iHood, VehicleMod.Hood);
            RefreshHornMenus();
            RefreshModMenuFor(ref mHydraulics, ref iHydraulics, VehicleMod.Hydraulics);
            RefreshModMenuFor(ref mLivery, ref iLivery, VehicleMod.Livery);
            RefreshModMenuForLivery2(ref mTornadoC, ref iTornadoC);
            RefreshModMenuFor(ref mPlaques, ref iPlaques, VehicleMod.Plaques);
            RefreshModMenuFor(ref mRoof, ref iRoof, VehicleMod.Roof);
            if (_roofSlotIsFrontPlate)
            {
                mRoof.NativeMenu.Name = "Front Plates";
            }
            RefreshModMenuFor(ref mSpeakers, ref iSpeaker, VehicleMod.Speakers);
            RefreshModMenuFor(ref mSpoilers, ref iSpoilers, VehicleMod.Spoilers);
            RefreshModMenuFor(ref mTank, ref iTank, VehicleMod.Tank);
            RefreshModMenuFor(ref mTrunk, ref iTrunk, VehicleMod.Trunk);
            RefreshModMenuFor(ref mTurbo, ref iTurbo, VehicleToggleMod.Turbo);
            RefreshPerformanceMenuFor(ref mSuspension, ref iSuspension, VehicleMod.Suspension, "CMOD_SUS_");
            RefreshPerformanceMenuFor(ref mArmor, ref iArmor, VehicleMod.Armor, "CMOD_ARM_");
            RefreshPerformanceMenuFor(ref mBrakes, ref iBrakes, VehicleMod.Brakes, "CMOD_BRA_");
            RefreshPerformanceMenuFor(ref mTransmission, ref iTransmission, VehicleMod.Transmission, "CMOD_GBX_");
            RefreshEnumModMenuFor(ref mTint, ref iTint, EnumTypes.VehicleWindowTint);
            // Motorcycles
            RefreshModMenuFor(ref mShifter, ref iShifter, VehicleMod.Fender);
            RefreshModMenuFor(ref mFMudguard, ref iFMudguard, VehicleMod.FrontBumper);
            RefreshModMenuFor(ref mBSeat, ref iBSeat, VehicleMod.Hood);
            RefreshModMenuFor(ref mOilTank, ref iOilTank, VehicleMod.Grille);
            RefreshModMenuFor(ref mRMudguard, ref iRMudguard, VehicleMod.RearBumper);
            if (veh.ClassType == VehicleClass.Motorcycles)
            {
                mFuelTank.MenuItems.Clear();
                if (_motorcycleFuelTankModType.HasValue)
                {
                    VehicleMod fuelTankModType = _motorcycleFuelTankModType.Value;
                    RefreshModMenuFor(ref mFuelTank, ref iFuelTank, fuelTankModType);
                }
            }
            else
            {
                RefreshModMenuFor(ref mFuelTank, ref iFuelTank, VehicleMod.Roof);
            }
            RefreshModMenuFor(ref mBeltDriveCovers, ref iBeltDriveCovers, VehicleMod.Spoilers);
            RefreshModMenuFor(ref mBEngineBlock, ref iBEngineBlock, VehicleMod.Frame);
            RefreshModMenuFor(ref mBAirFilter, ref iBAirFilter, VehicleMod.SideSkirt);
            RefreshModMenuFor(ref mBTank, ref iBTank, VehicleMod.Tank);
            RefreshMotorcycleSpecialCategoryMenus();
            RefreshInteriorMenu();
            RefreshMainMenu();
        }

        private static void AddEngineItemsToMainMenu(bool motorcycle)
        {
            bool hasEngineUpgrade = veh.GetModCount(VehicleMod.Engine) != 0;
            bool hasNitro = veh.CanInstallNitroMod();
            bool hasBennysEngineOptions = motorcycle
                ? (veh.GetModCount(VehicleMod.Frame) != 0 && !IsPromotedMotorcycleSlot(VehicleMod.Frame))
                    || (veh.GetModCount(VehicleMod.SideSkirt) != 0 && !IsPromotedMotorcycleSlot(VehicleMod.SideSkirt))
                : HasGroupedModSlot(VehicleMod.EngineBlock) || HasGroupedModSlot(VehicleMod.AirFilter) || HasGroupedModSlot(VehicleMod.Struts);

            if (!hasEngineUpgrade && !hasNitro && !hasBennysEngineOptions)
            {
                return;
            }

            if (bennysvehicle.Contains(veh.Model))
            {
                giEngine = new UIMenuItem(LocalizedModGroupName(GroupName.Engine), Game.GetLocalizedString("CMOD_SMOD_2_D"));
                MainMenu.AddItem(giEngine);
                MainMenu.BindMenuToItem(gmEngine, giEngine);
                return;
            }

            if (hasEngineUpgrade)
            {
                giEngine = new UIMenuItem(LocalizedModGroupName(GroupName.Engine), Game.GetLocalizedString("CMOD_SMOD_2_D"));
                MainMenu.AddItem(giEngine);
                MainMenu.BindMenuToItem(mEngine, giEngine);
            }

            if (motorcycle)
            {
                if (veh.GetModCount(VehicleMod.Frame) != 0 && !IsPromotedMotorcycleSlot(VehicleMod.Frame))
                {
                    giBEngineBlock = new UIMenuItem(LocalizedModTypeName(VehicleMod.Frame), Game.GetLocalizedString("SMOD_ENGINE_1"));
                    MainMenu.AddItem(giBEngineBlock);
                    MainMenu.BindMenuToItem(mBEngineBlock, giBEngineBlock);
                }
                if (veh.GetModCount(VehicleMod.SideSkirt) != 0 && !IsPromotedMotorcycleSlot(VehicleMod.SideSkirt))
                {
                    giBAirFilter = new UIMenuItem(LocalizedModTypeName(VehicleMod.SideSkirt), Game.GetLocalizedString("CMOD_SMOD_2_D"));
                    MainMenu.AddItem(giBAirFilter);
                    MainMenu.BindMenuToItem(mBAirFilter, giBAirFilter);
                }
            }
            else
            {
                if (HasGroupedModSlot(VehicleMod.EngineBlock))
                {
                    iEngineBlock = new UIMenuItem(LocalizedModTypeName(VehicleMod.EngineBlock), Game.GetLocalizedString("SMOD_ENGINE_1"));
                    MainMenu.AddItem(iEngineBlock);
                    MainMenu.BindMenuToItem(mEngineBlock, iEngineBlock);
                }
                if (HasGroupedModSlot(VehicleMod.AirFilter))
                {
                    giAirfilter = new UIMenuItem(LocalizedModTypeName(VehicleMod.AirFilter), Game.GetLocalizedString("SMOD_ENGINE_2"));
                    MainMenu.AddItem(giAirfilter);
                    MainMenu.BindMenuToItem(mAirFilter, giAirfilter);
                }
                if (HasGroupedModSlot(VehicleMod.Struts))
                {
                    giStruts = new UIMenuItem(LocalizedModTypeName(VehicleMod.Struts), Game.GetLocalizedString("SMOD_ENGINE_3b"));
                    MainMenu.AddItem(giStruts);
                    MainMenu.BindMenuToItem(mStruts, giStruts);
                }
            }

            if (hasNitro)
            {
                iNitro = new UIMenuItem(Game.GetLocalizedString("CMM_MOD_NJBOS"), Game.GetLocalizedString("SMOD_ENGINE_2"));
                MainMenu.AddItem(iNitro);
                MainMenu.BindMenuToItem(mNitro, iNitro);
            }
        }

        private static void MoveMainMenuItemToEnd(UIMenuItem item)
        {
            if (item != null && MainMenu.MenuItems.Remove(item))
            {
                MainMenu.AddItem(item);
            }
        }

        private static void AddSpecialUpgradesToMainMenu()
        {
            gmSpecialUpgrades.MenuItems.Clear();

            if (lowriders.Contains(veh.Model))
            {
                iUpgrade = new UIMenuItem("Benny's Performance Upgrades", Game.GetLocalizedString("CMOD_MOD_100_D"));
                iUpgrade.SetRightLabel("$" + veh.Model.GetUpgradePrice());
                iUpgrade.Tag = Convert.ToInt32(veh.Model.GetUpgradePrice());
                gmSpecialUpgrades.AddItem(iUpgrade);
            }
            if (TryGetLowriderBaseModel(veh.Model, out Model baseModel))
            {
                iRemoveUpgrade = new UIMenuItem("Remove Benny's Performance Upgrade", "Restore the original vehicle model.");
                iRemoveUpgrade.SetRightLabel("$0");
                iRemoveUpgrade.Tag = baseModel;
                gmSpecialUpgrades.AddItem(iRemoveUpgrade);
            }
            if (veh.DisplayName.IsUpgradeModExist())
            {
                Tuple<string, int> upgrade = veh.DisplayName.GetUpgradeModVehicleInfo();
                iUpgradeMod = new UIMenuItem("Benny's Performance Upgrades", Game.GetLocalizedString("CMOD_MOD_100_D"));
                iUpgradeMod.SetRightLabel("$" + upgrade.Item2);
                iUpgradeMod.Tag = upgrade.Item2;
                gmSpecialUpgrades.AddItem(iUpgradeMod);
            }
            if (arenawar.Contains(veh.Model) && mUpgradeAW.MenuItems.Count > 0)
            {
                iUpgradeAW = new UIMenuItem("Arena Performance", "Convert this vehicle for Arena War.");
                gmSpecialUpgrades.AddItem(iUpgradeAW);
                gmSpecialUpgrades.BindMenuToItem(mUpgradeAW, iUpgradeAW);

                UIMenuItem firstArenaUpgrade = mUpgradeAW.MenuItems.First();
                arenaVehImage = ((ArenaWarVehicle)firstArenaUpgrade.Tag).Image;
            }

            if (gmSpecialUpgrades.MenuItems.Count == 0)
            {
                return;
            }

            giSpecialUpgrades = new UIMenuItem("Special Upgrades", "Benny's and Arena performance conversions.");
            MainMenu.AddItem(giSpecialUpgrades);
            MainMenu.BindMenuToItem(gmSpecialUpgrades, giSpecialUpgrades);
            gmSpecialUpgrades.RefreshIndex();
        }

        private static void ApplyMainMenuCategoryOrder()
        {
            MoveMainMenuItemToEnd(iArmor);
            MoveMainMenuItemToEnd(giBodywork);
            MoveMainMenuItemToEnd(giBodyworkArena);
            MoveMainMenuItemToEnd(iArchCover);
            MoveMainMenuItemToEnd(iAerials);
            MoveMainMenuItemToEnd(iTrim);
            MoveMainMenuItemToEnd(iWindows);
            MoveMainMenuItemToEnd(giBackrests);
            MoveMainMenuItemToEnd(giFMudguard);
            MoveMainMenuItemToEnd(giRMudguard);
            MoveMainMenuItemToEnd(giMotorcycleSeats);
            MoveMainMenuItemToEnd(giSaddleBags);
            MoveMainMenuItemToEnd(giWindshields);
            MoveMainMenuItemToEnd(giBumper);
            MoveMainMenuItemToEnd(giEngine);
            MoveMainMenuItemToEnd(iEngineBlock);
            MoveMainMenuItemToEnd(giBEngineBlock);
            MoveMainMenuItemToEnd(giAirfilter);
            MoveMainMenuItemToEnd(giBAirFilter);
            MoveMainMenuItemToEnd(giStruts);
            MoveMainMenuItemToEnd(iNitro);
            MoveMainMenuItemToEnd(giExhaust);
            MoveMainMenuItemToEnd(iFender);
            MoveMainMenuItemToEnd(iRFender);
            MoveMainMenuItemToEnd(iFrame);
            MoveMainMenuItemToEnd(giGrille);
            MoveMainMenuItemToEnd(giHood);
            MoveMainMenuItemToEnd(iHorn);
            MoveMainMenuItemToEnd(giHydraulics);
            MoveMainMenuItemToEnd(giInterior);
            MoveMainMenuItemToEnd(iColumnShifterLevers);
            MoveMainMenuItemToEnd(iDashboard);
            MoveMainMenuItemToEnd(iDialDesign);
            MoveMainMenuItemToEnd(iOrnaments);
            MoveMainMenuItemToEnd(iSeats);
            MoveMainMenuItemToEnd(iSteeringWheels);
            MoveMainMenuItemToEnd(iTrimDesign);
            MoveMainMenuItemToEnd(giDoor);
            MoveMainMenuItemToEnd(iSpeaker);
            MoveMainMenuItemToEnd(giPlaques);
            MoveMainMenuItemToEnd(giLights);
            MoveMainMenuItemToEnd(iLivery);
            MoveMainMenuItemToEnd(iTornadoC);
            MoveMainMenuItemToEnd(giPlate);
            MoveMainMenuItemToEnd(giNumberPlate);
            MoveMainMenuItemToEnd(giPlateHolder);
            MoveMainMenuItemToEnd(giVanityPlate);
            MoveMainMenuItemToEnd(giRespray);
            MoveMainMenuItemToEnd(giBrakes);
            MoveMainMenuItemToEnd(iRoof);
            MoveMainMenuItemToEnd(giTank);
            MoveMainMenuItemToEnd(giSSkirt);
            MoveMainMenuItemToEnd(giSpoilers);
            MoveMainMenuItemToEnd(iSuspension);
            MoveMainMenuItemToEnd(iTransmission);
            MoveMainMenuItemToEnd(giTrunk);
            MoveMainMenuItemToEnd(iAdditionalBodywork);
            MoveMainMenuItemToEnd(iTurbo);
            MoveMainMenuItemToEnd(giWheels);
            MoveMainMenuItemToEnd(iTint);
        }

        public static void RefreshMainMenu()
        {
            try
            {
                MainMenu.MenuItems.Clear();

                if (veh.HasDamageDecals && !isRepairing)
                {
                    iRepair = new UIMenuItem(LocalizedModGroupName(GroupName.Repair), Game.GetLocalizedString("CMOD_MOD_0_D"));
                    {
                        var __with1 = iRepair;
                        __with1.SetRightLabel("$" + veh.GetRepairPrice());
                        __with1.Tag = veh.GetRepairPrice();
                    }
                    MainMenu.AddItem(iRepair);
                    MainMenu.RefreshIndex();
                    PlaySpeech("SHOP_SELL_REPAIR");
                }
                else if (veh.ClassType == VehicleClass.Motorcycles || veh.Model.ToString().Equals("blazer4", StringComparison.OrdinalIgnoreCase))
                {
                    AddSpecialUpgradesToMainMenu();

                    if (arenavehicle.Contains(veh.Model))
                    {
                        // Groups
                        if ((veh.GetModCount(VehicleMod.ArchCover) != 0 || veh.GetModCount(VehicleMod.RightFender) != 0 || veh.GetModCount(VehicleMod.Tank) != 0 || veh.GetModCount(VehicleMod.Roof) != 0))
                        {
                            giWeapon = new UIMenuItem(LocalizedModGroupName(GroupName.Weapons), Game.GetLocalizedString("CMOD_WEAPO_D"));
                            MainMenu.AddItem(giWeapon);
                            MainMenu.BindMenuToItem(gmWeapon, giWeapon);
                        }
                        if ((veh.GetModCount(VehicleMod.Plaques) != 0 || veh.GetModCount(VehicleMod.Frame) != 0 || veh.GetModCount(VehicleMod.Aerials) != 0 || veh.GetModCount(VehicleMod.Trim) != 0 || veh.GetModCount(VehicleMod.VanityPlates) != 0 || veh.GetModCount(VehicleMod.Ornaments) != 0))
                        {
                            giBodyworkArena = new UIMenuItem(LocalizedModGroupName(GroupName.Bodyworks), Game.GetLocalizedString("IE_BO_DT1"));
                            MainMenu.AddItem(giBodyworkArena);
                            MainMenu.BindMenuToItem(gmBodyworkArena, giBodyworkArena);
                        }
                        if ((veh.GetModCount(VehicleMod.Engine) != 0 || veh.GetModCount(VehicleMod.EngineBlock) != 0))
                        {
                            giEngine = new UIMenuItem(LocalizedModGroupName(GroupName.Engine), Game.GetLocalizedString("CMOD_SMOD_2_D"));
                            MainMenu.AddItem(giEngine);
                            MainMenu.BindMenuToItem(gmEngine, giEngine);
                        }

                        // Single Item
                        if (veh.GetModCount(VehicleMod.AirFilter) != 0)
                        {
                            giAirfilter = new UIMenuItem(LocalizedModTypeName(VehicleMod.AirFilter), Game.GetLocalizedString("SMOD_ENGINE_2"));
                            MainMenu.AddItem(giAirfilter);
                            MainMenu.BindMenuToItem(mAirFilter, giAirfilter);
                        }
                        if (veh.GetModCount(VehicleMod.Struts) != 0)
                        {
                            giStruts = new UIMenuItem(LocalizedModTypeName(VehicleMod.Struts), Game.GetLocalizedString("SMOD_ENGINE_3b"));
                            MainMenu.AddItem(giStruts);
                            MainMenu.BindMenuToItem(mStruts, giStruts);
                        }
                        if (veh.GetModCount(VehicleMod.PlateHolder) != 0)
                        {
                            giPlateHolder = new UIMenuItem(LocalizedModTypeName(VehicleMod.PlateHolder), Game.GetLocalizedString("CMOD_MOD_49_D"));
                            MainMenu.AddItem(giPlateHolder);
                            MainMenu.BindMenuToItem(mPlateHolder, giPlateHolder);
                        }
                        if (veh.GetModCount(VehicleMod.Speakers) != 0)
                        {
                            iSpeaker = new UIMenuItem(LocalizedModTypeName(VehicleMod.Speakers), Game.GetLocalizedString("CMOD_MOD_58_D"));
                            MainMenu.AddItem(iSpeaker);
                            MainMenu.BindMenuToItem(mSpeakers, iSpeaker);
                        }
                        giNumberPlate = new UIMenuItem(LocalizedModGroupName(GroupName.License), Game.GetLocalizedString("CMOD_MOD_18_D"));
                        MainMenu.AddItem(giNumberPlate);
                        MainMenu.BindMenuToItem(mNumberPlate, giNumberPlate);
                    }
                    else
                    {
                        // Groups
                        bool hasBodywork = veh.ClassType == VehicleClass.Motorcycles
                            ? HasMotorcycleBodyworkItems()
                            : (veh.GetModCount(VehicleMod.Fender) != 0 || veh.GetModCount(VehicleMod.FrontBumper) != 0 || veh.GetModCount(VehicleMod.Hood) != 0 || veh.GetModCount(VehicleMod.Grille) != 0 || veh.GetModCount(VehicleMod.RearBumper) != 0 || veh.GetModCount(VehicleMod.Roof) != 0 || veh.GetModCount(VehicleMod.Spoilers) != 0);

                        if (hasBodywork)
                        {
                            giBodywork = new UIMenuItem(LocalizedModGroupName(GroupName.Bodyworks), Game.GetLocalizedString("IE_BO_DT1"));
                            MainMenu.AddItem(giBodywork);
                            MainMenu.BindMenuToItem(gmBodywork, giBodywork);
                        }

                        AddEngineItemsToMainMenu(true);
                        AddMotorcycleSpecialCategoriesToMainMenu();

                        giPlate = new UIMenuItem(LocalizedModGroupName(GroupName.Plate), Game.GetLocalizedString("CMOD_MOD_18_D"));
                        MainMenu.AddItem(giPlate);
                        MainMenu.BindMenuToItem(gmPlate, giPlate);
                    }

                    giWheels = new UIMenuItem(LocalizedModGroupName(GroupName.Wheels), Game.GetLocalizedString("CMOD_MOD_60_D"));
                    MainMenu.AddItem(giWheels);
                    MainMenu.BindMenuToItem(gmWheels, giWheels);
                    giLights = new UIMenuItem(LocalizedModGroupName(GroupName.Lights), Game.GetLocalizedString("CMOD_MOD_15_D"));
                    MainMenu.AddItem(giLights);
                    MainMenu.BindMenuToItem(gmLights, giLights);
                    giRespray = new UIMenuItem(LocalizedModGroupName(GroupName.Respray), Game.GetLocalizedString("CMOD_MOD_6_D"));
                    MainMenu.AddItem(giRespray);
                    MainMenu.BindMenuToItem(gmRespray, giRespray);

                    // Single Item
                    if (veh.GetModCount(VehicleMod.Armor) != 0)
                    {
                        iArmor = new UIMenuItem(LocalizedModTypeName(VehicleMod.Armor), Game.GetLocalizedString("CMOD_MOD_1_D"));
                        MainMenu.AddItem(iArmor);
                        MainMenu.BindMenuToItem(mArmor, iArmor);
                    }
                    if (veh.GetModCount(VehicleMod.Brakes) != 0)
                    {
                        giBrakes = new UIMenuItem(LocalizedModTypeName(VehicleMod.Brakes), Game.GetLocalizedString("CMOD_MOD_3_D"));
                        MainMenu.AddItem(giBrakes);
                        MainMenu.BindMenuToItem(mBrakes, giBrakes);
                    }
                    if (veh.GetModCount(VehicleMod.Exhaust) != 0)
                    {
                        giExhaust = new UIMenuItem(LocalizedModTypeName(VehicleMod.Exhaust), Game.GetLocalizedString("CMOD_MOD_16_D"));
                        MainMenu.AddItem(giExhaust);
                        MainMenu.BindMenuToItem(mExhaust, giExhaust);
                    }
                    if (veh.GetModCount(VehicleMod.Horns) != 0)
                    {
                        iHorn = new UIMenuItem(LocalizedModTypeName(VehicleMod.Horns), Game.GetLocalizedString("CMOD_MOD_14_D"));
                        MainMenu.AddItem(iHorn);
                        MainMenu.BindMenuToItem(mHorn, iHorn);
                    }
                    if (veh.GetModCount(VehicleMod.Hydraulics) != 0)
                    {
                        giHydraulics = new UIMenuItem(GetModCategoryName(VehicleMod.Hydraulics), Game.GetLocalizedString("CMOD_SMOD_5_D"));
                        MainMenu.AddItem(giHydraulics);
                        MainMenu.BindMenuToItem(mHydraulics, giHydraulics);
                    }
                    if (GetPrimaryLiveryCountSafely() != 0)
                    {
                        iLivery = new UIMenuItem(GetModCategoryName(VehicleMod.Livery), Game.GetLocalizedString("CMOD_SMOD_6_D"));
                        MainMenu.AddItem(iLivery);
                        MainMenu.BindMenuToItem(mLivery, iLivery);
                    }
                    if (GetLivery2CountSafely() != 0)
                    {
                        iTornadoC = new UIMenuItem("Roof", Game.GetLocalizedString("CMOD_MOD_73_D"));
                        MainMenu.AddItem(iTornadoC);
                        MainMenu.BindMenuToItem(mTornadoC, iTornadoC);
                    }
                    if (veh.GetModCount(VehicleMod.Plaques) != 0)
                    {
                        giPlaques = new UIMenuItem(GetModCategoryName(VehicleMod.Plaques), Game.GetLocalizedString("SMOD_IN_PLAQUE"));
                        MainMenu.AddItem(giPlaques);
                        MainMenu.BindMenuToItem(mPlaques, giPlaques);
                    }
                    if (veh.GetModCount(VehicleMod.Suspension) != 0)
                    {
                        iSuspension = new UIMenuItem(LocalizedModTypeName(VehicleMod.Suspension), Game.GetLocalizedString("CMOD_MOD_24_D"));
                        MainMenu.AddItem(iSuspension);
                        MainMenu.BindMenuToItem(mSuspension, iSuspension);
                    }
                    if (veh.GetModCount(VehicleMod.Transmission) != 0)
                    {
                        iTransmission = new UIMenuItem(LocalizedModTypeName(VehicleMod.Transmission), Game.GetLocalizedString("CMOD_MOD_26_D"));
                        MainMenu.AddItem(iTransmission);
                        MainMenu.BindMenuToItem(mTransmission, iTransmission);
                    }
                    if (veh.GetModCount(VehicleMod.Trunk) != 0)
                    {
                        giTrunk = new UIMenuItem(GetModCategoryName(VehicleMod.Trunk), Game.GetLocalizedString("CMOD_MOD_62_D"));
                        MainMenu.AddItem(giTrunk);
                        MainMenu.BindMenuToItem(mTrunk, giTrunk);
                    }
                    iTurbo = new UIMenuItem(LocalizedModTypeName(VehicleToggleMod.Turbo), Game.GetLocalizedString("CMOD_MOD_27_D"));
                    MainMenu.AddItem(iTurbo);
                    MainMenu.BindMenuToItem(mTurbo, iTurbo);
                    MainMenu.RefreshIndex();
                }
                else
                {
                    AddSpecialUpgradesToMainMenu();

                    if (arenavehicle.Contains(veh.Model))
                    {
                        // Groups
                        if ((veh.GetModCount(VehicleMod.ArchCover) != 0 || veh.GetModCount(VehicleMod.RightFender) != 0 || veh.GetModCount(VehicleMod.Tank) != 0 || veh.GetModCount(VehicleMod.Roof) != 0))
                        {
                            giWeapon = new UIMenuItem(LocalizedModGroupName(GroupName.Weapons), Game.GetLocalizedString("CMOD_WEAPO_D"));
                            MainMenu.AddItem(giWeapon);
                            MainMenu.BindMenuToItem(gmWeapon, giWeapon);
                        }
                        if ((veh.GetModCount(VehicleMod.Plaques) != 0 || veh.GetModCount(VehicleMod.Frame) != 0 || veh.GetModCount(VehicleMod.Aerials) != 0 || veh.GetModCount(VehicleMod.Trim) != 0 || veh.GetModCount(VehicleMod.VanityPlates) != 0 || veh.GetModCount(VehicleMod.Ornaments) != 0))
                        {
                            giBodyworkArena = new UIMenuItem(LocalizedModGroupName(GroupName.Bodyworks), Game.GetLocalizedString("IE_BO_DT1"));
                            MainMenu.AddItem(giBodyworkArena);
                            MainMenu.BindMenuToItem(gmBodyworkArena, giBodyworkArena);
                        }
                        if ((veh.GetModCount(VehicleMod.Engine) != 0 || veh.GetModCount(VehicleMod.EngineBlock) != 0))
                        {
                            giEngine = new UIMenuItem(LocalizedModGroupName(GroupName.Engine), Game.GetLocalizedString("CMOD_SMOD_2_D"));
                            MainMenu.AddItem(giEngine);
                            MainMenu.BindMenuToItem(gmEngine, giEngine);
                        }

                        // Single Item
                        if (veh.GetModCount(VehicleMod.AirFilter) != 0)
                        {
                            giAirfilter = new UIMenuItem(LocalizedModTypeName(VehicleMod.AirFilter), Game.GetLocalizedString("SMOD_ENGINE_2"));
                            MainMenu.AddItem(giAirfilter);
                            MainMenu.BindMenuToItem(mAirFilter, giAirfilter);
                        }
                        if (veh.GetModCount(VehicleMod.Struts) != 0)
                        {
                            giStruts = new UIMenuItem(LocalizedModTypeName(VehicleMod.Struts), Game.GetLocalizedString("SMOD_ENGINE_3b"));
                            MainMenu.AddItem(giStruts);
                            MainMenu.BindMenuToItem(mStruts, giStruts);
                        }
                        if (veh.GetModCount(VehicleMod.PlateHolder) != 0)
                        {
                            giPlateHolder = new UIMenuItem(LocalizedModTypeName(VehicleMod.PlateHolder), Game.GetLocalizedString("CMOD_MOD_49_D"));
                            MainMenu.AddItem(giPlateHolder);
                            MainMenu.BindMenuToItem(mPlateHolder, giPlateHolder);
                        }
                        if (veh.GetModCount(VehicleMod.Speakers) != 0)
                        {
                            iSpeaker = new UIMenuItem(LocalizedModTypeName(VehicleMod.Speakers), Game.GetLocalizedString("CMOD_MOD_58_D"));
                            MainMenu.AddItem(iSpeaker);
                            MainMenu.BindMenuToItem(mSpeakers, iSpeaker);
                        }
                        giNumberPlate = new UIMenuItem(LocalizedModGroupName(GroupName.License), Game.GetLocalizedString("CMOD_MOD_18_D"));
                        MainMenu.AddItem(giNumberPlate);
                        MainMenu.BindMenuToItem(mNumberPlate, giNumberPlate);
                    }
                    else
                    {
                        // Groups
                        if (HasGroupedModSlot(VehicleMod.Aerials)
                            || HasGroupedModSlot(VehicleMod.Trim)
                            || HasGroupedModSlot(VehicleMod.Windows)
                            || HasGroupedModSlot(VehicleMod.ArchCover))
                        {
                            giBodywork = new UIMenuItem(LocalizedModGroupName(GroupName.Bodyworks), Game.GetLocalizedString("IE_BO_DT1"));
                            MainMenu.AddItem(giBodywork);
                            MainMenu.BindMenuToItem(gmBodywork, giBodywork);
                        }
                        AddEngineItemsToMainMenu(false);
                        if (HasGroupedModSlot(VehicleMod.ColumnShifterLevers)
                            || HasGroupedModSlot(VehicleMod.Dashboard)
                            || HasGroupedModSlot(VehicleMod.DialDesign)
                            || HasGroupedModSlot(VehicleMod.Ornaments)
                            || HasGroupedModSlot(VehicleMod.Seats)
                            || HasGroupedModSlot(VehicleMod.SteeringWheels)
                            || HasGroupedModSlot(VehicleMod.TrimDesign)
                            || HasGroupedModSlot(VehicleMod.DoorSpeakers)
                            || HasGroupedModSlot(VehicleMod.Speakers)
                            || bennysvehicle.Contains(veh.Model))
                        {
                            giInterior = new UIMenuItem(LocalizedModGroupName(GroupName.Interior), Game.GetLocalizedString("SMOD_IN_1"));
                            MainMenu.AddItem(giInterior);
                            MainMenu.BindMenuToItem(gmInterior, giInterior);
                        }
                        giPlate = new UIMenuItem(LocalizedModGroupName(GroupName.Plate), Game.GetLocalizedString("CMOD_MOD_18_D"));
                        MainMenu.AddItem(giPlate);
                        MainMenu.BindMenuToItem(gmPlate, giPlate);

                        AddRepurposedCustomModCategoriesToMainMenu();

                        // Single Item
                        if (veh.GetModCount(VehicleMod.Frame) != 0)
                        {
                            iFrame = new UIMenuItem(LocalizedModTypeName(VehicleMod.Frame), Game.GetLocalizedString("SMOD_ROLLCAGE_1"));
                            MainMenu.AddItem(iFrame);
                            MainMenu.BindMenuToItem(mFrame, iFrame);
                        }
                        if (veh.GetModCount(VehicleMod.RightFender) != 0)
                        {
                            iRFender = new UIMenuItem(LocalizedModTypeName(VehicleMod.RightFender), Game.GetLocalizedString("CMOD_MOD_9_D"));
                            MainMenu.AddItem(iRFender);
                            MainMenu.BindMenuToItem(mRFender, iRFender);
                        }
                        AddRoofCategoriesToMainMenu();
                        if (veh.GetModCount(VehicleMod.Tank) != 0)
                        {
                            giTank = new UIMenuItem(GetModCategoryName(VehicleMod.Tank), Game.GetLocalizedString("CMOD_MOD_45_D"));
                            MainMenu.AddItem(giTank);
                            MainMenu.BindMenuToItem(mTank, giTank);
                        }
                        if (veh.GetModCount(VehicleMod.Plaques) != 0)
                        {
                            giPlaques = new UIMenuItem(GetModCategoryName(VehicleMod.Plaques), Game.GetLocalizedString("SMOD_IN_PLAQUE"));
                            MainMenu.AddItem(giPlaques);
                            MainMenu.BindMenuToItem(mPlaques, giPlaques);
                        }
                    }

                    if ((veh.GetModCount(VehicleMod.FrontBumper) != 0 || veh.GetModCount(VehicleMod.RearBumper) != 0))
                    {
                        giBumper = new UIMenuItem(LocalizedModGroupName(GroupName.Bumpers), Game.GetLocalizedString("CMOD_MOD_4_D"));
                        MainMenu.AddItem(giBumper);
                        MainMenu.BindMenuToItem(gmBumper, giBumper);
                    }
                    if (veh.GetModCount(VehicleMod.SideSkirt) != 0)
                    {
                        giSSkirt = new UIMenuItem(LocalizedModTypeName(VehicleMod.SideSkirt), Game.GetLocalizedString("CMOD_MOD_21_D"));
                        MainMenu.AddItem(giSSkirt);
                        MainMenu.BindMenuToItem(mSSkirt, giSSkirt);
                    }

                    giWheels = new UIMenuItem(LocalizedModGroupName(GroupName.Wheels), Game.GetLocalizedString("CMOD_MOD_60_D"));
                    MainMenu.AddItem(giWheels);
                    MainMenu.BindMenuToItem(gmWheels, giWheels);
                    giLights = new UIMenuItem(LocalizedModGroupName(GroupName.Lights), Game.GetLocalizedString("CMOD_MOD_15_D"));
                    MainMenu.AddItem(giLights);
                    MainMenu.BindMenuToItem(gmLights, giLights);
                    giRespray = new UIMenuItem(LocalizedModGroupName(GroupName.Respray), Game.GetLocalizedString("CMOD_MOD_6_D"));
                    MainMenu.AddItem(giRespray);
                    MainMenu.BindMenuToItem(gmRespray, giRespray);

                    // Single Item
                    if (veh.GetModCount(VehicleMod.Armor) != 0)
                    {
                        iArmor = new UIMenuItem(LocalizedModTypeName(VehicleMod.Armor), Game.GetLocalizedString("CMOD_MOD_1_D"));
                        MainMenu.AddItem(iArmor);
                        MainMenu.BindMenuToItem(mArmor, iArmor);
                    }
                    if (veh.GetModCount(VehicleMod.Brakes) != 0)
                    {
                        giBrakes = new UIMenuItem(LocalizedModTypeName(VehicleMod.Brakes), Game.GetLocalizedString("CMOD_MOD_3_D"));
                        MainMenu.AddItem(giBrakes);
                        MainMenu.BindMenuToItem(mBrakes, giBrakes);
                    }

                    if (veh.GetModCount(VehicleMod.Exhaust) != 0)
                    {
                        giExhaust = new UIMenuItem(LocalizedModTypeName(VehicleMod.Exhaust), Game.GetLocalizedString("CMOD_MOD_16_D"));
                        MainMenu.AddItem(giExhaust);
                        MainMenu.BindMenuToItem(mExhaust, giExhaust);
                    }
                    if (veh.GetModCount(VehicleMod.Fender) != 0)
                    {
                        iFender = new UIMenuItem(LocalizedModTypeName(VehicleMod.Fender), Game.GetLocalizedString("CMOD_MOD_9_D"));
                        MainMenu.AddItem(iFender);
                        MainMenu.BindMenuToItem(mFender, iFender);
                    }
                    if (veh.GetModCount(VehicleMod.Grille) != 0)
                    {
                        string grilleCategoryName = GetModCategoryName(VehicleMod.Grille);
                        string grilleDescription = IsRepurposedCustomModSlot(VehicleMod.Grille)
                            ? "Customize " + grilleCategoryName + "."
                            : Game.GetLocalizedString("SMOD_CHASS_2c");
                        giGrille = new UIMenuItem(grilleCategoryName, grilleDescription);
                        MainMenu.AddItem(giGrille);
                        MainMenu.BindMenuToItem(mGrille, giGrille);
                    }
                    if (veh.GetModCount(VehicleMod.Hood) != 0)
                    {
                        giHood = new UIMenuItem(LocalizedModTypeName(VehicleMod.Hood), Game.GetLocalizedString("CMOD_MOD_72_D"));
                        MainMenu.AddItem(giHood);
                        MainMenu.BindMenuToItem(mHood, giHood);
                    }
                    if (veh.GetModCount(VehicleMod.Horns) != 0)
                    {
                        iHorn = new UIMenuItem(LocalizedModTypeName(VehicleMod.Horns), Game.GetLocalizedString("CMOD_MOD_14_D"));
                        MainMenu.AddItem(iHorn);
                        MainMenu.BindMenuToItem(mHorn, iHorn);
                    }
                    if (veh.GetModCount(VehicleMod.Hydraulics) != 0)
                    {
                        giHydraulics = new UIMenuItem(GetModCategoryName(VehicleMod.Hydraulics), Game.GetLocalizedString("CMOD_SMOD_5_D"));
                        MainMenu.AddItem(giHydraulics);
                        MainMenu.BindMenuToItem(mHydraulics, giHydraulics);
                    }
                    if (GetPrimaryLiveryCountSafely() != 0)
                    {
                        iLivery = new UIMenuItem(GetModCategoryName(VehicleMod.Livery), Game.GetLocalizedString("CMOD_SMOD_6_D"));
                        MainMenu.AddItem(iLivery);
                        MainMenu.BindMenuToItem(mLivery, iLivery);
                    }

                    if (veh.GetModCount(VehicleMod.Spoilers) != 0)
                    {
                        giSpoilers = new UIMenuItem(LocalizedModTypeName(VehicleMod.Spoilers), Game.GetLocalizedString("CMOD_MOD_37_D"));
                        MainMenu.AddItem(giSpoilers);
                        MainMenu.BindMenuToItem(mSpoilers, giSpoilers);
                    }
                    if (veh.GetModCount(VehicleMod.Suspension) != 0)
                    {
                        iSuspension = new UIMenuItem(LocalizedModTypeName(VehicleMod.Suspension), Game.GetLocalizedString("CMOD_MOD_24_D"));
                        MainMenu.AddItem(iSuspension);
                        MainMenu.BindMenuToItem(mSuspension, iSuspension);
                    }

                    if (veh.GetModCount(VehicleMod.Transmission) != 0)
                    {
                        iTransmission = new UIMenuItem(LocalizedModTypeName(VehicleMod.Transmission), Game.GetLocalizedString("CMOD_MOD_26_D"));
                        MainMenu.AddItem(iTransmission);
                        MainMenu.BindMenuToItem(mTransmission, iTransmission);
                    }
                    if (veh.GetModCount(VehicleMod.Trunk) != 0)
                    {
                        giTrunk = new UIMenuItem(GetModCategoryName(VehicleMod.Trunk), Game.GetLocalizedString("CMOD_MOD_62_D"));
                        MainMenu.AddItem(giTrunk);
                        MainMenu.BindMenuToItem(mTrunk, giTrunk);
                    }
                    if (bennysvehicle.Contains(veh.Model) && mAdditionalBodywork.MenuItems.Count > 1)
                    {
                        string categoryName = GetModCategoryName((VehicleMod)47);
                        if (string.IsNullOrWhiteSpace(categoryName) || categoryName.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                        {
                            categoryName = "Additional Bodywork";
                        }
                        iAdditionalBodywork = new UIMenuItem(categoryName, "Customize " + categoryName + ".");
                        MainMenu.AddItem(iAdditionalBodywork);
                        MainMenu.BindMenuToItem(mAdditionalBodywork, iAdditionalBodywork);
                    }
                    iTurbo = new UIMenuItem(LocalizedModTypeName(VehicleToggleMod.Turbo), Game.GetLocalizedString("CMOD_MOD_27_D"));
                    MainMenu.AddItem(iTurbo);
                    MainMenu.BindMenuToItem(mTurbo, iTurbo);
                    if (veh.HasBone("windscreen"))
                    {
                        iTint = new UIMenuItem(LocalizedModGroupName(GroupName.Windows), Game.GetLocalizedString("CMOD_MOD_29_D"));
                        MainMenu.AddItem(iTint);
                        MainMenu.BindMenuToItem(mTint, iTint);
                    }

                    MainMenu.RefreshIndex();
                }

                ApplyMainMenuCategoryOrder();
                MainMenu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshBodyworkArenaMenu()
        {
            try
            {
                gmBodyworkArena.MenuItems.Clear();

                if (veh.ClassType == VehicleClass.Motorcycles)
                {
                    if (veh.GetModCount(VehicleMod.Plaques) != 0)
                    {
                        iPlaques = new UIMenuItem(GetModCategoryName(VehicleMod.Plaques), Game.GetLocalizedString("collision_di2ru"));
                        gmBodyworkArena.AddItem(iPlaques);
                        gmBodyworkArena.BindMenuToItem(mPlaques, iPlaques);
                    }
                    if (veh.GetModCount(VehicleMod.Frame) != 0)
                    {
                        iFrame = new UIMenuItem(LocalizedModTypeName(VehicleMod.Frame), Game.GetLocalizedString("CMOD_ARMPL_D"));
                        gmBodyworkArena.AddItem(iFrame);
                        gmBodyworkArena.BindMenuToItem(mFrame, iFrame);
                    }
                    if (veh.GetModCount(VehicleMod.Aerials) != 0)
                    {
                        iAerials = new UIMenuItem(LocalizedModTypeName(VehicleMod.Aerials), Game.GetLocalizedString("collision_37l2i4l"));
                        gmBodyworkArena.AddItem(iAerials);
                        gmBodyworkArena.BindMenuToItem(mAerials, iAerials);
                    }
                    if (veh.GetModCount(VehicleMod.Trim) != 0)
                    {
                        iTrim = new UIMenuItem(LocalizedModTypeName(VehicleMod.Trim), Game.GetLocalizedString("collision_8t77hko"));
                        gmBodyworkArena.AddItem(iTrim);
                        gmBodyworkArena.BindMenuToItem(mTrim, iTrim);
                    }
                    if (veh.GetModCount(VehicleMod.VanityPlates) != 0)
                    {
                        giVanityPlate = new UIMenuItem(LocalizedModTypeName(VehicleMod.VanityPlates), Game.GetLocalizedString("collision_7we93ne"));
                        gmBodyworkArena.AddItem(giVanityPlate);
                        gmBodyworkArena.BindMenuToItem(mVanityPlates, giVanityPlate);
                    }
                }
                else
                {
                    if (veh.GetModCount(VehicleMod.Plaques) != 0)
                    {
                        iPlaques = new UIMenuItem(GetModCategoryName(VehicleMod.Plaques), Game.GetLocalizedString("collision_di2ru"));
                        gmBodyworkArena.AddItem(iPlaques);
                        gmBodyworkArena.BindMenuToItem(mPlaques, iPlaques);
                    }
                    if (veh.GetModCount(VehicleMod.Frame) != 0)
                    {
                        iFrame = new UIMenuItem(LocalizedModTypeName(VehicleMod.Frame), Game.GetLocalizedString("CMOD_ARMPL_D"));
                        gmBodyworkArena.AddItem(iFrame);
                        gmBodyworkArena.BindMenuToItem(mFrame, iFrame);
                    }
                    if (veh.GetModCount(VehicleMod.Aerials) != 0)
                    {
                        iAerials = new UIMenuItem(LocalizedModTypeName(VehicleMod.Aerials), Game.GetLocalizedString("collision_37l2i4l"));
                        gmBodyworkArena.AddItem(iAerials);
                        gmBodyworkArena.BindMenuToItem(mAerials, iAerials);
                    }
                    if (veh.GetModCount(VehicleMod.Trim) != 0)
                    {
                        iTrim = new UIMenuItem(LocalizedModTypeName(VehicleMod.Trim), Game.GetLocalizedString("collision_8t77hko"));
                        gmBodyworkArena.AddItem(iTrim);
                        gmBodyworkArena.BindMenuToItem(mTrim, iTrim);
                    }
                    if (veh.GetModCount(VehicleMod.VanityPlates) != 0)
                    {
                        giVanityPlate = new UIMenuItem(LocalizedModTypeName(VehicleMod.VanityPlates), Game.GetLocalizedString("collision_7we93ne"));
                        gmBodyworkArena.AddItem(giVanityPlate);
                        gmBodyworkArena.BindMenuToItem(mVanityPlates, giVanityPlate);
                    }
                    if (veh.GetModCount(VehicleMod.Ornaments) != 0)
                    {
                        giOrnaments = new UIMenuItem(LocalizedModTypeName(VehicleMod.Ornaments), Game.GetLocalizedString("CMOD_MOD_53_D"));
                        gmBodyworkArena.AddItem(giOrnaments);
                        gmBodyworkArena.BindMenuToItem(mOrnaments, giOrnaments);
                    }
                }

                gmBodyworkArena.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshWeaponMenu()
        {
            try
            {
                gmWeapon.MenuItems.Clear();

                if (veh.ClassType == VehicleClass.Motorcycles)
                {
                    if (veh.GetModCount(VehicleMod.Tank) != 0)
                    {
                        giTank = new UIMenuItem(GetModCategoryName(VehicleMod.Tank), Game.GetLocalizedString("collision_255bdwf"));
                        gmWeapon.AddItem(giTank);
                        gmWeapon.BindMenuToItem(mTank, giTank);
                    }
                }
                else
                {
                    if (veh.GetModCount(VehicleMod.ArchCover) != 0)
                    {
                        giArchCover = new UIMenuItem(LocalizedModTypeName(VehicleMod.ArchCover), Game.GetLocalizedString("collision_835p5rm"));
                        gmWeapon.AddItem(giArchCover);
                        gmWeapon.BindMenuToItem(mArchCover, giArchCover);
                    }
                    if (veh.GetModCount(VehicleMod.RightFender) != 0)
                    {
                        iRFender = new UIMenuItem(LocalizedModTypeName(VehicleMod.RightFender), Game.GetLocalizedString("CMOD_PROMI_D"));
                        gmWeapon.AddItem(iRFender);
                        gmWeapon.BindMenuToItem(mRFender, iRFender);
                    }
                    if (veh.GetModCount(VehicleMod.Tank) != 0)
                    {
                        giTank = new UIMenuItem(GetModCategoryName(VehicleMod.Tank), Game.GetLocalizedString("collision_255bdwf"));
                        gmWeapon.AddItem(giTank);
                        gmWeapon.BindMenuToItem(mTank, giTank);
                    }
                    if (veh.GetModCount(VehicleMod.Roof) != 0)
                    {
                        giRoof = new UIMenuItem(LocalizedModTypeName(VehicleMod.Roof), Game.GetLocalizedString("CMOD_SEWEAP_D"));
                        gmWeapon.AddItem(giRoof);
                        gmWeapon.BindMenuToItem(mRoof, giRoof);
                    }
                }

                gmWeapon.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshArenaWarMenu()
        {
            try
            {
                mUpgradeAW.MenuItems.Clear();

                void addArenaItem(string labelKey, string model, string image, int price)
                {
                    iUpgradeAWV = new UIMenuItem(GetLocalizedMenuText(labelKey, model));
                    iUpgradeAWV.Tag = new ArenaWarVehicle(model, image, price);
                    iUpgradeAWV.SetRightLabel($"${price}");
                    mUpgradeAW.AddItem(iUpgradeAWV);
                }

                switch (veh.Model.ToString().ToLowerInvariant())
                {
                    case "glendale":
                        addArenaItem("bruiser", "bruiser", "bruiser_apoc", 1609000);
                        addArenaItem("bruiser2", "bruiser2", "bruiser_scifi", 1609000);
                        addArenaItem("bruiser3", "bruiser3", "bruiser_cons", 1609000);
                        break;

                    case "gargoyle":
                        addArenaItem("deathbike", "deathbike", "deathbike_apoc", 1269000);
                        addArenaItem("deathbike2", "deathbike2", "deathbike_scifi", 1269000);
                        addArenaItem("deathbike3", "deathbike3", "deathbike_cons", 1269000);
                        break;

                    case "dominator":
                    case "dominator2":
                        addArenaItem("dominator4", "dominator4", "dominator_apoc", 1132000);
                        addArenaItem("dominator5", "dominator5", "dominator_scifi", 1132000);
                        addArenaItem("dominator6", "dominator6", "dominator_cons", 1132000);
                        break;

                    case "impaler":
                        addArenaItem("impaler2", "impaler2", "impaler_apoc", 1209500);
                        addArenaItem("impaler3", "impaler3", "impaler_scifi", 1209500);
                        addArenaItem("impaler4", "impaler4", "impaler_cons", 1209500);
                        break;

                    case "issi3":
                        addArenaItem("issi4", "issi4", "issi_apoc", 1089000);
                        addArenaItem("issi5", "issi5", "issi_scifi", 1089000);
                        addArenaItem("issi6", "issi6", "issi_cons", 1089000);
                        break;

                    case "ratloader":
                    case "ratloader2":
                        addArenaItem("monster3", "monster3", "sasquatch_apoc", 1530875);
                        addArenaItem("monster4", "monster4", "sasquatch_scifi", 1530875);
                        addArenaItem("monster5", "monster5", "sasquatch_cons", 1530875);
                        break;

                    case "slamvan":
                    case "slamvan2":
                    case "slamvan3":
                        addArenaItem("slamvan4", "slamvan4", "slamvan_apoc", 1321875);
                        addArenaItem("slamvan5", "slamvan5", "slamvan_scifi", 1321875);
                        addArenaItem("slamvan6", "slamvan6", "slamvan_cons", 1321875);
                        break;
                }

                mUpgradeAW.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshBodyworkMenu()
        {
            try
            {
                gmBodywork.MenuItems.Clear();

                if (veh.ClassType == VehicleClass.Motorcycles || veh.Model.ToString().Equals("blazer4", StringComparison.OrdinalIgnoreCase))
                {
                    if (veh.GetModCount(VehicleMod.Fender) != 0 && (veh.ClassType != VehicleClass.Motorcycles || !IsPromotedMotorcycleSlot(VehicleMod.Fender)))
                    {
                        giShifter = new UIMenuItem(LocalizedModTypeName(VehicleMod.Fender), Game.GetLocalizedString("CMOD_MOD_SHI_D"));
                        gmBodywork.AddItem(giShifter);
                        gmBodywork.BindMenuToItem(mShifter, giShifter);
                    }
                    if (veh.GetModCount(VehicleMod.FrontBumper) != 0 && veh.ClassType != VehicleClass.Motorcycles)
                    {
                        giFMudguard = new UIMenuItem(LocalizedModTypeName(VehicleMod.FrontBumper), Game.GetLocalizedString("CMOD_MOD_43_D"));
                        gmBodywork.AddItem(giFMudguard);
                        gmBodywork.BindMenuToItem(mFMudguard, giFMudguard);
                    }
                    if (veh.GetModCount(VehicleMod.Hood) != 0 && veh.ClassType != VehicleClass.Motorcycles)
                    {
                        iBSeat = new UIMenuItem(LocalizedModTypeName(VehicleMod.Hood), Game.GetLocalizedString("CMOD_MOD_44_D"));
                        gmBodywork.AddItem(iBSeat);
                        gmBodywork.BindMenuToItem(mBSeat, iBSeat);
                    }
                    if (veh.GetModCount(VehicleMod.Grille) != 0 && (veh.ClassType != VehicleClass.Motorcycles || !IsPromotedMotorcycleSlot(VehicleMod.Grille)))
                    {
                        giOilTank = new UIMenuItem(LocalizedModTypeName(VehicleMod.Grille), Game.GetLocalizedString("CMOD_MOD_OT_D"));
                        gmBodywork.AddItem(giOilTank);
                        gmBodywork.BindMenuToItem(mOilTank, giOilTank);
                    }
                    if (veh.GetModCount(VehicleMod.RearBumper) != 0 && veh.ClassType != VehicleClass.Motorcycles)
                    {
                        giRMudguard = new UIMenuItem(LocalizedModTypeName(VehicleMod.RearBumper), Game.GetLocalizedString("CMOD_MOD_43_D"));
                        gmBodywork.AddItem(giRMudguard);
                        gmBodywork.BindMenuToItem(mRMudguard, giRMudguard);
                    }
                    if (veh.ClassType == VehicleClass.Motorcycles)
                    {
                        if (_motorcycleFuelTankModType.HasValue
                            && veh.GetModCount(_motorcycleFuelTankModType.Value) > 0)
                        {
                            giFuelTank = new UIMenuItem("Fuel Tanks", Game.GetLocalizedString("CMOD_MOD_FUT_D"));
                            gmBodywork.AddItem(giFuelTank);
                            gmBodywork.BindMenuToItem(mFuelTank, giFuelTank);
                        }
                    }
                    else if (veh.GetModCount(VehicleMod.Roof) != 0)
                    {
                        giFuelTank = new UIMenuItem(LocalizedModTypeName(VehicleMod.Roof), Game.GetLocalizedString("CMOD_MOD_FUT_D"));
                        gmBodywork.AddItem(giFuelTank);
                        gmBodywork.BindMenuToItem(mFuelTank, giFuelTank);
                    }
                    if (veh.GetModCount(VehicleMod.Spoilers) != 0 && (veh.ClassType != VehicleClass.Motorcycles || !IsPromotedMotorcycleSlot(VehicleMod.Spoilers)))
                    {
                        giBeltDriveCovers = new UIMenuItem(LocalizedModTypeName(VehicleMod.Spoilers), Game.GetLocalizedString("CMOD_MOD_BEC_D"));
                        gmBodywork.AddItem(giBeltDriveCovers);
                        gmBodywork.BindMenuToItem(mBeltDriveCovers, giBeltDriveCovers);
                    }
                    if (veh.GetModCount(VehicleMod.RightFender) != 0 && (veh.ClassType != VehicleClass.Motorcycles || !IsPromotedMotorcycleSlot(VehicleMod.RightFender)))
                    {
                        iRFender = new UIMenuItem(LocalizedModTypeName(VehicleMod.RightFender), Game.GetLocalizedString("CMOD_MOD_41_D"));
                        gmBodywork.AddItem(iRFender);
                        gmBodywork.BindMenuToItem(mRFender, iRFender);
                    }
                    if (veh.GetModCount(VehicleMod.Tank) != 0 && (veh.ClassType != VehicleClass.Motorcycles || !IsPromotedMotorcycleSlot(VehicleMod.Tank)))
                    {
                        giBTank = new UIMenuItem(GetModCategoryName(VehicleMod.Tank), Game.GetLocalizedString("CMOD_MOD_45_D"));
                        gmBodywork.AddItem(giBTank);
                        gmBodywork.BindMenuToItem(mBTank, giBTank);
                    }
                }
                else
                {
                    if (HasGroupedModSlot(VehicleMod.Aerials))
                    {
                        iAerials = new UIMenuItem(LocalizedModTypeName(VehicleMod.Aerials), Game.GetLocalizedString("SMOD_CHASS_6"));
                        gmBodywork.AddItem(iAerials);
                        gmBodywork.BindMenuToItem(mAerials, iAerials);
                    }
                    if (HasGroupedModSlot(VehicleMod.Trim))
                    {
                        iTrim = new UIMenuItem(LocalizedModTypeName(VehicleMod.Trim), Game.GetLocalizedString("SMOD_CHASS_1b"));
                        gmBodywork.AddItem(iTrim);
                        gmBodywork.BindMenuToItem(mTrim, iTrim);
                    }
                    if (HasGroupedModSlot(VehicleMod.Windows))
                    {
                        iWindows = new UIMenuItem(LocalizedModTypeName(VehicleMod.Windows), Game.GetLocalizedString("SMOD_CHASS_5"));
                        gmBodywork.AddItem(iWindows);
                        gmBodywork.BindMenuToItem(mWindow, iWindows);
                    }
                    if (HasGroupedModSlot(VehicleMod.ArchCover))
                    {
                        iArchCover = new UIMenuItem(LocalizedModTypeName(VehicleMod.ArchCover), Game.GetLocalizedString("SMOD_CHASS_1c"));
                        gmBodywork.AddItem(iArchCover);
                        gmBodywork.BindMenuToItem(mArchCover, iArchCover);
                    }
                }

                gmBodywork.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshModMenuForLivery2(ref UIMenu menu, ref UIMenuItem item)
        {
            try
            {
                if (menu != null && menu.NativeMenu != null)
                {
                    menu.NativeMenu.Name = "Roof";
                }

                menu.MenuItems.Clear();
                int count = GetLivery2CountSafely();
                for (int i = 0; i < count; i++)
                {
                    item = new UIMenuItem(GetLivery2NameSafely(i, count));

                    if (veh.GetLivery2() == i)
                    {
                        item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        item.Tag = new ModClass(i, 0);
                    }
                    else
                    {
                        int price = 200 * (i + 1);
                        item.SetRightLabel($"${price}");
                        item.Tag = new ModClass(i, price);
                    }

                    menu.AddItem(item);
                }

                menu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        private static bool IsHornOptionMenu(UIMenu menu)
        {
            return menu == mHornStandard || menu == mHornMusical || menu == mHornLoop;
        }

        private static UIMenu GetHornOptionMenu(int index)
        {
            if (index <= 2 || index >= 52)
            {
                return mHornStandard;
            }
            if (index == 27 || index == 32 || index == 34 || index == 35 || index == 37 || (index >= 38 && index <= 51))
            {
                return mHornLoop;
            }
            return mHornMusical;
        }

        private static void RefreshHornMenus()
        {
            mHorn.MenuItems.Clear();
            mHornStandard.MenuItems.Clear();
            mHornMusical.MenuItems.Clear();
            mHornLoop.MenuItems.Clear();

            int count = veh.GetModCount(VehicleMod.Horns);
            if (count <= 0)
            {
                return;
            }

            int equippedIndex = veh.GetMod(VehicleMod.Horns);
            string equippedName = GetLocalizedModName(equippedIndex, count, VehicleMod.Horns);
            HashSet<string> usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int index = -1; index < count; index++)
            {
                string name = GetLocalizedModName(index, count, VehicleMod.Horns);
                if (name == "NULL")
                {
                    name = Game.GetLocalizedString("CMOD_ARM_0");
                }
                if (!usedNames.Add(name))
                {
                    continue;
                }

                UIMenu menu = GetHornOptionMenu(index);
                UIMenuItem hornItem = new UIMenuItem(name);
                bool equipped = index == equippedIndex || string.Equals(name, equippedName, StringComparison.OrdinalIgnoreCase);
                if (equipped)
                {
                    hornItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                    hornItem.Tag = new ModClass(index, 0);
                }
                else
                {
                    int price = GetIndexedModPrice(index, 200);
                    if (price > 0)
                    {
                        hornItem.SetRightLabel($"${price}");
                    }
                    hornItem.Tag = new ModClass(index, price);
                }
                menu.AddItem(hornItem);
            }

            if (mHornStandard.MenuItems.Count > 0)
            {
                iHornStandard = new UIMenuItem("Standard");
                mHorn.AddItem(iHornStandard);
                mHorn.BindMenuToItem(mHornStandard, iHornStandard);
                mHornStandard.RefreshIndex();
            }
            if (mHornMusical.MenuItems.Count > 0)
            {
                iHornMusical = new UIMenuItem("Musical");
                mHorn.AddItem(iHornMusical);
                mHorn.BindMenuToItem(mHornMusical, iHornMusical);
                mHornMusical.RefreshIndex();
            }
            if (mHornLoop.MenuItems.Count > 0)
            {
                iHornLoop = new UIMenuItem("Loop");
                mHorn.AddItem(iHornLoop);
                mHorn.BindMenuToItem(mHornLoop, iHornLoop);
                mHornLoop.RefreshIndex();
            }
            mHorn.RefreshIndex();
        }

        private static void UpdatePurchasedHornBadges(int equippedIndex)
        {
            UIMenu[] menus = { mHornStandard, mHornMusical, mHornLoop };
            int count = veh.GetModCount(VehicleMod.Horns);
            string equippedName = GetLocalizedModName(equippedIndex, count, VehicleMod.Horns);
            foreach (UIMenu menu in menus)
            {
                foreach (UIMenuItem hornItem in menu.MenuItems)
                {
                    if (!(hornItem.Tag is ModClass mod))
                    {
                        continue;
                    }
                    if (mod.ModID == equippedIndex || string.Equals(hornItem.Text, equippedName, StringComparison.OrdinalIgnoreCase))
                    {
                        hornItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        hornItem.SetRightLabel(null);
                        hornItem.Tag = new ModClass(mod.ModID, 0);
                    }
                    else if (hornItem.RightBadge == UIMenuItem.BadgeStyle.Car)
                    {
                        hornItem.SetRightBadge(UIMenuItem.BadgeStyle.Tick);
                    }
                }
            }
        }

        public static void RefreshModMenuFor(ref UIMenu menu, ref UIMenuItem item, VehicleMod vehmod)
        {
            try
            {
                if (menu != null && menu.NativeMenu != null)
                {
                    string categoryName = GetModCategoryName(vehmod);
                    if (!string.IsNullOrWhiteSpace(categoryName))
                    {
                        menu.NativeMenu.Name = categoryName;
                    }
                }

                menu.MenuItems.Clear();
                bool isPrimaryLivery = vehmod == VehicleMod.Livery;
                int count = isPrimaryLivery ? GetPrimaryLiveryCountSafely() : veh.GetModCount(vehmod);
                int equippedMod = isPrimaryLivery ? veh.GetPrimaryLivery() : veh.GetMod(vehmod);
                HashSet<string> hornNames = vehmod == VehicleMod.Horns
                    ? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                    : null;
                string equippedHornName = vehmod == VehicleMod.Horns
                    ? GetLocalizedModName(equippedMod, count, vehmod)
                    : null;

                for (int i = -1; i < count; i++)
                {
                    item = new UIMenuItem(isPrimaryLivery
                        ? GetPrimaryLiveryNameSafely(i, count)
                        : GetLocalizedModName(i, count, vehmod));
                    if (item.Text == "NULL")
                    {
                        item.Text = Game.GetLocalizedString("CMOD_ARM_0");
                    }

                    if (hornNames != null && !hornNames.Add(item.Text))
                    {
                        continue;
                    }

                    bool isEquipped = equippedMod == i
                        || (hornNames != null && string.Equals(item.Text, equippedHornName, StringComparison.OrdinalIgnoreCase));

                    if (isEquipped)
                    {
                        item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        item.Tag = new ModClass(i, 0);
                    }
                    else
                    {
                        int price = GetIndexedModPrice(i, 200);
                        if (price > 0)
                        {
                            item.SetRightLabel($"${price}");
                        }
                        item.Tag = new ModClass(i, price);
                    }

                    menu.AddItem(item);
                }
                menu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshModMenuFor(ref UIMenu menu, ref UIMenuItem item, VehicleToggleMod vehmod)
        {
            try
            {
                menu.MenuItems.Clear();

                int disabledPrice = vehmod == VehicleToggleMod.Turbo ? 500 : 1000;
                int enabledPrice = vehmod == VehicleToggleMod.Turbo ? GetTurboPrice() : 1000;

                item = new UIMenuItem(LocalizedModTypeName(vehmod, true));
                if (!veh.IsToggleModOn(vehmod))
                {
                    item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                    item.Tag = new ModClass(0, 0);
                }
                else
                {
                    item.SetRightLabel("$" + disabledPrice);
                    item.Tag = new ModClass(0, disabledPrice);
                }
                menu.AddItem(item);

                item = new UIMenuItem(LocalizedModTypeName(vehmod));
                if (veh.IsToggleModOn(vehmod))
                {
                    item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                    item.Tag = new ModClass(1, 0);
                }
                else
                {
                    item.SetRightLabel("$" + enabledPrice);
                    item.Tag = new ModClass(1, enabledPrice);
                }
                menu.AddItem(item);

                menu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshModMenuForHeadlightsColor(ref UIMenu menu, ref UIMenuItem item)
        {
            try
            {
                menu.MenuItems.Clear();

                bool xenonEnabled = veh.IsToggleModOn(VehicleToggleMod.XenonHeadlights);
                int currentColor = GetXenonHeadlightsColorIndex(veh);

                var stockItem = new UIMenuItem(Game.GetLocalizedString("CMOD_LGT_0"));
                if (!xenonEnabled)
                {
                    stockItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                    stockItem.Tag = new ToggleModClass(false, 255, 0);
                }
                else
                {
                    const int stockPrice = 500;
                    stockItem.SetRightLabel($"${stockPrice}");
                    stockItem.Tag = new ToggleModClass(false, 255, stockPrice);
                }

                menu.AddItem(stockItem);
                item = stockItem;

                var xenonItem = new UIMenuItem(LocalizedModTypeName(VehicleToggleMod.XenonHeadlights));
                if (xenonEnabled && currentColor == 255)
                {
                    xenonItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                    xenonItem.Tag = new ToggleModClass(true, 255, 0);
                }
                else if (xenonEnabled)
                {
                    xenonItem.SetRightBadge(UIMenuItem.BadgeStyle.Tick);
                    xenonItem.Tag = new ToggleModClass(true, 255, 0);
                }
                else
                {
                    const int xenonPrice = 1000;
                    xenonItem.SetRightLabel($"${xenonPrice}");
                    xenonItem.Tag = new ToggleModClass(true, 255, xenonPrice);
                }

                menu.AddItem(xenonItem);
                item = xenonItem;

                if (Helper.SupportsColoredXenonHeadlights)
                {
                    for (int i = 0; i <= 12; i++)
                    {
                        string label = LocalizedXenonColor(i);
                        var createdItem = new UIMenuItem(label);

                        if (xenonEnabled && currentColor == i)
                        {
                            createdItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                            createdItem.Tag = new ToggleModClass(true, i, 0);
                        }
                        else
                        {
                            int price = 500;
                            createdItem.SetRightLabel($"${price}");
                            createdItem.Tag = new ToggleModClass(true, i, price);
                        }

                        menu.AddItem(createdItem);
                        item = createdItem;
                    }
                }

                menu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        private static int GetXenonHeadlightsColorIndex(Vehicle vehicle)
        {
            try
            {
                return vehicle != null ? vehicle.GetXenonHeadlightsColor() : 255;
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
                return 255;
            }
        }

        private static string LocalizedXenonColor(int colorIndex)
        {
            switch (colorIndex)
            {
                case 0: return "White";
                case 1: return "Blue";
                case 2: return "Electric Blue";
                case 3: return "Mint Green";
                case 4: return "Lime Green";
                case 5: return "Yellow";
                case 6: return "Golden Shower";
                case 7: return "Orange";
                case 8: return "Red";
                case 9: return "Pony Pink";
                case 10: return "Hot Pink";
                case 11: return "Purple";
                case 12: return "Blacklight";
                default: return "Xenon";
            }
        }

        public static void RefreshEngineMenu()
        {
            try
            {
                gmEngine.MenuItems.Clear();

                if (veh.ClassType == VehicleClass.Motorcycles || veh.Model.ToString().Equals("blazer4", StringComparison.OrdinalIgnoreCase))
                {
                    if (veh.GetModCount(VehicleMod.Frame) != 0)
                    {
                        giBEngineBlock = new UIMenuItem(LocalizedModTypeName(VehicleMod.Frame), Game.GetLocalizedString("SMOD_ENGINE_1"));
                        gmEngine.AddItem(giBEngineBlock);
                        gmEngine.BindMenuToItem(mBEngineBlock, giBEngineBlock);
                    }
                    if (veh.GetModCount(VehicleMod.Engine) != 0)
                    {
                        iEngine = new UIMenuItem(LocalizedModTypeName(VehicleMod.Engine), Game.GetLocalizedString("SMOD_ENGINE_4"));
                        gmEngine.AddItem(iEngine);
                        gmEngine.BindMenuToItem(mEngine, iEngine);
                    }
                    if (veh.GetModCount(VehicleMod.SideSkirt) != 0)
                    {
                        giBAirFilter = new UIMenuItem(LocalizedModTypeName(VehicleMod.SideSkirt), Game.GetLocalizedString("CMOD_SMOD_2_D"));
                        gmEngine.AddItem(giBAirFilter);
                        gmEngine.BindMenuToItem(mBAirFilter, giBAirFilter);
                    }
                    if (veh.CanInstallNitroMod())
                    {
                        iNitro = new UIMenuItem(Game.GetLocalizedString("CMM_MOD_NJBOS"), Game.GetLocalizedString("SMOD_ENGINE_2"));
                        gmEngine.AddItem(iNitro);
                        gmEngine.BindMenuToItem(mNitro, iNitro);
                    }
                }
                else
                {
                    if (veh.GetModCount(VehicleMod.Engine) != 0)
                    {
                        iEngine = new UIMenuItem(LocalizedModTypeName(VehicleMod.Engine), Game.GetLocalizedString("SMOD_ENGINE_4"));
                        gmEngine.AddItem(iEngine);
                        gmEngine.BindMenuToItem(mEngine, iEngine);
                    }
                    if (HasGroupedModSlot(VehicleMod.EngineBlock))
                    {
                        iEngineBlock = new UIMenuItem(LocalizedModTypeName(VehicleMod.EngineBlock), Game.GetLocalizedString("SMOD_ENGINE_1"));
                        gmEngine.AddItem(iEngineBlock);
                        gmEngine.BindMenuToItem(mEngineBlock, iEngineBlock);
                    }
                    if (veh.CanInstallNitroMod())
                    {
                        iNitro = new UIMenuItem(Game.GetLocalizedString("CMM_MOD_NJBOS"), Game.GetLocalizedString("SMOD_ENGINE_2"));
                        gmEngine.AddItem(iNitro);
                        gmEngine.BindMenuToItem(mNitro, iNitro);
                    }
                    if (!arenavehicle.Contains(veh.Model))
                    {
                        if (HasGroupedModSlot(VehicleMod.AirFilter))
                        {
                            giAirfilter = new UIMenuItem(LocalizedModTypeName(VehicleMod.AirFilter), Game.GetLocalizedString("SMOD_ENGINE_2"));
                            gmEngine.AddItem(giAirfilter);
                            gmEngine.BindMenuToItem(mAirFilter, giAirfilter);
                        }
                        if (HasGroupedModSlot(VehicleMod.Struts))
                        {
                            giStruts = new UIMenuItem(LocalizedModTypeName(VehicleMod.Struts), Game.GetLocalizedString("SMOD_ENGINE_3b"));
                            gmEngine.AddItem(giStruts);
                            gmEngine.BindMenuToItem(mStruts, giStruts);
                        }
                    }
                }

                gmEngine.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshPerformanceMenuFor(ref UIMenu menu, ref UIMenuItem item, VehicleMod vehmod, string gxt)
        {
            try
            {
                menu.MenuItems.Clear();
                int count = veh.GetModCount(vehmod);
                for (int i = -1; i < count; i++)
                {
                    string label = vehmod == VehicleMod.Engine
                    ? Game.GetLocalizedString(gxt + (i + 2))
                    : Game.GetLocalizedString(gxt + (i + 1));

                    if (vehmod == VehicleMod.Suspension && i == 5)
                    {
                        label = "Lowrider";
                    }
                    else if (string.IsNullOrWhiteSpace(label) || label.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                    {
                        int suspensionNameIndex = i + 1;
                        if (vehmod == VehicleMod.Suspension && suspensionNameIndex >= 0 && suspensionNameIndex < SuspensionNames.Length)
                        {
                            label = SuspensionNames[suspensionNameIndex];
                        }
                        else
                        {
                            label = i == -1 ? "Stock " + vehmod : vehmod + " " + (i + 1);
                        }
                    }
                    item = new UIMenuItem(label);

                    if (veh.GetMod(vehmod) == i)
                    {
                        item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        item.Tag = new ModClass(i, 0);
                    }
                    else
                    {
                        int price = GetPerformanceModPrice(vehmod, i);
                        if (price > 0)
                        {
                            item.SetRightLabel($"${price}");
                        }
                        item.Tag = new ModClass(i, price);
                    }

                    menu.AddItem(item);
                }
                menu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshNitroMenu()
        {
            try
            {
                mNitro.MenuItems.Clear();

                void AddNitroItem(string labelGxt, int modId, int price)
                {
                    var nitroItem = new UIMenuItem(Game.GetLocalizedString(labelGxt));
                    if (nitroItem.Text == "NULL")
                    {
                        nitroItem.Text = Game.GetLocalizedString("CMOD_ARM_0");
                    }

                    if (MenuHelper.GetInt(veh, nitroMod) == modId)
                    {
                        nitroItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        nitroItem.Tag = new ModClass(modId, 0);
                    }
                    else
                    {
                        if (price > 0)
                        {
                            nitroItem.SetRightLabel($"${price}");
                        }
                        nitroItem.Tag = new ModClass(modId, price);
                    }

                    mNitro.AddItem(nitroItem);
                    iNitro = nitroItem;
                }

                AddNitroItem("CMOD_ARM_0", 0, 10000);
                AddNitroItem("CMOD_BOS_1", 1, 10000);
                AddNitroItem("CMOD_BOS_2", 2, 20000);
                AddNitroItem("CMOD_BOS_3", 3, 30000);

                mNitro.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshInteriorMenu()
        {
            try
            {
                gmInterior.MenuItems.Clear();
                if (HasGroupedModSlot(VehicleMod.ColumnShifterLevers))
                {
                    iColumnShifterLevers = new UIMenuItem(LocalizedModTypeName(VehicleMod.ColumnShifterLevers), Game.GetLocalizedString("SMOD_IN_KNOB"));
                    gmInterior.AddItem(iColumnShifterLevers);
                    gmInterior.BindMenuToItem(mColumnShifterLevers, iColumnShifterLevers);
                }
                if (HasGroupedModSlot(VehicleMod.Dashboard))
                {
                    iDashboard = new UIMenuItem(LocalizedModTypeName(VehicleMod.Dashboard), Game.GetLocalizedString("SMOD_IN_2"));
                    gmInterior.AddItem(iDashboard);
                    gmInterior.BindMenuToItem(mDashboard, iDashboard);
                }
                if (HasGroupedModSlot(VehicleMod.DialDesign))
                {
                    iDialDesign = new UIMenuItem(LocalizedModTypeName(VehicleMod.DialDesign), Game.GetLocalizedString("SMOD_IN_4"));
                    gmInterior.AddItem(iDialDesign);
                    gmInterior.BindMenuToItem(mDialDesign, iDialDesign);
                }
                if (!arenavehicle.Contains(veh.Model))
                {
                    if (HasGroupedModSlot(VehicleMod.Ornaments))
                    {
                        iOrnaments = new UIMenuItem(LocalizedModTypeName(VehicleMod.Ornaments), Game.GetLocalizedString("CMOD_MOD_64_D"));
                        gmInterior.AddItem(iOrnaments);
                        gmInterior.BindMenuToItem(mOrnaments, iOrnaments);
                    }
                }
                if (HasGroupedModSlot(VehicleMod.Seats))
                {
                    iSeats = new UIMenuItem(LocalizedModTypeName(VehicleMod.Seats), Game.GetLocalizedString("SMOD_IN_SEAT"));
                    gmInterior.AddItem(iSeats);
                    gmInterior.BindMenuToItem(mSeats, iSeats);
                }
                if (HasGroupedModSlot(VehicleMod.SteeringWheels))
                {
                    iSteeringWheels = new UIMenuItem(LocalizedModTypeName(VehicleMod.SteeringWheels), Game.GetLocalizedString("SMOD_IN_STEER"));
                    gmInterior.AddItem(iSteeringWheels);
                    gmInterior.BindMenuToItem(mSteeringWheels, iSteeringWheels);
                }
                if (HasGroupedModSlot(VehicleMod.TrimDesign))
                {
                    iTrimDesign = new UIMenuItem(LocalizedModTypeName(VehicleMod.TrimDesign), Game.GetLocalizedString("SMOD_IN_3"));
                    gmInterior.AddItem(iTrimDesign);
                    gmInterior.BindMenuToItem(mTrimDesign, iTrimDesign);
                }
                if (HasGroupedModSlot(VehicleMod.DoorSpeakers))
                {
                    giDoor = new UIMenuItem(LocalizedModTypeName(VehicleMod.DoorSpeakers), Game.GetLocalizedString("SMOD_IN_5b"));
                    gmInterior.AddItem(giDoor);
                    gmInterior.BindMenuToItem(mDoor, giDoor);
                }
                if (HasGroupedModSlot(VehicleMod.Speakers))
                {
                    iSpeaker = new UIMenuItem(LocalizedModTypeName(VehicleMod.Speakers), Game.GetLocalizedString("CMOD_MOD_23_D"));
                    gmInterior.AddItem(iSpeaker);
                    gmInterior.BindMenuToItem(mSpeakers, iSpeaker);
                }
                if (bennysvehicle.Contains(veh.Model))
                {
                    iDashboardColor = new UIMenuItem(LocalizedModGroupName(GroupName.LightColor), Game.GetLocalizedString("SMOD_LIGHT_COLb"));
                    gmInterior.AddItem(iDashboardColor);
                    gmInterior.BindMenuToItem(mLightsColor, iDashboardColor);
                    iTrimColor = new UIMenuItem(LocalizedModGroupName(GroupName.TrimColor), Game.GetLocalizedString("CMOD_MOD_6_D"));
                    gmInterior.AddItem(iTrimColor);
                    gmInterior.BindMenuToItem(mTrimColor, iTrimColor);
                }
                gmInterior.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshBumperMenu()
        {
            try
            {
                gmBumper.MenuItems.Clear();
                if (veh.GetModCount(VehicleMod.FrontBumper) != 0)
                {
                    giFBumper = new UIMenuItem(LocalizedModTypeName(VehicleMod.FrontBumper), Game.GetLocalizedString("CMOD_MOD_71_D"));
                    gmBumper.AddItem(giFBumper);
                    gmBumper.BindMenuToItem(mFBumper, giFBumper);
                }
                if (veh.GetModCount(VehicleMod.RearBumper) != 0)
                {
                    giRBumper = new UIMenuItem(LocalizedModTypeName(VehicleMod.RearBumper), Game.GetLocalizedString("CMOD_MOD_71_D"));
                    gmBumper.AddItem(giRBumper);
                    gmBumper.BindMenuToItem(mRBumper, giRBumper);
                }
                gmBumper.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshEnumModMenuFor(ref UIMenu menu, ref UIMenuItem item, EnumTypes enumType)
        {
            try
            {
                menu.MenuItems.Clear();

                switch (enumType)
                {
                    case EnumTypes.NumberPlateType:
                        foreach (LicensePlateStyle enumItem in Enum.GetValues(typeof(LicensePlateStyle)))
                        {
                            var createdItem = new UIMenuItem(LocalizedLicensePlate((int)enumItem));
                            if (veh.Mods.LicensePlateStyle == enumItem)
                            {
                                createdItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                createdItem.Tag = new ModClass((int)enumItem, 0);
                            }
                            else
                            {
                                createdItem.SetRightLabel($"${200}");
                                createdItem.Tag = new ModClass((int)enumItem, 200);
                            }
                            menu.AddItem(createdItem);
                            item = createdItem;
                        }
                        break;

                    case EnumTypes.VehicleWindowTint:
                        VehicleWindowTint equippedTint = veh.Mods.WindowTint;
                        if (equippedTint == VehicleWindowTint.Invalid || equippedTint == VehicleWindowTint.Stock)
                        {
                            equippedTint = VehicleWindowTint.None;
                        }
                        if (equippedTint == VehicleWindowTint.Limo)
                        {
                            equippedTint = VehicleWindowTint.PureBlack;
                            veh.Mods.WindowTint = equippedTint;
                            if (lastVehMemory != null)
                            {
                                lastVehMemory.Tint = equippedTint;
                            }
                        }
                        VehicleWindowTint[] tintOptions =
                        {
                            VehicleWindowTint.None,
                            VehicleWindowTint.LightSmoke,
                            VehicleWindowTint.DarkSmoke,
                            VehicleWindowTint.PureBlack,
                            VehicleWindowTint.Green,
                        };

                        foreach (VehicleWindowTint enumItem in tintOptions)
                        {
                            string tintName = enumItem == VehicleWindowTint.None
                                ? "Stock"
                                : enumItem == VehicleWindowTint.PureBlack
                                    ? "Limo / Pure Black"
                                    : LocalizedWindowsTint(enumItem);
                            if (string.IsNullOrWhiteSpace(tintName) || tintName.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                            {
                                tintName = enumItem == VehicleWindowTint.None
                                    ? "Stock"
                                    : RegularExpressions.Regex.Replace(enumItem.ToString(), "([a-z])([A-Z])", "$1 $2");
                            }

                            var createdItem = new UIMenuItem(tintName);
                            if (equippedTint == enumItem)
                            {
                                createdItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                createdItem.Tag = new ModClass((int)enumItem, 0);
                            }
                            else
                            {
                                int price;
                                switch (enumItem)
                                {
                                    case VehicleWindowTint.LightSmoke:
                                        price = 1500;
                                        break;
                                    case VehicleWindowTint.DarkSmoke:
                                        price = 3500;
                                        break;
                                    case VehicleWindowTint.Limo:
                                    case VehicleWindowTint.PureBlack:
                                    case VehicleWindowTint.Green:
                                        price = 5000;
                                        break;
                                    default:
                                        price = 500;
                                        break;
                                }
                                createdItem.SetRightLabel($"${price}");
                                createdItem.Tag = new ModClass((int)enumItem, price);
                            }
                            menu.AddItem(createdItem);
                            item = createdItem;
                        }
                        break;

                    case EnumTypes.VehicleColorPrimary:
                        foreach (VehicleColor enumItem in Enum.GetValues(typeof(VehicleColor)))
                        {
                            var createdItem = new UIMenuItem(GetLocalizedColorName(enumItem));
                            if (veh.Mods.PrimaryColor == enumItem)
                            {
                                createdItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                createdItem.Tag = new ModClass((int)enumItem, 0);
                            }
                            else
                            {
                                int price = GetResprayPrice(null, enumItem);
                                createdItem.SetRightLabel($"${price}");
                                createdItem.Tag = new ModClass((int)enumItem, price);
                            }
                            menu.AddItem(createdItem);
                            item = createdItem;
                        }
                        break;

                    case EnumTypes.VehicleColorSecondary:
                        foreach (VehicleColor enumItem in Enum.GetValues(typeof(VehicleColor)))
                        {
                            var createdItem = new UIMenuItem(GetLocalizedColorName(enumItem));
                            if (veh.Mods.SecondaryColor == enumItem)
                            {
                                createdItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                createdItem.Tag = new ModClass((int)enumItem, 0);
                            }
                            else
                            {
                                int price = GetResprayPrice(null, enumItem);
                                createdItem.SetRightLabel($"${price}");
                                createdItem.Tag = new ModClass((int)enumItem, price);
                            }
                            menu.AddItem(createdItem);
                            item = createdItem;
                        }
                        break;

                    case EnumTypes.VehicleColorTrim:
                        foreach (VehicleColor enumItem in Enum.GetValues(typeof(VehicleColor)))
                        {
                            var createdItem = new UIMenuItem(GetLocalizedColorName(enumItem));
                            if (veh.Mods.TrimColor == enumItem)
                            {
                                createdItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                createdItem.Tag = new ModClass((int)enumItem, 0);
                            }
                            else
                            {
                                createdItem.SetRightLabel($"${700}");
                                createdItem.Tag = new ModClass((int)enumItem, 700);
                            }
                            menu.AddItem(createdItem);
                            item = createdItem;
                        }
                        break;

                    case EnumTypes.VehicleColorDashboard:
                        foreach (VehicleColor enumItem in Enum.GetValues(typeof(VehicleColor)))
                        {
                            var createdItem = new UIMenuItem(GetLocalizedColorName(enumItem));
                            if (veh.Mods.DashboardColor == enumItem)
                            {
                                createdItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                createdItem.Tag = new ModClass((int)enumItem, 0);
                            }
                            else
                            {
                                createdItem.SetRightLabel($"${700}");
                                createdItem.Tag = new ModClass((int)enumItem, 700);
                            }
                            menu.AddItem(createdItem);
                            item = createdItem;
                        }
                        break;

                    case EnumTypes.VehicleColorRim:
                        VehicleColor defaultWheelColor = (VehicleColor)156;
                        var stockWheelColorItem = new UIMenuItem("Stock");
                        if (veh.Mods.RimColor == defaultWheelColor)
                        {
                            stockWheelColorItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                            stockWheelColorItem.Tag = new ModClass((int)defaultWheelColor, 0);
                        }
                        else
                        {
                            stockWheelColorItem.SetRightLabel("$500");
                            stockWheelColorItem.Tag = new ModClass((int)defaultWheelColor, 500);
                        }
                        menu.AddItem(stockWheelColorItem);
                        item = stockWheelColorItem;
                        bool includeChameleonColors = AreChameleonColorsAvailable();
                        foreach (VehicleColor enumItem in AllVehicleColors)
                        {
                            if (enumItem == defaultWheelColor || (!includeChameleonColors && ChameleonColor.Contains(enumItem)))
                            {
                                continue;
                            }

                            var createdItem = new UIMenuItem(GetLocalizedColorName(enumItem));
                            if (veh.Mods.RimColor == enumItem)
                            {
                                createdItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                createdItem.Tag = new ModClass((int)enumItem, 0);
                            }
                            else
                            {
                                createdItem.SetRightLabel($"${700}");
                                createdItem.Tag = new ModClass((int)enumItem, 700);
                            }
                            menu.AddItem(createdItem);
                            item = createdItem;
                        }
                        break;

                    case EnumTypes.vehicleColorPearlescent:
                        foreach (VehicleColor enumItem in Enum.GetValues(typeof(VehicleColor)))
                        {
                            var createdItem = new UIMenuItem(GetLocalizedColorName(enumItem));
                            if (veh.Mods.PearlescentColor == enumItem)
                            {
                                createdItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                createdItem.Tag = new ModClass((int)enumItem, 0);
                            }
                            else
                            {
                                int price = GetResprayPrice(PearlescentColor, enumItem);
                                createdItem.SetRightLabel($"${price}");
                                createdItem.Tag = new ModClass((int)enumItem, price);
                            }
                            menu.AddItem(createdItem);
                            item = createdItem;
                        }
                        break;
                }

                menu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshWheelsMenu()
        {
            try
            {
                gmWheels.MenuItems.Clear();
                giWheelType = new UIMenuItem(LocalizedModGroupName(GroupName.WheelType), Game.GetLocalizedString("CMOD_MOD_28_D"));
                gmWheels.AddItem(giWheelType);
                gmWheels.BindMenuToItem(gmWheelType, giWheelType);
                iRimColor = new UIMenuItem(LocalizedModGroupName(GroupName.WheelColor), Game.GetLocalizedString("CMOD_MOD_59_D"));
                gmWheels.AddItem(iRimColor);
                gmWheels.BindMenuToItem(mRimColor, iRimColor);
                giTires = new UIMenuItem(LocalizedModGroupName(GroupName.Tires), Game.GetLocalizedString("CMOD_IE_25_D"));
                gmWheels.AddItem(giTires);
                gmWheels.BindMenuToItem(gmTires, giTires);
                gmWheels.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshTiresGroupMenu()
        {
            try
            {
                gmTires.MenuItems.Clear();

                giTireDesign = new UIMenuItem(GetLocalizedMenuText("CMOD_MOD_TYR1", "Tire Design"), Game.GetLocalizedString("CMOD_IE_25_D"));
                gmTires.AddItem(giTireDesign);
                gmTires.BindMenuToItem(mTires, giTireDesign);

                giTireEnhancements = new UIMenuItem(GetLocalizedMenuText("CMOD_MOD_TYR2", "Tire Enhancements"), Game.GetLocalizedString("CMOD_IE_25_D"));
                gmTires.AddItem(giTireEnhancements);
                gmTires.BindMenuToItem(mTireEnhancements, giTireEnhancements);

                iTireSmoke = new UIMenuItem(GetLocalizedMenuText("CMOD_MOD_TYR3", "Tire Smoke"), Game.GetLocalizedString("CMOD_IE_25_D"));
                gmTires.AddItem(iTireSmoke);
                gmTires.BindMenuToItem(mTireSmoke, iTireSmoke);
                gmTires.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshTireEnhancementsMenu()
        {
            try
            {
                mTireEnhancements.MenuItems.Clear();

                iStandardTires = new UIMenuItem("None");
                if (veh.CanTiresBurst)
                {
                    iStandardTires.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                    iStandardTires.Tag = 0;
                }
                else
                {
                    iStandardTires.SetRightLabel("$350");
                    iStandardTires.Tag = 350;
                }
                mTireEnhancements.AddItem(iStandardTires);

                iBPTires = new UIMenuItem(GetLocalizedMenuText("CMOD_GLD2_1", "Bulletproof Tires"));
                if (!veh.CanTiresBurst)
                {
                    iBPTires.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                    iBPTires.Tag = 0;
                }
                else
                {
                    iBPTires.SetRightLabel("$4000");
                    iBPTires.Tag = 4000;
                }
                mTireEnhancements.AddItem(iBPTires);
                mTireEnhancements.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        private static void AddMotorcycleWheelTypeItem(ref UIMenuItem item, VehicleWheelType wheelType)
        {
            item = new UIMenuItem(GetLocalizedWheelTypeName(wheelType));
            item.Tag = new ModClass((int)wheelType, 0);
            gmWheelType.AddItem(item);
            gmWheelType.BindMenuToItem(gmMotorcycleWheelPosition, item);
        }

        private static void RefreshMotorcycleWheelPositionMenu()
        {
            gmMotorcycleWheelPosition.MenuItems.Clear();

            giMotorcycleFrontWheel = new UIMenuItem("Front Wheel");
            gmMotorcycleWheelPosition.AddItem(giMotorcycleFrontWheel);
            gmMotorcycleWheelPosition.BindMenuToItem(mMotorcycleFrontWheel, giMotorcycleFrontWheel);

            giMotorcycleRearWheel = new UIMenuItem("Rear Wheel");
            gmMotorcycleWheelPosition.AddItem(giMotorcycleRearWheel);
            gmMotorcycleWheelPosition.BindMenuToItem(mMotorcycleRearWheel, giMotorcycleRearWheel);

            gmMotorcycleWheelPosition.RefreshIndex();
        }

        private static void RefreshMotorcycleWheelModMenuFor(ref UIMenu menu, VehicleMod vehmod)
        {
            try
            {
                menu.MenuItems.Clear();

                if (veh == null || !veh.Exists())
                {
                    return;
                }

                int count = veh.GetModCount(vehmod);
                int end = count;

                int wheelTypeIndex = (int)_motorcycleWheelType;
                if (wheelTypeIndex >= 8 && wheelTypeIndex <= 12)
                {
                    end = count / 7;
                }

                for (int i = -1; i < end; i++)
                {
                    string wheelName = GetLocalizedModName(i, count, vehmod);
                    if (string.IsNullOrWhiteSpace(wheelName) || wheelName.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                    {
                        wheelName = i == -1
                            ? Game.GetLocalizedString("CMOD_WHE_B_0")
                            : "Wheel " + (i + 1).ToString();
                    }

                    UIMenuItem item = new UIMenuItem(wheelName);

                    if (veh.GetMod(vehmod) == i)
                    {
                        item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        item.Tag = new ModClass(i, 0);
                    }
                    else
                    {
                        int price = GetIndexedModPrice(i, 200);
                        if (price > 0)
                        {
                            item.SetRightLabel($"${price}");
                        }
                        item.Tag = new ModClass(i, price);
                    }

                    menu.AddItem(item);
                }

                menu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshWheelTypeMenu()
        {
            try
            {
                gmWheelType.MenuItems.Clear();

                switch (veh.ClassType)
                {
                    case VehicleClass.Motorcycles:
                        _motorcycleWheelType = VehicleWheelType.BikeWheels;
                        AddMotorcycleWheelTypeItem(ref giBikeWheels, VehicleWheelType.BikeWheels);
                        break;
                    case VehicleClass.Cycles:
                        giBikeWheels = new UIMenuItem(GetLocalizedWheelTypeName(VehicleWheelType.BikeWheels));
                        gmWheelType.AddItem(giBikeWheels);
                        gmWheelType.BindMenuToItem(gmBikeWheels, giBikeWheels);
                        break;
                    default:
                        giHighEndWheels = new UIMenuItem(GetLocalizedWheelTypeName(VehicleWheelType.HighEnd));
                        gmWheelType.AddItem(giHighEndWheels);
                        gmWheelType.BindMenuToItem(gmHighEnd, giHighEndWheels);
                        giLowriderWheels = new UIMenuItem(GetLocalizedWheelTypeName(VehicleWheelType.Lowrider));
                        gmWheelType.AddItem(giLowriderWheels);
                        gmWheelType.BindMenuToItem(gmLowrider, giLowriderWheels);
                        giMuscleWheels = new UIMenuItem(GetLocalizedWheelTypeName(VehicleWheelType.Muscle));
                        gmWheelType.AddItem(giMuscleWheels);
                        gmWheelType.BindMenuToItem(gmMuscle, giMuscleWheels);
                        giOffroadWheels = new UIMenuItem(GetLocalizedWheelTypeName(VehicleWheelType.Offroad));
                        gmWheelType.AddItem(giOffroadWheels);
                        gmWheelType.BindMenuToItem(gmOffroad, giOffroadWheels);
                        giSportWheels = new UIMenuItem(GetLocalizedWheelTypeName(VehicleWheelType.Sport));
                        gmWheelType.AddItem(giSportWheels);
                        gmWheelType.BindMenuToItem(gmSport, giSportWheels);
                        giSUVWheels = new UIMenuItem(GetLocalizedWheelTypeName(VehicleWheelType.SUV));
                        gmWheelType.AddItem(giSUVWheels);
                        gmWheelType.BindMenuToItem(gmSUV, giSUVWheels);
                        giTunerWheels = new UIMenuItem(GetLocalizedWheelTypeName(VehicleWheelType.Tuner));
                        gmWheelType.AddItem(giTunerWheels);
                        gmWheelType.BindMenuToItem(gmTuner, giTunerWheels);
                        giBennysWheels = new UIMenuItem(GetLocalizedWheelTypeName((VehicleWheelType)8));
                        gmWheelType.AddItem(giBennysWheels);
                        gmWheelType.BindMenuToItem(mBennysOriginals, giBennysWheels);
                        giBespokeWheels = new UIMenuItem(GetLocalizedWheelTypeName((VehicleWheelType)9));
                        gmWheelType.AddItem(giBespokeWheels);
                        gmWheelType.BindMenuToItem(mBespoke, giBespokeWheels);

                        giRacingWheels = new UIMenuItem(GetLocalizedWheelTypeName((VehicleWheelType)10));
                        gmWheelType.AddItem(giRacingWheels);
                        gmWheelType.BindMenuToItem(mRacing, giRacingWheels);
                        giStreetWheels = new UIMenuItem(GetLocalizedWheelTypeName((VehicleWheelType)11));
                        gmWheelType.AddItem(giStreetWheels);
                        gmWheelType.BindMenuToItem(mStreet, giStreetWheels);
                        giTrackWheels = new UIMenuItem(GetLocalizedWheelTypeName((VehicleWheelType)12));
                        gmWheelType.AddItem(giTrackWheels);
                        gmWheelType.BindMenuToItem(mTrack, giTrackWheels);
                        break;
                }

                gmWheelType.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshWheelRimMenu(ref UIMenu menu, ref UIMenu bindStock, ref UIMenu bindChrome, ref UIMenuItem itemStock, ref UIMenuItem itemChrome)
        {
            try
            {
                menu.MenuItems.Clear();
                itemStock = new UIMenuItem(Game.GetLocalizedString("CMOD_WHE4_0"));
                menu.AddItem(itemStock);
                menu.BindMenuToItem(bindStock, itemStock);
                itemChrome = new UIMenuItem(Game.GetLocalizedString("CMOD_WHE4_1"));
                menu.AddItem(itemChrome);
                menu.BindMenuToItem(bindChrome, itemChrome);
                menu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshStockWheelsModMenuFor(ref UIMenu menu, ref UIMenuItem item, VehicleMod vehmod)
        {
            try
            {
                menu.MenuItems.Clear();
                int count = veh.GetModCount(vehmod);
                int half = count / 2;

                for (int i = -1; i < half; i++)
                {
                    item = new UIMenuItem(GetLocalizedModName(i, count, vehmod));
                    if (item.Text == "NULL")
                    {
                        item.Text = Game.GetLocalizedString("CMOD_ARM_0");
                    }

                    if (veh.GetMod(vehmod) == i)
                    {
                        item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        item.Tag = new ModClass(i, 0);
                    }
                    else
                    {
                        int price = GetIndexedModPrice(i, 200);
                        item.SetRightLabel($"${price}");
                        item.Tag = new ModClass(i, price);
                    }

                    menu.AddItem(item);
                }

                menu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshChromeWheelsModMenuFor(ref UIMenu menu, ref UIMenuItem item, VehicleMod vehmod)
        {
            try
            {
                menu.MenuItems.Clear();
                int count = veh.GetModCount(vehmod);
                int half = count / 2;

                for (int i = half; i < count; i++)
                {
                    item = new UIMenuItem(GetLocalizedModName(i, count, vehmod));
                    if (item.Text == "NULL")
                    {
                        item.Text = Game.GetLocalizedString("CMOD_ARM_0");
                    }

                    if (veh.GetMod(vehmod) == i)
                    {
                        item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        item.Tag = new ModClass(i, 0);
                    }
                    else
                    {
                        int price = 200 * (i + 1);
                        item.SetRightLabel($"${price}");
                        item.Tag = new ModClass(i, price);
                    }

                    menu.AddItem(item);
                }

                menu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshLowriderDLCWheelsModMenuFor(ref UIMenu menu, ref UIMenuItem item, VehicleMod vehmod)
        {
            try
            {
                menu.MenuItems.Clear();
                int count = veh.GetModCount(vehmod);
                int oneOver6 = count / 7;

                for (int i = -1; i < oneOver6; i++)
                {
                    item = new UIMenuItem(GetLocalizedModName(i, count, vehmod));
                    if (item.Text == "NULL")
                    {
                        item.Text = Game.GetLocalizedString("CMOD_ARM_0");
                    }

                    if (veh.GetMod(vehmod) == i)
                    {
                        item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        item.Tag = new ModClass(i, 0);
                    }
                    else
                    {
                        int price = GetIndexedModPrice(i, 200);
                        if (price > 0)
                        {
                            item.SetRightLabel($"${price}");
                        }
                        item.Tag = new ModClass(i, price);
                    }

                    menu.AddItem(item);
                }

                menu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshBikeWheelsModMenuFor(ref UIMenu menu, ref UIMenuItem item, VehicleMod vehmod, bool chromeWheels)
        {
            try
            {
                menu.MenuItems.Clear();
                int count = veh.GetModCount(vehmod);
                List<int> standard = new List<int> { -1, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48 };
                List<int> chrome = new List<int> { -1, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66, 67, 68, 69, 70, 71 };

                foreach (int i in chromeWheels ? chrome : standard)
                {
                    if (i >= count && i != -1)
                    {
                        continue;
                    }

                    item = new UIMenuItem(GetLocalizedModName(i, count, vehmod));
                    if (item.Text == "NULL")
                    {
                        item.Text = Game.GetLocalizedString("CMOD_ARM_0");
                    }

                    if (veh.GetMod(vehmod) == i)
                    {
                        item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        item.Tag = new ModClass(i, 0);
                    }
                    else
                    {
                        int price = GetIndexedModPrice(i, 200);
                        if (price > 0)
                        {
                            item.SetRightLabel($"${price}");
                        }
                        item.Tag = new ModClass(i, price);
                    }

                    menu.AddItem(item);
                }

                menu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshTyresMenu()
        {
            try
            {
                mTires.MenuItems.Clear();

                void addTireItem(string label, int modId, int price, bool installed)
                {
                    iTires = new UIMenuItem(label);
                    if (installed)
                    {
                        iTires.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        iTires.Tag = new ModClass(modId, 0);
                    }
                    else
                    {
                        iTires.SetRightLabel($"${price}");
                        iTires.Tag = new ModClass(modId, price);
                    }
                    mTires.AddItem(iTires);
                }

                if (veh.GetMod(VehicleMod.FrontWheel) == -1)
                {
                    addTireItem(Game.GetLocalizedString("CMOD_TYR_0"), 1, 100, !IsCustomWheels());
                }
                else if (veh.GetWheelType() == (VehicleWheelType)8 || veh.GetWheelType() == (VehicleWheelType)9 || veh.GetWheelType() == (VehicleWheelType)10 || veh.GetWheelType() == (VehicleWheelType)11 || veh.GetWheelType() == (VehicleWheelType)12)
                {
                    int currentWheel = veh.GetMod(VehicleMod.FrontWheel);
                    int baseWheel = GetBennysOriginalRim(currentWheel);
                    int step = Math.Max(1, veh.GetModCount(VehicleMod.FrontWheel) / 7);
                    string[] labels =
                    {
                    Game.GetLocalizedString("CMOD_TYR_0"),
                    Game.GetLocalizedString("collision_v925jg"),
                    Game.GetLocalizedString("collision_v925jh"),
                    Game.GetLocalizedString("collision_v925ji"),
                    Game.GetLocalizedString("collision_v925jj"),
                    Game.GetLocalizedString("collision_v925jk"),
                    Game.GetLocalizedString("CMOD_TYR_1"),
                };

                    for (int variant = 0; variant < labels.Length; variant++)
                    {
                        int modId = baseWheel + (step * variant);
                        int price = 100 * (variant + 1);
                        addTireItem(labels[variant], modId, price, currentWheel == modId);
                    }
                }
                else
                {
                    addTireItem(Game.GetLocalizedString("CMOD_TYR_0"), 1, 100, !IsCustomWheels());
                    addTireItem(Game.GetLocalizedString("CMOD_TYR_1"), 7, 700, IsCustomWheels());
                }

                mTires.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshPlateMenu()
        {
            try
            {
                gmPlate.MenuItems.Clear();
                if (_roofSlotIsFrontPlate)
                {
                    _frontPlateRoofMenuItem = new UIMenuItem("Front Plates", "Customize front license plate addons.");
                    gmPlate.AddItem(_frontPlateRoofMenuItem);
                    gmPlate.BindMenuToItem(mRoof, _frontPlateRoofMenuItem);
                }
                if (HasGroupedModSlot(VehicleMod.PlateHolder))
                {
                    giPlateHolder = new UIMenuItem(LocalizedModTypeName(VehicleMod.PlateHolder), Game.GetLocalizedString("CMOD_MOD_49_D"));
                    gmPlate.AddItem(giPlateHolder);
                    gmPlate.BindMenuToItem(mPlateHolder, giPlateHolder);
                }
                if (!arenavehicle.Contains(veh.Model))
                {
                    if (HasGroupedModSlot(VehicleMod.VanityPlates))
                    {
                        giVanityPlate = new UIMenuItem(LocalizedModTypeName(VehicleMod.VanityPlates), Game.GetLocalizedString("CMOD_SMOD_4_D"));
                        gmPlate.AddItem(giVanityPlate);
                        gmPlate.BindMenuToItem(mVanityPlates, giVanityPlate);
                    }
                }
                giNumberPlate = new UIMenuItem(LocalizedModGroupName(GroupName.License), Game.GetLocalizedString("CMOD_MOD_18_D"));
                gmPlate.AddItem(giNumberPlate);
                gmPlate.BindMenuToItem(mNumberPlate, giNumberPlate);
                gmPlate.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshLightsMenu()
        {
            try
            {
                gmLights.MenuItems.Clear();
                iHeadlights = new UIMenuItem(LocalizedModGroupName(GroupName.Headlights), Game.GetLocalizedString("CMOD_MOD_47_D"));
                gmLights.AddItem(iHeadlights);
                gmLights.BindMenuToItem(mHeadlights, iHeadlights);
                if (veh.HasBone("neon_b"))
                {
                    giNeonKits = new UIMenuItem(LocalizedModGroupName(GroupName.NeonKits), Game.GetLocalizedString("CMOD_MOD_6_D"));
                    gmLights.AddItem(giNeonKits);
                    gmLights.BindMenuToItem(gmNeonKits, giNeonKits);
                }
                gmLights.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        private static bool HasNeonLayoutInstalled()
        {
            return veh.IsNeonLightsOn(VehicleNeonLight.Back)
                || veh.IsNeonLightsOn(VehicleNeonLight.Front)
                || veh.IsNeonLightsOn(VehicleNeonLight.Left)
                || veh.IsNeonLightsOn(VehicleNeonLight.Right);
        }

        public static void RefreshNeonKitsMenu()
        {
            try
            {
                gmNeonKits.MenuItems.Clear();
                iNeon = new UIMenuItem(LocalizedModGroupName(GroupName.NeonLayout));
                gmNeonKits.AddItem(iNeon);
                gmNeonKits.BindMenuToItem(mNeon, iNeon);
                if ((veh.ClassType != VehicleClass.Motorcycles || veh.Model.ToString().Equals("blazer4", StringComparison.OrdinalIgnoreCase)) && HasNeonLayoutInstalled())
                {
                    iNeonColor = new UIMenuItem(LocalizedModGroupName(GroupName.NeonColor), Game.GetLocalizedString("CMOD_MOD_6_D"));
                    gmNeonKits.AddItem(iNeonColor);
                    gmNeonKits.BindMenuToItem(mNeonColor, iNeonColor);
                }
                gmNeonKits.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshNeonMenu()
        {
            try
            {
                mNeon.MenuItems.Clear();

                iNeon = new UIMenuItem(Game.GetLocalizedString("CMOD_NEONLAY_0"));
                {
                    var __with1 = iNeon;
                    if (NeonLayout() == NeonLayouts.None)
                    {
                        __with1.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        __with1.Tag = new ModClass((int)NeonLayouts.None, 0);
                    }
                    else
                    {
                        __with1.Tag = new ModClass((int)NeonLayouts.None, 0);
                    }
                }
                mNeon.AddItem(iNeon);
                iNeon = new UIMenuItem(Game.GetLocalizedString("CMOD_NEONLAY_1"));
                {
                    var __with1 = iNeon;
                    if (NeonLayout() == NeonLayouts.Front)
                    {
                        __with1.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        __with1.Tag = new ModClass((int)NeonLayouts.Front, 0);
                    }
                    else
                    {
                        __with1.SetRightLabel($"${1000}");
                        __with1.Tag = new ModClass((int)NeonLayouts.Front, 1000);
                    }
                }
                mNeon.AddItem(iNeon);
                iNeon = new UIMenuItem(Game.GetLocalizedString("CMOD_NEONLAY_2"));
                {
                    var __with1 = iNeon;
                    if (NeonLayout() == NeonLayouts.Back)
                    {
                        __with1.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        __with1.Tag = new ModClass((int)NeonLayouts.Back, 0);
                    }
                    else
                    {
                        __with1.SetRightLabel($"${1000}");
                        __with1.Tag = new ModClass((int)NeonLayouts.Back, 1000);
                    }
                }
                mNeon.AddItem(iNeon);
                iNeon = new UIMenuItem(Game.GetLocalizedString("CMOD_NEONLAY_3"));
                {
                    var __with1 = iNeon;
                    if (NeonLayout() == NeonLayouts.Sides)
                    {
                        __with1.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        __with1.Tag = new ModClass((int)NeonLayouts.Sides, 0);
                    }
                    else
                    {
                        __with1.SetRightLabel($"${1250}");
                        __with1.Tag = new ModClass((int)NeonLayouts.Sides, 1250);
                    }
                }
                mNeon.AddItem(iNeon);
                iNeon = new UIMenuItem(Game.GetLocalizedString("CMOD_NEONLAY_4"));
                {
                    var __with1 = iNeon;
                    if (NeonLayout() == NeonLayouts.FrontAndBack)
                    {
                        __with1.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        __with1.Tag = new ModClass((int)NeonLayouts.FrontAndBack, 0);
                    }
                    else
                    {
                        __with1.SetRightLabel($"${1800}");
                        __with1.Tag = new ModClass((int)NeonLayouts.FrontAndBack, 1800);
                    }
                }
                mNeon.AddItem(iNeon);
                iNeon = new UIMenuItem(Game.GetLocalizedString("CMOD_NEONLAY_5"));
                {
                    var __with1 = iNeon;
                    if (NeonLayout() == NeonLayouts.FrontAndSides)
                    {
                        __with1.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        __with1.Tag = new ModClass((int)NeonLayouts.FrontAndSides, 0);
                    }
                    else
                    {
                        __with1.SetRightLabel($"${2000}");
                        __with1.Tag = new ModClass((int)NeonLayouts.FrontAndSides, 2000);
                    }
                }
                mNeon.AddItem(iNeon);
                iNeon = new UIMenuItem(Game.GetLocalizedString("CMOD_NEONLAY_6"));
                {
                    var __with1 = iNeon;
                    if (NeonLayout() == NeonLayouts.BackAndSides)
                    {
                        __with1.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        __with1.Tag = new ModClass((int)NeonLayouts.BackAndSides, 0);
                    }
                    else
                    {
                        __with1.SetRightLabel($"${2000}");
                        __with1.Tag = new ModClass((int)NeonLayouts.BackAndSides, 2000);
                    }
                }
                mNeon.AddItem(iNeon);
                iNeon = new UIMenuItem(Game.GetLocalizedString("CMOD_NEONLAY_7"));
                {
                    var __with1 = iNeon;
                    if (NeonLayout() == NeonLayouts.FrontBackAndSides)
                    {
                        __with1.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        __with1.Tag = new ModClass((int)NeonLayouts.FrontBackAndSides, 0);
                    }
                    else
                    {
                        __with1.SetRightLabel($"${3000}");
                        __with1.Tag = new ModClass((int)NeonLayouts.FrontBackAndSides, 3000);
                    }
                }
                mNeon.AddItem(iNeon);
                mNeon.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshResprayMenu()
        {
            try
            {
                gmRespray.MenuItems.Clear();
                giPrimaryCol = new UIMenuItem(LocalizedModGroupName(GroupName.PrimaryColor), Game.GetLocalizedString("CMOD_MOD_6_D"));
                gmRespray.AddItem(giPrimaryCol);
                gmRespray.BindMenuToItem(mPrimaryColor, giPrimaryCol);
                giSecondaryCol = new UIMenuItem(LocalizedModGroupName(GroupName.SecondaryColor), Game.GetLocalizedString("CMOD_MOD_6_D"));
                gmRespray.AddItem(giSecondaryCol);
                gmRespray.BindMenuToItem(mSecondaryColor, giSecondaryCol);
                giCustomPrimaryCol = new UIMenuItem("Custom Primary", Game.GetLocalizedString("CMOD_MOD_6_D"));
                gmRespray.AddItem(giCustomPrimaryCol);
                gmRespray.BindMenuToItem(mCustomPrimaryColor, giCustomPrimaryCol);
                giCustomSecondaryCol = new UIMenuItem("Custom Secondary", Game.GetLocalizedString("CMOD_MOD_6_D"));
                gmRespray.AddItem(giCustomSecondaryCol);
                gmRespray.BindMenuToItem(mCustomSecondaryColor, giCustomSecondaryCol);
                if (SupportsResprayAccentColor())
                {
                    iDashboardColor = new UIMenuItem(LocalizedModGroupName(GroupName.AccentColor), Game.GetLocalizedString("CMOD_MOD_6_D"));
                    gmRespray.AddItem(iDashboardColor);
                    gmRespray.BindMenuToItem(mLightsColor, iDashboardColor);
                }
                if (SupportsResprayTrimColor())
                {
                    iTrimColor = new UIMenuItem(LocalizedModGroupName(GroupName.TrimColor), Game.GetLocalizedString("CMOD_MOD_6_D"));
                    gmRespray.AddItem(iTrimColor);
                    gmRespray.BindMenuToItem(mTrimColor, iTrimColor);
                }
                gmRespray.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshPrimaryColorMenu()
        {
            try
            {
                mPrimaryColor.MenuItems.Clear();
                iPrimaryChromeColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Chrome), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mPrimaryColor.AddItem(iPrimaryChromeColor);
                mPrimaryColor.BindMenuToItem(mPrimaryChromeColor, iPrimaryChromeColor);
                iPrimaryClassicColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Classic), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mPrimaryColor.AddItem(iPrimaryClassicColor);
                mPrimaryColor.BindMenuToItem(mPrimaryClassicColor, iPrimaryClassicColor);
                iPrimaryUtilityColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Utility), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mPrimaryColor.AddItem(iPrimaryUtilityColor);
                mPrimaryColor.BindMenuToItem(mPrimaryUtilityColor, iPrimaryUtilityColor);
                iPrimaryWornColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Worn), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mPrimaryColor.AddItem(iPrimaryWornColor);
                mPrimaryColor.BindMenuToItem(mPrimaryWornColor, iPrimaryWornColor);
                iPrimarySpecialSolidColor = new UIMenuItem(LocalizedColorGroupName(ColorType.SpecialSolid), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mPrimaryColor.AddItem(iPrimarySpecialSolidColor);
                mPrimaryColor.BindMenuToItem(mPrimarySpecialSolidColor, iPrimarySpecialSolidColor);
                iPrimaryMatteColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Matte), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mPrimaryColor.AddItem(iPrimaryMatteColor);
                mPrimaryColor.BindMenuToItem(mPrimaryMatteColor, iPrimaryMatteColor);
                iPrimaryMetallicColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Metallic), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mPrimaryColor.AddItem(iPrimaryMetallicColor);
                mPrimaryColor.BindMenuToItem(mPrimaryMetallicColor, iPrimaryMetallicColor);
                iPrimaryMetalsColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Metals), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mPrimaryColor.AddItem(iPrimaryMetalsColor);
                mPrimaryColor.BindMenuToItem(mPrimaryMetalsColor, iPrimaryMetalsColor);
                iPrimaryPearlescentColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Pearlescent), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mPrimaryColor.AddItem(iPrimaryPearlescentColor);
                mPrimaryColor.BindMenuToItem(mPrimaryPearlescentColor, iPrimaryPearlescentColor);
                if (AreChameleonColorsAvailable())
                {
                    iPrimaryChameleonColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Chameleon), Game.GetLocalizedString("CMOD_MOD_6_D"));
                    mPrimaryColor.AddItem(iPrimaryChameleonColor);
                    mPrimaryColor.BindMenuToItem(mPrimaryChameleonColor, iPrimaryChameleonColor);
                }
                mPrimaryColor.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshSecondaryColorMenu()
        {
            try
            {
                mSecondaryColor.MenuItems.Clear();
                iSecondaryChromeColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Chrome), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mSecondaryColor.AddItem(iSecondaryChromeColor);
                mSecondaryColor.BindMenuToItem(mSecondaryChromeColor, iSecondaryChromeColor);
                iSecondaryClassicColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Classic), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mSecondaryColor.AddItem(iSecondaryClassicColor);
                mSecondaryColor.BindMenuToItem(mSecondaryClassicColor, iSecondaryClassicColor);
                iSecondaryUtilityColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Utility), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mSecondaryColor.AddItem(iSecondaryUtilityColor);
                mSecondaryColor.BindMenuToItem(mSecondaryUtilityColor, iSecondaryUtilityColor);
                iSecondaryWornColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Worn), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mSecondaryColor.AddItem(iSecondaryWornColor);
                mSecondaryColor.BindMenuToItem(mSecondaryWornColor, iSecondaryWornColor);
                iSecondarySpecialSolidColor = new UIMenuItem(LocalizedColorGroupName(ColorType.SpecialSolid), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mSecondaryColor.AddItem(iSecondarySpecialSolidColor);
                mSecondaryColor.BindMenuToItem(mSecondarySpecialSolidColor, iSecondarySpecialSolidColor);
                iSecondaryMatteColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Matte), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mSecondaryColor.AddItem(iSecondaryMatteColor);
                mSecondaryColor.BindMenuToItem(mSecondaryMatteColor, iSecondaryMatteColor);
                iSecondaryMetallicColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Metallic), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mSecondaryColor.AddItem(iSecondaryMetallicColor);
                mSecondaryColor.BindMenuToItem(mSecondaryMetallicColor, iSecondaryMetallicColor);
                iSecondaryMetalsColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Metals), Game.GetLocalizedString("CMOD_MOD_6_D"));
                mSecondaryColor.AddItem(iSecondaryMetalsColor);
                mSecondaryColor.BindMenuToItem(mSecondaryMetalsColor, iSecondaryMetalsColor);
                if (AreChameleonColorsAvailable())
                {
                    iSecondaryChameleonColor = new UIMenuItem(LocalizedColorGroupName(ColorType.Chameleon), Game.GetLocalizedString("CMOD_MOD_6_D"));
                    mSecondaryColor.AddItem(iSecondaryChameleonColor);
                    mSecondaryColor.BindMenuToItem(mSecondaryChameleonColor, iSecondaryChameleonColor);
                }
                mSecondaryColor.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        private static int GetColorFamilyOrder(string colorName, Color? rgbColor = null)
        {
            string name = (colorName ?? string.Empty).ToUpperInvariant();
            string[][] chromaticFamilies =
            {
                new[] { "RED", "BURGUNDY", "CABERNET", "GARNET", "CRIMSON", "SCARLET", "VERMILLION", "LAVA", "WINE" },
                new[] { "PINK", "SALMON", "ROSE" },
                new[] { "ORANGE", "COPPER" },
                new[] { "YELLOW", "GOLD" },
                new[] { "GREEN", "LIME", "OLIVE", "FOREST", "FOLIAGE", "TEAL", "TURQUOISE", "CYAN", "AQUA" },
                new[] { "BLUE", "NAVY", "AZURE", "SAXON", "MARINER", "HARBOR", "NAUTICAL" },
                new[] { "PURPLE", "MAGENTA", "VIOLET" },
                new[] { "BROWN", "BEIGE", "TAN", "CREAM", "CHOCOLATE", "SIENNA", "UMBER", "MAPLE", "SADDLE", "STRAW", "BISON", "BEECH", "SAND", "IVORY", "BRONZE", "CHAMPAGNE" },
            };

            int bestFamily = -1;
            int bestPosition = int.MaxValue;
            for (int family = 0; family < chromaticFamilies.Length; family++)
            {
                foreach (string keyword in chromaticFamilies[family])
                {
                    int position = name.IndexOf(keyword, StringComparison.Ordinal);
                    if (position >= 0 && position < bestPosition)
                    {
                        bestPosition = position;
                        bestFamily = family + 1;
                    }
                }
            }

            if (bestFamily >= 0)
            {
                return bestFamily;
            }

            if (name.Contains("BLACK") || name.Contains("GRAPHITE") || name.Contains("GREY") || name.Contains("GRAY") ||
                name.Contains("SILVER") || name.Contains("STEEL") || name.Contains("ALUMIN") || name.Contains("WHITE") ||
                name.Contains("CHROME") || name.Contains("GUNMETAL") || name.Contains("GUN METAL") || name.Contains("ALLOY"))
            {
                return 0;
            }

            if (rgbColor.HasValue)
            {
                Color color = rgbColor.Value;
                float saturation = color.GetSaturation();
                if (saturation < 0.12f)
                {
                    return 0;
                }

                float hue = color.GetHue();
                if (hue < 15f || hue >= 345f) return 1;
                if (hue < 345f && hue >= 320f) return 2;
                if (hue < 45f) return 3;
                if (hue < 70f) return 4;
                if (hue < 190f) return 5;
                if (hue < 260f) return 6;
                if (hue < 320f) return 7;
            }

            return 9;
        }

        private static int GetColorShadeOrder(string colorName)
        {
            string name = (colorName ?? string.Empty).ToUpperInvariant();
            if (name.Contains("BLACK") || name.Contains("MIDNIGHT") || name.Contains("DARK") || name.Contains("DEEP")) return 0;
            if (name.Contains("GRAPHITE") || name.Contains("ANTHRACITE") || name.Contains("GUNMETAL") || name.Contains("GUN METAL")) return 1;
            if (name.Contains("LIGHT") || name.Contains("BRIGHT") || name.Contains("BABY") || name.Contains("PALE") ||
                name.Contains("FROST") || name.Contains("PURE") || name.Contains("FLUORESCENT")) return 3;
            return 2;
        }

        private const int CustomResprayPrice = 2500;

        private static int GetResprayPrice(List<VehicleColor> palette, VehicleColor color)
        {
            if (palette == PearlescentColor) return 1100;
            if (IsChameleonResprayPalette(palette) || (palette == null && (int)color >= 161 && (int)color <= 222)) return 45000;
            if (palette == ChromeColor || (palette == null && ChromeColor.Contains(color))) return 1200;
            if (palette == MatteColor || (palette == null && MatteColor.Contains(color))) return 1000;
            if (palette == MetalColor || (palette == null && MetalColor.Contains(color))) return 900;
            if (palette == MetallicColor || (palette == null && !ClassicColor.Contains(color) && MetallicColor.Contains(color))) return 650;
            return 400;
        }

        public static void RefreshColorMenuFor(ref UIMenu menu, ref UIMenuItem item, List<VehicleColor> colorList, string prisecpear)
        {
            try
            {
                menu.MenuItems.Clear();
                VehicleColor equippedColor = prisecpear == "Primary"
                    ? GetCapturedVehiclePaintColor(veh, true)
                    : prisecpear == "Secondary" ? GetCapturedVehiclePaintColor(veh, false) : default(VehicleColor);
                var sortedColors = colorList
                    .Select(col => new { Color = col, Name = GetLocalizedColorName(col), SortName = GetColorSortName(col) })
                    .OrderBy(entry => GetColorFamilyOrder(entry.SortName))
                    .ThenBy(entry => GetColorShadeOrder(entry.SortName))
                    .ThenBy(entry => entry.Name, StringComparer.CurrentCultureIgnoreCase)
                    .ThenBy(entry => (int)entry.Color);

                foreach (var entry in sortedColors)
                {
                    VehicleColor col = entry.Color;
                    int price = GetResprayPrice(colorList, col);
                    item = new UIMenuItem(entry.Name);
                    {
                        var __with1 = item;
                        if (prisecpear == "Primary")
                        {
                            if (!veh.Mods.IsPrimaryColorCustom && equippedColor == col)
                            {
                                __with1.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                __with1.Tag = new ModClass((int)col, 0);
                            }
                            else
                            {
                                item.SetRightLabel($"${price}");
                                __with1.Tag = new ModClass((int)col, price);
                            }
                        }
                        else if (prisecpear == "Secondary")
                        {
                            if (!veh.Mods.IsSecondaryColorCustom && equippedColor == col)
                            {
                                __with1.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                __with1.Tag = new ModClass((int)col, 0);
                            }
                            else
                            {
                                item.SetRightLabel($"${price}");
                                __with1.Tag = new ModClass((int)col, price);
                            }
                        }
                        else if (prisecpear == "Pearlescent")
                        {
                            if (veh.Mods.PearlescentColor == col)
                            {
                                __with1.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                __with1.Tag = new ModClass((int)col, 0);
                            }
                            else
                            {
                                item.SetRightLabel($"${price}");
                                __with1.Tag = new ModClass((int)col, price);
                            }
                        }
                    }
                    menu.AddItem(item);
                }
                menu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void RefreshRGBColorMenuFor(ref UIMenu menu, ref UIMenuItem item, string neonsmoke)
        {
            try
            {
                menu.MenuItems.Clear();
                var removeList = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "R", "G", "B", "A", "IsKnownColor", "IsEmpty", "IsNamedColor", "IsSystemColor", "Name", "Transparent"
                };

                IEnumerable<Reflection.PropertyInfo> colorProperties = typeof(Color).GetProperties();
                bool sortResprayColors = string.Equals(neonsmoke, "Primary", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(neonsmoke, "Secondary", StringComparison.OrdinalIgnoreCase);
                bool sortSmokeColors = string.Equals(neonsmoke, "Smoke", StringComparison.OrdinalIgnoreCase);
                bool sortNeonColors = string.Equals(neonsmoke, "Neon", StringComparison.OrdinalIgnoreCase);
                bool smokeEnabled = sortSmokeColors && veh.IsToggleModOn(VehicleToggleMod.TireSmoke);
                if (sortSmokeColors)
                {
                    item = new UIMenuItem("Stock");
                    if (!smokeEnabled)
                    {
                        item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                    }
                    else
                    {
                        item.SetRightLabel("$200");
                    }
                    item.Tag = new RGBModClass(Color.Empty, smokeEnabled ? 200 : 0);
                    menu.AddItem(item);
                }

                if (sortResprayColors || sortSmokeColors || sortNeonColors)
                {
                    colorProperties = colorProperties
                        .Where(col => !removeList.Contains(col.Name))
                        .OrderBy(col =>
                        {
                            Color color = Color.FromName(col.Name);
                            string displayName = RegularExpressions.Regex.Replace(col.Name, "[A-Z]", " $0").Trim();
                            return GetColorFamilyOrder(displayName, color);
                        })
                        .ThenBy(col => Color.FromName(col.Name).GetBrightness())
                        .ThenBy(col => col.Name, StringComparer.CurrentCultureIgnoreCase);
                }

                foreach (Reflection.PropertyInfo col in colorProperties)
                {
                    if (removeList.Contains(col.Name))
                    {
                        continue;
                    }

                    item = new UIMenuItem(RegularExpressions.Regex.Replace(col.Name, "[A-Z]", " $0").Trim());
                    Color color = sortSmokeColors && col.Name == "Black"
                        ? Color.FromArgb(1, 1, 1)
                        : Color.FromName(col.Name);

                    if (string.Equals(neonsmoke, "Neon", StringComparison.OrdinalIgnoreCase))
                    {
                        if (veh.Mods.NeonLightsColor == color)
                        {
                            item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                            item.Tag = new RGBModClass(color, 0);
                        }
                        else
                        {
                            item.SetRightLabel("$200");
                            item.Tag = new RGBModClass(color, 200);
                        }
                    }
                    else if (string.Equals(neonsmoke, "Smoke", StringComparison.OrdinalIgnoreCase))
                    {
                        if (smokeEnabled && veh.Mods.TireSmokeColor.ToArgb() == color.ToArgb())
                        {
                            item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                            item.Tag = new RGBModClass(color, 0);
                        }
                        else
                        {
                            item.SetRightLabel("$200");
                            item.Tag = new RGBModClass(color, 200);
                        }
                    }
                    else if (string.Equals(neonsmoke, "Primary", StringComparison.OrdinalIgnoreCase))
                    {
                        bool equipped = veh.Mods.IsPrimaryColorCustom && veh.Mods.CustomPrimaryColor.ToArgb() == color.ToArgb();
                        if (equipped)
                        {
                            item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                            item.Tag = new RGBModClass(color, 0);
                        }
                        else
                        {
                            item.SetRightLabel($"${CustomResprayPrice}");
                            item.Tag = new RGBModClass(color, CustomResprayPrice);
                        }
                    }
                    else if (string.Equals(neonsmoke, "Secondary", StringComparison.OrdinalIgnoreCase))
                    {
                        bool equipped = veh.Mods.IsSecondaryColorCustom && veh.Mods.CustomSecondaryColor.ToArgb() == color.ToArgb();
                        if (equipped)
                        {
                            item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                            item.Tag = new RGBModClass(color, 0);
                        }
                        else
                        {
                            item.SetRightLabel($"${CustomResprayPrice}");
                            item.Tag = new RGBModClass(color, CustomResprayPrice);
                        }
                    }

                    menu.AddItem(item);
                }

                if (sortSmokeColors)
                {
                    Color patriotColor = Color.FromArgb(0, 0, 0);
                    item = new UIMenuItem("Patriot");
                    if (smokeEnabled && veh.Mods.TireSmokeColor.ToArgb() == patriotColor.ToArgb())
                    {
                        item.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        item.Tag = new RGBModClass(patriotColor, 0);
                    }
                    else
                    {
                        item.SetRightLabel("$200");
                        item.Tag = new RGBModClass(patriotColor, 200);
                    }
                    menu.AddItem(item);
                }

                menu.RefreshIndex();
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }
        #endregion

        public static void CreateMenus()
        {
            _menuSystemReady = false;
            _menuCreationFailures = 0;

            QuitMenu = NewUIMenu(ref QuitMenu, "CMOD_MOD_E", false, false, MainMenuCloseHandler, MainMenuItemSelectHandler, itemName: Game.GetLocalizedString("ITEM_EXIT"), itemDesc: Game.GetLocalizedString("collision_6p1r1v"));
            MainMenu = NewUIMenu(ref MainMenu, "CMOD_MOD_T", false, true, MainMenuCloseHandler, MainMenuItemSelectHandler);
            gmSpecialUpgrades = NewUIMenu(ref gmSpecialUpgrades, "SPECIAL UPGRADES", false, selectHandler: MainMenuItemSelectHandler);
            mUpgradeAW = NewUIMenu(ref mUpgradeAW, "ARENA PERFORMANCE", false, selectHandler: ModsMenuItemSelectHandler, indexChangeHandler: ArenaWarMenuIndexChangedHandler);
            gmBodywork = NewUIMenu(ref gmBodywork, "CMOD_BW_T", false, true, selectHandler: ModsMenuItemSelectHandler);
            gmBodyworkArena = NewUIMenu(ref gmBodyworkArena, "CMOD_BW_T", false, true, selectHandler: ModsMenuItemSelectHandler);
            gmRoofSelection = NewUIMenu(ref gmRoofSelection, "CMOD_ROF_T", false, true, RoofSelectionMenuCloseHandler);
            gmWeapon = NewUIMenu(ref gmWeapon, "PM_SCR_WEA", false, true, selectHandler: ModsMenuItemSelectHandler);
            mAerials = NewUIMenu(ref mAerials, "CMM_MOD_ST18", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mTrim = NewUIMenu(ref mTrim, "CMM_MOD_ST19", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mWindow = NewUIMenu(ref mWindow, "CMM_MOD_ST21", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mAdditionalBodywork = NewUIMenu(ref mAdditionalBodywork, "CMM_MOD_ST22", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mArchCover = NewUIMenu(ref mArchCover, "CMM_MOD_ST17", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmEngine = NewUIMenu(ref gmEngine, "CMM_MOD_GT3", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler);
            mEngine = NewUIMenu(ref mEngine, "CMM_MOD_GT3", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mNitro = NewUIMenu(ref mNitro, "CMM_MOD_TBOS", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mEngineBlock = NewUIMenu(ref mEngineBlock, "CMOD_EB_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mAirFilter = NewUIMenu(ref mAirFilter, "CMM_MOD_ST15", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mStruts = NewUIMenu(ref mStruts, "CMM_MOD_ST16", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmInterior = NewUIMenu(ref gmInterior, "CMM_MOD_GT1", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler);
            mColumnShifterLevers = NewUIMenu(ref mColumnShifterLevers, "CMM_MOD_ST9", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mDashboard = NewUIMenu(ref mDashboard, "CMM_MOD_ST4", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mLightsColor = NewUIMenu(ref mLightsColor, "CMM_MOD_ST26", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mDialDesign = NewUIMenu(ref mDialDesign, "CMM_MOD_ST5", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mOrnaments = NewUIMenu(ref mOrnaments, "CMM_MOD_ST3", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSeats = NewUIMenu(ref mSeats, "CMM_MOD_ST7", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSteeringWheels = NewUIMenu(ref mSteeringWheels, "CMM_MOD_ST8", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mTrimDesign = NewUIMenu(ref mTrimDesign, "CMM_MOD_ST2", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mTrimColor = NewUIMenu(ref mTrimColor, "CMOD_MOD_TRIM2", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mDoor = NewUIMenu(ref mDoor, "CMM_MOD_ST6", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmBumper = NewUIMenu(ref gmBumper, "CMOD_BUM_T", false, true, selectHandler: ModsMenuItemSelectHandler);
            mFBumper = NewUIMenu(ref mFBumper, "CMOD_BUMF_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mRBumper = NewUIMenu(ref mRBumper, "CMOD_BUMR_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSSkirt = NewUIMenu(ref mSSkirt, "CMOD_SS_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmWheels = NewUIMenu(ref gmWheels, "CMOD_WHE0_T", false, true, ModsMenuCloseHandler, WheelsMenuItemSelectHandler);
            gmWheelType = NewUIMenu(ref gmWheelType, "CMOD_WHE1_T", false, true, selectHandler: ModsMenuItemSelectHandler);
            gmMotorcycleWheelPosition = NewUIMenu(ref gmMotorcycleWheelPosition, "WHEEL POSITION", true, selectHandler: ModsMenuItemSelectHandler);
            mMotorcycleFrontWheel = NewUIMenu(ref mMotorcycleFrontWheel, "FRONT WHEEL", true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mMotorcycleRearWheel = NewUIMenu(ref mMotorcycleRearWheel, "REAR WHEEL", true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmBikeWheels = NewUIMenu(ref gmBikeWheels, GetLocalizedWheelTypeName(VehicleWheelType.BikeWheels).ToUpper(), true, selectHandler: ModsMenuItemSelectHandler);
            mSBikeWheels = NewUIMenu(ref mSBikeWheels, GetLocalizedWheelTypeName(VehicleWheelType.BikeWheels).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mCBikeWheels = NewUIMenu(ref mCBikeWheels, GetLocalizedWheelTypeName(VehicleWheelType.BikeWheels).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmHighEnd = NewUIMenu(ref gmHighEnd, GetLocalizedWheelTypeName(VehicleWheelType.HighEnd).ToUpper(), true, selectHandler: ModsMenuItemSelectHandler);
            mSHighEnd = NewUIMenu(ref mSHighEnd, GetLocalizedWheelTypeName(VehicleWheelType.HighEnd).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mCHighEnd = NewUIMenu(ref mCHighEnd, GetLocalizedWheelTypeName(VehicleWheelType.HighEnd).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmLowrider = NewUIMenu(ref gmLowrider, GetLocalizedWheelTypeName(VehicleWheelType.Lowrider).ToUpper(), true, selectHandler: ModsMenuItemSelectHandler);
            mSLowrider = NewUIMenu(ref mSLowrider, GetLocalizedWheelTypeName(VehicleWheelType.Lowrider).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mCLowrider = NewUIMenu(ref mCLowrider, GetLocalizedWheelTypeName(VehicleWheelType.Lowrider).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmMuscle = NewUIMenu(ref gmMuscle, GetLocalizedWheelTypeName(VehicleWheelType.Muscle).ToUpper(), true, selectHandler: ModsMenuItemSelectHandler);
            mSMuscle = NewUIMenu(ref mSMuscle, GetLocalizedWheelTypeName(VehicleWheelType.Muscle).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mCMuscle = NewUIMenu(ref mCMuscle, GetLocalizedWheelTypeName(VehicleWheelType.Muscle).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmOffroad = NewUIMenu(ref gmOffroad, GetLocalizedWheelTypeName(VehicleWheelType.Offroad).ToUpper(), true, selectHandler: ModsMenuItemSelectHandler);
            mSOffroad = NewUIMenu(ref mSOffroad, GetLocalizedWheelTypeName(VehicleWheelType.Offroad).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mCOffroad = NewUIMenu(ref mCOffroad, GetLocalizedWheelTypeName(VehicleWheelType.Offroad).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmSport = NewUIMenu(ref gmSport, GetLocalizedWheelTypeName(VehicleWheelType.Sport).ToUpper(), true, selectHandler: ModsMenuItemSelectHandler);
            mSSport = NewUIMenu(ref mSSport, GetLocalizedWheelTypeName(VehicleWheelType.Sport).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mCSport = NewUIMenu(ref mCSport, GetLocalizedWheelTypeName(VehicleWheelType.Sport).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmSUV = NewUIMenu(ref gmSUV, GetLocalizedWheelTypeName(VehicleWheelType.SUV).ToUpper(), true, selectHandler: ModsMenuItemSelectHandler);
            mSSUV = NewUIMenu(ref mSSUV, GetLocalizedWheelTypeName(VehicleWheelType.SUV).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mCSUV = NewUIMenu(ref mCSUV, GetLocalizedWheelTypeName(VehicleWheelType.SUV).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmTuner = NewUIMenu(ref gmTuner, GetLocalizedWheelTypeName(VehicleWheelType.Tuner).ToUpper(), true, selectHandler: ModsMenuItemSelectHandler);
            mSTuner = NewUIMenu(ref mSTuner, GetLocalizedWheelTypeName(VehicleWheelType.Tuner).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mCTuner = NewUIMenu(ref mCTuner, GetLocalizedWheelTypeName(VehicleWheelType.Tuner).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mBennysOriginals = NewUIMenu(ref mBennysOriginals, GetLocalizedWheelTypeName((VehicleWheelType)8).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mBespoke = NewUIMenu(ref mBespoke, GetLocalizedWheelTypeName((VehicleWheelType)9).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mRacing = NewUIMenu(ref mRacing, GetLocalizedWheelTypeName((VehicleWheelType)10).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mStreet = NewUIMenu(ref mStreet, GetLocalizedWheelTypeName((VehicleWheelType)11).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mTrack = NewUIMenu(ref mTrack, GetLocalizedWheelTypeName((VehicleWheelType)12).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mRimColor = NewUIMenu(ref mRimColor, LocalizedModGroupName(GroupName.WheelColor).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmTires = NewUIMenu(ref gmTires, GetLocalizedMenuText("CMOD_TYR_T", "Tires"), true, ModsMenuCloseHandler, WheelsMenuItemSelectHandler);
            mTires = NewUIMenu(ref mTires, GetLocalizedMenuText("CMOD_MOD_TYR1", "Tire Design"), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mTireEnhancements = NewUIMenu(ref mTireEnhancements, GetLocalizedMenuText("CMOD_MOD_TYR2", "Tire Enhancements"), true, ModsMenuCloseHandler, WheelsMenuItemSelectHandler);
            mTireSmoke = NewUIMenu(ref mTireSmoke, GetLocalizedMenuText("CMOD_MOD_TYR3", "Tire Smoke").ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmPlate = NewUIMenu(ref gmPlate, "CMM_MOD_GT2", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler);
            mPlateHolder = NewUIMenu(ref mPlateHolder, "CMOD_PLH_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mVanityPlates = NewUIMenu(ref mVanityPlates, "CMM_MOD_ST1", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mNumberPlate = NewUIMenu(ref mNumberPlate, "CMOD_MOD_PLA2", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmLights = NewUIMenu(ref gmLights, "CMOD_LGT_T", false, true, ModsMenuCloseHandler);
            mHeadlights = NewUIMenu(ref mHeadlights, "CMOD_HED_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmNeonKits = NewUIMenu(ref gmNeonKits, "CMOD_MOD_LGT_N", true, true);
            mNeon = NewUIMenu(ref mNeon, "CMOD_NEON_0", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mNeonColor = NewUIMenu(ref mNeonColor, "CMOD_NEON_1", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            gmRespray = NewUIMenu(ref gmRespray, "CMOD_COL0_T", false, true);
            mCustomPrimaryColor = NewUIMenu(ref mCustomPrimaryColor, "CUSTOM PRIMARY", true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mCustomSecondaryColor = NewUIMenu(ref mCustomSecondaryColor, "CUSTOM SECONDARY", true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mPrimaryColor = NewUIMenu(ref mPrimaryColor, "CMOD_COL1_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mPrimaryClassicColor = NewUIMenu(ref mPrimaryClassicColor, "CMOD_COL0_0", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mPrimaryUtilityColor = NewUIMenu(ref mPrimaryUtilityColor, "CMOD_COL0_0", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mPrimaryWornColor = NewUIMenu(ref mPrimaryWornColor, "CMOD_COL0_0", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mPrimarySpecialSolidColor = NewUIMenu(ref mPrimarySpecialSolidColor, "CMOD_COL0_0", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mPrimaryChromeColor = NewUIMenu(ref mPrimaryChromeColor, "CMOD_COL0_0", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mPrimaryMetallicColor = NewUIMenu(ref mPrimaryMetallicColor, "CMOD_COL0_0", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mPrimaryMetalsColor = NewUIMenu(ref mPrimaryMetalsColor, "CMOD_COL0_0", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mPrimaryMatteColor = NewUIMenu(ref mPrimaryMatteColor, "CMOD_COL0_0", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mPrimaryPearlescentColor = NewUIMenu(ref mPrimaryPearlescentColor, "CMOD_COL0_0", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mPrimaryChameleonColor = NewUIMenu(ref mPrimaryChameleonColor, LocalizedColorGroupName(ColorType.Chameleon).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSecondaryColor = NewUIMenu(ref mSecondaryColor, "CMOD_COL1_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSecondaryClassicColor = NewUIMenu(ref mSecondaryClassicColor, "CMOD_COL0_1", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSecondaryUtilityColor = NewUIMenu(ref mSecondaryUtilityColor, "CMOD_COL0_1", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSecondaryWornColor = NewUIMenu(ref mSecondaryWornColor, "CMOD_COL0_1", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSecondarySpecialSolidColor = NewUIMenu(ref mSecondarySpecialSolidColor, "CMOD_COL0_1", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSecondaryChromeColor = NewUIMenu(ref mSecondaryChromeColor, "CMOD_COL0_1", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSecondaryMetallicColor = NewUIMenu(ref mSecondaryMetallicColor, "CMOD_COL0_1", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSecondaryMetalsColor = NewUIMenu(ref mSecondaryMetalsColor, "CMOD_COL0_1", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSecondaryMatteColor = NewUIMenu(ref mSecondaryMatteColor, "CMOD_COL0_1", true, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSecondaryChameleonColor = NewUIMenu(ref mSecondaryChameleonColor, LocalizedColorGroupName(ColorType.Chameleon).ToUpper(), true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mExhaust = NewUIMenu(ref mExhaust, "CMOD_EXH_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mFender = NewUIMenu(ref mFender, "CMOD_WNG_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mRFender = NewUIMenu(ref mRFender, "CMOD_WNG_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mFrame = NewUIMenu(ref mFrame, "CMOD_RC_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mGrille = NewUIMenu(ref mGrille, "CMOD_GRL_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mHood = NewUIMenu(ref mHood, "CMOD_BON_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mHorn = NewUIMenu(ref mHorn, "CMOD_HRN_T", false, true, ModsMenuCloseHandler);
            mHornStandard = NewUIMenu(ref mHornStandard, "STANDARD", false, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mHornMusical = NewUIMenu(ref mHornMusical, "MUSICAL", false, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mHornLoop = NewUIMenu(ref mHornLoop, "LOOP", false, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mHydraulics = NewUIMenu(ref mHydraulics, "CMM_MOD_ST13", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mLivery = NewUIMenu(ref mLivery, "CMM_MOD_ST23", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mTornadoC = NewUIMenu(ref mTornadoC, "Roof", true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mPlaques = NewUIMenu(ref mPlaques, "CMM_MOD_ST10", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mRoof = NewUIMenu(ref mRoof, "CMOD_ROF_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSpeakers = NewUIMenu(ref mSpeakers, "CMM_MOD_S11", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSpoilers = NewUIMenu(ref mSpoilers, "CMOD_SPO_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mTank = NewUIMenu(ref mTank, "CMM_MOD_ST20", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mTrunk = NewUIMenu(ref mTrunk, "CMOD_TR_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mTurbo = NewUIMenu(ref mTurbo, "CMOD_TUR_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSuspension = NewUIMenu(ref mSuspension, "CMOD_SUS_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mArmor = NewUIMenu(ref mArmor, "CMOD_ARM_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mBrakes = NewUIMenu(ref mBrakes, "CMOD_BRA_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mTransmission = NewUIMenu(ref mTransmission, "CMOD_GBX_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mTint = NewUIMenu(ref mTint, "CMOD_WIN_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            // Motorcycles
            mShifter = NewUIMenu(ref mShifter, "CMOD_SHIFTER_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mFMudguard = NewUIMenu(ref mFMudguard, "CMOD_FMUD_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mBSeat = NewUIMenu(ref mBSeat, "CMM_MOD_ST7", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mOilTank = NewUIMenu(ref mOilTank, "CMM_MOD_ST29", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mRMudguard = NewUIMenu(ref mRMudguard, "CMOD_RMUD_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mFuelTank = NewUIMenu(ref mFuelTank, "CMOD_FUL_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mBeltDriveCovers = NewUIMenu(ref mBeltDriveCovers, "CMOD_MOD_BLT", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mBEngineBlock = NewUIMenu(ref mBEngineBlock, "CMOD_EB_T", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mBAirFilter = NewUIMenu(ref mBAirFilter, "CMM_MOD_ST15", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mBTank = NewUIMenu(ref mBTank, "CMM_MOD_ST20", false, true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mBackrests = NewUIMenu(ref mBackrests, "BACKRESTS", true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mWindshields = NewUIMenu(ref mWindshields, "WINDSHIELDS", true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mMotorcycleSeats = NewUIMenu(ref mMotorcycleSeats, "SEATS", true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);
            mSaddleBags = NewUIMenu(ref mSaddleBags, "SADDLE BAGS", true, ModsMenuCloseHandler, ModsMenuItemSelectHandler, ModsMenuIndexChangedHandler);

            _menuSystemReady = _menuCreationFailures == 0
                && _menuPool != null
                && MainMenu != null
                && QuitMenu != null;

            if (!_menuSystemReady)
            {
                Logger.Log("CreateMenus incomplete. failures=" + _menuCreationFailures
                    + ", pool=" + (_menuPool != null)
                    + ", mainMenu=" + (MainMenu != null)
                    + ", quitMenu=" + (QuitMenu != null));
            }
        }



        #region Menu Event Handlers

        public static void WheelsMenuItemSelectHandler(UIMenu sender, UIMenuItem selectedItem, int index)
        {
            if (sender == gmWheels)
            {
                RefreshTyresMenu();
            }
            else if (sender == gmTires)
            {
                if (selectedItem == giTireDesign)
                {
                    RefreshTyresMenu();
                }
            }
            else if (sender == mTireEnhancements && (selectedItem == iStandardTires || selectedItem == iBPTires))
            {
                if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                {
                    if (!CanAffordPurchase(GetPurchasePrice(selectedItem)))
                    {
                        return;
                    }

                    foreach (UIMenuItem item in sender.MenuItems)
                    {
                        if (item.RightBadge == UIMenuItem.BadgeStyle.Car)
                        {
                            item.SetRightBadge(UIMenuItem.BadgeStyle.Tick);
                        }
                    }

                    veh.CanTiresBurst = selectedItem == iStandardTires;
                    selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                    selectedItem.SetRightLabel(null);
                    Game.Player.Money = (Game.Player.Money - Convert.ToInt32(selectedItem.Tag));
                    selectedItem.Tag = 0;
                    lastVehMemory.BulletProofTires = veh.CanTiresBurst;
                    MarkWorkshopVehicleAsOwned(veh);
                }
            }
        }

        private static bool IsConfirmedBodyResprayMenu(UIMenu sender)
        {
            return sender == mPrimaryChromeColor || sender == mPrimaryClassicColor
                || sender == mPrimaryUtilityColor || sender == mPrimaryWornColor
                || sender == mPrimarySpecialSolidColor || sender == mPrimaryChameleonColor
                || sender == mPrimaryMatteColor || sender == mPrimaryMetalsColor
                || sender == mPrimaryMetallicColor || sender == mPrimaryPearlescentColor
                || sender == mSecondaryChromeColor || sender == mSecondaryClassicColor
                || sender == mSecondaryUtilityColor || sender == mSecondaryWornColor
                || sender == mSecondarySpecialSolidColor || sender == mSecondaryChameleonColor
                || sender == mSecondaryMatteColor || sender == mSecondaryMetallicColor
                || sender == mSecondaryMetalsColor || sender == mCustomPrimaryColor
                || sender == mCustomSecondaryColor;
        }

        public static void ModsMenuItemSelectHandler(UIMenu sender, UIMenuItem selectedItem, int index)
        {
            try
            {
                if (sender == mNeonColor && !HasNeonLayoutInstalled())
                {
                    return;
                }

                if (IsHornOptionMenu(sender) && selectedItem.RightBadge == UIMenuItem.BadgeStyle.Car)
                {
                    return;
                }

                if (!CanAffordPurchase(GetPurchasePrice(selectedItem)))
                {
                    return;
                }

                bool buyingUnequippedOption = selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car;
                foreach (UIMenuItem i in sender.MenuItems)
                {
                    if (i.RightBadge == UIMenuItem.BadgeStyle.Car)
                    {
                        i.SetRightBadge(UIMenuItem.BadgeStyle.Tick);
                    }
                }

                // Arena War Upgrade
                if (sender == mUpgradeAW)
                {
                    GTA.UI.Screen.FadeOut(1000);
                    Script.Wait(1000);
                    Vehicle newAWVeh = World.CreateVehicle(((ArenaWarVehicle)(selectedItem.Tag)).Model, veh.Position, veh.Heading);
                    TransferWorkshopVehicleIdentity(veh, newAWVeh);
                    newAWVeh.InstallModKit();
                    ApplySavedVehiclePaint(newAWVeh, lastVehMemory);
                    newAWVeh.Mods.DashboardColor = lastVehMemory.LightsColor;
                    newAWVeh.Mods.PearlescentColor = lastVehMemory.PearlescentColor;
                    newAWVeh.Mods.TrimColor = lastVehMemory.TrimColor;
                    newAWVeh.Mods.RimColor = lastVehMemory.RimColor;
                    newAWVeh.Mods.NeonLightsColor = lastVehMemory.NeonLightsColor;
                    newAWVeh.Mods.TireSmokeColor = lastVehMemory.TireSmokeColor;

                    newAWVeh.SetWheelType(lastVehMemory.WheelType);
                    newAWVeh.SetMod(VehicleMod.Aerials, lastVehMemory.Aerials, false);
                    newAWVeh.SetMod(VehicleMod.AirFilter, lastVehMemory.AirFilter, false);
                    newAWVeh.SetMod(VehicleMod.ArchCover, lastVehMemory.ArchCover, false);
                    newAWVeh.SetMod(VehicleMod.Armor, lastVehMemory.Armor, false);
                    newAWVeh.SetMod(VehicleMod.RearWheel, lastVehMemory.BackWheels, false);
                    newAWVeh.SetMod(VehicleMod.Brakes, lastVehMemory.Brakes, false);
                    newAWVeh.SetMod(VehicleMod.ColumnShifterLevers, lastVehMemory.ColumnShifterLevers, false);
                    newAWVeh.SetMod(VehicleMod.Dashboard, lastVehMemory.Dashboard, false);
                    newAWVeh.SetMod(VehicleMod.DialDesign, lastVehMemory.DialDesign, false);
                    newAWVeh.SetMod(VehicleMod.DoorSpeakers, lastVehMemory.DoorSpeakers, false);
                    newAWVeh.SetMod(VehicleMod.Engine, lastVehMemory.Engine, false);
                    newAWVeh.SetMod(VehicleMod.EngineBlock, lastVehMemory.EngineBlock, false);
                    newAWVeh.SetMod(VehicleMod.Exhaust, lastVehMemory.Exhaust, false);
                    newAWVeh.SetMod(VehicleMod.Fender, lastVehMemory.Fender, false);
                    newAWVeh.SetMod(VehicleMod.Frame, lastVehMemory.Frame, false);
                    newAWVeh.SetMod(VehicleMod.FrontBumper, lastVehMemory.FrontBumper, false);
                    newAWVeh.SetMod(VehicleMod.FrontWheel, lastVehMemory.FrontWheels, false);
                    newAWVeh.SetMod(VehicleMod.Grille, lastVehMemory.Grille, false);
                    newAWVeh.SetMod(VehicleMod.Hood, lastVehMemory.Hood, false);
                    newAWVeh.SetMod(VehicleMod.Horns, lastVehMemory.Horns, false);
                    newAWVeh.SetMod(VehicleMod.Hydraulics, lastVehMemory.Hydraulics, false);
                    newAWVeh.SetPrimaryLivery(lastVehMemory.Livery);
                    newAWVeh.SetLivery2(lastVehMemory.Livery2);
                    newAWVeh.SetMod(VehicleMod.Ornaments, lastVehMemory.Ornaments, false);
                    newAWVeh.SetMod(VehicleMod.Plaques, lastVehMemory.Plaques, false);
                    newAWVeh.SetMod(VehicleMod.PlateHolder, lastVehMemory.PlateHolder, false);
                    newAWVeh.SetMod(VehicleMod.RearBumper, lastVehMemory.RearBumper, false);
                    newAWVeh.SetMod(VehicleMod.RightFender, lastVehMemory.RightFender, false);
                    newAWVeh.SetMod(VehicleMod.Roof, lastVehMemory.Roof, false);
                    newAWVeh.SetMod(VehicleMod.Seats, lastVehMemory.Seats, false);
                    newAWVeh.SetMod(VehicleMod.SideSkirt, lastVehMemory.SideSkirt, false);
                    newAWVeh.SetMod(VehicleMod.Speakers, lastVehMemory.Speakers, false);
                    newAWVeh.SetMod(VehicleMod.Spoilers, lastVehMemory.Spoilers, false);
                    newAWVeh.SetMod(VehicleMod.SteeringWheels, lastVehMemory.SteeringWheels, false);
                    newAWVeh.SetMod(VehicleMod.Struts, lastVehMemory.Struts, false);
                    newAWVeh.SetMod(VehicleMod.Suspension, lastVehMemory.Suspension, false);
                    newAWVeh.SetMod(VehicleMod.Tank, lastVehMemory.Tank, false);
                    newAWVeh.SetMod(VehicleMod.Transmission, lastVehMemory.Transmission, false);
                    newAWVeh.SetMod(VehicleMod.Trim, lastVehMemory.Trim, false);
                    newAWVeh.SetMod(VehicleMod.TrimDesign, lastVehMemory.TrimDesign, false);
                    newAWVeh.SetMod(VehicleMod.Trunk, lastVehMemory.Trunk, false);
                    newAWVeh.SetMod(VehicleMod.VanityPlates, lastVehMemory.VanityPlates, false);
                    newAWVeh.SetMod(VehicleMod.Windows, lastVehMemory.Windows, false);
                    newAWVeh.SetMod((VehicleMod)47, lastVehMemory.AdditionalBodywork, false);
                    newAWVeh.ToggleMod(VehicleToggleMod.TireSmoke, lastVehMemory.TireSmokeEnabled);
                    newAWVeh.ToggleMod(VehicleToggleMod.Turbo, lastVehMemory.Turbo);
                    newAWVeh.ToggleMod(VehicleToggleMod.XenonHeadlights, lastVehMemory.Headlights);
                    newAWVeh.SetXenonHeadlightsColor(lastVehMemory.HeadlightsColor, newAWVeh.IsToggleModOn(VehicleToggleMod.XenonHeadlights));
                    newAWVeh.Mods.LicensePlateStyle = lastVehMemory.NumberPlate;
                    newAWVeh.Mods.LicensePlate = lastVehMemory.PlateNumbers;
                    newAWVeh.CanTiresBurst = lastVehMemory.BulletProofTires;
                    veh.Delete();
                    ply.Task.WarpIntoVehicle(newAWVeh, VehicleSeat.Driver);
                    veh = newAWVeh;
                    newAWVeh.InstallModKit();
                    lastVehMemory = CaptureWorkshopVehicleMemory();
                    isRepairing = true;
                    RefreshMenus();
                    MainMenu.Visible = true;
                    camera.RepositionFor(newAWVeh);
                    Script.Wait(1000);
                    GTA.UI.Screen.FadeIn(1000);
                    Game.Player.Money = (Game.Player.Money - ((ArenaWarVehicle)(selectedItem.Tag)).Price);
                    Function.Call((Hash)0x2206BF9A37B7F724UL, "MP_corona_switch_supermod", 0, true);
                    Function.Call(Hash.PLAY_SOUND_FRONTEND, -1, "Lowrider_Upgrade", "Lowrider_Super_Mod_Garage_Sounds", 1);
                    PlaySpeech("LR_UPGRADE_SUPERMOD");
                }

                // Performance Mods
                if (sender == mSuspension)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mi = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Suspension, mi.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mi.Price);
                        selectedItem.Tag = new ModClass(mi.ModID, 0);
                        lastVehMemory.Suspension = mi.ModID;
                        PlaySpeech("SHOP_SELL_SUSPENSION");
                    }
                }
                else if (sender == mArmor)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mi = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Armor, mi.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mi.Price);
                        selectedItem.Tag = new ModClass(mi.ModID, 0);
                        lastVehMemory.Armor = mi.ModID;
                        PlaySpeech("SHOP_SELL_ARMOUR");
                    }
                }
                else if (sender == mBrakes)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mi = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Brakes, mi.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mi.Price);
                        selectedItem.Tag = new ModClass(mi.ModID, 0);
                        lastVehMemory.Brakes = mi.ModID;
                        PlaySpeech("SHOP_SELL_BRAKES");
                    }
                }
                else if (sender == mTransmission)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mi = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Transmission, mi.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mi.Price);
                        selectedItem.Tag = new ModClass(mi.ModID, 0);
                        lastVehMemory.Transmission = mi.ModID;
                        PlaySpeech("SHOP_SELL_TRANS_UPGRADE");
                    }
                }
                else if (sender == mEngine)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mi = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Engine, mi.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mi.Price);
                        selectedItem.Tag = new ModClass(mi.ModID, 0);
                        lastVehMemory.Engine = mi.ModID;
                        PlaySpeech("SHOP_SELL_ENGINE_UPGRADE");
                    }
                }
                else if (sender == mNitro)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetInt(nitroMod, mc.ModID);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Nitro = mc.ModID;
                        PlaySpeech("SHOP_SELL_ENGINE_UPGRADE");
                    }
                }

                // Mods
                if (sender == mFBumper)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.FrontBumper, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.FrontBumper = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mRBumper)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.RearBumper, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.RearBumper = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mSSkirt)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.SideSkirt, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.SideSkirt = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mNumberPlate)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.Mods.LicensePlateStyle = (LicensePlateStyle)mc.ModID;
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.NumberPlate = (LicensePlateStyle)mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mHeadlights)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ToggleModClass tmc = (ToggleModClass)selectedItem.Tag;
                        veh.ToggleMod(VehicleToggleMod.XenonHeadlights, tmc.ModToggle);
                        veh.SetXenonHeadlightsColor(tmc.ModID, tmc.ModToggle);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - tmc.Price);
                        selectedItem.Tag = new ToggleModClass(tmc.ModToggle, tmc.ModID, 0);
                        lastVehMemory.Headlights = tmc.ModToggle;
                        lastVehMemory.HeadlightsColor = tmc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mArchCover)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.ArchCover, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.ArchCover = mc.ModID;
                        PlaySpeech("SHOP_SELL_COSMETICS");
                    }
                }
                else if (sender == mExhaust)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Exhaust, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Exhaust = mc.ModID;
                        PlaySpeech("SHOP_SELL_EXHAUST");
                    }
                }
                else if (sender == mFender)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Fender, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Fender = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mRFender)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.RightFender, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.RightFender = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mDoor)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.DoorSpeakers, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.DoorSpeakers = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mFrame)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Frame, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Frame = mc.ModID;
                        PlaySpeech("LR_SELL_EXCHASSIS_MOD");
                    }
                }
                else if (sender == mAerials)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Aerials, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Aerials = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mTrim)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Trim, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Trim = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mEngineBlock)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.EngineBlock, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.EngineBlock = mc.ModID;
                        PlaySpeech("LR_UPGRADE_ENGINE");
                    }
                }
                else if (sender == mAirFilter)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.AirFilter, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.AirFilter = mc.ModID;
                        PlaySpeech("LR_UPGRADE_ENGINE");
                    }
                }
                else if (sender == mStruts)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Struts, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Struts = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mColumnShifterLevers)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.ColumnShifterLevers, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.ColumnShifterLevers = mc.ModID;
                        PlaySpeech("LR_UPGRADE_GEARKNOB");
                    }
                }
                else if (sender == mDashboard)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Dashboard, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Dashboard = mc.ModID;
                        PlaySpeech("LR_SELL_SUPERMOD_INTERIOR");
                    }
                }
                else if (sender == mDialDesign)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.DialDesign, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.DialDesign = mc.ModID;
                        PlaySpeech("LR_SELL_SUPERMOD_INTERIOR");
                    }
                }
                else if (sender == mOrnaments)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Ornaments, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Ornaments = mc.ModID;
                        PlaySpeech("LR_SELL_DOLL");
                    }
                }
                else if (sender == mSeats)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Seats, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Seats = mc.ModID;
                        PlaySpeech("LR_SELL_SUPERMOD_INTERIOR");
                    }
                }
                else if (sender == mSteeringWheels)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.SteeringWheels, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.SteeringWheels = mc.ModID;
                        PlaySpeech("LR_SELL_SUPERMOD_INTERIOR");
                    }
                }
                else if (sender == mTrimDesign)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.TrimDesign, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.TrimDesign = mc.ModID;
                        PlaySpeech("LR_SELL_SUPERMOD_INTERIOR");
                    }
                }
                else if (sender == mPlateHolder)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.PlateHolder, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.PlateHolder = mc.ModID;
                        PlaySpeech("LR_UPGRADE_PLATEHOLDER");
                    }
                }
                else if (sender == mVanityPlates)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.VanityPlates, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.VanityPlates = mc.ModID;
                        PlaySpeech("LR_SELL_VANITYPLATE");
                    }
                }
                else if (sender == mGrille)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Grille, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Grille = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mHood)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Hood, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Hood = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (IsHornOptionMenu(sender))
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Horns, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Horns = mc.ModID;
                        UpdatePurchasedHornBadges(mc.ModID);
                        PlaySpeech("SHOP_SELL_HORN");
                    }
                }
                else if (sender == mHydraulics)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Hydraulics, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Hydraulics = mc.ModID;
                        PlaySpeech("LR_UPGRADE_HYDRAULICS");
                    }
                }
                else if (sender == mLivery)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetPrimaryLivery(mc.ModID);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Livery = mc.ModID;
                        PlaySpeech("LR_SELL_LIVERY");
                    }
                }
                else if (sender == mTornadoC)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetLivery2(mc.ModID);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Livery2 = mc.ModID;
                        PlaySpeech("LR_SELL_LIVERY");
                    }
                }
                else if (sender == mPlaques)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Plaques, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Plaques = mc.ModID;
                        PlaySpeech("LR_UPGRADE_PLAQUE");
                    }
                }
                else if (sender == mRoof)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Roof, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Roof = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mSpeakers)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Speakers, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Speakers = mc.ModID;
                        PlaySpeech("LR_UPGRADE_ICE");
                    }
                }
                else if (sender == mSpoilers)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Spoilers, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Spoilers = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mTank)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Tank, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Tank = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mTrunk)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Trunk, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Trunk = mc.ModID;
                        PlaySpeech("LR_UPGRADE_TRUNK");
                    }
                }
                else if (sender == mWindow)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Windows, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Windows = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mAdditionalBodywork)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod((VehicleMod)47, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.AdditionalBodywork = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mTurbo)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.ToggleMod(VehicleToggleMod.Turbo, mc.ModIDBool());
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModIDBool(), 0);
                        lastVehMemory.Turbo = mc.ModIDBool();
                        PlaySpeech("SHOP_SELL_TURBO");
                    }
                }
                else if (sender == mTint)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.Mods.WindowTint = (VehicleWindowTint)mc.ModID;
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Tint = (VehicleWindowTint)mc.ModID;
                        PlaySpeech("");
                    }
                }

                if (TryPurchaseMotorcycleSpecialMod(sender, selectedItem))
                {
                }
                // Bike Mods
                else if (sender == mShifter)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Fender, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Fender = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mFMudguard)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.FrontBumper, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.FrontBumper = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mBSeat)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Hood, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Hood = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mOilTank)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Grille, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Grille = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mRMudguard)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.RearBumper, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.RearBumper = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mFuelTank)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        VehicleMod fuelTankModType = veh.ClassType == VehicleClass.Motorcycles && _motorcycleFuelTankModType.HasValue
                            ? _motorcycleFuelTankModType.Value
                            : VehicleMod.Roof;

                        veh.SetMod(fuelTankModType, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        UpdateLastVehicleModMemory(fuelTankModType, mc.ModID);
                        PlaySpeech("");
                    }
                }
                else if (sender == mBeltDriveCovers)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Spoilers, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Spoilers = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mBEngineBlock)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Frame, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Frame = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mBAirFilter)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.SideSkirt, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.SideSkirt = mc.ModID;
                        PlaySpeech("");
                    }
                }
                else if (sender == mBTank)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.Tank, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.Tank = mc.ModID;
                        PlaySpeech("");
                    }
                }

                // Neons Mods
                if (sender == mNeon)
                {
                    ModClass mc = (ModClass)selectedItem.Tag;
                    switch ((NeonLayouts)mc.ModID)
                    {
                        case NeonLayouts.None:
                            if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                            {
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, false);
                                selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                selectedItem.SetRightLabel(null);
                                Game.Player.Money = Game.Player.Money - mc.Price;
                                selectedItem.Tag = new ModClass(mc.ModID, 0);
                                lastVehMemory.FrontNeon = false;
                                lastVehMemory.BackNeon = false;
                                lastVehMemory.LeftNeon = false;
                                lastVehMemory.RightNeon = false;
                            }
                            break;
                        case NeonLayouts.Front:
                            if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                            {
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, false);
                                selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                selectedItem.SetRightLabel(null);
                                Game.Player.Money = Game.Player.Money - mc.Price;
                                selectedItem.Tag = new ModClass(mc.ModID, 0);
                                lastVehMemory.FrontNeon = true;
                                lastVehMemory.BackNeon = false;
                                lastVehMemory.LeftNeon = false;
                                lastVehMemory.RightNeon = false;
                            }
                            break;
                        case NeonLayouts.Back:
                            if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                            {
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, false);
                                selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                selectedItem.SetRightLabel(null);
                                Game.Player.Money = Game.Player.Money - mc.Price;
                                selectedItem.Tag = new ModClass(mc.ModID, 0);
                                lastVehMemory.FrontNeon = false;
                                lastVehMemory.BackNeon = true;
                                lastVehMemory.LeftNeon = false;
                                lastVehMemory.RightNeon = false;
                            }
                            break;
                        case NeonLayouts.Sides:
                            if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                            {
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, true);
                                selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                selectedItem.SetRightLabel(null);
                                Game.Player.Money = Game.Player.Money - mc.Price;
                                selectedItem.Tag = new ModClass(mc.ModID, 0);
                                lastVehMemory.FrontNeon = false;
                                lastVehMemory.BackNeon = false;
                                lastVehMemory.LeftNeon = true;
                                lastVehMemory.RightNeon = true;
                            }
                            break;
                        case NeonLayouts.FrontAndBack:
                            if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                            {
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, false);
                                selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                selectedItem.SetRightLabel(null);
                                Game.Player.Money = Game.Player.Money - mc.Price;
                                selectedItem.Tag = new ModClass(mc.ModID, 0);
                                lastVehMemory.FrontNeon = true;
                                lastVehMemory.BackNeon = true;
                                lastVehMemory.LeftNeon = false;
                                lastVehMemory.RightNeon = false;
                            }
                            break;
                        case NeonLayouts.FrontAndSides:
                            if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                            {
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, true);
                                selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                selectedItem.SetRightLabel(null);
                                Game.Player.Money = Game.Player.Money - mc.Price;
                                selectedItem.Tag = new ModClass(mc.ModID, 0);
                                lastVehMemory.FrontNeon = true;
                                lastVehMemory.BackNeon = false;
                                lastVehMemory.LeftNeon = true;
                                lastVehMemory.RightNeon = true;
                            }
                            break;
                        case NeonLayouts.BackAndSides:
                            if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                            {
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, true);
                                selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                selectedItem.SetRightLabel(null);
                                Game.Player.Money = Game.Player.Money - mc.Price;
                                selectedItem.Tag = new ModClass(mc.ModID, 0);
                                lastVehMemory.FrontNeon = false;
                                lastVehMemory.BackNeon = true;
                                lastVehMemory.LeftNeon = true;
                                lastVehMemory.RightNeon = true;
                            }
                            break;
                        case NeonLayouts.FrontBackAndSides:
                            if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                            {
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, true);
                                selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                                selectedItem.SetRightLabel(null);
                                Game.Player.Money = Game.Player.Money - mc.Price;
                                selectedItem.Tag = new ModClass(mc.ModID, 0);
                                lastVehMemory.FrontNeon = true;
                                lastVehMemory.BackNeon = true;
                                lastVehMemory.LeftNeon = true;
                                lastVehMemory.RightNeon = true;
                            }
                            break;
                    }

                    PlaySpeech("");
                    RefreshNeonKitsMenu();
                }
                // Wheels Mods
                if ((sender == mMotorcycleFrontWheel) || (sender == mMotorcycleRearWheel))
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        VehicleMod wheelSlot = sender == mMotorcycleRearWheel
                            ? VehicleMod.RearWheel
                            : VehicleMod.FrontWheel;

                        veh.SetWheelType(_motorcycleWheelType);
                        veh.SetMod(wheelSlot, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);

                        lastVehMemory.WheelType = veh.GetWheelType();
                        lastVehMemory.FrontWheels = veh.GetMod(VehicleMod.FrontWheel);
                        lastVehMemory.BackWheels = veh.GetMod(VehicleMod.RearWheel);

                        RefreshWheelsMenu();
                        PlaySpeech("LR_UPGRADE_WHEEL");
                    }
                }
                else if ((sender == mSBikeWheels) || (sender == mCBikeWheels))
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.FrontWheel, mc.ModID, false);
                        veh.SetMod(VehicleMod.RearWheel, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, mc.Price);
                        lastVehMemory.WheelType = veh.GetWheelType();
                        lastVehMemory.FrontWheels = mc.ModID;
                        lastVehMemory.BackWheels = mc.ModID;
                        RefreshWheelsMenu();
                        PlaySpeech("LR_UPGRADE_WHEEL");
                    }
                }
                else if ((sender == mSHighEnd) || (sender == mSLowrider) || (sender == mSMuscle) || (sender == mSOffroad) || (sender == mSSport) || (sender == mSSUV) || (sender == mSTuner) || (sender == mCHighEnd) || (sender == mCLowrider) || (sender == mCMuscle) || (sender == mCOffroad) || (sender == mCSport) || (sender == mCSUV) || (sender == mCTuner) || (sender == mBennysOriginals) || (sender == mBespoke) || (sender == mRacing) || (sender == mStreet) || (sender == mTrack))
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.SetMod(VehicleMod.FrontWheel, mc.ModID, false);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.WheelType = veh.GetWheelType();
                        lastVehMemory.FrontWheels = mc.ModID;
                        RefreshWheelsMenu();
                        PlaySpeech("LR_UPGRADE_WHEEL");
                    }
                }
                if (sender == mTires)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        bool bennysWheelType = veh.GetWheelType() == (VehicleWheelType)8 || veh.GetWheelType() == (VehicleWheelType)9 || veh.GetWheelType() == (VehicleWheelType)10 || veh.GetWheelType() == (VehicleWheelType)11 || veh.GetWheelType() == (VehicleWheelType)12;

                        if (bennysWheelType)
                        {
                            veh.SetMod(VehicleMod.FrontWheel, mc.ModID, false);
                            lastVehMemory.FrontWheels = mc.ModID;
                        }
                        else if (mc.ModID == 1)
                        {
                            veh.SetMod(VehicleMod.FrontWheel, veh.GetMod(VehicleMod.FrontWheel), false);
                            if (veh.ClassType == VehicleClass.Motorcycles)
                            {
                                veh.SetMod(VehicleMod.RearWheel, veh.GetMod(VehicleMod.RearWheel), false);
                            }
                            lastVehMemory.WheelsVariation = false;
                        }
                        else if (mc.ModID == 7)
                        {
                            veh.SetMod(VehicleMod.FrontWheel, veh.GetMod(VehicleMod.FrontWheel), true);
                            if (veh.ClassType == VehicleClass.Motorcycles)
                            {
                                veh.SetMod(VehicleMod.RearWheel, veh.GetMod(VehicleMod.RearWheel), true);
                            }
                            lastVehMemory.WheelsVariation = true;
                        }

                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = Game.Player.Money - mc.Price;
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        PlaySpeech("LR_UPGRADE_WHEEL");
                    }
                }

                // Wheel Type
                if (sender == gmWheelType)
                {
                    if (veh.ClassType == VehicleClass.Motorcycles && selectedItem.Tag is ModClass motorcycleWheelType)
                    {
                        _motorcycleWheelType = (VehicleWheelType)motorcycleWheelType.ModID;
                        veh.SetWheelType(_motorcycleWheelType);
                        RefreshMotorcycleWheelPositionMenu();
                        RefreshMotorcycleWheelModMenuFor(ref mMotorcycleFrontWheel, VehicleMod.FrontWheel);
                        RefreshMotorcycleWheelModMenuFor(ref mMotorcycleRearWheel, VehicleMod.RearWheel);
                    }
                    else if (selectedItem == giBikeWheels)
                    {
                        veh.SetWheelType(VehicleWheelType.BikeWheels);
                        RefreshBikeWheelsModMenuFor(ref mSBikeWheels, ref iSBikeWheels, VehicleMod.RearWheel, false);
                        RefreshBikeWheelsModMenuFor(ref mCBikeWheels, ref iCBikeWheels, VehicleMod.RearWheel, true);
                    }
                    else if (selectedItem == giHighEndWheels)
                    {
                        veh.SetWheelType(VehicleWheelType.HighEnd);
                        RefreshStockWheelsModMenuFor(ref mSHighEnd, ref iSHighEnd, VehicleMod.FrontWheel);
                        RefreshChromeWheelsModMenuFor(ref mCHighEnd, ref iCHighEnd, VehicleMod.FrontWheel);
                    }
                    else if (selectedItem == giLowriderWheels)
                    {
                        veh.SetWheelType(VehicleWheelType.Lowrider);
                        RefreshStockWheelsModMenuFor(ref mSLowrider, ref iSLowrider, VehicleMod.FrontWheel);
                        RefreshChromeWheelsModMenuFor(ref mCLowrider, ref iCLowrider, VehicleMod.FrontWheel);
                    }
                    else if (selectedItem == giMuscleWheels)
                    {
                        veh.SetWheelType(VehicleWheelType.Muscle);
                        RefreshStockWheelsModMenuFor(ref mSMuscle, ref iSMuscle, VehicleMod.FrontWheel);
                        RefreshChromeWheelsModMenuFor(ref mCMuscle, ref iCMuscle, VehicleMod.FrontWheel);
                    }
                    else if (selectedItem == giOffroadWheels)
                    {
                        veh.SetWheelType(VehicleWheelType.Offroad);
                        RefreshStockWheelsModMenuFor(ref mSOffroad, ref iSOffroad, VehicleMod.FrontWheel);
                        RefreshChromeWheelsModMenuFor(ref mCOffroad, ref iCOffroad, VehicleMod.FrontWheel);
                    }
                    else if (selectedItem == giSportWheels)
                    {
                        veh.SetWheelType(VehicleWheelType.Sport);
                        RefreshStockWheelsModMenuFor(ref mSSport, ref iSSport, VehicleMod.FrontWheel);
                        RefreshChromeWheelsModMenuFor(ref mCSport, ref iCSport, VehicleMod.FrontWheel);
                    }
                    else if (selectedItem == giSUVWheels)
                    {
                        veh.SetWheelType(VehicleWheelType.SUV);
                        RefreshStockWheelsModMenuFor(ref mSSUV, ref iSSUV, VehicleMod.FrontWheel);
                        RefreshChromeWheelsModMenuFor(ref mCSUV, ref iCSUV, VehicleMod.FrontWheel);
                    }
                    else if (selectedItem == giTunerWheels)
                    {
                        veh.SetWheelType(VehicleWheelType.Tuner);
                        RefreshStockWheelsModMenuFor(ref mSTuner, ref iSTuner, VehicleMod.FrontWheel);
                        RefreshChromeWheelsModMenuFor(ref mCTuner, ref iCTuner, VehicleMod.FrontWheel);
                    }
                    else if (selectedItem == giBennysWheels)
                    {
                        veh.SetWheelType((VehicleWheelType)8);
                        RefreshLowriderDLCWheelsModMenuFor(ref mBennysOriginals, ref iBennys, VehicleMod.FrontWheel);
                    }
                    else if (selectedItem == giBespokeWheels)
                    {
                        veh.SetWheelType((VehicleWheelType)9);
                        RefreshLowriderDLCWheelsModMenuFor(ref mBespoke, ref iBespoke, VehicleMod.FrontWheel);
                    }
                    else if (selectedItem == giRacingWheels)
                    {
                        veh.SetWheelType((VehicleWheelType)10);
                        RefreshLowriderDLCWheelsModMenuFor(ref mRacing, ref iRacing, VehicleMod.FrontWheel);
                    }
                    else if (selectedItem == giStreetWheels)
                    {
                        veh.SetWheelType((VehicleWheelType)11);
                        RefreshLowriderDLCWheelsModMenuFor(ref mStreet, ref iStreet, VehicleMod.FrontWheel);
                    }
                    else if (selectedItem == giTrackWheels)
                    {
                        veh.SetWheelType((VehicleWheelType)12);
                        RefreshLowriderDLCWheelsModMenuFor(ref mTrack, ref iTrack, VehicleMod.FrontWheel);
                    }
                }
                if (sender == gmMotorcycleWheelPosition)
                {
                    veh.SetWheelType(_motorcycleWheelType);
                    if (selectedItem == giMotorcycleFrontWheel)
                    {
                        RefreshMotorcycleWheelModMenuFor(ref mMotorcycleFrontWheel, VehicleMod.FrontWheel);
                    }
                    else if (selectedItem == giMotorcycleRearWheel)
                    {
                        RefreshMotorcycleWheelModMenuFor(ref mMotorcycleRearWheel, VehicleMod.RearWheel);
                    }
                }

                if (sender == gmBikeWheels)
                {
                    veh.SetWheelType(VehicleWheelType.BikeWheels);
                }
                else if (sender == gmHighEnd)
                {
                    veh.SetWheelType(VehicleWheelType.HighEnd);
                }
                else if (sender == gmLowrider)
                {
                    veh.SetWheelType(VehicleWheelType.Lowrider);
                }
                else if (sender == gmMuscle)
                {
                    veh.SetWheelType(VehicleWheelType.Muscle);
                }
                else if (sender == gmOffroad)
                {
                    veh.SetWheelType(VehicleWheelType.Offroad);
                }
                else if (sender == gmSport)
                {
                    veh.SetWheelType(VehicleWheelType.Sport);
                }
                else if (sender == gmSUV)
                {
                    veh.SetWheelType(VehicleWheelType.SUV);
                }
                else if (sender == gmTuner)
                {
                    veh.SetWheelType(VehicleWheelType.Tuner);
                }
                else if (sender == mBennysOriginals)
                {
                    veh.SetWheelType((VehicleWheelType)8);
                }
                else if (sender == mBespoke)
                {
                    veh.SetWheelType((VehicleWheelType)9);
                }
                else if (sender == mRacing)
                {
                    veh.SetWheelType((VehicleWheelType)10);
                }
                else if (sender == mStreet)
                {
                    veh.SetWheelType((VehicleWheelType)11);
                }
                else if (sender == mTrack)
                {
                    veh.SetWheelType((VehicleWheelType)12);
                }

                // Color()
                if (sender == mLightsColor)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.Mods.DashboardColor = ((VehicleColor)(mc.ModID));
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.LightsColor = ((VehicleColor)(mc.ModID));
                        PlaySpeech("SHOP_SELL_COSMETICS");
                    }
                }
                else if (sender == mTrimColor)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.Mods.TrimColor = ((VehicleColor)(mc.ModID));
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.TrimColor = ((VehicleColor)(mc.ModID));
                        PlaySpeech("SHOP_SELL_COSMETICS");
                    }
                }
                else if (sender == mRimColor)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.Mods.RimColor = ((VehicleColor)(mc.ModID));
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.RimColor = ((VehicleColor)(mc.ModID));
                        PlaySpeech("SHOP_SELL_COSMETICS");
                    }
                }
                else if ((sender == mPrimaryChromeColor) || (sender == mPrimaryClassicColor) || (sender == mPrimaryUtilityColor) || (sender == mPrimaryWornColor) || (sender == mPrimarySpecialSolidColor) || (sender == mPrimaryChameleonColor) || (sender == mPrimaryMatteColor) || (sender == mPrimaryMetalsColor))
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        ApplyPrimaryPaintPreview(veh, (VehicleColor)mc.ModID);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.PrimaryColor = ((VehicleColor)(mc.ModID));
                        lastVehMemory.IsPrimaryColorCustom = false;
                        PlaySpeech("SHOP_SELL_COSMETICS");
                    }
                }
                else if (sender == mPrimaryMetallicColor)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.Mods.ClearCustomPrimaryColor();
                        veh.Mods.PrimaryColor = ((VehicleColor)(mc.ModID));
                        veh.Mods.PearlescentColor = ((VehicleColor)(mc.ModID));
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.PrimaryColor = ((VehicleColor)(mc.ModID));
                        lastVehMemory.IsPrimaryColorCustom = false;
                        lastVehMemory.PearlescentColor = ((VehicleColor)(mc.ModID));
                        PlaySpeech("SHOP_SELL_COSMETICS");
                    }
                }
                else if (sender == mPrimaryPearlescentColor)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        veh.Mods.PearlescentColor = ((VehicleColor)(mc.ModID));
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.PearlescentColor = ((VehicleColor)(mc.ModID));
                        PlaySpeech("SHOP_SELL_COSMETICS");
                    }
                }
                else if ((sender == mSecondaryChromeColor) || (sender == mSecondaryClassicColor) || (sender == mSecondaryUtilityColor) || (sender == mSecondaryWornColor) || (sender == mSecondarySpecialSolidColor) || (sender == mSecondaryChameleonColor) || (sender == mSecondaryMatteColor) || (sender == mSecondaryMetallicColor) || (sender == mSecondaryMetalsColor))
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        ModClass mc = (ModClass)selectedItem.Tag;
                        ApplySecondaryPaintPreview(veh, (VehicleColor)mc.ModID);
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new ModClass(mc.ModID, 0);
                        lastVehMemory.SecondaryColor = ((VehicleColor)(mc.ModID));
                        lastVehMemory.IsSecondaryColorCustom = false;
                        PlaySpeech("SHOP_SELL_COSMETICS");
                    }
                }
                else if (sender == mCustomPrimaryColor)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        RGBModClass mc = (RGBModClass)selectedItem.Tag;
                        veh.Mods.PrimaryColor = VehicleColor.MetallicBlack;
                        veh.Mods.CustomPrimaryColor = mc.Color();
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new RGBModClass(mc.Color(), 0);
                        lastVehMemory.CustomPrimaryColor = mc.Color();
                        lastVehMemory.IsPrimaryColorCustom = true;
                        PlaySpeech("SHOP_SELL_COSMETICS");
                    }
                }
                else if (sender == mCustomSecondaryColor)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        RGBModClass mc = (RGBModClass)selectedItem.Tag;
                        veh.Mods.SecondaryColor = VehicleColor.MetallicBlack;
                        veh.Mods.CustomSecondaryColor = mc.Color();
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new RGBModClass(mc.Color(), 0);
                        lastVehMemory.CustomSecondaryColor = mc.Color();
                        lastVehMemory.IsSecondaryColorCustom = true;
                        PlaySpeech("SHOP_SELL_COSMETICS");
                    }
                }
                else if (sender == mNeonColor)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        RGBModClass mc = (RGBModClass)selectedItem.Tag;
                        veh.Mods.NeonLightsColor = mc.Color();
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new RGBModClass(mc.Color(), 0);
                        lastVehMemory.NeonLightsColor = mc.Color();
                        PlaySpeech("");
                    }
                }
                else if (sender == mTireSmoke)
                {
                    if (selectedItem.RightBadge != UIMenuItem.BadgeStyle.Car)
                    {
                        RGBModClass mc = (RGBModClass)selectedItem.Tag;
                        if (index == 0)
                        {
                            veh.ToggleMod(VehicleToggleMod.TireSmoke, false);
                        }
                        else
                        {
                            veh.Mods.TireSmokeColor = mc.Color();
                            veh.ToggleMod(VehicleToggleMod.TireSmoke, true);
                        }
                        selectedItem.SetRightBadge(UIMenuItem.BadgeStyle.Car);
                        selectedItem.SetRightLabel(null);
                        Game.Player.Money = (Game.Player.Money - mc.Price);
                        selectedItem.Tag = new RGBModClass(mc.Color(), 0);
                        lastVehMemory.TireSmokeColor = veh.Mods.TireSmokeColor;
                        lastVehMemory.TireSmokeEnabled = veh.IsToggleModOn(VehicleToggleMod.TireSmoke);
                        PlaySpeech("");
                    }
                }

                if (buyingUnequippedOption && selectedItem.RightBadge == UIMenuItem.BadgeStyle.Car)
                {
                    if (!IsConfirmedBodyResprayMenu(sender))
                    {
                        lastVehMemory = CaptureWorkshopVehicleMemory();
                    }
                    MarkWorkshopVehicleAsOwned(veh);

                    if (IsConfirmedBodyResprayMenu(sender))
                    {
                        ClearWorkshopWantedLevelAfterRespray();
                    }
                }

                if (IsPerformanceStatsPreviewMenu(sender) && selectedItem.RightBadge == UIMenuItem.BadgeStyle.Car)
                {
                    ClearPerformanceStatsPreview();
                }

                // Camera
                if (sender == gmBumper)
                {
                    if (selectedItem == giFBumper)
                    {
                        switch (veh.Model.ToString().ToLowerInvariant())
                        {
                            case "monster3":
                                break;
                            case "monster4":
                                break;
                            case "monster5":
                                break;
                            case "openwheel1":
                                break;
                            case "openwheel2":
                                break;
                            case "formula":
                                break;
                            case "formula2":
                                camera.MainCameraPosition = CameraPosition.Car;
                                break;
                            default:
                                if (veh.HasBone("neon_f"))
                                {
                                    camera.MainCameraPosition = CameraPosition.FrontBumper;
                                    break;
                                }
                                else
                                {
                                    camera.MainCameraPosition = CameraPosition.Hood;
                                }
                                break;
                        }
                    }
                    else if (selectedItem == giRBumper)
                    {
                        switch (veh.Model.ToString().ToLowerInvariant())
                        {
                            case "monster3":
                                break;
                            case "monster4":
                                break;
                            case "monster5":
                                camera.MainCameraPosition = CameraPosition.Car;
                                break;
                            default:
                                if (veh.HasBone("neon_r"))
                                {
                                    switch (veh.Model.ToString().ToLowerInvariant())
                                    {
                                        case "barrage":
                                            camera.MainCameraPosition = CameraPosition.Car;
                                            break;
                                        default:
                                            camera.MainCameraPosition = CameraPosition.RearBumper;
                                            break;
                                    }
                                    break;
                                }
                                else
                                {
                                    camera.MainCameraPosition = CameraPosition.Trunk;
                                }
                                break;
                        }
                    }
                }
                else if (sender == gmPlate)
                {
                    if (selectedItem == _frontPlateRoofMenuItem && _roofSlotIsFrontPlate)
                    {
                        camera.MainCameraPosition = CameraPosition.FrontPlate;
                    }
                    else if (selectedItem == giNumberPlate)
                    {
                        if (veh.ClassType == VehicleClass.Motorcycles)
                        {
                            camera.MainCameraPosition = CameraPosition.BackPlate;
                        }
                        else if (veh.HasBone("platelight") || veh.HasBone("neon_b"))
                        {
                            if (veh.Model.ToString().Equals("blazer4", StringComparison.OrdinalIgnoreCase))
                            {
                                camera.MainCameraPosition = CameraPosition.Car;
                            }
                            else
                            {
                                camera.MainCameraPosition = CameraPosition.BackPlate;
                            }
                        }
                        else if (veh.HasBone("neon_f"))
                        {
                            switch (veh.Model.ToString().ToLowerInvariant())
                            {
                                case "stromberg":
                                    break;
                                case "z190":
                                    break;
                                case "comet4":
                                    break;
                                case "autarch":
                                    camera.MainCameraPosition = CameraPosition.Car;
                                    break;
                                default:
                                    camera.MainCameraPosition = CameraPosition.FrontPlate;
                                    break;
                            }
                        }
                        else
                        {
                            camera.MainCameraPosition = CameraPosition.Car;
                        }
                    }
                    else if (selectedItem == giPlateHolder)
                    {
                        switch (veh.Model.ToString().ToLowerInvariant())
                        {
                            case "slamvan3":
                                break;
                            case "buccaneer2":
                                break;
                            case "chino2":
                                break;
                            case "sabregt2":
                                break;
                            case "voodoo":
                                break;
                            case "primo2":
                                break;
                            case "tornado5":
                                break;
                            case "minivan2":
                                camera.MainCameraPosition = CameraPosition.RearBumper;
                                break;
                            default:
                                camera.MainCameraPosition = CameraPosition.BackPlate;
                                break;
                        }

                    }
                    else if (selectedItem == giVanityPlate)
                    {
                        camera.MainCameraPosition = CameraPosition.FrontBumper;
                    }
                }
                else if (sender == gmInterior)
                {
                    veh.CloseDoor(VehicleDoorIndex.Trunk, false);
                    veh.OpenDoor(VehicleDoorIndex.FrontLeftDoor, false, false);
                    veh.OpenDoor(VehicleDoorIndex.FrontRightDoor, false, false);
                    camera.MainCameraPosition = CameraPosition.Interior;

                    if (selectedItem == iDashboard || selectedItem == iDialDesign || selectedItem == iDashboardColor)
                    {
                        camera.FocusInteriorComponent(InteriorCameraFocus.Dashboard);
                    }
                    else if (selectedItem == iOrnaments)
                    {
                        camera.FocusInteriorComponent(InteriorCameraFocus.Ornaments);
                    }
                    else if (selectedItem == iSeats)
                    {
                        camera.FocusInteriorComponent(InteriorCameraFocus.Seats);
                    }
                    else if (selectedItem == iSteeringWheels)
                    {
                        camera.FocusInteriorComponent(InteriorCameraFocus.SteeringWheel);
                    }
                    else if (selectedItem == giDoor)
                    {
                        camera.FocusInteriorComponent(InteriorCameraFocus.DoorSpeaker);
                    }
                    else if (selectedItem == iSpeaker)
                    {
                        camera.FocusInteriorComponent(InteriorCameraFocus.RearSpeakers);
                    }
                }
                else if (sender == gmBodywork)
                {
                    if (((selectedItem == giShifter) || (selectedItem == giFuelTank) || (selectedItem == giOilTank) || (selectedItem == giBeltDriveCovers) || (selectedItem == giBTank)))
                    {
                        camera.MainCameraPosition = CameraPosition.Wheels;
                    }
                    else if (selectedItem == giFMudguard)
                    {
                        switch (veh.Model.ToString().ToLowerInvariant())
                        {
                            case "blazer4":
                                camera.MainCameraPosition = CameraPosition.Engine;
                                break;
                            default:
                                camera.MainCameraPosition = CameraPosition.FrontMuguard;
                                break;
                        }

                    }
                    else if (selectedItem == giRMudguard)
                    {
                        camera.MainCameraPosition = CameraPosition.RearMuguard;
                    }
                }
                else if (sender == gmEngine)
                {
                    if (veh.ClassType == VehicleClass.Motorcycles || veh.Model == "blazer4")
                    {
                        camera.MainCameraPosition = CameraPosition.Engine;
                    }
                    else if (selectedItem == giStruts && veh.Model == "comet3")
                    {
                        veh.OpenDoor(VehicleDoorIndex.Trunk, false, false);
                        camera.MainCameraPosition = CameraPosition.FrontBumper;
                    }
                    else
                    {
                        ApplyEnginePreviewCamera(true);
                    }
                }
                else if (sender == gmBodyworkArena)
                {
                    if (selectedItem == giOrnaments)
                    {
                        camera.MainCameraPosition = CameraPosition.Interior;
                    }
                }
                else if (sender == gmWeapon)
                {
                    if (selectedItem == giArchCover)
                    {
                        switch (veh.Model.ToString().ToLowerInvariant())
                        {
                            case "monster3":
                                break;
                            case "monster4":
                                break;
                            case "monster5":
                                camera.MainCameraPosition = CameraPosition.Car;
                                break;
                            default:
                                camera.MainCameraPosition = CameraPosition.FrontBumper;
                                break;
                        }
                    }
                    else if (selectedItem == giTank)
                    {
                        HoodCamera(false);
                    }
                    else if (selectedItem == giRoof)
                    {
                        UpdateRoofCamera(GetCurrentMenuItem(mRoof));
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void ArenaWarMenuIndexChangedHandler(UIMenu sender, UIMenuItem selectedItem, int index)
        {
            if (selectedItem?.Tag is ArenaWarVehicle arenaVehicle)
            {
                arenaVehImage = arenaVehicle.Image;
            }
        }

        public static void ModsMenuIndexChangedHandler(UIMenu sender, UIMenuItem selectedItem, int index)
        {
            try
            {
                if (sender == mNeonColor && !HasNeonLayoutInstalled())
                {
                    return;
                }

                PreparePerformanceStatsPreview(sender, selectedItem);

                if (sender == mHeadlights)
                {
                    // Headlights color
                    ToggleModClass tmc = (ToggleModClass)selectedItem.Tag;
                    veh.ToggleMod(VehicleToggleMod.XenonHeadlights, tmc.ModToggle);
                    veh.SetXenonHeadlightsColor(tmc.ModID, tmc.ModToggle);
                }
                else if ((sender == mNeonColor) || (sender == mTireSmoke) || (sender == mCustomPrimaryColor) || (sender == mCustomSecondaryColor))
                {
                    // RGB Color()
                    RGBModClass mc = (RGBModClass)selectedItem.Tag;
                    if (sender == mNeonColor)
                    {
                        veh.Mods.NeonLightsColor = mc.Color();
                    }
                    else if (sender == mTireSmoke)
                    {
                        if (index == 0)
                        {
                            veh.ToggleMod(VehicleToggleMod.TireSmoke, false);
                        }
                        else
                        {
                            veh.Mods.TireSmokeColor = mc.Color();
                            veh.ToggleMod(VehicleToggleMod.TireSmoke, true);
                        }
                    }
                    else if (sender == mCustomPrimaryColor)
                    {
                        veh.Mods.PrimaryColor = VehicleColor.MetallicBlack;
                        veh.Mods.CustomPrimaryColor = mc.Color();
                    }
                    else if (sender == mCustomSecondaryColor)
                    {
                        veh.Mods.SecondaryColor = VehicleColor.MetallicBlack;
                        veh.Mods.CustomSecondaryColor = mc.Color();
                    }
                }
                else
                {
                    ModClass mc = (ModClass)selectedItem.Tag;

                    // Performance
                    if (sender == mSuspension)
                    {
                        veh.SetMod(VehicleMod.Suspension, mc.ModID, false);
                    }
                    else if (sender == mArmor)
                    {
                        veh.SetMod(VehicleMod.Armor, mc.ModID, false);
                    }
                    else if (sender == mBrakes)
                    {
                        veh.SetMod(VehicleMod.Brakes, mc.ModID, false);
                    }
                    else if (sender == mTransmission)
                    {
                        veh.SetMod(VehicleMod.Transmission, mc.ModID, false);
                    }
                    else if (sender == mEngine)
                    {
                        veh.SetMod(VehicleMod.Engine, mc.ModID, false);
                    }
                    else if (sender == mNitro)
                    {
                        veh.SetInt(nitroMod, mc.ModID);
                    }

                    // Mod
                    if (sender == mFBumper)
                    {
                        veh.SetMod(VehicleMod.FrontBumper, mc.ModID, false);
                    }
                    else if (sender == mRBumper)
                    {
                        veh.SetMod(VehicleMod.RearBumper, mc.ModID, false);
                    }
                    else if (sender == mSSkirt)
                    {
                        veh.SetMod(VehicleMod.SideSkirt, mc.ModID, false);
                        UpdateSideSkirtCamera(selectedItem);
                    }
                    else if (sender == mNumberPlate)
                    {
                        veh.Mods.LicensePlateStyle = (LicensePlateStyle)mc.ModID;
                    }
                    else if (sender == mArchCover)
                    {
                        veh.SetMod(VehicleMod.ArchCover, mc.ModID, false);
                    }
                    else if (sender == mExhaust)
                    {
                        veh.SetMod(VehicleMod.Exhaust, mc.ModID, false);
                    }
                    else if (sender == mFender)
                    {
                        veh.SetMod(VehicleMod.Fender, mc.ModID, false);
                    }
                    else if (sender == mRFender)
                    {
                        veh.SetMod(VehicleMod.RightFender, mc.ModID, false);
                    }
                    else if (sender == mDoor)
                    {
                        veh.SetMod(VehicleMod.DoorSpeakers, mc.ModID, false);
                    }
                    else if (sender == mFrame)
                    {
                        veh.SetMod(VehicleMod.Frame, mc.ModID, false);
                    }
                    else if (sender == mAerials)
                    {
                        veh.SetMod(VehicleMod.Aerials, mc.ModID, false);
                    }
                    else if (sender == mTrim)
                    {
                        veh.SetMod(VehicleMod.Trim, mc.ModID, false);
                    }
                    else if (sender == mEngineBlock)
                    {
                        veh.SetMod(VehicleMod.EngineBlock, mc.ModID, false);
                    }
                    else if (sender == mAirFilter)
                    {
                        veh.SetMod(VehicleMod.AirFilter, mc.ModID, false);
                    }
                    else if (sender == mStruts)
                    {
                        veh.SetMod(VehicleMod.Struts, mc.ModID, false);
                    }
                    else if (sender == mColumnShifterLevers)
                    {
                        veh.SetMod(VehicleMod.ColumnShifterLevers, mc.ModID, false);
                    }
                    else if (sender == mDashboard)
                    {
                        veh.SetMod(VehicleMod.Dashboard, mc.ModID, false);
                    }
                    else if (sender == mDialDesign)
                    {
                        veh.SetMod(VehicleMod.DialDesign, mc.ModID, false);
                    }
                    else if (sender == mOrnaments)
                    {
                        veh.SetMod(VehicleMod.Ornaments, mc.ModID, false);
                    }
                    else if (sender == mSeats)
                    {
                        veh.SetMod(VehicleMod.Seats, mc.ModID, false);
                    }
                    else if (sender == mSteeringWheels)
                    {
                        veh.SetMod(VehicleMod.SteeringWheels, mc.ModID, false);
                    }
                    else if (sender == mTrimDesign)
                    {
                        veh.SetMod(VehicleMod.TrimDesign, mc.ModID, false);
                    }
                    else if (sender == mPlateHolder)
                    {
                        veh.SetMod(VehicleMod.PlateHolder, mc.ModID, false);
                    }
                    else if (sender == mVanityPlates)
                    {
                        veh.SetMod(VehicleMod.VanityPlates, mc.ModID, false);
                    }
                    else if (sender == mGrille)
                    {
                        veh.SetMod(VehicleMod.Grille, mc.ModID, false);
                    }
                    else if (sender == mHood)
                    {
                        veh.SetMod(VehicleMod.Hood, mc.ModID, false);
                    }
                    else if (IsHornOptionMenu(sender))
                    {
                        veh.SetMod(VehicleMod.Horns, mc.ModID, false);
                        SetHornPreviewMode(true);
                        veh.SoundHorn(3000);
                    }
                    else if (sender == mHydraulics)
                    {
                        veh.SetMod(VehicleMod.Hydraulics, mc.ModID, false);
                    }
                    else if (sender == mLivery)
                    {
                        veh.SetPrimaryLivery(mc.ModID);
                    }
                    else if (sender == mTornadoC)
                    {
                        veh.SetLivery2(mc.ModID);
                        UpdateRoofCamera(selectedItem);
                    }
                    else if (sender == mPlaques)
                    {
                        veh.SetMod(VehicleMod.Plaques, mc.ModID, false);
                    }
                    else if (sender == mRoof)
                    {
                        veh.SetMod(VehicleMod.Roof, mc.ModID, false);
                        UpdateRoofCamera(selectedItem);
                    }
                    else if (sender == mSpeakers)
                    {
                        veh.SetMod(VehicleMod.Speakers, mc.ModID, false);
                    }
                    else if (sender == mSpoilers)
                    {
                        veh.SetMod(VehicleMod.Spoilers, mc.ModID, false);
                    }
                    else if (sender == mTank)
                    {
                        veh.SetMod(VehicleMod.Tank, mc.ModID, false);
                    }
                    else if (sender == mTrunk)
                    {
                        veh.SetMod(VehicleMod.Trunk, mc.ModID, false);
                    }
                    else if (sender == mWindow)
                    {
                        veh.SetMod(VehicleMod.Windows, mc.ModID, false);
                    }
                    else if (sender == mAdditionalBodywork)
                    {
                        veh.SetMod((VehicleMod)47, mc.ModID, false);
                    }
                    else if (sender == mTurbo)
                    {
                        veh.ToggleMod(VehicleToggleMod.Turbo, mc.ModIDBool());
                    }
                    else if (sender == mTint)
                    {
                        veh.Mods.WindowTint = (VehicleWindowTint)mc.ModID;
                    }

                    if (sender == mBackrests && _motorcycleBackrestModType.HasValue)
                    {
                        veh.SetMod(_motorcycleBackrestModType.Value, mc.ModID, false);
                    }
                    else if (sender == mWindshields && _motorcycleWindshieldModType.HasValue)
                    {
                        veh.SetMod(_motorcycleWindshieldModType.Value, mc.ModID, false);
                    }
                    else if (sender == mMotorcycleSeats && _motorcycleSeatModType.HasValue)
                    {
                        veh.SetMod(_motorcycleSeatModType.Value, mc.ModID, false);
                    }
                    else if (sender == mSaddleBags && _motorcycleSaddleBagModType.HasValue)
                    {
                        veh.SetMod(_motorcycleSaddleBagModType.Value, mc.ModID, false);
                    }
                    // Bike Mods
                    else if (sender == mShifter)
                    {
                        veh.SetMod(VehicleMod.Fender, mc.ModID, false);
                    }
                    else if (sender == mFMudguard)
                    {
                        veh.SetMod(VehicleMod.FrontBumper, mc.ModID, false);
                    }
                    else if (sender == mBSeat)
                    {
                        veh.SetMod(VehicleMod.Hood, mc.ModID, false);
                    }
                    else if (sender == mOilTank)
                    {
                        veh.SetMod(VehicleMod.Grille, mc.ModID, false);
                    }
                    else if (sender == mRMudguard)
                    {
                        veh.SetMod(VehicleMod.RearBumper, mc.ModID, false);
                    }
                    else if (sender == mFuelTank)
                    {
                        VehicleMod fuelTankModType = veh.ClassType == VehicleClass.Motorcycles && _motorcycleFuelTankModType.HasValue
                            ? _motorcycleFuelTankModType.Value
                            : VehicleMod.Roof;
                        veh.SetMod(fuelTankModType, mc.ModID, false);
                    }
                    else if (sender == mBeltDriveCovers)
                    {
                        veh.SetMod(VehicleMod.Spoilers, mc.ModID, false);
                    }
                    else if (sender == mBEngineBlock)
                    {
                        veh.SetMod(VehicleMod.Frame, mc.ModID, false);
                    }
                    else if (sender == mBAirFilter)
                    {
                        veh.SetMod(VehicleMod.SideSkirt, mc.ModID, false);
                    }
                    else if (sender == mBTank)
                    {
                        veh.SetMod(VehicleMod.Tank, mc.ModID, false);
                    }

                    // Neons Mods
                    if (sender == mNeon)
                    {
                        switch (((NeonLayouts)(mc.ModID)))
                        {
                            case NeonLayouts.None:
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, false);
                                break;
                            case NeonLayouts.Front:
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, false);
                                break;
                            case NeonLayouts.Back:
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, false);
                                break;
                            case NeonLayouts.Sides:
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, true);
                                break;
                            case NeonLayouts.FrontAndBack:
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, false);
                                break;
                            case NeonLayouts.FrontAndSides:
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, true);
                                break;
                            case NeonLayouts.BackAndSides:
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, false);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, true);
                                break;
                            case NeonLayouts.FrontBackAndSides:
                                veh.SetNeonLightsOn(VehicleNeonLight.Back, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Front, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Left, true);
                                veh.SetNeonLightsOn(VehicleNeonLight.Right, true);
                                break;
                        }
                    }

                    // Wheels Mods
                    if ((sender == mMotorcycleFrontWheel) || (sender == mMotorcycleRearWheel))
                    {
                        VehicleMod wheelSlot = sender == mMotorcycleRearWheel
                            ? VehicleMod.RearWheel
                            : VehicleMod.FrontWheel;
                        veh.SetWheelType(_motorcycleWheelType);
                        veh.SetMod(wheelSlot, mc.ModID, false);
                    }
                    else if ((sender == mSBikeWheels) || (sender == mCBikeWheels))
                    {
                        veh.SetMod(VehicleMod.FrontWheel, mc.ModID, false);
                        veh.SetMod(VehicleMod.RearWheel, mc.ModID, false);
                    }
                    else if ((sender == mSHighEnd) || (sender == mSLowrider) || (sender == mSMuscle) || (sender == mSOffroad) || (sender == mSSport) || (sender == mSSUV) || (sender == mSTuner) || (sender == mCHighEnd) || (sender == mCLowrider) || (sender == mCMuscle) || (sender == mCOffroad) || (sender == mCSport) || (sender == mCSUV) || (sender == mCTuner) || (sender == mBennysOriginals) || (sender == mBespoke) || (sender == mRacing) || (sender == mStreet) || (sender == mTrack))
                    {
                        veh.SetMod(VehicleMod.FrontWheel, mc.ModID, false);
                    }
                    if (sender == mTires)
                    {
                        bool bennysWheelType = veh.GetWheelType() == (VehicleWheelType)8 || veh.GetWheelType() == (VehicleWheelType)9 || veh.GetWheelType() == (VehicleWheelType)10 || veh.GetWheelType() == (VehicleWheelType)11 || veh.GetWheelType() == (VehicleWheelType)12;
                        if (bennysWheelType)
                        {
                            veh.SetMod(VehicleMod.FrontWheel, mc.ModID, false);
                        }
                        else if (mc.ModID == 1)
                        {
                            veh.SetMod(VehicleMod.FrontWheel, veh.GetMod(VehicleMod.FrontWheel), false);
                            if (veh.ClassType == VehicleClass.Motorcycles)
                            {
                                veh.SetMod(VehicleMod.RearWheel, veh.GetMod(VehicleMod.RearWheel), false);
                            }
                        }
                        else if (mc.ModID == 7)
                        {
                            veh.SetMod(VehicleMod.FrontWheel, veh.GetMod(VehicleMod.FrontWheel), true);
                            if (veh.ClassType == VehicleClass.Motorcycles)
                            {
                                veh.SetMod(VehicleMod.RearWheel, veh.GetMod(VehicleMod.RearWheel), true);
                            }
                        }
                    }

                    // Color()
                    if (sender == mLightsColor)
                    {
                        veh.Mods.DashboardColor = ((VehicleColor)(mc.ModID));
                    }
                    else if (sender == mTrimColor)
                    {
                        veh.Mods.TrimColor = ((VehicleColor)(mc.ModID));
                    }
                    else if (sender == mRimColor)
                    {
                        veh.Mods.RimColor = ((VehicleColor)(mc.ModID));
                    }
                    else if ((sender == mPrimaryChromeColor) || (sender == mPrimaryClassicColor) || (sender == mPrimaryUtilityColor) || (sender == mPrimaryWornColor) || (sender == mPrimarySpecialSolidColor) || (sender == mPrimaryChameleonColor) || (sender == mPrimaryMatteColor) || (sender == mPrimaryMetalsColor))
                    {
                        ApplyPrimaryPaintPreview(veh, (VehicleColor)mc.ModID);
                    }
                    else if (sender == mPrimaryMetallicColor)
                    {
                        veh.Mods.ClearCustomPrimaryColor();
                        veh.Mods.PrimaryColor = ((VehicleColor)(mc.ModID));
                        veh.Mods.PearlescentColor = ((VehicleColor)(mc.ModID));
                    }
                    else if (sender == mPrimaryPearlescentColor)
                    {
                        veh.Mods.PearlescentColor = ((VehicleColor)(mc.ModID));
                    }
                    else if ((sender == mSecondaryChromeColor) || (sender == mSecondaryClassicColor) || (sender == mSecondaryUtilityColor) || (sender == mSecondaryWornColor) || (sender == mSecondarySpecialSolidColor) || (sender == mSecondaryChameleonColor) || (sender == mSecondaryMatteColor) || (sender == mSecondaryMetallicColor) || (sender == mSecondaryMetalsColor))
                    {
                        ApplySecondaryPaintPreview(veh, (VehicleColor)mc.ModID);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void MainMenuCloseHandler(UIMenu sender)
        {
            try
            {
                if (_suppressMenuRestoreOnClose)
                {
                    return;
                }

                if (sender == QuitMenu)
                {
                    MainMenu.Visible = true;
                }
                else if (sender == MainMenu)
                {
                    QuitMenu.Visible = true;
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void MainMenuItemSelectHandler(UIMenu sender, UIMenuItem selectedItem, int index)
        {
            try
            {
                if (sender == MainMenu || sender == gmSpecialUpgrades)
                {
                    if ((selectedItem == iRepair || selectedItem == iUpgrade || selectedItem == iUpgradeMod)
                        && !CanAffordPurchase(GetPurchasePrice(selectedItem)))
                    {
                        return;
                    }

                    if (selectedItem == iRepair)
                    {
                        isRepairing = true;
                        veh.Repair();
                        veh.Wash();
                        Game.Player.Money = (Game.Player.Money - Convert.ToInt32(selectedItem.Tag));
                        RefreshMenus();
                    }
                    else if (selectedItem == iUpgrade || selectedItem == iRemoveUpgrade)
                    {
                        GTA.UI.Screen.FadeOut(1000);
                        Script.Wait(1000);
                        bool isRemovingUpgrade = selectedItem == iRemoveUpgrade;
                        Model replacementModel = isRemovingUpgrade
                            ? (Model)selectedItem.Tag
                            : LowriderUpgrade(veh.Model);
                        Vehicle newVeh = World.CreateVehicle(replacementModel, veh.Position, veh.Heading);
                        TransferWorkshopVehicleIdentity(veh, newVeh);
                        newVeh.InstallModKit();
                        ApplySavedVehiclePaint(newVeh, lastVehMemory);
                        newVeh.Mods.DashboardColor = lastVehMemory.LightsColor;
                        newVeh.Mods.PearlescentColor = lastVehMemory.PearlescentColor;
                        newVeh.Mods.TrimColor = lastVehMemory.TrimColor;
                        newVeh.Mods.RimColor = lastVehMemory.RimColor;
                        newVeh.Mods.NeonLightsColor = lastVehMemory.NeonLightsColor;
                        newVeh.Mods.TireSmokeColor = lastVehMemory.TireSmokeColor;

                        newVeh.SetWheelType(lastVehMemory.WheelType);
                        newVeh.SetMod(VehicleMod.Aerials, lastVehMemory.Aerials, false);
                        newVeh.SetMod(VehicleMod.AirFilter, lastVehMemory.AirFilter, false);
                        newVeh.SetMod(VehicleMod.ArchCover, lastVehMemory.ArchCover, false);
                        newVeh.SetMod(VehicleMod.Armor, lastVehMemory.Armor, false);
                        newVeh.SetMod(VehicleMod.RearWheel, lastVehMemory.BackWheels, false);
                        newVeh.SetMod(VehicleMod.Brakes, lastVehMemory.Brakes, false);
                        newVeh.SetMod(VehicleMod.ColumnShifterLevers, lastVehMemory.ColumnShifterLevers, false);
                        newVeh.SetMod(VehicleMod.Dashboard, lastVehMemory.Dashboard, false);
                        newVeh.SetMod(VehicleMod.DialDesign, lastVehMemory.DialDesign, false);
                        newVeh.SetMod(VehicleMod.DoorSpeakers, lastVehMemory.DoorSpeakers, false);
                        newVeh.SetMod(VehicleMod.Engine, lastVehMemory.Engine, false);
                        newVeh.SetMod(VehicleMod.EngineBlock, lastVehMemory.EngineBlock, false);
                        newVeh.SetMod(VehicleMod.Exhaust, lastVehMemory.Exhaust, false);
                        newVeh.SetMod(VehicleMod.Fender, lastVehMemory.Fender, false);
                        newVeh.SetMod(VehicleMod.Frame, lastVehMemory.Frame, false);
                        newVeh.SetMod(VehicleMod.FrontBumper, lastVehMemory.FrontBumper, false);
                        newVeh.SetMod(VehicleMod.FrontWheel, lastVehMemory.FrontWheels, false);
                        newVeh.SetMod(VehicleMod.Grille, lastVehMemory.Grille, false);
                        newVeh.SetMod(VehicleMod.Hood, lastVehMemory.Hood, false);
                        newVeh.SetMod(VehicleMod.Horns, lastVehMemory.Horns, false);
                        newVeh.SetMod(VehicleMod.Hydraulics, lastVehMemory.Hydraulics, false);
                        newVeh.SetPrimaryLivery(lastVehMemory.Livery);
                        newVeh.SetLivery2(lastVehMemory.Livery2);
                        newVeh.SetMod(VehicleMod.Ornaments, lastVehMemory.Ornaments, false);
                        newVeh.SetMod(VehicleMod.Plaques, lastVehMemory.Plaques, false);
                        newVeh.SetMod(VehicleMod.PlateHolder, lastVehMemory.PlateHolder, false);
                        newVeh.SetMod(VehicleMod.RearBumper, lastVehMemory.RearBumper, false);
                        newVeh.SetMod(VehicleMod.RightFender, lastVehMemory.RightFender, false);
                        newVeh.SetMod(VehicleMod.Roof, lastVehMemory.Roof, false);
                        newVeh.SetMod(VehicleMod.Seats, lastVehMemory.Seats, false);
                        newVeh.SetMod(VehicleMod.SideSkirt, lastVehMemory.SideSkirt, false);
                        newVeh.SetMod(VehicleMod.Speakers, lastVehMemory.Speakers, false);
                        newVeh.SetMod(VehicleMod.Spoilers, lastVehMemory.Spoilers, false);
                        newVeh.SetMod(VehicleMod.SteeringWheels, lastVehMemory.SteeringWheels, false);
                        newVeh.SetMod(VehicleMod.Struts, lastVehMemory.Struts, false);
                        newVeh.SetMod(VehicleMod.Suspension, lastVehMemory.Suspension, false);
                        newVeh.SetMod(VehicleMod.Tank, lastVehMemory.Tank, false);
                        newVeh.SetMod(VehicleMod.Transmission, lastVehMemory.Transmission, false);
                        newVeh.SetMod(VehicleMod.Trim, lastVehMemory.Trim, false);
                        newVeh.SetMod(VehicleMod.TrimDesign, lastVehMemory.TrimDesign, false);
                        newVeh.SetMod(VehicleMod.Trunk, lastVehMemory.Trunk, false);
                        newVeh.SetMod(VehicleMod.VanityPlates, lastVehMemory.VanityPlates, false);
                        newVeh.SetMod(VehicleMod.Windows, lastVehMemory.Windows, false);
                        newVeh.SetMod((VehicleMod)47, lastVehMemory.AdditionalBodywork, false);
                        newVeh.ToggleMod(VehicleToggleMod.TireSmoke, lastVehMemory.TireSmokeEnabled);
                        newVeh.ToggleMod(VehicleToggleMod.Turbo, lastVehMemory.Turbo);
                        newVeh.ToggleMod(VehicleToggleMod.XenonHeadlights, lastVehMemory.Headlights);
                        newVeh.SetXenonHeadlightsColor(lastVehMemory.HeadlightsColor, newVeh.IsToggleModOn(VehicleToggleMod.XenonHeadlights));
                        newVeh.Mods.LicensePlateStyle = lastVehMemory.NumberPlate;
                        newVeh.Mods.LicensePlate = lastVehMemory.PlateNumbers;
                        newVeh.CanTiresBurst = lastVehMemory.BulletProofTires;
                        if (IsNitroModInstalled()) { newVeh.SetInt(nitroMod, lastVehMemory.Nitro); }
                        veh.Delete();
                        ply.Task.WarpIntoVehicle(newVeh, VehicleSeat.Driver);
                        veh = newVeh;
                        newVeh.InstallModKit();
                        lastVehMemory = CaptureWorkshopVehicleMemory();
                        sender.MenuItems.Remove(selectedItem);
                        isRepairing = true;
                        RefreshMenus();
                        MainMenu.Visible = true;
                        camera.RepositionFor(newVeh);
                        camera.MainCameraPosition = CameraPosition.Car;
                        Script.Wait(1000);
                        GTA.UI.Screen.FadeIn(1000);
                        if (!isRemovingUpgrade)
                        {
                            Game.Player.Money = (Game.Player.Money - Convert.ToInt32(selectedItem.Tag));
                        }
                        Function.Call((Hash)0x2206BF9A37B7F724UL, "MP_corona_switch_supermod", 0, true);
                        Function.Call(Hash.PLAY_SOUND_FRONTEND, -1, "Lowrider_Upgrade", "Lowrider_Super_Mod_Garage_Sounds", 1);
                        PlaySpeech("LR_UPGRADE_SUPERMOD");
                    }
                    else if (selectedItem == iUpgradeMod)
                    {
                        GTA.UI.Screen.FadeOut(1000);
                        Script.Wait(1000);
                        Tuple<string, int> upgrade2 = veh.DisplayName.GetUpgradeModVehicleInfo();
                        Vehicle newVeh = World.CreateVehicle(upgrade2.Item1, veh.Position, veh.Heading);
                        TransferWorkshopVehicleIdentity(veh, newVeh);
                        newVeh.InstallModKit();
                        ApplySavedVehiclePaint(newVeh, lastVehMemory);
                        newVeh.Mods.DashboardColor = lastVehMemory.LightsColor;
                        newVeh.Mods.PearlescentColor = lastVehMemory.PearlescentColor;
                        newVeh.Mods.TrimColor = lastVehMemory.TrimColor;
                        newVeh.Mods.RimColor = lastVehMemory.RimColor;
                        newVeh.Mods.NeonLightsColor = lastVehMemory.NeonLightsColor;
                        newVeh.Mods.TireSmokeColor = lastVehMemory.TireSmokeColor;

                        newVeh.SetWheelType(lastVehMemory.WheelType);
                        newVeh.SetMod(VehicleMod.Aerials, lastVehMemory.Aerials, false);
                        newVeh.SetMod(VehicleMod.AirFilter, lastVehMemory.AirFilter, false);
                        newVeh.SetMod(VehicleMod.ArchCover, lastVehMemory.ArchCover, false);
                        newVeh.SetMod(VehicleMod.Armor, lastVehMemory.Armor, false);
                        newVeh.SetMod(VehicleMod.RearWheel, lastVehMemory.BackWheels, false);
                        newVeh.SetMod(VehicleMod.Brakes, lastVehMemory.Brakes, false);
                        newVeh.SetMod(VehicleMod.ColumnShifterLevers, lastVehMemory.ColumnShifterLevers, false);
                        newVeh.SetMod(VehicleMod.Dashboard, lastVehMemory.Dashboard, false);
                        newVeh.SetMod(VehicleMod.DialDesign, lastVehMemory.DialDesign, false);
                        newVeh.SetMod(VehicleMod.DoorSpeakers, lastVehMemory.DoorSpeakers, false);
                        newVeh.SetMod(VehicleMod.Engine, lastVehMemory.Engine, false);
                        newVeh.SetMod(VehicleMod.EngineBlock, lastVehMemory.EngineBlock, false);
                        newVeh.SetMod(VehicleMod.Exhaust, lastVehMemory.Exhaust, false);
                        newVeh.SetMod(VehicleMod.Fender, lastVehMemory.Fender, false);
                        newVeh.SetMod(VehicleMod.Frame, lastVehMemory.Frame, false);
                        newVeh.SetMod(VehicleMod.FrontBumper, lastVehMemory.FrontBumper, false);
                        newVeh.SetMod(VehicleMod.FrontWheel, lastVehMemory.FrontWheels, false);
                        newVeh.SetMod(VehicleMod.Grille, lastVehMemory.Grille, false);
                        newVeh.SetMod(VehicleMod.Hood, lastVehMemory.Hood, false);
                        newVeh.SetMod(VehicleMod.Horns, lastVehMemory.Horns, false);
                        newVeh.SetMod(VehicleMod.Hydraulics, lastVehMemory.Hydraulics, false);
                        newVeh.SetPrimaryLivery(lastVehMemory.Livery);
                        newVeh.SetLivery2(lastVehMemory.Livery2);
                        newVeh.SetMod(VehicleMod.Ornaments, lastVehMemory.Ornaments, false);
                        newVeh.SetMod(VehicleMod.Plaques, lastVehMemory.Plaques, false);
                        newVeh.SetMod(VehicleMod.PlateHolder, lastVehMemory.PlateHolder, false);
                        newVeh.SetMod(VehicleMod.RearBumper, lastVehMemory.RearBumper, false);
                        newVeh.SetMod(VehicleMod.RightFender, lastVehMemory.RightFender, false);
                        newVeh.SetMod(VehicleMod.Roof, lastVehMemory.Roof, false);
                        newVeh.SetMod(VehicleMod.Seats, lastVehMemory.Seats, false);
                        newVeh.SetMod(VehicleMod.SideSkirt, lastVehMemory.SideSkirt, false);
                        newVeh.SetMod(VehicleMod.Speakers, lastVehMemory.Speakers, false);
                        newVeh.SetMod(VehicleMod.Spoilers, lastVehMemory.Spoilers, false);
                        newVeh.SetMod(VehicleMod.SteeringWheels, lastVehMemory.SteeringWheels, false);
                        newVeh.SetMod(VehicleMod.Struts, lastVehMemory.Struts, false);
                        newVeh.SetMod(VehicleMod.Suspension, lastVehMemory.Suspension, false);
                        newVeh.SetMod(VehicleMod.Tank, lastVehMemory.Tank, false);
                        newVeh.SetMod(VehicleMod.Transmission, lastVehMemory.Transmission, false);
                        newVeh.SetMod(VehicleMod.Trim, lastVehMemory.Trim, false);
                        newVeh.SetMod(VehicleMod.TrimDesign, lastVehMemory.TrimDesign, false);
                        newVeh.SetMod(VehicleMod.Trunk, lastVehMemory.Trunk, false);
                        newVeh.SetMod(VehicleMod.VanityPlates, lastVehMemory.VanityPlates, false);
                        newVeh.SetMod(VehicleMod.Windows, lastVehMemory.Windows, false);
                        newVeh.SetMod((VehicleMod)47, lastVehMemory.AdditionalBodywork, false);
                        newVeh.ToggleMod(VehicleToggleMod.TireSmoke, lastVehMemory.TireSmokeEnabled);
                        newVeh.ToggleMod(VehicleToggleMod.Turbo, lastVehMemory.Turbo);
                        newVeh.ToggleMod(VehicleToggleMod.XenonHeadlights, lastVehMemory.Headlights);
                        newVeh.SetXenonHeadlightsColor(lastVehMemory.HeadlightsColor, newVeh.IsToggleModOn(VehicleToggleMod.XenonHeadlights));
                        newVeh.Mods.LicensePlateStyle = lastVehMemory.NumberPlate;
                        newVeh.Mods.LicensePlate = lastVehMemory.PlateNumbers;
                        newVeh.CanTiresBurst = lastVehMemory.BulletProofTires;
                        if (IsNitroModInstalled()) { newVeh.SetInt(nitroMod, lastVehMemory.Nitro); }
                        veh.Delete();
                        ply.Task.WarpIntoVehicle(newVeh, VehicleSeat.Driver);
                        veh = newVeh;
                        newVeh.InstallModKit();
                        lastVehMemory = CaptureWorkshopVehicleMemory();
                        sender.MenuItems.Remove(selectedItem);
                        isRepairing = true;
                        RefreshMenus();
                        MainMenu.Visible = true;
                        camera.RepositionFor(newVeh);
                        camera.MainCameraPosition = CameraPosition.Car;
                        Script.Wait(1000);
                        GTA.UI.Screen.FadeIn(1000);
                        Game.Player.Money = (Game.Player.Money - Convert.ToInt32(selectedItem.Tag));
                        Function.Call((Hash)0x2206BF9A37B7F724UL, "MP_corona_switch_supermod", 0, true);
                        Function.Call(Hash.PLAY_SOUND_FRONTEND, -1, "Lowrider_Upgrade", "Lowrider_Super_Mod_Garage_Sounds", 1);
                        PlaySpeech("LR_UPGRADE_SUPERMOD");
                    }
                    else if (selectedItem == iUpgradeAW)
                    {
                        var sitem = mUpgradeAW.MenuItems.First();
                        arenaVehImage = ((ArenaWarVehicle)(sitem.Tag)).Image;
                    }
                    else if (TryApplyRepurposedModCamera(selectedItem))
                    {
                    }
                    else if (selectedItem == iFrame)
                    {
                        Logger.Debug("Roll cage selected: vehicle=" + (veh != null && veh.Exists() ? veh.Model.ToString() : "none")
                            + " handle=" + (veh != null && veh.Exists() ? veh.Handle : 0)
                            + " menu=" + (sender == MainMenu ? "main" : "other"));
                        camera.MainCameraPosition = veh.Model == "slamvan3" ? CameraPosition.Spoiler : CameraPosition.RollCage;
                    }
                    else if (selectedItem == giEngine)
                    {
                        switch (veh.Model.ToString().ToLowerInvariant())
                        {
                            case "alpha":
                                veh.OpenDoor(VehicleDoorIndex.Hood, false, false);
                                camera.MainCameraPosition = CameraPosition.Hood;
                                break;
                            case "openwheel1":
                                break;
                            case "openwheel2":
                                break;
                            case "formula":
                                break;
                            case "formula2":
                                camera.MainCameraPosition = CameraPosition.RearEngine;
                                break;
                            default:
                                if (veh.ClassType != VehicleClass.Motorcycles || veh.Model.ToString().Equals("blazer4", StringComparison.OrdinalIgnoreCase))
                                {
                                    ApplyEnginePreviewCamera(true);
                                    break;
                                }
                                else
                                {
                                    camera.MainCameraPosition = CameraPosition.Wheels;
                                }
                                break;
                        }
                    }
                    else if (selectedItem == giInterior)
                    {
                        if (veh.ClassType == VehicleClass.Motorcycles || veh.Model == "blazer4")
                        {
                            camera.MainCameraPosition = CameraPosition.Car;
                        }
                        else
                        {
                            veh.OpenDoor(VehicleDoorIndex.FrontLeftDoor, false, false);
                            veh.OpenDoor(VehicleDoorIndex.FrontRightDoor, false, false);
                            camera.MainCameraPosition = CameraPosition.Interior;
                        }
                    }
                    else if (selectedItem == giWheels)
                    {
                        camera.MainCameraPosition = CameraPosition.Wheels;
                    }
                    else if (selectedItem == giLights)
                    {
                        veh.SetHighBeamsState(true);
                        veh.SetLightsState(true);
                    }
                    else if (selectedItem == giExhaust)
                    {
                        switch (veh.Model.ToString().ToLowerInvariant())
                        {
                            case "sultanrs":
                                break;
                            case "guardian":
                                break;
                            case "ratloader":
                                break;
                            case "ratloader2":
                                break;
                            case "banshee":
                                break;
                            case "mamba":
                                break;
                            case "feltzer3":
                                break;
                            case "le7b":
                                break;
                            case "barrage":
                                camera.MainCameraPosition = CameraPosition.Wheels;
                                break;
                            case "police3":
                                camera.MainCameraPosition = CameraPosition.Trunk;
                                break;
                            case "tornado6":
                                camera.MainCameraPosition = CameraPosition.Engine;
                                break;
                            default:
                                if (veh.ClassType == VehicleClass.Motorcycles || veh.Model.ToString().Equals("blazer4", StringComparison.OrdinalIgnoreCase))
                                {
                                    camera.MainCameraPosition = CameraPosition.BikeExhaust;
                                    break;
                                }
                                else
                                {
                                    camera.MainCameraPosition = CameraPosition.Exhaust;
                                }
                                break;
                        }
                    }
                    else if (selectedItem == giBrakes)
                    {
                        camera.MainCameraPosition = CameraPosition.Wheels;
                    }
                    else if (selectedItem == giSSkirt)
                    {
                        UpdateSideSkirtCamera(GetCurrentMenuItem(mSSkirt));
                    }
                    else if (selectedItem == giBackrests)
                    {
                        camera.MainCameraPosition = CameraPosition.BikeBackrest;
                    }
                    else if (selectedItem == giFMudguard && veh.ClassType == VehicleClass.Motorcycles)
                    {
                        camera.MainCameraPosition = CameraPosition.FrontMuguard;
                    }
                    else if (selectedItem == giRMudguard && veh.ClassType == VehicleClass.Motorcycles)
                    {
                        camera.MainCameraPosition = CameraPosition.RearMuguard;
                    }
                    else if (selectedItem == giWindshields)
                    {
                        camera.MainCameraPosition = CameraPosition.BikeWindshield;
                    }
                    else if (selectedItem == giMotorcycleSeats)
                    {
                        camera.MainCameraPosition = CameraPosition.Wheels;
                    }
                    else if (selectedItem == giSaddleBags)
                    {
                        camera.MainCameraPosition = CameraPosition.Wheels;
                    }
                    else if (selectedItem == giGrille)
                    {
                        switch (veh.Model.ToString().ToLowerInvariant())
                        {
                            case "penetrator":
                                break;
                            case "torero":
                                break;
                            case "viseris":
                                camera.MainCameraPosition = CameraPosition.RearEngine;
                                break;
                            case "banshee2":
                                camera.MainCameraPosition = CameraPosition.Trunk;
                                break;
                            case "zr3802":
                                camera.MainCameraPosition = CameraPosition.Car;
                                break;
                            default:
                                camera.MainCameraPosition = CameraPosition.Grille;
                                break;
                        }
                    }
                    else if (selectedItem == giHood)
                    {
                        HoodCamera(false);
                    }
                    else if (selectedItem == iSpeaker)
                    {
                        veh.OpenDoor(VehicleDoorIndex.Trunk, false, false);
                        camera.MainCameraPosition = CameraPosition.Trunk;
                    }
                    else if (selectedItem == giHydraulics)
                    {
                        veh.OpenDoor(VehicleDoorIndex.Trunk, false, false);
                        camera.MainCameraPosition = CameraPosition.Trunk;
                    }
                    else if (selectedItem == giTrunk)
                    {
                        veh.OpenDoor(VehicleDoorIndex.Trunk, false, false);
                        camera.MainCameraPosition = CameraPosition.Trunk;
                    }
                    else if (selectedItem == iAdditionalBodywork)
                    {
                        camera.MainCameraPosition = veh.Model == "slamvan3" ? CameraPosition.Trunk : CameraPosition.Car;
                    }
                    else if (selectedItem == giPlaques)
                    {
                        camera.MainCameraPosition = CameraPosition.Plaque;
                    }
                    else if (selectedItem == iRoof || selectedItem == iTornadoC)
                    {
                        UpdateRoofCamera(selectedItem == iTornadoC || (_roofSlotIsFrontPlate || veh.GetModCount(VehicleMod.Roof) == 0)
                            ? GetCurrentMenuItem(mTornadoC)
                            : GetCurrentMenuItem(mRoof));
                    }
                    else if (selectedItem == giSpoilers)
                    {
                        camera.MainCameraPosition = CameraPosition.Spoiler;
                    }
                    else if (selectedItem == giTank)
                    {
                        switch (veh.Model.ToString().ToLowerInvariant())
                        {
                            case "slamvan3":
                                camera.MainCameraPosition = CameraPosition.Trunk;
                                break;
                            case "elegy":
                                camera.MainCameraPosition = CameraPosition.FrontPlate;
                                break;
                            default:
                                camera.MainCameraPosition = CameraPosition.Tank;
                                break;
                        }
                    }
                    else if ((selectedItem == iEngineBlock) || (selectedItem == giAirfilter) || (selectedItem == giStruts))
                    {
                        switch (veh.Model.ToString().ToLowerInvariant())
                        {
                            case "zr380":
                                break;
                            case "zr3802":
                                break;
                            case "zr3803":
                                break;
                            case "issi4":
                                break;
                            case "issi5":
                                break;
                            case "issi6":
                                camera.MainCameraPosition = CameraPosition.Boost;
                                break;
                            case "bruiser":
                                break;
                            case "bruiser2":
                                break;
                            case "bruiser3":
                                break;
                            case "cerberus":
                                break;
                            case "cerberus2":
                                break;
                            case "cerberus3":
                                break;
                            case "deathbike":
                                break;
                            case "deathbike2":
                                break;
                            case "deathbike3":
                                break;
                            case "dominator4":
                                break;
                            case "dominator5":
                                break;
                            case "dominator6":
                                break;
                            case "impaler2":
                                break;
                            case "impaler3":
                                break;
                            case "impaler4":
                                break;
                            case "imperator":
                                break;
                            case "imperator2":
                                break;
                            case "imperator3":
                                break;
                            case "monster3":
                                break;
                            case "monster4":
                                break;
                            case "monster5":
                                break;
                            case "slamvan4":
                                break;
                            case "slamvan5":
                                break;
                            case "slamvan6":
                                break;
                            case "brutus":
                                break;
                            case "brutus2":
                                break;
                            case "brutus3":
                                break;
                            case "scarab":
                                break;
                            case "scarab2":
                                break;
                            case "scarab3":
                                HoodCamera(false);
                                break;
                            default:
                                ApplyEnginePreviewCamera(true);
                                break;
                        }
                    }
                    else if (selectedItem == giNumberPlate)
                    {
                        if (veh.ClassType == VehicleClass.Motorcycles)
                        {
                            camera.MainCameraPosition = CameraPosition.BackPlate;
                        }
                        else if (veh.HasBone("platelight") || veh.HasBone("neon_b"))
                        {
                            if (veh.Model.ToString().Equals("blazer4", StringComparison.OrdinalIgnoreCase))
                            {
                                camera.MainCameraPosition = CameraPosition.Car;
                            }
                            else
                            {
                                camera.MainCameraPosition = CameraPosition.BackPlate;
                            }
                        }
                        else if (veh.HasBone("neon_f"))
                        {
                            switch (veh.Model.ToString().ToLowerInvariant())
                            {
                                case "stromberg":
                                    break;
                                case "z190":
                                    break;
                                case "comet4":
                                    break;
                                case "autarch":
                                    camera.MainCameraPosition = CameraPosition.Car;
                                    break;
                                default:
                                    camera.MainCameraPosition = CameraPosition.FrontPlate;
                                    break;
                            }
                        }
                        else
                        {
                            camera.MainCameraPosition = CameraPosition.Car;
                        }
                    }
                }
                else if (sender == QuitMenu)
                {
                    HideAllMenus();
                    BennysMenu.RestoreWorkshopVisualsOnExit();
                    CommitStoryPersonalVehicleOnWorkshopExit();
                    PlayExitCutScene();
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        private static void RoofSelectionMenuCloseHandler(UIMenu sender)
        {
            if (camera != null && veh != null && veh.Exists() && camera.MainCameraPosition != CameraPosition.Car)
            {
                camera.MainCameraPosition = CameraPosition.Car;
            }
        }

        public static void ModsMenuCloseHandler(UIMenu sender)
        {
            try
            {
                if (sender == mHorn || IsHornOptionMenu(sender))
                {
                    SetHornPreviewMode(false);
                }

                // Performance Mods
                veh.SetMod(VehicleMod.Suspension, lastVehMemory.Suspension, false);
                veh.SetMod(VehicleMod.Armor, lastVehMemory.Armor, false);
                veh.SetMod(VehicleMod.Brakes, lastVehMemory.Brakes, false);
                veh.SetMod(VehicleMod.Transmission, lastVehMemory.Transmission, false);
                veh.SetMod(VehicleMod.Engine, lastVehMemory.Engine, false);
                if (IsNitroModInstalled()) { veh.SetInt(nitroMod, lastVehMemory.Nitro); }
                ClearPerformanceStatsPreview();

                // Mods
                veh.SetMod(VehicleMod.FrontBumper, lastVehMemory.FrontBumper, false);
                veh.SetMod(VehicleMod.RearBumper, lastVehMemory.RearBumper, false);
                veh.SetMod(VehicleMod.SideSkirt, lastVehMemory.SideSkirt, false);
                veh.Mods.LicensePlateStyle = lastVehMemory.NumberPlate;
                veh.SetWheelType(lastVehMemory.WheelType);
                veh.SetMod(VehicleMod.FrontWheel, lastVehMemory.FrontWheels, lastVehMemory.WheelsVariation);
                veh.SetMod(VehicleMod.RearWheel, lastVehMemory.BackWheels, lastVehMemory.WheelsVariation);
                veh.ToggleMod(VehicleToggleMod.XenonHeadlights, lastVehMemory.Headlights);
                veh.SetXenonHeadlightsColor(lastVehMemory.HeadlightsColor, veh.IsToggleModOn(VehicleToggleMod.XenonHeadlights));
                veh.SetNeonLightsOn(VehicleNeonLight.Back, lastVehMemory.BackNeon);
                veh.SetNeonLightsOn(VehicleNeonLight.Front, lastVehMemory.FrontNeon);
                veh.SetNeonLightsOn(VehicleNeonLight.Left, lastVehMemory.LeftNeon);
                veh.SetNeonLightsOn(VehicleNeonLight.Right, lastVehMemory.RightNeon);
                veh.SetMod(VehicleMod.ArchCover, lastVehMemory.ArchCover, false);
                veh.SetMod(VehicleMod.Exhaust, lastVehMemory.Exhaust, false);
                veh.SetMod(VehicleMod.Fender, lastVehMemory.Fender, false);
                veh.SetMod(VehicleMod.RightFender, lastVehMemory.RightFender, false);
                veh.SetMod(VehicleMod.DoorSpeakers, lastVehMemory.DoorSpeakers, false);
                veh.SetMod(VehicleMod.Frame, lastVehMemory.Frame, false);
                veh.SetMod(VehicleMod.Grille, lastVehMemory.Grille, false);
                veh.SetMod(VehicleMod.Hood, lastVehMemory.Hood, false);
                veh.SetMod(VehicleMod.Horns, lastVehMemory.Horns, false);
                veh.SetMod(VehicleMod.Hydraulics, lastVehMemory.Hydraulics, false);
                veh.SetPrimaryLivery(lastVehMemory.Livery);
                veh.SetLivery2(lastVehMemory.Livery2);
                veh.SetMod(VehicleMod.Plaques, lastVehMemory.Plaques, false);
                veh.SetMod(VehicleMod.Roof, lastVehMemory.Roof, false);
                veh.SetMod(VehicleMod.Speakers, lastVehMemory.Speakers, false);
                veh.SetMod(VehicleMod.Spoilers, lastVehMemory.Spoilers, false);
                veh.SetMod(VehicleMod.Aerials, lastVehMemory.Aerials, false);
                veh.SetMod(VehicleMod.Trim, lastVehMemory.Trim, false);
                veh.SetMod(VehicleMod.EngineBlock, lastVehMemory.EngineBlock, false);
                veh.SetMod(VehicleMod.AirFilter, lastVehMemory.AirFilter, false);
                veh.SetMod(VehicleMod.Struts, lastVehMemory.Struts, false);
                veh.SetMod(VehicleMod.ColumnShifterLevers, lastVehMemory.ColumnShifterLevers, false);
                veh.SetMod(VehicleMod.Dashboard, lastVehMemory.Dashboard, false);
                veh.SetMod(VehicleMod.DialDesign, lastVehMemory.DialDesign, false);
                veh.SetMod(VehicleMod.Ornaments, lastVehMemory.Ornaments, false);
                veh.SetMod(VehicleMod.Seats, lastVehMemory.Seats, false);
                veh.SetMod(VehicleMod.SteeringWheels, lastVehMemory.SteeringWheels, false);
                veh.SetMod(VehicleMod.TrimDesign, lastVehMemory.TrimDesign, false);
                veh.SetMod(VehicleMod.PlateHolder, lastVehMemory.PlateHolder, false);
                veh.SetMod(VehicleMod.VanityPlates, lastVehMemory.VanityPlates, false);
                veh.SetMod(VehicleMod.Tank, lastVehMemory.Tank, false);
                veh.SetMod(VehicleMod.Trunk, lastVehMemory.Trunk, false);
                veh.SetMod(VehicleMod.Windows, lastVehMemory.Windows, false);
                veh.SetMod((VehicleMod)47, lastVehMemory.AdditionalBodywork, false);
                veh.ToggleMod(VehicleToggleMod.Turbo, lastVehMemory.Turbo);
                veh.Mods.WindowTint = lastVehMemory.Tint;
                veh.CanTiresBurst = lastVehMemory.BulletProofTires;

                // Color()
                veh.Mods.DashboardColor = lastVehMemory.LightsColor;
                veh.Mods.TrimColor = lastVehMemory.TrimColor;
                ApplySavedVehiclePaint(veh, lastVehMemory);
                veh.Mods.PearlescentColor = lastVehMemory.PearlescentColor;
                veh.Mods.RimColor = lastVehMemory.RimColor;
                veh.Mods.NeonLightsColor = lastVehMemory.NeonLightsColor;
                veh.Mods.TireSmokeColor = lastVehMemory.TireSmokeColor;
                veh.ToggleMod(VehicleToggleMod.TireSmoke, lastVehMemory.TireSmokeEnabled);

                // Close Doors
                if (sender == gmEngine)
                {
                    Function.Call(Hash.SET_VEHICLE_DOORS_SHUT, veh, false);
                }
                if (sender == gmInterior)
                {
                    Function.Call(Hash.SET_VEHICLE_DOORS_SHUT, veh, false);
                }
                if (sender == mStruts && sender.ParentMenu != gmEngine)
                {
                    switch (veh.Model.ToString().ToLowerInvariant())
                    {
                        case "comet3":
                            veh.CloseDoor(VehicleDoorIndex.Trunk, false);
                            camera.MainCameraPosition = CameraPosition.RearBumper;
                            break;
                    }
                }
                if (sender == mDoor && sender.ParentMenu != gmInterior)
                {
                    Function.Call(Hash.SET_VEHICLE_DOORS_SHUT, veh, false);
                }
                if (sender == mHydraulics) { veh.CloseDoor(VehicleDoorIndex.Trunk, false); }
                if (sender == mSpeakers && sender.ParentMenu != gmInterior) { veh.CloseDoor(VehicleDoorIndex.Trunk, false); }
                if (sender == mTrunk) { veh.CloseDoor(VehicleDoorIndex.Trunk, false); }
                if (sender == mAdditionalBodywork) { camera.MainCameraPosition = CameraPosition.Car; }
                if (sender == gmLights)
                {
                    veh.SetLightsState(true);
                    veh.SetHighBeamsState(false);
                }
                // Reset Camera Position
                if ((sender == gmInterior) || (sender == gmEngine) || (sender == mFrame) || (sender == mFBumper) || (sender == mRBumper) || (sender == mSSkirt) || (sender == mNumberPlate) || (sender == mPlateHolder) || (sender == mSpoilers) || (sender == mVanityPlates) || (sender == gmWheels) || (sender == mExhaust) || (sender == mBrakes) || (sender == mGrille) || (sender == mHood) || (sender == mHydraulics) || (sender == mPlaques) || (sender == mTank) || (sender == mShifter) || (sender == mFMudguard) || (sender == mOilTank) || (sender == mRMudguard) || (sender == mBackrests) || (sender == mWindshields) || (sender == mMotorcycleSeats) || (sender == mSaddleBags) || (sender == mFuelTank) || (sender == mBeltDriveCovers) || (sender == mBTank) || (sender == mTrunk) || (sender == mArchCover) || (sender == mRoof) || (sender == mTornadoC) || (sender == mSpeakers && sender.ParentMenu != gmInterior))
                {
                    camera.MainCameraPosition = CameraPosition.Car;
                }
                if (sender.ParentMenu != gmEngine && IsEnginePreviewMenu(sender))
                {
                    Function.Call(Hash.SET_VEHICLE_DOORS_SHUT, veh, false);
                    camera.MainCameraPosition = CameraPosition.Car;
                }
                if (IsPromotedCustomModMenu(sender))
                {
                    Function.Call(Hash.SET_VEHICLE_DOORS_SHUT, veh, false);
                    veh.CloseDoor(VehicleDoorIndex.Trunk, false);
                    camera.MainCameraPosition = CameraPosition.Car;
                }
                if (sender.ParentMenu != gmInterior)
                {
                    if (sender == mOrnaments)
                    {
                        camera.MainCameraPosition = CameraPosition.Car;
                    }
                }
                else
                {
                    veh.CloseDoor(VehicleDoorIndex.Trunk, false);
                    veh.OpenDoor(VehicleDoorIndex.FrontLeftDoor, false, false);
                    veh.OpenDoor(VehicleDoorIndex.FrontRightDoor, false, false);
                    camera.MainCameraPosition = CameraPosition.Interior;
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        #endregion

        public static UIMenu NewUIMenu(ref UIMenu menu, string gxt, bool gxtUpper, bool showStats, UIMenu.MenuCloseEvent closeHandler = null, UIMenu.ItemSelectEvent selectHandler = null, UIMenu.IndexChangedEvent indexChangeHandler = null, string itemName = "null", string itemDesc = null)
        {
            string title = Game.GetLocalizedString(gxt) ?? string.Empty;
            if (gxtUpper)
            {
                title = title.ToUpper();
            }
            return NewUIMenu(ref menu, title, showStats, closeHandler, selectHandler, indexChangeHandler, itemName, itemDesc);
        }

        public static UIMenu NewUIMenu(ref UIMenu menu, string title, bool showStats, UIMenu.MenuCloseEvent closeHandler = null, UIMenu.ItemSelectEvent selectHandler = null, UIMenu.IndexChangedEvent indexChangeHandler = null, string itemName = "null", string itemDesc = null)
        {
            try
            {
                menu = new UIMenu(string.Empty, title ?? string.Empty, showStats);
            }
            catch (Exception ex)
            {
                _menuCreationFailures++;
                Logger.Log("NewUIMenu construction failed for '" + (title ?? string.Empty) + "': " + ex.Message + " " + ex.StackTrace);
                return menu;
            }

            if (_menuPool == null)
            {
                _menuCreationFailures++;
                Logger.Log("NewUIMenu: menu pool was null while creating '" + (title ?? string.Empty) + "'.");
                return menu;
            }

            try
            {
                _menuPool.Add(menu.NativeMenu);
                _registeredMenus.Add(menu);
            }
            catch (Exception ex)
            {
                _menuCreationFailures++;
                Logger.Log("NewUIMenu pool registration failed for '" + (title ?? string.Empty) + "': " + ex.Message + " " + ex.StackTrace);
                return menu;
            }

            menu.MouseEdgeEnabled = false;
            menu.NativeMenu.ResetCursorWhenOpened = false;
            UIMenu createdMenu = menu;

            try
            {
                menu.SetBannerType(new ScaledTexture(PointF.Empty, new SizeF(0f, 108f), "shopui_title_supermod", "shopui_title_supermod"));
            }
            catch (Exception ex)
            {
                Logger.Log("NewUIMenu banner setup failed for '" + (title ?? string.Empty) + "': " + ex.Message);
            }

            try { menu.NativeMenu.Buttons.Add(BtnDoor); }
            catch (Exception ex) { Logger.Log("Door instructional button unavailable: " + ex.Message); }

            try { menu.NativeMenu.Buttons.Add(BtnFirstPerson); }
            catch (Exception ex) { Logger.Log("First-person instructional button unavailable: " + ex.Message); }

            try { menu.NativeMenu.Buttons.Add(BtnZoom); }
            catch (Exception ex) { Logger.Log("Zoom instructional button unavailable: " + ex.Message); }

            try { menu.NativeMenu.Buttons.Add(BtnZoomOut); }
            catch (Exception ex) { Logger.Log("Zoom-out instructional button unavailable: " + ex.Message); }

            try
            {
                if (!string.IsNullOrWhiteSpace(itemName) && !string.Equals(itemName, "null", StringComparison.OrdinalIgnoreCase))
                {
                    menu.AddItem(new UIMenuItem(itemName, itemDesc));
                    menu.RefreshIndex();
                }
            }
            catch (Exception ex)
            {
                Logger.Log("NewUIMenu initial item setup failed for '" + (title ?? string.Empty) + "': " + ex.Message + " " + ex.StackTrace);
            }

            try
            {
                if (closeHandler != null)
                {
                    menu.OnMenuClose += closeHandler;
                }

                if (selectHandler != null)
                {
                    menu.OnItemSelect += selectHandler;

                    menu.NativeMenu.ItemActivated += (sender, args) =>
                    {
                        int selectedIndex = createdMenu.NativeMenu.SelectedIndex;
                        if (selectedIndex >= 0 && selectedIndex < createdMenu.MenuItems.Count)
                        {
                            UIMenuItem selectedItem = createdMenu.MenuItems[selectedIndex];
                            if (selectedItem.Submenu != null)
                            {
                                selectHandler(createdMenu, selectedItem, selectedIndex);
                            }
                        }
                    };
                }

                if (indexChangeHandler != null)
                {
                    menu.OnIndexChange += indexChangeHandler;
                }
            }
            catch (Exception ex)
            {
                Logger.Log("NewUIMenu event setup failed for '" + (title ?? string.Empty) + "': " + ex.Message + " " + ex.StackTrace);
            }

            return menu;
        }

        public static int GetInt(this Vehicle vehicle, string decorName)
        {
            try
            {
                return vehicle != null ? Function.Call<int>((Hash)0xA06C969B02A97298UL, vehicle.Handle, decorName) : 0;
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
                return 0;
            }
        }

        public static VehicleWheelType GetWheelType(this Vehicle vehicle)
        {
            try
            {
                return vehicle != null ? Function.Call<VehicleWheelType>(Hash.GET_VEHICLE_WHEEL_TYPE, vehicle.Handle) : VehicleWheelType.HighEnd;
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
                return VehicleWheelType.HighEnd;
            }
        }

        public static void SetWheelType(this Vehicle vehicle, VehicleWheelType wheelType)
        {
            try
            {
                if (vehicle != null)
                {
                    Function.Call(Hash.SET_VEHICLE_WHEEL_TYPE, vehicle.Handle, (int)wheelType);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void SetNeonLightsOn(this Vehicle vehicle, VehicleNeonLight light, bool enabled)
        {
            try
            {
                if (vehicle != null)
                {
                    Function.Call(Hash.SET_VEHICLE_NEON_ENABLED, vehicle.Handle, (int)light, enabled);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void SetLightsState(this Vehicle vehicle, bool enabled)
        {
            try
            {
                if (vehicle != null)
                {
                    Function.Call(Hash.SET_VEHICLE_LIGHTS, vehicle.Handle, enabled ? 3 : 0);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void SetHighBeamsState(this Vehicle vehicle, bool enabled)
        {
            try
            {
                if (vehicle != null)
                {
                    Function.Call(Hash.SET_VEHICLE_FULLBEAM, vehicle.Handle, enabled);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void SetMod(this Vehicle vehicle, VehicleMod modType, int modIndex, bool variation)
        {
            try
            {
                if (vehicle != null)
                {
                    Function.Call(Hash.SET_VEHICLE_MOD, vehicle, (int)modType, modIndex, variation);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }

        public static void SetInt(this Vehicle vehicle, string decorName, int value)
        {
            try
            {
                if (vehicle != null)
                {
                    Function.Call((Hash)0x0CE3AA5E1CA19E10UL, vehicle.Handle, decorName, value);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
            }
        }
    }
}
