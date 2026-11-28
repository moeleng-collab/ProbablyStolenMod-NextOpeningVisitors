using System;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Safety rules for the standalone lock-stocking context window. The
    /// official grid and all existing buttons must remain untouched.
    /// </summary>
    internal static class LockForSaleHookRules
    {
        internal const int OfficialContextRows = 7;
        internal const string OfficialPinObjectName = "nodeButtonPin";
        internal const string LockButtonObjectName = "nodeButtonLockStocking";

        private static readonly string[] OfficialContextButtonNames =
        {
            "nodeButtonOpen",
            "nodeButtonUse",
            "nodeButtonEquip",
            "nodeButtonActivate",
            "nodeButtonToggle",
            "nodeButtonUnload",
            OfficialPinObjectName
        };

        internal static bool MustKeepOfficialGrid => true;

        internal static bool MayReplaceOfficialGrid => false;

        internal static bool UsesStandaloneWindow => true;

        internal static bool TryEnter(ref bool busy)
        {
            if (busy) return false;
            busy = true;
            return true;
        }

        internal static void Exit(ref bool busy)
        {
            busy = false;
        }

        internal static bool IsLockButtonName(string? objectName)
        {
            return objectName == LockButtonObjectName;
        }

        internal static bool IsOfficialPinName(string? objectName)
        {
            return objectName == OfficialPinObjectName;
        }

        internal static bool IsOfficialContextButtonName(string? objectName)
        {
            if (string.IsNullOrEmpty(objectName)) return false;
            foreach (string name in OfficialContextButtonNames)
            {
                if (name == objectName) return true;
            }
            return false;
        }

        internal static bool MayHideOrRelabel(string? objectName)
        {
            return IsLockButtonName(objectName);
        }

        /// <summary>
        /// The standalone row uses the official menu's X translation and sits
        /// immediately below its measured height. Negative heights are clamped.
        /// </summary>
        internal static (float X, float Y) LockWindowTranslation(
            float officialX, float officialY, float officialHeight)
        {
            return (officialX, officialY - Math.Max(0f, officialHeight));
        }
    }
}
