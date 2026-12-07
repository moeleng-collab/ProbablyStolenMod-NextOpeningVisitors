using System;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Pure rules for restoring official commissary night-destination discovery
    /// when another mod forces IsBannedCommissary without the banned_commissary perk.
    /// </summary>
    internal static class CommissaryNightAccessRules
    {
        internal const string OfficialLocationId = "commissary";
        internal const string BannedCommissaryPerkId = "banned_commissary";

        /// <summary>
        /// Returns the IsDiscovered result after optionally restoring visibility.
        /// </summary>
        internal static bool ShouldExposeCommissary(
            bool featureEnabled,
            bool vanillaDiscovered,
            bool hasBannedCommissaryPerk,
            bool stampIntroduced,
            bool afterhoursIntroduced)
        {
            if (!featureEnabled)
                return vanillaDiscovered;
            if (vanillaDiscovered)
                return true;
            if (hasBannedCommissaryPerk)
                return false;
            return stampIntroduced || afterhoursIntroduced;
        }
    }
}
