using System;
using System.Collections.Generic;
using HarmonyLib;

namespace NextOpeningVisitors
{
    internal static class SelectiveAdsorbentAdapter
    {
        internal static bool IsFeatureEnabled()
        {
            return FeatureSettings.IsEnabled(ModFeature.SelectiveContaminantAdsorbent);
        }

        internal static GameItem CreateItem(string id)
        {
            GameItem item = ItemDirectory.CreateEmptyItem(id)
                .SetSpriteAndShapeFromMod(SelectiveAdsorbentRules.ManifestId, id);
            item.name = SelectiveAdsorbentLocalization.ItemName(id);
            item.shortDescription = SelectiveAdsorbentLocalization.ItemDescription(id);
            item.SetGameItemType("MATERIAL");
            item.unitValue = SelectiveAdsorbentRules.UnitValue;
            DurabilityHelper.InitItemWithDurability(item, SelectiveAdsorbentRules.InitialDurability);
            item.maySelectSlotItemFunc = (GameItem s, GameInventory _, SlotMarker _) => GeneralHelper.IsItemOwned(s);
            item.canSelectSlotItemFunc = (GameItem s, GameInventory _, SlotMarker _) => GeneralHelper.IsItemOwned(s);
            item.mayThisTargetItemFunc = (GameItem s, GameItem t) => CanTarget(s, t);
            item.canThisTargetItemFunc = (GameItem s, GameItem t) => CanTarget(s, t);
            item.onThisTargetItemFunc = (GameItem s, GameItem t) => UseOnContainer(s, t);
            return item;
        }

        internal static bool CanTarget(GameItem adsorbent, GameItem target)
        {
            if (!IsFeatureEnabled()) return false;
            if (adsorbent == null || target == null) return false;
            if (SelectiveAdsorbentRules.TargetIdForItem(adsorbent.identifier) == null) return false;
            if (!GeneralHelper.IsItemOwned(adsorbent) || !GeneralHelper.IsItemOwned(target)) return false;
            if (!target.IsTag("LIQUID_CONTAINER_TAG")) return false;
            return !WaterHelper.IsEmpty(target);
        }

        internal static void UseOnContainer(GameItem adsorbent, GameItem container)
        {
            if (!IsFeatureEnabled()) return;
            if (adsorbent == null || container == null) return;
            string? targetId = SelectiveAdsorbentRules.TargetIdForItem(adsorbent.identifier);
            if (targetId == null) return;
            if (!GeneralHelper.IsItemOwned(adsorbent) || !GeneralHelper.IsItemOwned(container)) return;
            if (!container.IsTag("LIQUID_CONTAINER_TAG") || WaterHelper.IsEmpty(container)) return;

            Dictionary<string, int> parts = ReadParts(container);
            int durability = DurabilityHelper.GetRealDurability(adsorbent);
            SelectiveAdsorbentResult result = SelectiveAdsorbentRules.Apply(parts, targetId, durability);
            if (result.Kind == SelectiveAdsorbentResultKind.Invalid) return;
            if (result.Kind == SelectiveAdsorbentResultKind.NoTarget ||
                result.Kind == SelectiveAdsorbentResultKind.NoDurability)
            {
                return;
            }

            WriteParts(container, result.Parts);
            if (result.DurabilitySpent > 0)
                DurabilityHelper.ChangeDurability(adsorbent, -result.DurabilitySpent);
        }

        internal static Dictionary<string, int> ReadParts(GameItem container)
        {
            var parts = new Dictionary<string, int>(StringComparer.Ordinal);
            if (container == null || Liquid.Liquids == null) return parts;
            foreach (Liquid liquid in Liquid.Liquids)
            {
                if (liquid == null || string.IsNullOrEmpty(liquid.identifier) || string.IsNullOrEmpty(liquid.currentPart))
                    continue;
                parts[liquid.identifier] = Math.Max(0, container.GetTagReadonly(liquid.currentPart).GetInt());
            }
            return parts;
        }

        private static void WriteParts(GameItem container, Dictionary<string, int> parts)
        {
            if (container == null || parts == null || Liquid.Liquids == null) return;
            foreach (Liquid liquid in Liquid.Liquids)
            {
                if (liquid == null || string.IsNullOrEmpty(liquid.identifier) || string.IsNullOrEmpty(liquid.currentPart))
                    continue;
                if (!parts.TryGetValue(liquid.identifier, out int volume)) continue;
                int current = container.GetTagReadonly(liquid.currentPart).GetInt();
                if (current == volume) continue;
                container.ModifyTag(liquid.currentPart, state => state.SetInt(Math.Max(0, volume)));
            }
        }

        internal static void AddUnpackExtras(GameInventory inventory)
        {
            if (!IsFeatureEnabled() || inventory == null) return;
            foreach (string id in SelectiveAdsorbentRules.AdsorbentIds)
            {
                try
                {
                    GraphUtils.EmporiumTryAdd(inventory, DirectoryMaster.Item(id));
                }
                catch (Exception exception)
                {
                    NextOpeningVisitorsMod.Log?.Warning(
                        "Could not add unpacked adsorbent '" + id + "'. " + exception.Message);
                }
            }
        }

    }

    [HarmonyPatch(typeof(MaterialDirectory), "CommonChemicalSupplies")]
    internal static class CommonChemicalAdsorbentUnpackPatch
    {
        private static void Postfix(GameItem __result)
        {
            try
            {
                if (__result == null) return;
                Action<GameItem, GameInventory, SlotMarker> original = __result.onActivateSlotItemFunc;
                __result.onActivateSlotItemFunc = (GameItem curItem, GameInventory curInv, SlotMarker marker) =>
                {
                    SelectiveAdsorbentUnpackGate.Begin(curInv);
                    try
                    {
                        original?.Invoke(curItem, curInv, marker);
                    }
                    finally
                    {
                        SelectiveAdsorbentUnpackGate.EndIfUnused();
                    }
                };
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not attach the common-chemical unpack extras. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(MaterialDirectory), "UnpackOrWarn")]
    internal static class ChemicalUnpackOrWarnAdsorbentPatch
    {
        private static void Prefix(ref Action unpack)
        {
            try
            {
                if (!SelectiveAdsorbentUnpackGate.TryCapture(out GameInventory? inventory) || inventory == null)
                    return;
                Action inner = unpack;
                unpack = () =>
                {
                    inner?.Invoke();
                    SelectiveAdsorbentAdapter.AddUnpackExtras(inventory);
                };
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not wrap chemical unpack for adsorbents; vanilla unpack will continue. " +
                    exception.Message);
            }
        }
    }

    internal static class SelectiveAdsorbentUnpackGate
    {
        private static bool _pending;
        private static bool _captured;
        private static GameInventory? _inventory;

        internal static void Begin(GameInventory inventory)
        {
            _pending = true;
            _captured = false;
            _inventory = inventory;
        }

        internal static bool TryCapture(out GameInventory? inventory)
        {
            inventory = null;
            if (!_pending || _captured) return false;
            _captured = true;
            inventory = _inventory;
            _pending = false;
            return inventory != null;
        }

        internal static void EndIfUnused()
        {
            if (_captured) return;
            _pending = false;
            _inventory = null;
        }
    }
}
