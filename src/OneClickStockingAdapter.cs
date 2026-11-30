using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class OneClickStockingAdapter
    {
        private const int MaxContainerDepth = 32;
        private const string ItemBehindLockTag = "ITEM_BEHIND_LOCK_TAG";
        private static bool _running;

        internal static void StockOnce()
        {
            if (_running) return;
            _running = true;
            try
            {
                StockOnceCore();
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "One-click stocking stopped to preserve the official trade flow. " + exception);
            }
            finally
            {
                _running = false;
                RefreshTradeUi();
            }
        }

        internal static bool CanStockMore()
        {
            if (!TryGetBuyingClient(out StoreClient? client, out _) || client == null)
                return false;
            if (NegociationUIManager.IsTradeLocked() || client.isBusinessComplete)
                return false;

            List<GameItem> sellable = NegociationUIManager.Instance != null
                ? NegociationUIManager.Instance.GetSellableItem()
                : new List<GameItem>();
            long currentSale = SumOfficialSale(sellable);
            long? remainingBudget = OneClickStockingRules.RemainingBudget(
                client.useClientBudget,
                client.GetBudget(),
                currentSale,
                FeatureSettings.GetStockingBudgetAllowance());
            if (remainingBudget == 0)
                return false;

            GameGridInventory? counter = Counter();
            if (counter == null) return false;

            var onCounter = new HashSet<GameItem>(BackCounterItems());
            foreach (StockableItem candidate in CollectCandidates(client, onCounter))
            {
                if (remainingBudget.HasValue && candidate.EstimatedSale > remainingBudget.Value)
                    continue;
                if (counter.TryFindOneValidInventorySlot(candidate.Item) != null)
                    return true;
            }
            return false;
        }

        internal static long OfficialSaleTotal(StoreClient client)
        {
            List<GameItem> sellable = NegociationUIManager.Instance != null
                ? NegociationUIManager.Instance.GetSellableItem()
                : new List<GameItem>();
            return SumOfficialSale(sellable);
        }

        internal static long OfficialCostTotal()
        {
            List<GameItem> sellable = NegociationUIManager.Instance != null
                ? NegociationUIManager.Instance.GetSellableItem()
                : new List<GameItem>();
            long total = 0L;
            foreach (GameItem item in sellable)
                total += CostOf(item, 0);
            return total;
        }

        private const string BoughtPriceTag = PlayerStore.BOUGHT_PRICE_TAG;

        private static long CostOf(GameItem item, int depth)
        {
            if (item == null) return 0L;
            if (item.IsTag("LIQUID_CONTAINER_TAG"))
            {
                bool hasPurchasePrice = HasRecordedPurchasePrice(item);
                long paid = hasPurchasePrice ? item.GetTagReadonly(BoughtPriceTag).GetInt() : 0L;
                return TradeDealValueRules.LiquidContainerItemCost(
                    hasPurchasePrice,
                    paid,
                    WaterHelper.GetContainerPrice(item),
                    item.GetBaseValue(),
                    WaterHelper.IsEmpty(item));
            }
            if (HasRecordedPurchasePrice(item))
            {
                return TradeDealValueRules.ItemCost(
                    true, item.GetTagReadonly(BoughtPriceTag).GetInt(), 0L);
            }
            if (depth >= MaxContainerDepth || !AnyUnlockedDescendantHasPurchasePrice(item))
            {
                return TradeDealValueRules.ItemCost(false, 0L, item.GetBaseValue());
            }

            var childCosts = new List<long>();
            foreach (GameItem child in item.FindAllChildItems())
            {
                if (IsDirectUnlockedChild(item, child))
                    childCosts.Add(CostOf(child, depth + 1));
            }
            return TradeDealValueRules.ComposedCost(SelfBaseWithoutChildren(item), childCosts);
        }

        private static bool HasRecordedPurchasePrice(GameItem item)
        {
            return item != null && item.IsTag(BoughtPriceTag);
        }

        private static bool AnyUnlockedDescendantHasPurchasePrice(GameItem item)
        {
            if (item == null) return false;
            foreach (GameItem child in item.FindAllChildItems())
            {
                if (child == null || child.IsTag(ItemBehindLockTag)) continue;
                if (HasRecordedPurchasePrice(child)) return true;
            }
            return false;
        }

        private static bool IsDirectUnlockedChild(GameItem parent, GameItem child)
        {
            if (parent == null || child == null || child.IsTag(ItemBehindLockTag))
                return false;
            if (child.parentInventory == null) return false;
            return GraphUtils.FindParentType<GameItem>(child.parentInventory) == parent;
        }

        private static long SelfBaseWithoutChildren(GameItem item)
        {
            long complexe = item.GetComplexeItemValue();
            int misc = item.GetItemMiscValue(
                useMarkup: false, withChild: false, includeEvents: false,
                forceMarkup: false, inheritClientMods: false);
            return GameItem.CheckValueSafe(
                item.unitValue + complexe + misc + WaterHelper.GetContainerPrice(item));
        }

        internal static bool TryGetBuyingClient(out StoreClient? client, out int intent)
        {
            client = null;
            intent = 0;
            if (PlayerStore.Instance == null || PlayerStore.Instance.currentClientInstance == null)
                return false;
            client = PlayerStore.Instance.currentClientInstance.GetClientBlueprint();
            if (client == null) return false;
            intent = (int)client.clientIntent;
            return true;
        }

        private static void StockOnceCore()
        {
            if (!FeatureSettings.IsEnabled(ModFeature.OneClickStocking)) return;
            if (!TryGetBuyingClient(out StoreClient? client, out int intent) || client == null) return;
            if (OneClickStockingRules.IsExplicitlyExcludedIntent(intent)) return;
            if (!OneClickStockingRules.MayShowStockButton(intent, modeIsBuying: true, stockingEnabled: true))
                return;
            if (NegociationUIManager.IsTradeLocked() || client.isBusinessComplete) return;

            GameGridInventory? counter = Counter();
            if (counter == null || EmporiumEntry.Instance == null) return;

            var onCounter = new HashSet<GameItem>(BackCounterItems());
            List<StockableItem> candidates = CollectCandidates(client, onCounter);
            candidates.Sort((a, b) => OneClickStockingRules.CompareCandidates(a.Key, b.Key));
            List<StockableItem> allCandidates = candidates;

            long currentSale = OfficialSaleTotal(client);
            long? remainingBudget = OneClickStockingRules.RemainingBudget(
                client.useClientBudget,
                client.GetBudget(),
                currentSale,
                FeatureSettings.GetStockingBudgetAllowance());
            var candidatesByKey = new Dictionary<StockCandidate, StockableItem>();
            var sortedKeys = new List<StockCandidate>(candidates.Count);
            foreach (StockableItem candidate in candidates)
            {
                candidatesByKey[candidate.Key] = candidate;
                sortedKeys.Add(candidate.Key);
            }
            List<StockCandidate> selectedKeys = OneClickStockingRules.SelectGreedy(
                sortedKeys,
                remainingBudget,
                CountFreeCells(counter));
            var selected = new List<StockableItem>(selectedKeys.Count);
            foreach (StockCandidate key in selectedKeys)
                selected.Add(candidatesByKey[key]);
            candidates = selected;

            bool placementFailed = TryMoveCandidates(candidates, counter, client, onCounter);
            bool exactTargetMissed = remainingBudget.HasValue &&
                OfficialSaleTotal(client) < currentSale + remainingBudget.Value;
            if (placementFailed || exactTargetMissed)
                TryMoveCandidates(allCandidates, counter, client, onCounter);
        }

        private static bool TryMoveCandidates(
            List<StockableItem> candidates,
            GameGridInventory counter,
            StoreClient client,
            HashSet<GameItem> onCounter)
        {
            bool placementFailed = false;
            foreach (StockableItem candidate in candidates)
            {
                GameItem item = candidate.Item;
                if (item == null || onCounter.Contains(item)) continue;
                GameInventory? originalParent = item.parentInventory;
                long saleBefore = OfficialSaleTotal(client);
                var counterBefore = new HashSet<GameItem>(counter.childItems);
                SlotMarker? destination = counter.TryFindOneValidInventorySlot(item);
                GameItem? stackTarget = destination?.targetItem;
                int originalStackCount = stackTarget?.unitCount ?? 0;

                int leftover = GraphUtils.TryAcceptAll(counter, item);
                int stackAdded = stackTarget == null
                    ? 0
                    : OneClickStockingRules.StackTransferAmount(originalStackCount, stackTarget.unitCount);
                bool directlyOnCounter = IsOnCounter(item);
                bool mergedIntoCounterStack = stackTarget != null && stackAdded > 0;
                long saleAfter = OfficialSaleTotal(client);
                bool exceedsBudget = OneClickStockingRules.WouldExceedBudget(
                    client.useClientBudget,
                    client.GetBudget(),
                    saleAfter,
                    FeatureSettings.GetStockingBudgetAllowance());
                bool accepted = OneClickStockingRules.IsPlacementAccepted(
                    leftover, directlyOnCounter, mergedIntoCounterStack);

                if (exceedsBudget || !accepted)
                {
                    bool reverted = RevertCandidate(
                        counter, counterBefore, item, originalParent, stackTarget, originalStackCount);
                    placementFailed = true;
                    if (!reverted || OfficialSaleTotal(client) > saleBefore)
                    {
                        NextOpeningVisitorsMod.Log?.Warning(
                            "Could not completely revert an over-budget or partial stocking move; " +
                            "further automatic moves were stopped for this pass. Item: " + item.identifier);
                        return placementFailed;
                    }
                    continue;
                }

                // A fully stacked source has no direct parent on the counter, but its
                // newly added units are a real placement and were budget-checked above.
                onCounter.Add(item);
            }
            return placementFailed;
        }

        private static bool RevertCandidate(
            GameGridInventory counter,
            HashSet<GameItem> counterBefore,
            GameItem item,
            GameInventory? originalParent,
            GameItem? stackTarget,
            int originalStackCount)
        {
            bool success = true;
            if (stackTarget != null)
            {
                int added = OneClickStockingRules.StackTransferAmount(
                    originalStackCount, stackTarget.unitCount);
                if (added > 0)
                    SlotMarker.StackItemUnchecked(stackTarget, item, added);
                if (stackTarget.unitCount != originalStackCount) success = false;
            }

            // Partial placement can create a split clone rather than moving the source
            // object. Return every new root introduced by this move, not only the source.
            var introduced = new List<GameItem>();
            foreach (GameItem placed in counter.childItems)
                if (!counterBefore.Contains(placed)) introduced.Add(placed);
            foreach (GameItem placed in introduced)
                if (!Revert(placed, originalParent)) success = false;

            if (!Revert(item, originalParent)) success = false;
            return success;
        }

        private static bool Revert(GameItem item, GameInventory? originalParent)
        {
            if (item == null) return false;
            if (originalParent != null && item.parentInventory == originalParent) return true;
            if (originalParent != null && GraphUtils.TryAcceptAll(originalParent, item) == 0 &&
                item.parentInventory == originalParent)
                return true;
            if (EmporiumEntry.Instance != null)
            {
                GameGridInventory inventory = EmporiumEntry.Instance.invElement;
                if (item.parentInventory == inventory) return true;
                if (GraphUtils.TryAcceptAll(inventory, item) == 0 && item.parentInventory == inventory)
                    return true;
            }
            return item.parentInventory != null && !IsOnCounter(item);
        }

        private static List<StockableItem> CollectCandidates(StoreClient client, HashSet<GameItem> onCounter)
        {
            var result = new List<StockableItem>();
            var seen = new HashSet<GameItem>();
            if (EmporiumEntry.Instance == null || EmporiumEntry.Instance.invElement == null)
                return result;

            List<GameItem> roots = new List<GameItem>(EmporiumEntry.Instance.invElement.childItems);
            foreach (GameItem root in roots)
                Collect(root, EmporiumEntry.Instance.invElement, client, onCounter, result, seen, 0);
            return result;
        }

        private static void Collect(
            GameItem item,
            GameInventory parent,
            StoreClient client,
            HashSet<GameItem> onCounter,
            List<StockableItem> result,
            HashSet<GameItem> seen,
            int depth)
        {
            if (item == null || !seen.Add(item)) return;
            if (onCounter.Contains(item)) return;
            if (depth > MaxContainerDepth) return;
            if (!GeneralHelper.IsItemOwned(item)) return;
            if (item.IsTag(ItemBehindLockTag)) return;
            if (IsInsideToolbox(item)) return;
            if (!OneClickStockingRules.MayStockItemFromCurrentLocation(IsInsideMachine(item)))
                return;

            bool machineHost = IsMachineHost(item);
            if (client.IsClientBuyingThisItem(item) && !LockForSaleStore.ShouldExclude(item) &&
                !machineHost)
            {
                int cells = CountOccupiedCells(item);
                if (cells > 0)
                {
                    long estimated = (int)item.GetNegociatedValue();
                    result.Add(new StockableItem(item, parent, estimated, cells));
                }
                return;
            }

            if (machineHost)
            {
                // A customer buying the machine itself may receive the whole unit,
                // but stocking must never strip installed parts or machine-internal items.
                if (client.IsClientBuyingThisItem(item) && !LockForSaleStore.ShouldExclude(item))
                {
                    int cells = CountOccupiedCells(item);
                    if (cells > 0)
                    {
                        long estimated = (int)item.GetNegociatedValue();
                        result.Add(new StockableItem(item, parent, estimated, cells));
                    }
                }
                return;
            }

            if (LockHelper.IsCurrentlyLocked(item)) return;
            if (item.IsTag("ADV_GUN_TAG")) return;
            if (item.contentWindow == null) return;
            if (!OneClickStockingRules.MayRecurseIntoItemContents(
                    false,
                    LockHelper.IsCurrentlyLocked(item),
                    item.IsTag("ADV_GUN_TAG"),
                    item.contentWindow != null))
                return;

            foreach (GameItem child in GraphUtils.FindChildrenType<GameItem>(item))
            {
                if (child == null || child == item) continue;
                GameInventory childParent = child.parentInventory ?? parent;
                Collect(child, childParent, client, onCounter, result, seen, depth + 1);
            }
        }

        private static bool IsMachineHost(GameItem item)
        {
            if (item == null) return false;
            bool machineryPanel = item.contentWindow != null && item.contentWindow.childElement is MachineryPanelRow;
            return OneClickStockingRules.IsMachineHost(
                item.IsTag(OneClickStockingRules.MachineryTag),
                item.IsTag(MachineHelper.STANDARD_MACHINE_TAG),
                item.IsGameItemType(OneClickStockingRules.MachineItemType) ||
                    item.HaveType(OneClickStockingRules.MachineItemType),
                machineryPanel,
                item.IsTag(OneClickStockingRules.RasTag),
                item.IsGameItemType(OneClickStockingRules.StorageItemType) ||
                    item.HaveType(OneClickStockingRules.StorageItemType),
                BackpackUpgradeRules.IsSupported(item.identifier));
        }

        private static bool IsInsideMachine(GameItem item)
        {
            GameInventory? inventory = item == null ? null : item.parentInventory;
            var ancestors = new List<bool>();
            int depth = 0;
            while (inventory != null && depth < MaxContainerDepth)
            {
                GameItem? parent = GraphUtils.FindParentType<GameItem>(inventory);
                if (parent == null) break;
                ancestors.Add(IsMachineHost(parent));
                inventory = parent.parentInventory;
                depth++;
            }
            return OneClickStockingRules.IsInsideMachine(ancestors);
        }

        private static bool IsInsideToolbox(GameItem item)
        {
            GameInventory? inventory = item == null ? null : item.parentInventory;
            int depth = 0;
            while (inventory != null && depth < MaxContainerDepth)
            {
                if (inventory.IsTag(OneClickStockingRules.ToolboxSlotTag)) return true;
                GameItem? parent = GraphUtils.FindParentType<GameItem>(inventory);
                if (parent == null) break;
                if (parent.IsTag(OneClickStockingRules.ToolboxTag)) return true;
                inventory = parent.parentInventory;
                depth++;
            }
            return false;
        }

        private static int CountFreeCells(GameGridInventory counter)
        {
            if (counter?.inventoryShape == null) return 0;
            int free = 0;
            for (int y = 0; y < counter.inventoryShape.height; y++)
            {
                for (int x = 0; x < counter.inventoryShape.width; x++)
                {
                    if (counter.inventoryShape.Get(x, y) != 0) continue;
                    bool occupied = false;
                    foreach (GameItem item in counter.childItems)
                    {
                        if (item.modifiedShape.Intersects(x, y))
                        {
                            occupied = true;
                            break;
                        }
                    }
                    if (!occupied) free++;
                }
            }
            return free;
        }

        private static int CountOccupiedCells(GameItem item)
        {
            GridShape? shape = item.modifiedShape ?? item.shape;
            if (shape == null) return 0;
            int count = 0;
            for (int y = 0; y < shape.height; y++)
            {
                for (int x = 0; x < shape.width; x++)
                {
                    if (shape.GetLocal(x, y) == 1)
                        count++;
                }
            }
            return count;
        }

        private static long SumOfficialSale(List<GameItem> items)
        {
            long total = 0L;
            foreach (GameItem item in items)
                total += (int)item.GetNegociatedValue();
            return total;
        }

        private static List<GameItem> BackCounterItems()
        {
            if (EmporiumEntry.Instance == null) return new List<GameItem>();
            return new List<GameItem>(EmporiumEntry.Instance.GetBackInvItems());
        }

        private static GameGridInventory? Counter()
        {
            return EmporiumEntry.Instance == null ? null : EmporiumEntry.Instance.backInvinvElement;
        }

        private static bool IsOnCounter(GameItem item)
        {
            GameGridInventory? counter = Counter();
            return item != null && counter != null && item.parentInventory == counter;
        }

        private static void RefreshTradeUi()
        {
            if (NegociationUIManager.Instance != null)
                NegociationUIManager.Instance.RefreshUI();
        }

        private readonly struct StockableItem
        {
            internal StockableItem(GameItem item, GameInventory parent, long estimatedSale, int cells)
            {
                Item = item;
                Parent = parent;
                EstimatedSale = estimatedSale;
                Key = new StockCandidate(item.identifier ?? "", item.GetHashCode(), estimatedSale, cells);
            }

            internal GameItem Item { get; }
            internal GameInventory Parent { get; }
            internal long EstimatedSale { get; }
            internal StockCandidate Key { get; }
        }
    }
}
