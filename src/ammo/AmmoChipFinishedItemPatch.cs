using System;
using System.Collections.Generic;
using HarmonyLib;

namespace NextOpeningVisitors
{
    [HarmonyPatch(typeof(MachineProgressHelper), nameof(MachineProgressHelper.GetFinishedItem))]
    internal static class AmmoChipFinishedItemPatch
    {
        private static void Postfix(GameItem blueprintItem, List<GameItem> __result)
        {
            try
            {
                if (!FeatureSettings.IsEnabled(ModFeature.AmmoManufacturing))
                    return;
                if (blueprintItem == null || __result == null)
                    return;
                if (!AmmoItemIds.TryGetChip(blueprintItem.identifier, out ChipSpec spec))
                    return;

                foreach (GameItem item in __result)
                {
                    if (item != null && item.identifier == AmmoItemIds.AmmoCase)
                        AmmoCaseHelper.FillWithAmmo(item, spec.TargetAmmoId, AmmoItemIds.ChipOutputCount);
                }
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not fill a printed ammo_case; the printer output will continue. " + exception.Message);
            }
        }
    }
}
