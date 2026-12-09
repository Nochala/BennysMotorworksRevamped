using System;
using System.Collections.Generic;
using GTA;
using GTA.Native;

namespace BennysMotorworksRevamped
{
    public static partial class Helper
    {
        private const int LegacyChromePaintType = 5;
        private const int SpChameleonFirstCustomColor = 223;
        private const int SpChameleonLastCustomColor = 242;
        private static readonly List<VehicleColor> SpChameleonColors = CreateVehicleColorRange(161, SpChameleonLastCustomColor);
        private static readonly string[] SpChameleonCustomLabels =
        {
            "YKTA_MONOCHROME", "YKTA_NITE_DAY", "YKTA_VERLIERER2", "YKTA_SPRUNK_EX",
            "YKTA_VICE_CITY", "YKTA_SYNTHWAVE", "YKTA_FOUR_SEASO", "YKTA_M9_THROWBA",
            "YKTA_BUBBLEGUM", "YKTA_FULL_RBOW", "YKTA_SUNSETS", "YKTA_THE_SEVEN",
            "YKTA_KAMENRIDER", "YKTA_CHROMABERA", "YKTA_CHRISTMAS", "YKTA_TEMPERATUR",
            "YKTA_HSW", "YKTA_ELECTRO", "YKTA_MONIKA", "YKTA_FUBUKI"
        };
        private static bool? _spChameleonAvailable;

        internal static List<VehicleColor> GetAvailableChameleonColors()
        {
            if (IsEnhancedGameBuild())
            {
                return ChameleonColor;
            }

            return IsSpChameleonAvailable() ? SpChameleonColors : null;
        }

        internal static bool AreChameleonColorsAvailable()
        {
            return GetAvailableChameleonColors() != null;
        }

        internal static bool IsChameleonResprayPalette(List<VehicleColor> palette)
        {
            return palette == ChameleonColor || palette == SpChameleonColors;
        }

        private static bool IsSpChameleonAvailable()
        {
            if (!_spChameleonAvailable.HasValue)
            {
                try
                {
                    _spChameleonAvailable = DoesGXTEntryExist(SpChameleonCustomLabels[0])
                        && DoesGXTEntryExist(SpChameleonCustomLabels[SpChameleonCustomLabels.Length - 1])
                        && Function.Call<int>(Hash.GET_NUM_MOD_COLORS, LegacyChromePaintType, true) >= SpChameleonColors.Count;
                }
                catch (Exception ex)
                {
                    _spChameleonAvailable = false;
                    Logger.Debug("Could not check the SP Chameleon palette. " + ex.Message);
                }

                if (_spChameleonAvailable.Value)
                {
                    Logger.Debug("SP Chameleon paint available in Legacy.");
                }
            }

            return _spChameleonAvailable.Value;
        }

        private static string GetSpChameleonColorName(VehicleColor color)
        {
            int index = (int)color - SpChameleonFirstCustomColor;
            if (index < 0 || index >= SpChameleonCustomLabels.Length || IsEnhancedGameBuild() || !IsSpChameleonAvailable())
            {
                return null;
            }

            string label = SpChameleonCustomLabels[index];
            return DoesGXTEntryExist(label) ? Game.GetLocalizedString(label) : null;
        }
    }
}
