using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Official StoreClient.ClientIntent values in Probably Stolen 0.46D.
    /// Kept as integers so the rules stay unit-testable without Unity.
    /// </summary>
    internal static class OfficialClientIntent
    {
        internal const int Buy = 1;
        internal const int SellAndBuy = 3;
        internal const int AppraisalService = 14;
        internal const int Gunsmith = 15;
    }

    internal readonly struct StockCandidate
    {
        internal StockCandidate(string identifier, int stableId, long estimatedSale, int cells)
            : this(identifier, stableId, estimatedSale, cells, 1, 0)
        {
        }

        internal StockCandidate(
            string identifier, int stableId, long estimatedSale, int cells, int unitCount)
            : this(identifier, stableId, estimatedSale, cells, unitCount, 0)
        {
        }

        internal StockCandidate(
            string identifier,
            int stableId,
            long estimatedSale,
            int cells,
            int unitCount,
            int takeCount)
        {
            Identifier = identifier ?? "";
            StableId = stableId;
            EstimatedSale = estimatedSale;
            Cells = cells;
            UnitCount = unitCount < 1 ? 1 : unitCount;
            TakeCount = takeCount < 0 ? 0 : takeCount;
        }

        internal string Identifier { get; }
        internal int StableId { get; }
        /// <summary>
        /// Official negotiated unit sale: 0.46D <c>GetNegociatedValue()</c> does
        /// not multiply by <c>unitCount</c>. Tooltip 总价 uses <c>GetValue</c> × count.
        /// </summary>
        internal long EstimatedSale { get; }
        internal int Cells { get; }
        internal int UnitCount { get; }
        /// <summary>
        /// Units planned to move. 0 means not yet chosen.
        /// </summary>
        internal int TakeCount { get; }

        internal StockCandidate WithTakeCount(int takeCount)
        {
            return new StockCandidate(Identifier, StableId, EstimatedSale, Cells, UnitCount, takeCount);
        }

        internal StockCandidate WithoutTakeCount()
        {
            return new StockCandidate(Identifier, StableId, EstimatedSale, Cells, UnitCount, 0);
        }
    }

    internal enum StockingBudgetAllowance
    {
        AtOrBelowBudget = 0,
        Above1Percent = 1,
        Above5Percent = 5,
        Above10Percent = 10
    }

    internal static class OneClickStockingRules
    {
        internal const int CounterWidth = 18;
        internal const int CounterHeight = 4;
        internal const int CounterCells = CounterWidth * CounterHeight;

        internal static bool MayShowStockButton(int clientIntent, bool modeIsBuying, bool stockingEnabled)
        {
            if (!stockingEnabled) return false;
            if (!modeIsBuying) return false;
            if (clientIntent == OfficialClientIntent.AppraisalService) return false;
            if (clientIntent == OfficialClientIntent.Gunsmith) return false;
            return clientIntent == OfficialClientIntent.Buy ||
                   clientIntent == OfficialClientIntent.SellAndBuy;
        }

        internal static bool IsExplicitlyExcludedIntent(int clientIntent)
        {
            return clientIntent == OfficialClientIntent.AppraisalService ||
                   clientIntent == OfficialClientIntent.Gunsmith;
        }

        internal static bool IsKnownAllowance(StockingBudgetAllowance allowance)
        {
            return allowance == StockingBudgetAllowance.AtOrBelowBudget ||
                   allowance == StockingBudgetAllowance.Above1Percent ||
                   allowance == StockingBudgetAllowance.Above5Percent ||
                   allowance == StockingBudgetAllowance.Above10Percent;
        }

        internal static int PercentOverBudget(StockingBudgetAllowance allowance)
        {
            return IsKnownAllowance(allowance) ? (int)allowance : 0;
        }

        /// <summary>
        /// Official post-placement sale-total cap for one-click stocking.
        /// Null means the official client does not use a budget, so no value cap applies.
        /// The cap is floor(budget * (100 + p) / 100) for p in {0, 1, 5, 10}.
        /// </summary>
        internal static long? AllowedSaleCap(
            bool useClientBudget, long budget, StockingBudgetAllowance allowance)
        {
            if (!useClientBudget) return null;
            if (budget < 0) budget = 0;
            int percent = PercentOverBudget(allowance);
            return budget + (budget * percent) / 100L;
        }

        /// <summary>
        /// Remaining allowance in official sale-total units. Null means the official
        /// client does not use a budget cap. Defaults to the original at-or-below-budget rule.
        /// </summary>
        internal static long? RemainingBudget(
            bool useClientBudget,
            long budget,
            long currentOfficialSaleTotal,
            StockingBudgetAllowance allowance = StockingBudgetAllowance.AtOrBelowBudget)
        {
            long? cap = AllowedSaleCap(useClientBudget, budget, allowance);
            if (!cap.HasValue) return null;
            long remaining = cap.Value - currentOfficialSaleTotal;
            return remaining < 0 ? 0 : remaining;
        }

        internal static bool WouldExceedBudget(
            bool useClientBudget,
            long budget,
            long saleTotalAfterPlacement,
            StockingBudgetAllowance allowance = StockingBudgetAllowance.AtOrBelowBudget)
        {
            long? cap = AllowedSaleCap(useClientBudget, budget, allowance);
            if (!cap.HasValue) return false;
            return saleTotalAfterPlacement > cap.Value;
        }

        /// <summary>
        /// Official post-placement unit sale learned from the tablet Σ
        /// delta. In-storage GetNegociatedValue can omit on-counter deal
        /// markup (e.g. 交易加成 +25%), so a planned 61 may become 76
        /// after the stack lands.
        /// </summary>
        internal static long OfficialUnitSaleFromDelta(
            long saleBefore, long saleAfter, int unitsPlaced)
        {
            if (unitsPlaced < 1) return 0L;
            long delta = saleAfter - saleBefore;
            if (delta <= 0) return 0L;
            return delta / unitsPlaced;
        }

        /// <summary>
        /// Use the higher of the official tablet Σ and the accounted
        /// official-unit total so a temporarily undercounted Σ cannot
        /// keep accepting units that would later exceed the cap.
        /// </summary>
        internal static long EffectiveSaleForCap(long officialSale, long accountedSale)
        {
            return accountedSale > officialSale ? accountedSale : officialSale;
        }

        /// <summary>
        /// Largest number of this step's units that can stay on the
        /// counter without official sale going above the cap. For the
        /// proven log: placed 5, official unit 76, sale before 0,
        /// cap 316 → keep 4 (304), not 0.
        /// </summary>
        internal static int UnitsKeptUnderOfficialCap(
            int placedThisStep,
            long officialUnitSale,
            long saleBefore,
            long? allowedCap)
        {
            if (placedThisStep < 1) return 0;
            if (!allowedCap.HasValue) return placedThisStep;
            if (officialUnitSale <= 0) return 0;
            int kept = 0;
            for (int k = 1; k <= placedThisStep; k++)
            {
                long sale = saleBefore + StackSale(officialUnitSale, k);
                if (sale > allowedCap.Value) break;
                kept = k;
            }
            return kept;
        }

        internal static int OverflowUnitsToRevert(int placedThisStep, int kept)
        {
            if (placedThisStep < 0) placedThisStep = 0;
            if (kept < 0) kept = 0;
            int overflow = placedThisStep - kept;
            return overflow < 0 ? 0 : overflow;
        }

        /// <summary>
        /// Prefer a 1-unit official accept so a post-placement markup
        /// spike reverts at most the overflowing unit.
        /// </summary>
        internal static int PreferredAcceptRequest(int remainingTake)
        {
            if (remainingTake < 1) return 0;
            return 1;
        }

        internal static int TightenPlannedTake(
            int originalPlanned,
            int alreadyPlaced,
            int sourceLeft,
            long officialUnitSale,
            long? remainingCap)
        {
            if (alreadyPlaced < 0) alreadyPlaced = 0;
            if (originalPlanned < alreadyPlaced) return alreadyPlaced;
            int more = MaxAffordableUnits(sourceLeft, officialUnitSale, remainingCap);
            int tightened = alreadyPlaced + more;
            if (tightened > originalPlanned) tightened = originalPlanned;
            if (tightened < alreadyPlaced) tightened = alreadyPlaced;
            return tightened;
        }

        /// <summary>
        /// Plan with the in-storage unit sale, then apply the official
        /// post-placement unit after each accepted step. Keep units that
        /// still fit; revert only overflow. Preferred accept size is 1.
        /// Planning 61 / official 76 / budget 316 / 8-stack → 4, not 0 or 5.
        /// </summary>
        internal static int SimulateStockingWithLearnedOfficialSale(
            int unitCount,
            long planningUnitSale,
            long officialUnitSale,
            int cells,
            long? remainingBudget,
            int remainingCells,
            int officialMaxUnitsPerAccept)
        {
            int planned = PlannedTakeCount(
                unitCount, planningUnitSale, cells, remainingBudget, remainingCells);
            int placedTotal = 0;
            int sourceLeft = unitCount < 0 ? 0 : unitCount;
            long officialSale = 0L;
            long learned = 0L;
            int maxPerAccept = officialMaxUnitsPerAccept < 0 ? 0 : officialMaxUnitsPerAccept;
            bool hasCap = remainingBudget.HasValue;
            long cap = remainingBudget.GetValueOrDefault();

            for (int i = 0; i < 40 && placedTotal < planned && sourceLeft > 0; i++)
            {
                long unitForCap = learned > 0 ? learned : planningUnitSale;
                long accounted = StackSale(unitForCap, placedTotal);
                long effective = EffectiveSaleForCap(officialSale, accounted);
                long? remain = hasCap
                    ? (cap - effective < 0 ? 0L : cap - effective)
                    : (long?)null;
                if (learned > 0)
                    planned = TightenPlannedTake(
                        planned, placedTotal, sourceLeft, learned, remain);
                int remainingTake = RemainingTake(planned, placedTotal);
                int request = PreferredAcceptRequest(remainingTake);
                if (request < 1 || maxPerAccept < 1) break;
                int transferred = request < maxPerAccept ? request : maxPerAccept;
                if (transferred > sourceLeft) transferred = sourceLeft;
                int placed = OfficialUnitsPlaced(request, request - transferred);
                if (placed < 1) break;

                long saleBefore = officialSale;
                long saleAfter = officialSale + StackSale(officialUnitSale, placed);
                long stepUnit = OfficialUnitSaleFromDelta(saleBefore, saleAfter, placed);
                if (stepUnit > 0) learned = stepUnit;

                bool exceeds = hasCap && saleAfter > cap;
                if (exceeds)
                {
                    long unit = learned > 0 ? learned : officialUnitSale;
                    int kept = UnitsKeptUnderOfficialCap(
                        placed, unit, saleBefore, hasCap ? cap : (long?)null);
                    if (kept > 0)
                    {
                        placedTotal += kept;
                        sourceLeft -= kept;
                        officialSale = saleBefore + StackSale(unit, kept);
                    }
                    break;
                }
                if (!ShouldKeepStockingTransfer(placed, false)) break;
                placedTotal += placed;
                sourceLeft -= placed;
                officialSale = saleAfter;
            }
            return placedTotal;
        }

        internal static bool IsPlacementAccepted(
            int leftover,
            bool itemDirectlyOnCounter,
            bool mergedIntoCounterStack,
            bool splitClonePlaced = false)
        {
            return leftover == 0 &&
                (itemDirectlyOnCounter || mergedIntoCounterStack || splitClonePlaced);
        }

        /// <summary>
        /// Official 0.46D <c>GraphUtils.TryAcceptAll</c> returns leftover =
        /// requested - placed. A leftover greater than 0 is not automatically
        /// a failed click: the back counter often transfers only 1 unit per
        /// accept because <c>GameItem.MaxNumAdd</c> defaults to 1 when both the
        /// inventory and the item leave <c>maxSlotAmountItemFunc</c> unset
        /// (<c>EmporiumEntry.backInvinvElement</c> only sets
        /// <c>slotPriorityFunc</c>). Keep any under-budget units already on
        /// the counter and continue until the planned take, remaining cap,
        /// source stack, or space is exhausted.
        /// </summary>
        internal static int OfficialUnitsPlaced(int requested, int leftover)
        {
            if (requested < 1) return 0;
            if (leftover < 0) leftover = 0;
            int placed = requested - leftover;
            return placed < 0 ? 0 : placed;
        }

        internal static int RemainingTake(int planned, int alreadyPlaced)
        {
            if (planned < 1) return 0;
            if (alreadyPlaced < 0) alreadyPlaced = 0;
            int remaining = planned - alreadyPlaced;
            return remaining < 0 ? 0 : remaining;
        }

        internal static bool ShouldKeepStockingTransfer(int placed, bool exceedsBudget)
        {
            return placed > 0 && !exceedsBudget;
        }

        /// <summary>
        /// One-click move simulation: plan the needed count, then repeatedly
        /// apply an official accept whose per-call maximum may be smaller than
        /// the remaining take. Account unit sale × placed so official Σ
        /// <c>GetNegociatedValue()</c> (which does not multiply <c>unitCount</c>)
        /// cannot shrink a 3-unit plan to 1 or dump the remainder.
        /// </summary>
        internal static int SimulatePlannedStockingMove(
            int unitCount,
            long unitSale,
            int cells,
            long? remainingBudget,
            int remainingCells,
            int officialMaxUnitsPerAccept)
        {
            int planned = PlannedTakeCount(
                unitCount, unitSale, cells, remainingBudget, remainingCells);
            int placedTotal = 0;
            int sourceLeft = unitCount < 0 ? 0 : unitCount;
            long accounted = 0L;
            int maxPerAccept = officialMaxUnitsPerAccept < 0 ? 0 : officialMaxUnitsPerAccept;
            for (int i = 0; i < 40 && placedTotal < planned && sourceLeft > 0; i++)
            {
                int request = RemainingTake(planned, placedTotal);
                if (request < 1 || maxPerAccept < 1) break;
                int transferred = request < maxPerAccept ? request : maxPerAccept;
                if (transferred > sourceLeft) transferred = sourceLeft;
                int placed = OfficialUnitsPlaced(request, request - transferred);
                bool exceeds = remainingBudget.HasValue &&
                    accounted + StackSale(unitSale, placed) > remainingBudget.Value;
                if (!ShouldKeepStockingTransfer(placed, exceeds)) break;
                placedTotal += placed;
                sourceLeft -= placed;
                accounted += StackSale(unitSale, placed);
            }
            return placedTotal;
        }

        internal static bool StockButtonInteractable(
            bool locked, bool tradeLocked, bool businessComplete, bool canStockMore)
        {
            return !locked && !tradeLocked && !businessComplete && canStockMore;
        }

        /// <summary>
        /// Official <c>RefreshNow</c> rebuilds the tablet only when
        /// <c>BuildSignature</c> changes. That signature records each
        /// counter item's hash and <c>GetNegociatedValue()</c> but not
        /// <c>unitCount</c>, and the official sale value does not multiply
        /// stack size. The shared stock-button interactable must be
        /// recomputed on every official sale-UI refresh, not only after a
        /// stocking click, a customer change, or a Rebuild.
        /// </summary>
        internal static bool MustRebuildOfficialTabletToSyncStockButton()
        {
            return false;
        }

        internal static bool StockButtonInteractableAfterCounterChange(
            long? remainingAfterChange,
            bool hasEligibleGoodsAndSpace)
        {
            if (!hasEligibleGoodsAndSpace) return false;
            if (remainingAfterChange.HasValue && remainingAfterChange.Value <= 0) return false;
            return true;
        }

        internal static int StackTransferAmount(int originalTargetCount, int currentTargetCount)
        {
            return Math.Max(0, currentTargetCount - originalTargetCount);
        }

        /// <summary>
        /// Official 0.46D <c>GetNegociatedValue()</c> is the per-object / per-unit
        /// negotiated sale, not tooltip 总价. Planning a split uses this unit
        /// value times the number of units taken, so a 34-stack is neither
        /// skipped as one huge total nor moved in full when only a few units fit.
        /// </summary>
        internal static long StackSale(long unitSale, int units)
        {
            if (unitSale <= 0 || units <= 0) return 0L;
            return unitSale * units;
        }

        /// <summary>
        /// Official 0.46D <c>GetNegociatedValue()</c> does not multiply
        /// <c>unitCount</c>. The inventory tooltip total uses
        /// <c>GetValue(..., singleValue: false)</c>, which does
        /// (<c>inventoryUnitHint</c> × <c>unitCount</c>, e.g. 178×65=11570).
        /// If a runtime hook or a mistaken caller hands that stack total
        /// to planning, <c>PlannedTakeCount</c> returns 0 whenever the
        /// remaining budget can only cover a few units. When the official
        /// figure is an exact multiple of the stack size and lies in the
        /// same range as the tooltip stack total (allowing a modest
        /// bargain markup), plan with the per-unit amount. A genuine
        /// per-unit 65 on a 178-stack is not a multiple of 178 and is
        /// left unchanged.
        /// </summary>
        internal static long UnitSaleForPlanning(
            long officialNegotiated,
            int unitCount,
            long inventoryUnitHint = 0L)
        {
            if (officialNegotiated <= 0 || unitCount <= 1)
                return officialNegotiated;
            if (officialNegotiated % unitCount != 0)
                return officialNegotiated;
            long unit = officialNegotiated / unitCount;
            if (unit <= 0)
                return officialNegotiated;
            if (inventoryUnitHint <= 0)
                return officialNegotiated;
            long stackAtHint = inventoryUnitHint * (long)unitCount;
            if (officialNegotiated == stackAtHint)
                return unit;
            // Permit a modest markup on the stack total (e.g. 餐饮议价 +10%
            // applied as 72×178) without treating a small genuine unit
            // price such as 80 on a 10-stack as 8.
            if (officialNegotiated >= stackAtHint - stackAtHint / 2 &&
                unit >= inventoryUnitHint - inventoryUnitHint / 2 &&
                unit <= inventoryUnitHint * 4L)
                return unit;
            return officialNegotiated;
        }

        /// <summary>
        /// Tag-level mirror of official <c>IsClientBuyingThisItem</c> after
        /// the refuse pass: a black tag on the item types rejects first;
        /// otherwise any buying tag present on the item is enough.
        /// Official <c>SetGameItemType("FOOD")</c> appends FOOD and does
        /// not remove MATERIAL, so a MATERIAL buyer still accepts a
        /// MATERIAL+FILTER+FOOD stack unless FOOD is officially blacklisted.
        /// The live adapter must still call the official method (do not
        /// invent a looser runtime rule). This helper exists so a
        /// FOOD-tagged kotton-like stack is specified and tested as
        /// stockable for a MATERIAL buyer.
        /// </summary>
        internal static bool OfficialBuyerAcceptsItemTypes(
            IReadOnlyList<string> itemTypes,
            IReadOnlyList<string> buyingTags,
            IReadOnlyList<string>? blackTags = null)
        {
            if (itemTypes == null || buyingTags == null)
                return false;
            if (blackTags != null)
            {
                for (int i = 0; i < blackTags.Count; i++)
                {
                    string black = blackTags[i];
                    if (string.IsNullOrEmpty(black)) continue;
                    for (int j = 0; j < itemTypes.Count; j++)
                    {
                        if (itemTypes[j] == black) return false;
                    }
                }
            }
            for (int i = 0; i < buyingTags.Count; i++)
            {
                string buy = buyingTags[i];
                if (string.IsNullOrEmpty(buy)) continue;
                for (int j = 0; j < itemTypes.Count; j++)
                {
                    if (itemTypes[j] == buy) return true;
                }
            }
            return false;
        }

        /// <summary>
        /// A MATERIAL+FILTER+FOOD kotton-like stack is stockable when the
        /// official customer still buys MATERIAL and the remaining budget
        /// covers at least one official unit sale (after unwrapping a
        /// stack-total-looking negotiated figure).
        /// </summary>
        internal static bool IsEdibleProduceStockableForMaterialBuyer(
            IReadOnlyList<string> itemTypes,
            int unitCount,
            long officialNegotiated,
            long inventoryUnitHint,
            long remainingBudget,
            int cells,
            int remainingCells)
        {
            if (!OfficialBuyerAcceptsItemTypes(
                    itemTypes,
                    new[] { "MATERIAL" },
                    Array.Empty<string>()))
                return false;
            long unitSale = UnitSaleForPlanning(
                officialNegotiated, unitCount, inventoryUnitHint);
            return PlannedTakeCount(
                unitCount, unitSale, cells, remainingBudget, remainingCells) >= 1;
        }

        internal static long TakenSale(StockCandidate candidate)
        {
            int take = candidate.TakeCount > 0 ? candidate.TakeCount : 0;
            return StackSale(candidate.EstimatedSale, take);
        }

        internal static int MaxAffordableUnits(int unitCount, long unitSale, long? remainingBudget)
        {
            int count = unitCount < 1 ? 0 : unitCount;
            if (count < 1) return 0;
            if (!remainingBudget.HasValue) return count;
            if (remainingBudget.Value <= 0) return 0;
            if (unitSale <= 0) return count;
            long max = remainingBudget.Value / unitSale;
            if (max <= 0) return 0;
            return max > count ? count : (int)max;
        }

        /// <summary>
        /// A stack still occupies one footprint whether it holds 1 or 34 units.
        /// If that footprint does not fit, no units can be placed as a new stack.
        /// Merging into an existing counter stack is modeled by passing cells = 0.
        /// </summary>
        internal static int PlannedTakeCount(
            int unitCount,
            long unitSale,
            int cells,
            long? remainingBudget,
            int remainingCells)
        {
            if (unitCount < 1) return 0;
            if (cells > remainingCells) return 0;
            if (cells <= 0 && remainingCells < 0) return 0;
            return MaxAffordableUnits(unitCount, unitSale, remainingBudget);
        }

        internal static StockingBudgetAllowance ParseAllowanceOrDefault(string? text)
        {
            return TryParseAllowance(text, out StockingBudgetAllowance allowance)
                ? allowance
                : StockingBudgetAllowance.AtOrBelowBudget;
        }

        internal static bool TryParseAllowance(string? text, out StockingBudgetAllowance allowance)
        {
            allowance = StockingBudgetAllowance.AtOrBelowBudget;
            if (text == null || string.IsNullOrWhiteSpace(text)) return false;
            string trimmed = text.Trim();
            if (string.Equals(trimmed, "atOrBelowBudget", StringComparison.OrdinalIgnoreCase))
            {
                allowance = StockingBudgetAllowance.AtOrBelowBudget;
                return true;
            }
            if (string.Equals(trimmed, "above1Percent", StringComparison.OrdinalIgnoreCase))
            {
                allowance = StockingBudgetAllowance.Above1Percent;
                return true;
            }
            if (string.Equals(trimmed, "above5Percent", StringComparison.OrdinalIgnoreCase))
            {
                allowance = StockingBudgetAllowance.Above5Percent;
                return true;
            }
            if (string.Equals(trimmed, "above10Percent", StringComparison.OrdinalIgnoreCase))
            {
                allowance = StockingBudgetAllowance.Above10Percent;
                return true;
            }
            if (FeatureSettingsLocalization.TryMatchStockingCapLabel(trimmed, out allowance))
                return true;
            if (Enum.TryParse(trimmed, ignoreCase: true, out StockingBudgetAllowance parsed) &&
                IsKnownAllowance(parsed))
            {
                allowance = parsed;
                return true;
            }
            return false;
        }

        internal static int CompareCandidates(StockCandidate a, StockCandidate b)
        {
            int cells = b.Cells.CompareTo(a.Cells);
            if (cells != 0) return cells;
            int sale = b.EstimatedSale.CompareTo(a.EstimatedSale);
            if (sale != 0) return sale;
            int id = string.CompareOrdinal(a.Identifier, b.Identifier);
            if (id != 0) return id;
            return a.StableId.CompareTo(b.StableId);
        }

        internal static void SortCandidates(List<StockCandidate> candidates)
        {
            candidates.Sort(CompareCandidates);
        }

        internal static int MaxExactStates => StockingSearchSettings.StateLimit;
        internal static int MaxExactCandidates => StockingSearchSettings.CandidateLimit;

        private readonly struct ExactState
        {
            internal ExactState(long previousSum, int candidateIndex, int cells, int takeCount)
            {
                PreviousSum = previousSum;
                CandidateIndex = candidateIndex;
                Cells = cells;
                TakeCount = takeCount;
            }

            internal long PreviousSum { get; }
            internal int CandidateIndex { get; }
            internal int Cells { get; }
            internal int TakeCount { get; }
        }

        /// <summary>

        // Official variety buyers track sold directory ids in varietyTrackingList
        // (StoreClient.IsItemInVarietyList / PlayerStore.SellItem → TrackItemVariety).
        // One-click stocking must not place a second GameItem with the same identifier
        // for those buyers, including ids already on the back counter this deal.
        internal static bool ShouldEnforceVarietyUniqueness(bool isRequireVariety)
        {
            return isRequireVariety;
        }

        internal static bool IsBlockedVarietyIdentity(string? identifier, ISet<string>? blockedIdentities)
        {
            if (blockedIdentities == null || blockedIdentities.Count == 0)
                return false;
            if (identifier == null)
                return false;
            return blockedIdentities.Contains(identifier);
        }

        internal static bool MayStockVarietyCandidate(
            bool enforce,
            string? identifier,
            ISet<string>? blockedOrAlreadySelected)
        {
            if (!enforce)
                return true;
            return !IsBlockedVarietyIdentity(identifier, blockedOrAlreadySelected);
        }

        internal static void RememberVarietyIdentity(ISet<string> blockedOrSelected, string? identifier)
        {
            if (blockedOrSelected == null || identifier == null)
                return;
            blockedOrSelected.Add(identifier);
        }

        /// <summary>
        /// Keep the first sorted candidate for each directory identifier and skip
        /// identities already blocked. When <paramref name="enforce"/> is false,
        /// returns a shallow copy of the input order unchanged.
        /// </summary>
        internal static List<StockCandidate> ApplyVarietyUniqueness(
            IReadOnlyList<StockCandidate> sortedCandidates,
            ISet<string>? blockedIdentities,
            bool enforce)
        {
            if (sortedCandidates == null || sortedCandidates.Count == 0)
                return new List<StockCandidate>();
            if (!enforce)
                return new List<StockCandidate>(sortedCandidates);

            var blocked = blockedIdentities != null
                ? new HashSet<string>(blockedIdentities, StringComparer.Ordinal)
                : new HashSet<string>(StringComparer.Ordinal);
            var result = new List<StockCandidate>(sortedCandidates.Count);
            for (int i = 0; i < sortedCandidates.Count; i++)
            {
                StockCandidate candidate = sortedCandidates[i];
                string id = candidate.Identifier ?? "";
                if (blocked.Contains(id))
                    continue;
                blocked.Add(id);
                result.Add(candidate);
            }
            return result;
        }

        /// Select an exact-budget subset first, then fall back to large-footprint-first
        /// greedy selection when no exact subset exists. Stacks may contribute 1..N
        /// units at unit sale × take; a stack is not skipped merely because the
        /// full stack value exceeds the remainder, and it is not taken in full
        /// when fewer units fit. Does not reshape items or simulate official 2D
        /// packing / rotation. Already-on-counter items must be omitted from
        /// <paramref name="sortedCandidates"/>.
        /// </summary>
        internal static List<StockCandidate> SelectGreedy(
            IReadOnlyList<StockCandidate> sortedCandidates,
            long? remainingBudget,
            int remainingCells)
        {
            if (remainingCells > 0 && remainingBudget.HasValue && remainingBudget.Value > 0)
            {
                List<StockCandidate>? exact = SelectExact(sortedCandidates, remainingBudget.Value, remainingCells);
                if (exact != null) return exact;
            }

            var chosen = new List<StockCandidate>();
            long usedBudget = 0L;
            int usedCells = 0;
            foreach (StockCandidate candidate in sortedCandidates)
            {
                long? remaining = remainingBudget.HasValue
                    ? remainingBudget.Value - usedBudget
                    : (long?)null;
                int take = PlannedTakeCount(
                    candidate.UnitCount,
                    candidate.EstimatedSale,
                    candidate.Cells,
                    remaining,
                    remainingCells - usedCells);
                if (take < 1) continue;
                chosen.Add(candidate.WithTakeCount(take));
                usedBudget += StackSale(candidate.EstimatedSale, take);
                usedCells += candidate.Cells;
            }
            return chosen;
        }

        private static List<StockCandidate>? SelectExact(
            IReadOnlyList<StockCandidate> sortedCandidates,
            long target,
            int remainingCells)
        {
            if (MaxExactCandidates <= 0 || MaxExactStates <= 0) return null;

            var states = new Dictionary<long, ExactState>
            {
                [0] = new ExactState(-1, -1, 0, 0),
            };
            for (int index = 0; index < sortedCandidates.Count && index < MaxExactCandidates; index++)
            {
                StockCandidate candidate = sortedCandidates[index];
                if (candidate.Cells <= 0) continue;
                if (candidate.EstimatedSale <= 0 && candidate.UnitCount > 0)
                    continue;

                var additions = new List<KeyValuePair<long, ExactState>>();
                foreach (KeyValuePair<long, ExactState> pair in states)
                {
                    int maxTake = PlannedTakeCount(
                        candidate.UnitCount,
                        candidate.EstimatedSale,
                        candidate.Cells,
                        target - pair.Key,
                        remainingCells - pair.Value.Cells);
                    for (int take = 1; take <= maxTake; take++)
                    {
                        long nextSum = pair.Key + StackSale(candidate.EstimatedSale, take);
                        if (nextSum > target) break;
                        int nextCells = pair.Value.Cells + candidate.Cells;
                        if (nextCells > remainingCells) break;
                        if (states.TryGetValue(nextSum, out ExactState existing) && existing.Cells <= nextCells)
                            continue;
                        additions.Add(new KeyValuePair<long, ExactState>(
                            nextSum, new ExactState(pair.Key, index, nextCells, take)));
                    }
                }
                foreach (KeyValuePair<long, ExactState> addition in additions)
                    states[addition.Key] = addition.Value;

                if (states.TryGetValue(target, out ExactState exact))
                    return ReconstructExact(states, exact, sortedCandidates);
                if (states.Count > MaxExactStates) break;
            }
            return null;
        }

        private static List<StockCandidate> ReconstructExact(
            Dictionary<long, ExactState> states,
            ExactState final,
            IReadOnlyList<StockCandidate> sortedCandidates)
        {
            var chosen = new List<StockCandidate>();
            long sum = final.PreviousSum;
            int candidateIndex = final.CandidateIndex;
            int takeCount = final.TakeCount;
            while (candidateIndex >= 0)
            {
                StockCandidate candidate = sortedCandidates[candidateIndex];
                chosen.Add(candidate.WithTakeCount(takeCount));
                ExactState previousState = states[sum];
                long previous = previousState.PreviousSum;
                candidateIndex = previousState.CandidateIndex;
                takeCount = previousState.TakeCount;
                sum = previous;
            }
            chosen.Reverse();
            return chosen;
        }

        internal const string MachineryTag = "machinery";
        internal const string StandardMachineTag = "STANDARD_MACHINE_TAG";
        internal const string MachineItemType = "MACHINE";
        internal const string StorageItemType = "STORAGE";
        internal const string RasTag = "RAS_TAG";
        internal const string RasWaterTankTag = "RAS_WATER_TANK_TAG";
        internal const string RasIdentifier = "ras";
        internal const string RasWaterTankIdentifier = "ras_water_tank";
        internal const string ToolboxTag = "TOOLBOX_TAG";
        internal const string ToolboxSlotTag = "TOOLBOX_SLOT_TAG";

        /// <summary>
        /// Official machine host: InitMachinery writes type MACHINE and tag
        /// machinery. A MachineryPanelRow also marks a machine only when the
        /// item is not STORAGE. Expanded STORAGE bays use the same panel type
        /// but remain ordinary containers whose contents may be stocked.
        /// </summary>
        internal static bool IsMachineHost(
            bool hasMachineryTag,
            bool hasStandardMachineTag,
            bool hasMachineItemType,
            bool contentWindowIsMachineryPanelRow,
            bool hasRasTag,
            bool hasStorageItemType = false,
            bool hasExpandableBackpack = false)
        {
            return hasMachineryTag
                || hasStandardMachineTag
                || hasMachineItemType
                || (contentWindowIsMachineryPanelRow && !hasStorageItemType && !hasExpandableBackpack)
                || hasRasTag;
        }

        /// <summary>
        /// True when any ancestor is a machine host. Installed parts such as
        /// ras_water_tank, fish in the RAS grid, filters, batteries, and
        /// in-progress craft slots must not be stocked.
        /// </summary>
        internal static bool IsInsideMachine(IReadOnlyList<bool>? ancestorIsMachineHost)
        {
            if (ancestorIsMachineHost == null) return false;
            for (int i = 0; i < ancestorIsMachineHost.Count; i++)
            {
                if (ancestorIsMachineHost[i]) return true;
            }
            return false;
        }

        internal static bool IsInsideToolbox(IReadOnlyList<bool>? ancestorIsToolbox)
        {
            if (ancestorIsToolbox == null) return false;
            for (int i = 0; i < ancestorIsToolbox.Count; i++)
            {
                if (ancestorIsToolbox[i]) return true;
            }
            return false;
        }

        internal static bool MayRecurseIntoItemContents(
            bool isMachineHost, bool isLocked, bool isAdvGun, bool hasContentWindow)
        {
            if (isMachineHost) return false;
            if (isLocked || isAdvGun || !hasContentWindow) return false;
            return true;
        }

        internal static bool MayStockItemFromCurrentLocation(bool isInsideMachine)
        {
            return !isInsideMachine;
        }

        private static int CompareDensityDescending(StockCandidate a, StockCandidate b)
        {
            // Compare estimatedSale/cells without floating point:
            // a is denser than b when a.sale * b.cells > b.sale * a.cells.
            int cellsA = a.Cells < 1 ? 1 : a.Cells;
            int cellsB = b.Cells < 1 ? 1 : b.Cells;
            decimal left = (decimal)a.EstimatedSale * cellsB;
            decimal right = (decimal)b.EstimatedSale * cellsA;
            return right.CompareTo(left);
        }
    }
}
