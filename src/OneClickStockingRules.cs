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
        {
            Identifier = identifier ?? "";
            StableId = stableId;
            EstimatedSale = estimatedSale;
            Cells = cells;
        }

        internal string Identifier { get; }
        internal int StableId { get; }
        internal long EstimatedSale { get; }
        internal int Cells { get; }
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

        internal static bool IsPlacementAccepted(
            int leftover,
            bool itemDirectlyOnCounter,
            bool mergedIntoCounterStack)
        {
            return leftover == 0 && (itemDirectlyOnCounter || mergedIntoCounterStack);
        }

        internal static int StackTransferAmount(int originalTargetCount, int currentTargetCount)
        {
            return Math.Max(0, currentTargetCount - originalTargetCount);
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
            internal ExactState(long previousSum, int candidateIndex, int cells)
            {
                PreviousSum = previousSum;
                CandidateIndex = candidateIndex;
                Cells = cells;
            }

            internal long PreviousSum { get; }
            internal int CandidateIndex { get; }
            internal int Cells { get; }
        }

        /// <summary>
        /// Select an exact-budget subset first, then fall back to large-footprint-first
        /// greedy selection when no exact subset exists. Does not reshape items or
        /// simulate official 2D packing / rotation. Already-on-counter items must be
        /// omitted from <paramref name="sortedCandidates"/>.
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
                if (candidate.Cells <= 0) continue;
                if (usedCells + candidate.Cells > remainingCells) continue;
                if (remainingBudget.HasValue && usedBudget + candidate.EstimatedSale > remainingBudget.Value)
                    continue;
                chosen.Add(candidate);
                usedBudget += candidate.EstimatedSale;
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
                [0] = new ExactState(-1, -1, 0),
            };
            for (int index = 0; index < sortedCandidates.Count && index < MaxExactCandidates; index++)
            {
                StockCandidate candidate = sortedCandidates[index];
                if (candidate.Cells <= 0 || candidate.EstimatedSale <= 0 || candidate.EstimatedSale > target)
                    continue;

                var additions = new List<KeyValuePair<long, ExactState>>();
                foreach (KeyValuePair<long, ExactState> pair in states)
                {
                    long nextSum = pair.Key + candidate.EstimatedSale;
                    if (nextSum > target) continue;
                    int nextCells = pair.Value.Cells + candidate.Cells;
                    if (nextCells > remainingCells) continue;
                    if (states.TryGetValue(nextSum, out ExactState existing) && existing.Cells <= nextCells)
                        continue;
                    additions.Add(new KeyValuePair<long, ExactState>(
                        nextSum, new ExactState(pair.Key, index, nextCells)));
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
            while (candidateIndex >= 0)
            {
                StockCandidate candidate = sortedCandidates[candidateIndex];
                chosen.Add(candidate);
                long previous = states[sum].PreviousSum;
                candidateIndex = states[sum].CandidateIndex;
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
