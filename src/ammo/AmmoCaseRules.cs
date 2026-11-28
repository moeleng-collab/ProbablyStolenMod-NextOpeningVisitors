using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class AmmoCaseRules
    {
        internal const string ContainerTag = "CONTAINER_TAG";
        internal const string BackpackTag = "BACKPACK_TAG";
        internal const string LockedContainerTag = "LOCKED_CONTAINER_TAG";
        internal const string OfficialAmmoBoxTag = "AMMO_BOX_TAG";
        internal const string OfficialAmmoBoxPackagedTag = "AMMO_BOX_PACKAGED_TAG";
        internal const string OfficialContentCaliberTag = "AMMO_BOX_CONTENT_CALIBER_TAG";

        internal static readonly string[] TagsNeverApplied =
        {
            ContainerTag,
            BackpackTag,
            LockedContainerTag,
            OfficialAmmoBoxTag,
            OfficialAmmoBoxPackagedTag
        };

        internal static bool MayAccept(bool isOwned, bool isAmmunitionType, bool hasOfficialAmmoBoxTag, string? identifier)
        {
            if (!isOwned || !isAmmunitionType || hasOfficialAmmoBoxTag)
                return false;
            if (string.IsNullOrEmpty(identifier) || identifier == AmmoItemIds.AmmoCase)
                return false;
            return true;
        }

        internal static bool TryGetSingleContentCaliber(IReadOnlyList<int?> calibers, out int caliber)
        {
            caliber = 0;
            if (calibers == null || calibers.Count == 0)
                return false;

            int? first = null;
            foreach (int? value in calibers)
            {
                if (!value.HasValue)
                    return false;
                if (!first.HasValue)
                    first = value;
                else if (first.Value != value.Value)
                    return false;
            }

            if (!first.HasValue)
                return false;
            caliber = first.Value;
            return true;
        }
    }
}
