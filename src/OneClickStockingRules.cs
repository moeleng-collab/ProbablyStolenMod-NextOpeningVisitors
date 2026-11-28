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
            int density = CompareDensityDescending(a, b);
            if (density != 0) return density;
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

        /// <summary>
        /// Greedy selection under an optional budget and a remaining-cell cap.
        /// Does not reshape items or simulate official 2D packing / rotation.
        /// Already-on-counter items must be omitted from <paramref name="sortedCandidates"/>.
        /// </summary>
        internal static List<StockCandidate> SelectGreedy(
            IReadOnlyList<StockCandidate> sortedCandidates,
            long? remainingBudget,
            int remainingCells)
        {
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

        internal const string MachineryTag = "machinery";
        internal const string StandardMachineTag = "STANDARD_MACHINE_TAG";
        internal const string MachineItemType = "MACHINE";
        internal const string RasTag = "RAS_TAG";
        internal const string RasWaterTankTag = "RAS_WATER_TANK_TAG";
        internal const string RasIdentifier = "ras";
        internal const string RasWaterTankIdentifier = "ras_water_tank";

        /// <summary>
        /// Official machine host: InitMachinery writes type MACHINE and tag
        /// machinery; standard machines, RAS, and any item whose content window
        /// is a MachineryPanelRow also count. Do not recurse into these.
        /// </summary>
        internal static bool IsMachineHost(
            bool hasMachineryTag,
            bool hasStandardMachineTag,
            bool hasMachineItemType,
            bool contentWindowIsMachineryPanelRow,
            bool hasRasTag)
        {
            return hasMachineryTag
                || hasStandardMachineTag
                || hasMachineItemType
                || contentWindowIsMachineryPanelRow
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
