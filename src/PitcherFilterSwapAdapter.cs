using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace NextOpeningVisitors
{
    internal static class PitcherFilterSwapAdapter
    {
        internal static bool IsFeatureEnabled()
        {
            return FeatureSettings.IsEnabled(ModFeature.PitcherFilterSwap);
        }

        internal static bool IsPitcher(GameItem? item)
        {
            return item != null && item.identifier == PitcherFilterSwapRules.PitcherId;
        }

        internal static bool IsLegalFilter(GameItem? item)
        {
            if (item == null) return false;
            return PitcherFilterSwapRules.IsLegalPitcherFilter(
                GeneralHelper.IsItemOwned(item),
                item.IsTag(PitcherFilterSwapRules.WaterFilterTag),
                item.identifier);
        }

        internal static GameSlotInventory? FindPitcherFilterSlot(GameItem pitcher)
        {
            if (pitcher == null) return null;
            List<GameSlotInventory> slots = GraphUtils.FindAllChildrenType<GameSlotInventory>(pitcher);
            if ((slots == null || slots.Count == 0) && pitcher.contentWindow != null)
                slots = GraphUtils.FindAllChildrenType<GameSlotInventory>(pitcher.contentWindow);
            if (slots == null || slots.Count == 0) return null;
            return slots[0];
        }

        internal static GameItem? ParentPitcher(GameInventory inventory)
        {
            if (inventory == null) return null;
            GameItem parent = GraphUtils.FindParentType<GameItem>(inventory);
            return IsPitcher(parent) ? parent : null;
        }

        internal static bool CanTargetPitcher(GameItem source, GameItem target)
        {
            GameSlotInventory? slot = IsPitcher(target) ? FindPitcherFilterSlot(target) : null;
            bool occupied = slot != null && slot.childItem != null;
            bool occupiedLegal = occupied && IsLegalFilter(slot!.childItem);
            return PitcherFilterSwapRules.Resolve(
                IsFeatureEnabled(),
                source != null && GeneralHelper.IsItemOwned(source),
                source != null && source.IsTag(PitcherFilterSwapRules.WaterFilterTag),
                source?.identifier,
                target != null && GeneralHelper.IsItemOwned(target),
                IsPitcher(target),
                occupied,
                occupiedLegal) != PitcherFilterSwapAction.Reject;
        }

        internal static void UseOnPitcher(GameItem source, GameItem target)
        {
            if (!CanTargetPitcher(source, target)) return;
            GameSlotInventory? slot = FindPitcherFilterSlot(target);
            if (slot == null) return;
            GameItem? current = slot.childItem;
            PitcherFilterSwapAction action = PitcherFilterSwapRules.Resolve(
                IsFeatureEnabled(),
                GeneralHelper.IsItemOwned(source),
                source.IsTag(PitcherFilterSwapRules.WaterFilterTag),
                source.identifier,
                GeneralHelper.IsItemOwned(target),
                IsPitcher(target),
                current != null,
                IsLegalFilter(current));
            try
            {
                if (action == PitcherFilterSwapAction.InstallEmpty)
                {
                    if (GraphUtils.TryAcceptOnce(slot, source) != 0)
                        NextOpeningVisitorsMod.Log?.Warning("Could not install a pitcher filter by dropping it onto the pitcher.");
                }
                else if (action == PitcherFilterSwapAction.Swap && current != null)
                {
                    if (!GraphUtils.SwapItemsInPlace(source, current))
                        NextOpeningVisitorsMod.Log?.Warning("Could not swap the pitcher filter in place.");
                }
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Pitcher filter drop failed; vanilla behavior continues. " + exception.Message);
            }
        }

        internal static void AttachToFilter(GameItem item)
        {
            if (item == null || !item.IsTag(PitcherFilterSwapRules.WaterFilterTag)) return;
            item.mayThisTargetItemFunc = (Func<GameItem, GameItem, bool>?)Delegate.Combine(
                item.mayThisTargetItemFunc,
                new Func<GameItem, GameItem, bool>(CanTargetPitcher));
            item.canThisTargetItemFunc = (Func<GameItem, GameItem, bool>?)Delegate.Combine(
                item.canThisTargetItemFunc,
                new Func<GameItem, GameItem, bool>(CanTargetPitcher));
            item.onThisTargetItemFunc = (Action<GameItem, GameItem>?)Delegate.Combine(
                item.onThisTargetItemFunc,
                new Action<GameItem, GameItem>(UseOnPitcher));
        }

        internal static bool ShouldOfferOccupiedSwap(GameSlotInventory inventory, GameItem incoming)
        {
            if (!IsFeatureEnabled() || inventory == null || incoming == null) return false;
            GameItem? pitcher = ParentPitcher(inventory);
            if (pitcher == null) return false;
            GameItem current = inventory.childItem;
            if (current == null || current == incoming) return false;
            return PitcherFilterSwapRules.Resolve(
                true,
                GeneralHelper.IsItemOwned(incoming),
                incoming.IsTag(PitcherFilterSwapRules.WaterFilterTag),
                incoming.identifier,
                GeneralHelper.IsItemOwned(pitcher),
                true,
                true,
                IsLegalFilter(current)) == PitcherFilterSwapAction.Swap;
        }

        internal static bool TryAcceptOccupiedSwap(SlotMarker marker, out int accepted)
        {
            accepted = 0;
            if (marker == null || !(marker.inventory is GameSlotInventory slot)) return false;
            GameItem incoming = marker.item;
            if (!ShouldOfferOccupiedSwap(slot, incoming)) return false;
            GameItem current = slot.childItem;
            if (current == null) return false;
            if (!GraphUtils.SwapItemsInPlace(incoming, current)) return false;
            accepted = incoming.unitCount > 0 ? incoming.unitCount : Math.Max(1, marker.numTransfer);
            return true;
        }
    }

    [HarmonyPatch(typeof(AmenitiesItemDirectory), "KottonFabric")]
    internal static class KottonFabricPitcherSwapPatch
    {
        private static void Postfix(GameItem __result) => SafeAttach(__result, "kotton_fabric");
        private static void SafeAttach(GameItem item, string name)
        {
            try { PitcherFilterSwapAdapter.AttachToFilter(item); }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not attach pitcher filter swap to " + name + ". " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(AmenitiesItemDirectory), "WaterFilter")]
    internal static class WaterFilterPitcherSwapPatch
    {
        private static void Postfix(GameItem __result)
        {
            try { PitcherFilterSwapAdapter.AttachToFilter(__result); }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not attach pitcher filter swap to water_filter. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(AmenitiesItemDirectory), "WaterFilterAdvanced")]
    internal static class WaterFilterAdvancedPitcherSwapPatch
    {
        private static void Postfix(GameItem __result)
        {
            try { PitcherFilterSwapAdapter.AttachToFilter(__result); }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not attach pitcher filter swap to water_filter_adv. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(AmenitiesItemDirectory), "HydroreedFilter")]
    internal static class HydroreedFilterPitcherSwapPatch
    {
        private static void Postfix(GameItem __result)
        {
            try { PitcherFilterSwapAdapter.AttachToFilter(__result); }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not attach pitcher filter swap to hydroreed_filter. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(GameSlotInventory), nameof(GameSlotInventory.TryInventorySlot),
        new Type[] { typeof(GameItem), typeof(int), typeof(Vector2), typeof(GridShape), typeof(TagSystem) })]
    internal static class PitcherFilterOccupiedSlotOfferPatch
    {
        private static void Postfix(
            GameSlotInventory __instance,
            GameItem item,
            int requestedNum,
            Vector2 itemGraphicsCenterPosition,
            GridShape tempShape,
            TagSystem tempState,
            ref SlotMarker __result)
        {
            try
            {
                if (__result != null && __result.numTransfer > 0) return;
                if (!PitcherFilterSwapAdapter.ShouldOfferOccupiedSwap(__instance, item)) return;
                GridShape shape = tempShape ?? item.modifiedShape;
                __result = new SlotMarker
                {
                    item = item,
                    inventory = __instance,
                    itemGridShape = shape,
                    numTransfer = Math.Max(1, requestedNum)
                };
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not offer a pitcher filter swap on the occupied slot. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(SlotMarker), nameof(SlotMarker.TryAcceptOnce))]
    internal static class PitcherFilterOccupiedSlotAcceptPatch
    {
        private static bool Prefix(SlotMarker __instance, int amount, ref int __result)
        {
            try
            {
                if (!PitcherFilterSwapAdapter.TryAcceptOccupiedSwap(__instance, out int accepted))
                    return true;
                __result = accepted;
                return false;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not accept a pitcher filter swap; vanilla reject will continue. " + exception.Message);
                return true;
            }
        }
    }
}
