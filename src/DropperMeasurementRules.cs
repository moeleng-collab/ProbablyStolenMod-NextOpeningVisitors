using System;
using System.Globalization;

namespace NextOpeningVisitors
{
    internal static class DropperMeasurementRules
    {
        internal const string SupportedIdentifier = "1ml_dropper";
        internal const string AmountTag = "NEXTOPENING_DROPPER_AMOUNT_UL";
        internal const int MinAmountUl = 1;
        internal const int MaxAmountUl = 1000;
        internal const int DefaultAmountUl = MaxAmountUl;

        internal static bool IsSupported(string? identifier)
        {
            return string.Equals(identifier, SupportedIdentifier, StringComparison.Ordinal);
        }

        internal static int ClampAmount(int amountUl)
        {
            if (amountUl < MinAmountUl) return MinAmountUl;
            if (amountUl > MaxAmountUl) return MaxAmountUl;
            return amountUl;
        }

        internal static bool TryParseAmount(string? text, out int amountUl)
        {
            if (int.TryParse(text?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out amountUl) ||
                int.TryParse(text?.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out amountUl))
            {
                amountUl = ClampAmount(amountUl);
                return true;
            }
            amountUl = DefaultAmountUl;
            return false;
        }

        internal static string FormatVolume(int volumeUl)
        {
            int value = Math.Max(0, volumeUl);
            if (value < 1000)
                return value.ToString(CultureInfo.InvariantCulture) + " µl";
            string format = value % 1000 == 0 ? "F0" : "F3";
            return (value / 1000.0).ToString(format, CultureInfo.InvariantCulture) + " ml";
        }

        internal static string FormatCapacity(int currentUl, int totalUl)
        {
            return " " + FormatVolume(currentUl) + " / " + FormatVolume(totalUl);
        }

        internal static bool MayActivate(bool enabled, string? identifier)
        {
            return enabled && IsSupported(identifier);
        }

        internal static int ResolveTransferAmount(
            bool enabled,
            string? sourceIdentifier,
            string? targetIdentifier,
            int sourceSelectedUl,
            int targetSelectedUl,
            int targetFreeUl,
            int sourceAvailableUl)
        {
            int vanillaAmount = Math.Min(Math.Max(0, targetFreeUl), Math.Max(0, sourceAvailableUl));
            if (!enabled || vanillaAmount <= 0) return vanillaAmount;
            bool sourceIsDropper = IsSupported(sourceIdentifier);
            bool targetIsDropper = IsSupported(targetIdentifier);
            if (!sourceIsDropper && !targetIsDropper) return vanillaAmount;
            int selected = sourceIsDropper ? sourceSelectedUl : targetSelectedUl;
            return Math.Min(vanillaAmount, ClampAmount(selected));
        }
    }
}
