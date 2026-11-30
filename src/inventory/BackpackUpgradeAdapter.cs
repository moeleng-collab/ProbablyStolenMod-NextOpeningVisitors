using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class BackpackUpgradeAdapter
    {
        internal static int GetLevel(GameItem? item)
        {
            if (item == null || !item.IsTag(BackpackUpgradeRules.UpgradeLevelTag)) return 0;
            return BackpackUpgradeRules.ClampLevel(item.GetTagReadonly(BackpackUpgradeRules.UpgradeLevelTag).GetInt());
        }

        internal static int GetPages(GameItem? item)
        {
            if (item == null) return 1;
            return 1 + BackpackUpgradeRules.ClampExtraTabs(StorageExpansionHelper.GetExtraTabs(item));
        }

        internal static bool CanUpgradeSize(GameItem? source, GameItem? target)
        {
            if (source == null || target == null) return false;
            bool owned = GeneralHelper.IsItemOwned(source, target);
            bool supported = BackpackUpgradeRules.IsSupported(target.identifier);
            return BackpackUpgradeRules.CanUpgradeSize(
                FeatureSettings.IsEnabled(ModFeature.BackpackUpgrade),
                owned,
                supported,
                supported && GetGrids(target).Count > 0,
                GetLevel(target));
        }

        internal static bool TryUpgradeSize(GameItem source, GameItem target)
        {
            if (!CanUpgradeSize(source, target)) return false;
            if (!BackpackUpgradeRules.TryGetNextSize(target.identifier, GetLevel(target),
                    out int nextLevel, out BackpackSize nextSize, out _)) return false;

            List<GameGridInventory> grids = GetGrids(target);
            var previous = new List<BackpackSize>(grids.Count);
            foreach (GameGridInventory grid in grids)
                previous.Add(new BackpackSize(grid.inventoryShape.width, grid.inventoryShape.height));

            try
            {
                ApplySize(grids, nextSize);
                target.contentWindow?.Validate();
            }
            catch (Exception exception)
            {
                try
                {
                    for (int i = 0; i < grids.Count; i++)
                        grids[i].SetShape(previous[i].Width, previous[i].Height);
                    target.contentWindow?.Validate();
                }
                catch (Exception rollbackException)
                {
                    NextOpeningVisitorsMod.Log?.Warning(
                        $"Could not roll back backpack size for '{target.identifier}' ({target.uniqueId}). " + rollbackException.Message);
                }
                NextOpeningVisitorsMod.Log?.Warning(
                    $"Could not upgrade backpack '{target.identifier}' ({target.uniqueId}); materials were not consumed. " + exception.Message);
                return false;
            }

            target.ModifyTag(BackpackUpgradeRules.UpgradeLevelTag,
                state => state.Enable().SetInt(nextLevel));
            target.unitValue += source.unitValue;
            StartingPerkContent.ConsumeUpgradeMaterial(source);
            if (AudioManager.Instance != null)
                AudioManager.Instance.Play2("scrap_metal_drop");
            NextOpeningVisitorsMod.Log?.Log(
                $"Upgraded backpack '{target.identifier}' ({target.uniqueId}) to size level {nextLevel}: {nextSize} on {grids.Count} page(s).");
            return true;
        }

        internal static void Restore(GameItem? item)
        {
            if (item == null || !BackpackUpgradeRules.IsSupported(item.identifier)) return;
            int level = GetLevel(item);
            try
            {
                List<GameGridInventory> grids = GetGrids(item);
                if (grids.Count == 0)
                {
                    if (level > 0 || StorageExpansionHelper.GetExtraTabs(item) > 0)
                        NextOpeningVisitorsMod.Log?.Warning(
                            $"Could not restore upgraded backpack '{item.identifier}' ({item.uniqueId}): no page grid was found.");
                    return;
                }
                ApplySize(grids, BackpackUpgradeRules.GetSize(item.identifier, level));
                item.contentWindow?.Validate();
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    $"Could not restore backpack '{item.identifier}' ({item.uniqueId}) at size level {level}. " + exception.Message);
            }
        }

        internal static List<GameGridInventory> GetGrids(GameItem? item)
        {
            var grids = new List<GameGridInventory>();
            if (item?.contentWindow == null) return grids;
            if (item.contentWindow.childElement is GameGridInventory direct)
            {
                grids.Add(direct);
                return grids;
            }

            MachineryTabs? tabs = GetTabs(item);
            if (tabs == null) return grids;
            var seen = new HashSet<GameGridInventory>();
            for (int i = 0; i < tabs.count; i++)
            {
                if (tabs.GetTabInventory(i) is GameGridInventory grid && seen.Add(grid))
                    grids.Add(grid);
            }
            return grids;
        }

        private static MachineryTabs? GetTabs(GameItem? item)
        {
            return (item?.contentWindow?.childElement as MachineryPanelRow)?
                .GetPanel("storage")?.content as MachineryTabs;
        }

        private static void ApplySize(List<GameGridInventory> grids, BackpackSize size)
        {
            foreach (GameGridInventory grid in grids)
                grid.SetShape(size.Width, size.Height);
        }
    }
}
