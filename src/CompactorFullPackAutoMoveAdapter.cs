using System;
using System.Collections.Generic;
using HarmonyLib;

namespace NextOpeningVisitors
{
    /// <summary>
    /// After vanilla packing-tool use, move any full (count==20) compacted packs
    /// from the tool grid to the counter, then the warehouse.
    /// </summary>
    internal static class CompactorFullPackAutoMoveAdapter
    {
        internal static bool IsFeatureEnabled()
        {
            return FeatureSettings.IsEnabled(ModFeature.CompactorFullPackAutoMove);
        }

        internal static void AfterToolUse(GameItem? tool)
        {
            try
            {
                if (tool == null) return;
                if (!CompactorFullPackAutoMoveRules.ShouldHandleAfterUse(
                        IsFeatureEnabled(), tool.identifier))
                    return;

                GameGridInventory? grid = MaterialCompactorHelper.GetGrid(tool);
                if (grid == null)
                {
                    DebugLog.Log(() =>
                        "[CompactorFullPackAutoMove] tool=" + tool.identifier +
                        " has no inner grid; skip.");
                    return;
                }

                EmporiumEntry? emporium = EmporiumEntry.Instance;
                if (emporium == null)
                {
                    DebugLog.Log(() =>
                        "[CompactorFullPackAutoMove] EmporiumEntry missing; leave packs in tool.");
                    return;
                }

                GameGridInventory? counter = emporium.backInvinvElement;
                GameGridInventory? warehouse = emporium.invElement;

                // Snapshot: moving mutates childItems.
                var packs = new List<GameItem>(grid.childItems);
                int moved = 0;
                int stayed = 0;
                for (int i = 0; i < packs.Count; i++)
                {
                    GameItem? pack = packs[i];
                    if (pack == null) continue;
                    if (MaterialCompactorHelper.KindOfCompacted(pack) == null)
                        continue;

                    int count = MaterialCompactorHelper.GetCount(pack);
                    if (!CompactorFullPackAutoMoveRules.IsFullPackCount(count))
                        continue;

                    // May have been moved already if stacks merged oddly; only act while still in tool.
                    if (pack.parentInventory != grid)
                        continue;

                    bool counterOk = counter != null && GraphUtils.CanAccept(counter, pack);
                    bool warehouseOk = warehouse != null && GraphUtils.CanAccept(warehouse, pack);
                    string destination = CompactorFullPackAutoMoveRules.ChooseDestination(
                        counterOk, warehouseOk);

                    if (destination == CompactorFullPackAutoMoveRules.DestinationNone)
                    {
                        stayed++;
                        DebugLog.Log(() =>
                            "[CompactorFullPackAutoMove] full pack id=" + pack.identifier +
                            " count=" + count + " stays in tool; counter and warehouse full.");
                        continue;
                    }

                    GameGridInventory dest =
                        destination == CompactorFullPackAutoMoveRules.DestinationCounter
                            ? counter!
                            : warehouse!;

                    if (!TryMovePack(grid, dest, pack, destination, count))
                    {
                        stayed++;
                        DebugLog.Log(() =>
                            "[CompactorFullPackAutoMove] move failed for id=" + pack.identifier +
                            " dest=" + destination + "; pack left in tool.");
                        continue;
                    }

                    moved++;
                }

                if (moved > 0 || stayed > 0)
                {
                    DebugLog.Log(() =>
                        "[CompactorFullPackAutoMove] tool=" + tool.identifier +
                        " moved=" + moved + " stayedFull=" + stayed);
                }
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not auto-move full packs from a packing tool. " +
                    exception.Message);
            }
        }

        private static bool TryMovePack(
            GameGridInventory toolGrid,
            GameGridInventory destination,
            GameItem pack,
            string destinationLabel,
            int count)
        {
            if (pack.parentInventory != toolGrid)
                return false;
            if (pack.parentInventory != null && !pack.MayRemove())
                return false;

            int leftover = GraphUtils.TryAcceptAll(destination, pack);
            bool placed = leftover == 0 && pack.parentInventory == destination;
            if (!placed)
            {
                // Prefer leaving the pack in the tool. If vanilla already detached it
                // without placing, try to put it back.
                if (pack.parentInventory == null)
                {
                    int back = GraphUtils.TryAcceptAll(toolGrid, pack);
                    if (back != 0 || pack.parentInventory != toolGrid)
                    {
                        NextOpeningVisitorsMod.Log?.Warning(
                            "Full pack left unplaced after failed auto-move; attempted restore to tool.");
                    }
                }
                return false;
            }

            try { destination.Validate(); } catch (Exception) { }
            try { toolGrid.Validate(); } catch (Exception) { }

            DebugLog.Log(() =>
                "[CompactorFullPackAutoMove] moved id=" + pack.identifier +
                " count=" + count + " to " + destinationLabel);
            return true;
        }
    }

    [HarmonyPatch(typeof(MaterialCompactorHelper), nameof(MaterialCompactorHelper.OnToolTarget))]
    internal static class CompactorFullPackAutoMoveOnToolTargetPatch
    {
        private static void Postfix(GameItem tool, GameItem target)
        {
            CompactorFullPackAutoMoveAdapter.AfterToolUse(tool);
        }
    }
}
