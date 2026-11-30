using System;
using HarmonyLib;

namespace NextOpeningVisitors
{
    [HarmonyPatch(typeof(MaterialDirectory), nameof(MaterialDirectory.CanIngotTarget))]
    internal static class BackpackCanIngotTargetPatch
    {
        private static void Postfix(GameItem source, GameItem target, ref bool __result)
        {
            if (__result) return;
            try { __result = BackpackUpgradeAdapter.CanUpgradeSize(source, target); }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not evaluate a backpack metal-ingot target. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(MaterialDirectory), nameof(MaterialDirectory.OnIngotTarget))]
    internal static class BackpackOnIngotTargetPatch
    {
        private static bool Prefix(GameItem source, GameItem target)
        {
            if (target == null || !BackpackUpgradeRules.IsSupported(target.identifier)) return true;
            try { BackpackUpgradeAdapter.TryUpgradeSize(source, target); }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    $"Unexpected backpack upgrade failure for '{target.identifier}' ({target.uniqueId}). " + exception.Message);
            }
            return false;
        }
    }

    [HarmonyPatch(typeof(StorageExpansionHelper), "GetKitTabs")]
    internal static class BackpackGetKitTabsPatch
    {
        private static void Postfix(GameItem bay, ref int __result)
        {
            if (__result != 0) return;
            try { __result = BackpackUpgradeRules.GetKitTabs(bay?.identifier); }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not evaluate a backpack expansion-kit target. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(StorageExpansionHelper), nameof(StorageExpansionHelper.CanExpand))]
    internal static class BackpackCanExpandPatch
    {
        private static void Postfix(GameItem bay, ref bool __result)
        {
            if (!BackpackUpgradeRules.IsSupported(bay?.identifier)) return;
            if (!FeatureSettings.IsEnabled(ModFeature.BackpackUpgrade)) __result = false;
        }
    }

    [HarmonyPatch(typeof(StorageExpansionHelper), nameof(StorageExpansionHelper.RestoreTabs))]
    internal static class BackpackRestoreTabsPatch
    {
        private static void Postfix(GameItem item)
        {
            try { BackpackUpgradeAdapter.Restore(item); }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not restore a backpack upgrade. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(StorageExpansionHelper), nameof(StorageExpansionHelper.CreateTooltip))]
    internal static class BackpackNativeStorageTooltipPatch
    {
        private static bool Prefix(RichTextBuilder builder, GameItem item)
        {
            // The official late-tooltip hook adds localized size and page lines
            // for these backpacks, so suppress only their duplicate native line.
            return !BackpackUpgradeRules.IsSupported(item?.identifier);
        }
    }
}
