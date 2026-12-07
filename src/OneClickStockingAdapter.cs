using System;
using System.Collections.Generic;
using UnityEngine;

namespace NextOpeningVisitors
{
    internal static class OneClickStockingAdapter
    {
        private const int MaxContainerDepth = 32;
        private const string ItemBehindLockTag = "ITEM_BEHIND_LOCK_TAG";
        private static bool _running;
        private static int _lastStockFrame = -1;

        internal static void StockOnce()
        {
            int frame = SafeUnityFrame();
            if (_running)
            {
                return;
            }
            if (_lastStockFrame >= 0 && frame == _lastStockFrame)
            {
                return;
            }
            _running = true;
            _lastStockFrame = frame;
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
                try { RefreshTradeUi(); }
                catch (Exception) { }
                _running = false;
            }
        }

        private static int SafeUnityFrame()
        {
            try { return Time.frameCount; }
            catch (Exception) { return -1; }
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
            int freeCells = CountFreeCells(counter);
            bool enforceVariety = OneClickStockingRules.ShouldEnforceVarietyUniqueness(
                ClientRequiresVariety(client));
            HashSet<string> varietyBlocked = enforceVariety
                ? BuildVarietyBlockedIdentities(client)
                : new HashSet<string>(StringComparer.Ordinal);
            foreach (StockableItem candidate in CollectCandidates(client, onCounter))
            {
                GameItem item = candidate.Item;
                if (item == null) continue;
                string identity = candidate.Key.Identifier ?? (item.identifier ?? "");
                if (!OneClickStockingRules.MayStockVarietyCandidate(
                        enforceVariety, identity, varietyBlocked))
                    continue;
                SlotMarker? slot = counter.TryFindOneValidInventorySlot(item);
                if (slot == null) continue;
                int cells = slot.targetItem != null ? 0 : candidate.Key.Cells;
                int take = OneClickStockingRules.PlannedTakeCount(
                    Math.Max(1, item.unitCount),
                    candidate.EstimatedSale,
                    cells,
                    remainingBudget,
                    freeCells);
                if (take >= 1)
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
            if (!FeatureSettings.IsEnabled(ModFeature.OneClickStocking))
            {
                return;
            }
            if (!TryGetBuyingClient(out StoreClient? client, out int intent) || client == null)
            {
                return;
            }
            if (OneClickStockingRules.IsExplicitlyExcludedIntent(intent))
            {
                return;
            }
            if (!OneClickStockingRules.MayShowStockButton(intent, modeIsBuying: true, stockingEnabled: true))
            {
                return;
            }
            if (NegociationUIManager.IsTradeLocked() || client.isBusinessComplete)
            {
                return;
            }

            GameGridInventory? counter = Counter();
            if (counter == null || EmporiumEntry.Instance == null)
            {
                return;
            }

            var onCounter = new HashSet<GameItem>(BackCounterItems());
            List<StockableItem> candidates = CollectCandidates(client, onCounter);
            candidates.Sort((a, b) => OneClickStockingRules.CompareCandidates(a.Key, b.Key));
            bool enforceVariety = OneClickStockingRules.ShouldEnforceVarietyUniqueness(
                ClientRequiresVariety(client));
            HashSet<string> varietyBlocked = enforceVariety
                ? BuildVarietyBlockedIdentities(client)
                : new HashSet<string>(StringComparer.Ordinal);
            candidates = ApplyVarietyUniquenessToStockables(
                candidates, varietyBlocked, enforceVariety);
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
            {
                if (!candidatesByKey.TryGetValue(key.WithoutTakeCount(), out StockableItem match))
                    continue;
                selected.Add(match.WithTakeCount(key.TakeCount));
            }
            candidates = selected;

            long accountedAdded = 0L;
            bool placementFailed = TryMoveCandidates(
                candidates, counter, client, onCounter, remainingBudget, ref accountedAdded,
                enforceVariety, varietyBlocked);
            bool exactTargetMissed = remainingBudget.HasValue &&
                accountedAdded < remainingBudget.Value;
            if (placementFailed || exactTargetMissed)
            {
                TryMoveCandidates(
                    allCandidates, counter, client, onCounter, remainingBudget, ref accountedAdded,
                    enforceVariety, varietyBlocked);
            }
        }

        private static bool TryMoveCandidates(
            List<StockableItem> candidates,
            GameGridInventory counter,
            StoreClient client,
            HashSet<GameItem> onCounter,
            long? remainingBudget,
            ref long accountedAdded,
            bool enforceVariety,
            HashSet<string> varietyBlocked)
        {
            bool placementFailed = false;
            foreach (StockableItem candidate in candidates)
            {
                GameItem item = candidate.Item;
                if (item == null || onCounter.Contains(item)) continue;
                string identity = candidate.Key.Identifier ?? (item.identifier ?? "");
                if (!OneClickStockingRules.MayStockVarietyCandidate(enforceVariety, identity, varietyBlocked))
                    continue;

                int unitCount = item.unitCount < 1 ? 1 : item.unitCount;
                long unitSale = candidate.EstimatedSale;
                int cells = CountOccupiedCells(item);
                int mergeCells = 0;
                SlotMarker? peekSlot = counter.TryFindOneValidInventorySlot(item);
                if (peekSlot != null && peekSlot.targetItem != null)
                    mergeCells = 0;
                else
                    mergeCells = cells;

                long? remainingForPlan = remainingBudget.HasValue
                    ? remainingBudget.Value - accountedAdded
                    : (long?)null;
                int planned = OneClickStockingRules.PlannedTakeCount(
                    unitCount,
                    unitSale,
                    mergeCells,
                    remainingForPlan,
                    CountFreeCells(counter));
                if (candidate.TakeCount > 0)
                    planned = Math.Min(planned, candidate.TakeCount);
                if (planned < 1)
                {
                    continue;
                }

                int alreadyPlaced = 0;
                long learnedOfficialUnitSale = 0L;
                for (int step = 0; step < 40; step++)
                {
                    long officialNow = OfficialSaleTotal(client);
                    long? cap = OneClickStockingRules.AllowedSaleCap(
                        client.useClientBudget,
                        client.GetBudget(),
                        FeatureSettings.GetStockingBudgetAllowance());
                    long unitForCap = learnedOfficialUnitSale > 0
                        ? learnedOfficialUnitSale
                        : unitSale;
                    long accountedSale = officialNow;
                    if (remainingBudget.HasValue)
                    {
                        long startSale = remainingBudget.HasValue && cap.HasValue
                            ? cap.Value - remainingBudget.Value
                            : 0L;
                        if (startSale < 0) startSale = 0L;
                        accountedSale = OneClickStockingRules.EffectiveSaleForCap(
                            officialNow, startSale + accountedAdded);
                    }
                    long? remainCap = cap.HasValue
                        ? (cap.Value - accountedSale < 0 ? 0L : cap.Value - accountedSale)
                        : (long?)null;
                    if (learnedOfficialUnitSale > 0)
                    {
                        int sourceLeft = item.unitCount < 1 ? 0 : item.unitCount;
                        planned = OneClickStockingRules.TightenPlannedTake(
                            planned, alreadyPlaced, sourceLeft, learnedOfficialUnitSale, remainCap);
                    }
                    else if (remainCap.HasValue && unitForCap > 0 &&
                        OneClickStockingRules.MaxAffordableUnits(1, unitForCap, remainCap) < 1)
                    {
                        break;
                    }
                    int remainingTake = OneClickStockingRules.RemainingTake(planned, alreadyPlaced);
                    int request = OneClickStockingRules.PreferredAcceptRequest(remainingTake);
                    if (request < 1) break;
                    if (item.unitCount < 1) break;

                    GameInventory? originalParent = item.parentInventory;
                    long saleBefore = OfficialSaleTotal(client);
                    var counterBefore = new HashSet<GameItem>(counter.childItems);
                    SlotMarker? destination = counter.TryFindOneValidInventorySlot(item);
                    if (destination == null)
                    {
                        break;
                    }
                    GameItem? stackTarget = destination.targetItem;
                    int originalStackCount = stackTarget?.unitCount ?? 0;

                    // Official player drop of a partial stack: GraphUtils.TryAcceptAll
                    // then SlotMarker.TryAcceptOnce, which calls GetSplitItem when
                    // the requested amount is less than unitCount, or moves the
                    // whole stack when it fits. The back counter often accepts
                    // only 1 unit per call (MaxNumAdd defaults to 1). Leftover
                    // greater than 0 is not a failed click: keep under-budget
                    // units and continue until the planned take is filled.
                    item.parentInventory?.Validate();
                    counter.Validate();
                    int leftover;
                    try
                    {
                        leftover = GraphUtils.TryAcceptAll(counter, item, request);
                    }
                    catch (Exception)
                    {
                        leftover = request;
                    }
                    int stackAdded = stackTarget == null
                        ? 0
                        : OneClickStockingRules.StackTransferAmount(originalStackCount, stackTarget.unitCount);
                    bool directlyOnCounter = IsOnCounter(item);
                    int cloneUnits = 0;
                    foreach (GameItem placedItem in counter.childItems)
                    {
                        if (!counterBefore.Contains(placedItem))
                            cloneUnits += placedItem.unitCount < 1 ? 1 : placedItem.unitCount;
                    }
                    int placed = OneClickStockingRules.OfficialUnitsPlaced(request, leftover);
                    if (placed < 1)
                    {
                        if (stackAdded > 0) placed = stackAdded;
                        else if (cloneUnits > 0) placed = cloneUnits;
                        else if (directlyOnCounter) placed = request;
                    }
                    long saleAfter = OfficialSaleTotal(client);
                    long stepUnit = OneClickStockingRules.OfficialUnitSaleFromDelta(
                        saleBefore, saleAfter, placed);
                    if (stepUnit > 0)
                        learnedOfficialUnitSale = stepUnit;
                    long officialUnit = learnedOfficialUnitSale > 0
                        ? learnedOfficialUnitSale
                        : unitSale;
                    bool exceedsBudget = OneClickStockingRules.WouldExceedBudget(
                        client.useClientBudget,
                        client.GetBudget(),
                        saleAfter,
                        FeatureSettings.GetStockingBudgetAllowance());
                    // Official post-placement tablet Σ is the cap source of truth.
                    // In-storage GetNegociatedValue may omit on-counter deal markup.

                    if (exceedsBudget)
                    {
                        int kept = OneClickStockingRules.UnitsKeptUnderOfficialCap(
                            placed, officialUnit, saleBefore, cap);
                        int overflow = OneClickStockingRules.OverflowUnitsToRevert(placed, kept);
                        bool reverted;
                        if (overflow >= placed)
                        {
                            reverted = RevertCandidate(
                                counter, counterBefore, item, originalParent, stackTarget, originalStackCount);
                            kept = 0;
                            overflow = placed;
                        }
                        else
                        {
                            reverted = RevertOverflowUnits(
                                counter, counterBefore, item, originalParent,
                                stackTarget, originalStackCount, overflow);
                            long saleAfterPartial = OfficialSaleTotal(client);
                            if (cap.HasValue && saleAfterPartial > cap.Value)
                            {
                                reverted = RevertCandidate(
                                    counter, counterBefore, item, originalParent, stackTarget, originalStackCount);
                                kept = 0;
                                overflow = placed;
                            }
                        }
                        long saleAfterRevert = OfficialSaleTotal(client);
                        bool actuallyReverted = RevertActuallyHappened(
                            reverted, saleAfter, saleAfterRevert, overflow);
                        if (kept > 0)
                        {
                            long keptSale = saleAfterRevert - saleBefore;
                            if (keptSale < OneClickStockingRules.StackSale(officialUnit, kept))
                                keptSale = OneClickStockingRules.StackSale(officialUnit, kept);
                            if (keptSale < 0) keptSale = 0;
                            accountedAdded += keptSale;
                            alreadyPlaced += kept;
                            OneClickStockingRules.RememberVarietyIdentity(varietyBlocked, identity);
                        }
                        else
                        {
                        }
                        if (cap.HasValue && saleAfterRevert > cap.Value)
                        {
                            NextOpeningVisitorsMod.Log?.Warning(
                                "Could not completely revert an over-budget stocking move; " +
                                "further automatic moves were stopped for this pass. Item: " + item.identifier);
                            return true;
                        }
                        break;
                    }

                    if (!OneClickStockingRules.ShouldKeepStockingTransfer(placed, exceedsBudget))
                    {
                        break;
                    }

                    long addedSale = saleAfter - saleBefore;
                    long accountedDelta = OneClickStockingRules.StackSale(officialUnit, placed);
                    if (addedSale < accountedDelta) addedSale = accountedDelta;
                    if (addedSale < 0) addedSale = 0;
                    accountedAdded += addedSale;
                    alreadyPlaced += placed;
                    OneClickStockingRules.RememberVarietyIdentity(varietyBlocked, identity);
                    // A partial split leaves the remainder on the source item in its
                    // original inventory; only consume the source when it actually
                    // left, so a later pass can still take more remaining units if
                    // accounted budget remains.
                    if (IsOnCounter(item) || item.unitCount < 1)
                    {
                        onCounter.Add(item);
                        break;
                    }
                }
            }
            return placementFailed;
        }

        private static bool RevertActuallyHappened(
            bool apiSaidOk, long saleBeforeRevert, long saleAfterRevert, int overflowUnits)
        {
            if (saleAfterRevert < saleBeforeRevert) return true;
            if (overflowUnits < 1) return false;
            return apiSaidOk && saleAfterRevert <= saleBeforeRevert;
        }

        private static bool RevertOverflowUnits(
            GameGridInventory counter,
            HashSet<GameItem> counterBefore,
            GameItem item,
            GameInventory? originalParent,
            GameItem? stackTarget,
            int originalStackCount,
            int overflowUnits)
        {
            if (overflowUnits < 1) return true;
            bool success = true;
            int stillToReturn = overflowUnits;

            if (stackTarget != null)
            {
                int added = OneClickStockingRules.StackTransferAmount(
                    originalStackCount, stackTarget.unitCount);
                int toReturn = stillToReturn < added ? stillToReturn : added;
                if (toReturn > 0)
                {
                    int before = stackTarget.unitCount;
                    SlotMarker.StackItemUnchecked(stackTarget, item, toReturn);
                    int returned = before - stackTarget.unitCount;
                    if (returned < 0) returned = 0;
                    stillToReturn -= returned;
                    if (returned < 1) success = false;
                }
            }

            var introduced = new List<GameItem>();
            foreach (GameItem placed in counter.childItems)
                if (!counterBefore.Contains(placed)) introduced.Add(placed);
            foreach (GameItem placed in introduced)
            {
                if (stillToReturn < 1) break;
                if (placed == null) continue;
                int count = placed.unitCount < 1 ? 1 : placed.unitCount;
                int request = stillToReturn < count ? stillToReturn : count;
                int returned = ReturnUnitsToOrigin(placed, originalParent, request);
                stillToReturn -= returned;
                if (returned < request) success = false;
            }

            if (stillToReturn > 0 && IsOnCounter(item))
            {
                int count = item.unitCount < 1 ? 1 : item.unitCount;
                int request = stillToReturn < count ? stillToReturn : count;
                int returned = ReturnUnitsToOrigin(item, originalParent, request);
                stillToReturn -= returned;
                if (returned < request) success = false;
            }

            return stillToReturn <= 0 && success;
        }

        private static int ReturnUnitsToOrigin(
            GameItem item, GameInventory? originalParent, int units)
        {
            if (item == null || units < 1) return 0;
            int count = item.unitCount < 1 ? 1 : item.unitCount;
            if (units >= count)
                return Revert(item, originalParent) ? count : 0;

            GameInventory? dest = originalParent;
            if (dest == null && EmporiumEntry.Instance != null)
                dest = EmporiumEntry.Instance.invElement;
            if (dest == null) return 0;
            try
            {
                item.parentInventory?.Validate();
                dest.Validate();
                int leftover = GraphUtils.TryAcceptAll(dest, item, units);
                int returned = OneClickStockingRules.OfficialUnitsPlaced(units, leftover);
                return returned < 0 ? 0 : returned;
            }
            catch (Exception)
            {
                return 0;
            }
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
            // A split clone merged back into the source stack is destroyed
            // (Unity fake-null). That is a successful revert, not a failure.
            if (item == null) return true;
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
            if (onCounter.Contains(item))
            {
                return;
            }
            if (depth > MaxContainerDepth)
            {
                return;
            }
            if (!GeneralHelper.IsItemOwned(item))
            {
                return;
            }
            if (item.IsTag(ItemBehindLockTag))
            {
                return;
            }
            if (IsInsideToolbox(item))
            {
                return;
            }
            if (!OneClickStockingRules.MayStockItemFromCurrentLocation(IsInsideMachine(item)))
            {
                return;
            }

            bool machineHost = IsMachineHost(item);
            bool buying = false;
            bool excluded = false;
            try { buying = client.IsClientBuyingThisItem(item); }
            catch (Exception)
            {
                buying = false;
            }
            try { excluded = LockForSaleStore.ShouldExclude(item); }
            catch (Exception)
            {
                excluded = true;
            }
            if (buying && !excluded && !machineHost)
            {
                int cells = CountOccupiedCells(item);
                if (cells > 0)
                {
                    long estimated = PlannedUnitSale(item);
                    result.Add(new StockableItem(item, parent, estimated, cells));
                }
                return;
            }

            if (machineHost)
            {
                // A customer buying the machine itself may receive the whole unit,
                // but stocking must never strip installed parts or machine-internal items.
                if (buying && !excluded)
                {
                    int cells = CountOccupiedCells(item);
                    if (cells > 0)
                    {
                        long estimated = PlannedUnitSale(item);
                        result.Add(new StockableItem(item, parent, estimated, cells));
                    }
                }
                return;
            }

            if (LockHelper.IsCurrentlyLocked(item))
            {
                return;
            }
            if (item.IsTag("ADV_GUN_TAG"))
            {
                return;
            }
            if (item.contentWindow == null)
            {
                return;
            }
            if (!OneClickStockingRules.MayRecurseIntoItemContents(
                    false,
                    LockHelper.IsCurrentlyLocked(item),
                    item.IsTag("ADV_GUN_TAG"),
                    item.contentWindow != null))
            {
                return;
            }

            foreach (GameItem child in GraphUtils.FindChildrenType<GameItem>(item))
            {
                if (child == null || child == item) continue;
                GameInventory childParent = child.parentInventory ?? parent;
                Collect(child, childParent, client, onCounter, result, seen, depth + 1);
            }
        }

        private static bool SafeBuying(StoreClient client, GameItem item)
        {
            try { return client != null && item != null && client.IsClientBuyingThisItem(item); }
            catch (Exception) { return false; }
        }

        private static bool SafeExcluded(GameItem item)
        {
            try { return item != null && LockForSaleStore.ShouldExclude(item); }
            catch (Exception) { return false; }
        }

        private static long PlannedUnitSale(GameItem item)
        {
            long official = 0L;
            if (item != null)
                official = (int)item.GetNegociatedValue();
            int unitCount = item != null && item.unitCount > 1 ? item.unitCount : 1;
            long hint = 0L;
            try
            {
                if (item != null)
                    hint = item.GetValue(null, null, singleValue: true);
            }
            catch (Exception)
            {
                hint = 0L;
            }
            return OneClickStockingRules.UnitSaleForPlanning(official, unitCount, hint);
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


        private static bool ClientRequiresVariety(StoreClient? client)
        {
            return client != null && client.isRequireVariety;
        }

        private static HashSet<string> BuildVarietyBlockedIdentities(StoreClient client)
        {
            var blocked = new HashSet<string>(StringComparer.Ordinal);
            if (client.varietyTrackingList != null)
            {
                foreach (string id in client.varietyTrackingList)
                {
                    if (!string.IsNullOrEmpty(id))
                        blocked.Add(id);
                }
            }
            foreach (GameItem item in BackCounterItems())
            {
                if (item == null || !GeneralHelper.IsItemOwned(item))
                    continue;
                string id = item.identifier ?? "";
                if (!string.IsNullOrEmpty(id))
                    blocked.Add(id);
            }
            return blocked;
        }

        private static List<StockableItem> ApplyVarietyUniquenessToStockables(
            List<StockableItem> sortedCandidates,
            HashSet<string> blockedIdentities,
            bool enforce)
        {
            if (sortedCandidates == null || sortedCandidates.Count == 0)
                return new List<StockableItem>();
            if (!enforce)
                return new List<StockableItem>(sortedCandidates);

            var localBlocked = new HashSet<string>(blockedIdentities, StringComparer.Ordinal);
            var result = new List<StockableItem>(sortedCandidates.Count);
            for (int i = 0; i < sortedCandidates.Count; i++)
            {
                StockableItem candidate = sortedCandidates[i];
                string id = candidate.Key.Identifier ?? "";
                if (string.IsNullOrEmpty(id))
                {
                    result.Add(candidate);
                    continue;
                }
                if (localBlocked.Contains(id))
                    continue;
                localBlocked.Add(id);
                result.Add(candidate);
            }
            return result;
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
                : this(item, parent, estimatedSale, cells, 0)
            {
            }

            internal StockableItem(
                GameItem item, GameInventory parent, long estimatedSale, int cells, int takeCount)
            {
                Item = item;
                Parent = parent;
                EstimatedSale = estimatedSale;
                string identifier = item != null ? (item.identifier ?? "") : "";
                int stableId = item != null ? item.GetHashCode() : 0;
                int unitCount = item != null && item.unitCount > 1 ? item.unitCount : 1;
                Key = new StockCandidate(
                    identifier, stableId, estimatedSale, cells, unitCount, 0);
                TakeCount = takeCount;
            }

            internal GameItem Item { get; }
            internal GameInventory Parent { get; }
            internal long EstimatedSale { get; }
            internal StockCandidate Key { get; }
            internal int TakeCount { get; }

            internal StockableItem WithTakeCount(int takeCount)
            {
                return new StockableItem(Item, Parent, EstimatedSale, Key.Cells, takeCount);
            }
        }
    }
}
