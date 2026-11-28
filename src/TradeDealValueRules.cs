using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class TradeDealValueRules
    {
        internal static long SafeCost(long baseValue)
        {
            return baseValue <= 0 ? 0L : baseValue;
        }

        /// <summary>
        /// Cost of one official sellable item for the profit row.
        /// Purchased items use the recorded paid price even when it is below or
        /// above the official base value (including a recorded paid price of 0).
        /// Items with no purchase price (self-produced, found, and any other
        /// official item that never received BOUGHT_PRICE_TAG) use fallbackBaseValue,
        /// which is official GetBaseValue().
        /// </summary>
        internal static long ItemCost(bool hasPurchasePrice, long purchasePrice, long fallbackBaseValue)
        {
            return hasPurchasePrice ? SafeCost(purchasePrice) : SafeCost(fallbackBaseValue);
        }

        /// <summary>
        /// Cost of a sold unit that itself has no purchase price, but some
        /// unlocked child does. selfBaseWithoutChildren is the official
        /// GetBaseValue() calculation with withChild:false.
        /// </summary>
        internal static long ComposedCost(long selfBaseWithoutChildren, IEnumerable<long> childCosts)
        {
            long total = SafeCost(selfBaseWithoutChildren);
            if (childCosts == null) return total;
            foreach (long childCost in childCosts)
                total += SafeCost(childCost);
            return total;
        }

        /// <summary>
        /// Official liquid base of the contents only: filled GetBaseValue()
        /// minus the empty-container catalog base from GetContainerPrice().
        /// The filled base already includes that empty-container base, so the
        /// water portion of a 89-base large bottle is 89 - 9 = 80, not 89.
        /// </summary>
        internal static long WaterPortionBase(long officialFilledBase, long officialEmptyBase)
        {
            long water = officialFilledBase - officialEmptyBase;
            return water > 0 ? water : 0L;
        }

        /// <summary>
        /// Whether the recorded paid price is for an empty container, so later
        /// self-filled liquid should be added at official water base.
        /// Official buy tags do not snapshot volume; this uses empty vs filled
        /// official bases. Equal distance is treated as a filled purchase.
        /// </summary>
        internal static bool IsPurchaseOfEmptyContainer(
            long purchasePrice, long officialEmptyBase, long officialFilledBase)
        {
            long paid = purchasePrice < 0 ? 0L : purchasePrice;
            if (paid <= officialEmptyBase) return true;
            long distEmpty = paid >= officialEmptyBase ? paid - officialEmptyBase : officialEmptyBase - paid;
            long distFilled = paid >= officialFilledBase ? paid - officialFilledBase : officialFilledBase - paid;
            return distEmpty < distFilled;
        }

        internal static long LiquidContainerItemCost(
            bool hasPurchasePrice,
            long purchasePrice,
            long officialEmptyBase,
            long officialFilledBase,
            bool isEmpty)
        {
            if (!hasPurchasePrice)
                return SafeCost(officialFilledBase);
            if (isEmpty)
                return SafeCost(purchasePrice);
            if (IsPurchaseOfEmptyContainer(purchasePrice, officialEmptyBase, officialFilledBase))
                return SafeCost(purchasePrice) + SafeCost(WaterPortionBase(officialFilledBase, officialEmptyBase));
            return SafeCost(purchasePrice);
        }

        internal static long SumSales(IEnumerable<int> salePrices)
        {
            long total = 0L;
            foreach (int sale in salePrices)
                total += sale;
            return total;
        }

        internal static long SumCosts(IEnumerable<long> itemCosts)
        {
            long total = 0L;
            foreach (long value in itemCosts)
                total += SafeCost(value);
            return total;
        }

        internal static long Profit(long saleTotal, long costTotal)
        {
            return saleTotal - costTotal;
        }

        internal static bool IsLoss(long profit)
        {
            return profit < 0;
        }
    }
}
