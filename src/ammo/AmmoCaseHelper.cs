using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class AmmoCaseHelper
    {
        internal static bool MayAcceptItem(GameItem added)
        {
            if (added == null)
                return false;
            return AmmoCaseRules.MayAccept(
                GeneralHelper.IsItemOwned(added),
                added.IsGameItemType(AmmoItemIds.AmmunitionTag),
                added.IsTag(AmmoCaseRules.OfficialAmmoBoxTag),
                added.identifier);
        }

        internal static void AttachInventory(GameItem caseItem, GameInventory inventory)
        {
            if (caseItem == null || inventory == null)
                return;

            inventory.mayInventoryAddItemFunc = (GameItem added, GameInventory _) => MayAcceptItem(added);
            inventory.onSlotAddItemEndFunc = (Action<GameItem, GameInventory, SlotMarker>)Delegate.Combine(
                inventory.onSlotAddItemEndFunc,
                (Action<GameItem, GameInventory, SlotMarker>)((_, __, ___) => RefreshSellingTags(caseItem)));
            inventory.onSlotRemoveItemEndFunc = (Action<GameItem, GameInventory, SlotMarker>)Delegate.Combine(
                inventory.onSlotRemoveItemEndFunc,
                (Action<GameItem, GameInventory, SlotMarker>)((_, __, ___) => RefreshSellingTags(caseItem)));
        }

        internal static GameInventory? GetInventory(GameItem caseItem)
        {
            if (caseItem?.contentWindow?.child is GameInventory inventory)
                return inventory;
            return null;
        }

        internal static void RefreshSellingTags(GameItem caseItem)
        {
            if (caseItem == null)
                return;

            List<int?> calibers = new List<int?>();
            GameInventory? inventory = GetInventory(caseItem);
            if (inventory?.childItems != null)
            {
                foreach (GameItem child in inventory.childItems)
                {
                    if (child == null)
                        continue;
                    if (child.IsTag("GUN_CALIBER_TAG"))
                        calibers.Add(child.GetTagReadonly("GUN_CALIBER_TAG").GetInt());
                    else
                        calibers.Add(null);
                }
            }

            if (AmmoCaseRules.TryGetSingleContentCaliber(calibers, out int caliber))
            {
                caseItem.EnableTag(AmmoItemIds.AmmunitionTag);
                caseItem.ModifyTag(AmmoCaseRules.OfficialContentCaliberTag, state => state.Enable().SetInt(caliber));
                return;
            }

            caseItem.DisableTag(AmmoItemIds.AmmunitionTag);
            caseItem.ModifyTag(AmmoCaseRules.OfficialContentCaliberTag, state => state.Disable().SetInt(0));
        }

        internal static void FillWithAmmo(GameItem caseItem, string ammoId, int count)
        {
            GameInventory? inventory = GetInventory(caseItem);
            if (caseItem == null || inventory == null || string.IsNullOrEmpty(ammoId) || count <= 0)
                return;

            for (int i = 0; i < count; i++)
            {
                GameItem ammo = DirectoryMaster.Item(ammoId);
                int leftover = GraphUtils.TryAcceptAll(inventory, ammo);
                if (leftover > 0)
                    NextOpeningVisitorsMod.Log?.Warning($"Could not place all printed '{ammoId}' into ammo_case; leftover {leftover}.");
            }

            RefreshSellingTags(caseItem);
        }
    }
}
