using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Pure rules for underground-exchange enhancements (todo 2/3/4).
    /// No Unity or game manager calls.
    /// </summary>
    internal static class UndergroundExchangeRules
    {
        internal const int MaxAcceptsPerBarter = 256;

        internal static bool ShouldBypassDailyBarterLimit(bool featureEnabled)
        {
            return featureEnabled;
        }

        internal static bool ShouldEvaluateTrashHighlight(bool featureEnabled, bool exchangeUnlocked)
        {
            return featureEnabled && exchangeUnlocked;
        }

        internal static bool ShouldShowTradeListOnTrash(bool featureEnabled, bool exchangeUnlocked)
        {
            return featureEnabled && exchangeUnlocked;
        }

        internal static bool ShouldClearHighlightOnTrashOpen(bool highlightActive, bool trashContentVisible)
        {
            return highlightActive && trashContentVisible;
        }

        /// <summary>
        /// Item 3 (t244u): "第二天开店时" starts with the morning (storeState MORNING), before the
        /// shutter is raised. Evaluate at the morning wake-up and when a morning save is loaded;
        /// the shutter-open evaluation is kept. Other store states are not evaluated on load.
        /// </summary>
        internal static bool ShouldEvaluateTrashHighlightOnLoad(bool isMorning)
        {
            return isMorning;
        }

        /// <summary>
        /// The player opened the trash during this morning/day, so the reminder was acknowledged.
        /// Raising the shutter later the same morning must not light it again.
        /// </summary>
        internal static bool ShouldActivateTrashHighlight(bool conditionMet, bool acknowledgedThisMorning)
        {
            return conditionMet && !acknowledgedThisMorning;
        }

        /// <summary>
        /// Only a closed-to-open transition of the trash content window counts as "opening the trash".
        /// A window that is already open (or reports visible) before the reminder appears does not
        /// clear it on every frame.
        /// </summary>
        internal static bool TrashJustOpened(bool wasOpen, bool isOpen)
        {
            return isOpen && !wasOpen;
        }

        /// <summary>
        /// Returns true when any item is accepted by any matcher (one matcher per barter condition).
        /// </summary>
        internal static bool TrashContainsTradable<T>(
            IReadOnlyList<T> items,
            IReadOnlyList<Func<T, bool>> conditionMatchers)
        {
            if (items == null || items.Count == 0 || conditionMatchers == null || conditionMatchers.Count == 0)
                return false;

            for (int i = 0; i < items.Count; i++)
            {
                T item = items[i];
                if (item == null) continue;
                for (int c = 0; c < conditionMatchers.Count; c++)
                {
                    Func<T, bool>? matcher = conditionMatchers[c];
                    if (matcher != null && matcher(item))
                        return true;
                }
            }
            return false;
        }

        /// <summary>
        /// uniqueIds of trash items that are new since the pre-delivery snapshot, or whose
        /// unit count grew (an exchange reward stacked onto an item already kept in the trash).
        /// </summary>
        internal static HashSet<int> DetectDeliveredUniqueIds(
            IReadOnlyDictionary<int, int> beforeUnits,
            IReadOnlyDictionary<int, int> afterUnits)
        {
            var delivered = new HashSet<int>();
            if (afterUnits == null) return delivered;
            foreach (KeyValuePair<int, int> pair in afterUnits)
            {
                if (pair.Key <= 0) continue;
                if (beforeUnits == null || !beforeUnits.TryGetValue(pair.Key, out int before))
                {
                    delivered.Add(pair.Key);
                }
                else if (pair.Value > before)
                {
                    delivered.Add(pair.Key);
                }
            }
            return delivered;
        }

        /// <summary>
        /// Keeps earlier delivered ids that are still in the trash (e.g. a kept exchange reward
        /// such as smuggler_bay_mod) and adds this delivery's ids.
        /// </summary>
        internal static HashSet<int> MergeDeliveredRecords(
            IEnumerable<int>? previous,
            IEnumerable<int>? trashIdsAfter,
            IEnumerable<int>? newlyDelivered)
        {
            var result = new HashSet<int>();
            if (trashIdsAfter == null) return result;
            var trash = new HashSet<int>(trashIdsAfter);
            if (previous != null)
            {
                foreach (int id in previous)
                    if (id > 0 && trash.Contains(id)) result.Add(id);
            }
            if (newlyDelivered != null)
            {
                foreach (int id in newlyDelivered)
                    if (id > 0 && trash.Contains(id)) result.Add(id);
            }
            return result;
        }

        internal static bool TrashStillHasDelivered(
            IEnumerable<int>? trashIds,
            IReadOnlyCollection<int>? deliveredIds)
        {
            if (trashIds == null || deliveredIds == null || deliveredIds.Count == 0)
                return false;
            var delivered = deliveredIds as HashSet<int> ?? new HashSet<int>(deliveredIds);
            foreach (int id in trashIds)
                if (id > 0 && delivered.Contains(id)) return true;
            return false;
        }

        /// <summary>
        /// Item 3: highlight when unexchanged inputs remain, or when an exchange delivery is still in the trash.
        /// </summary>
        internal static bool ShouldHighlightTrashContents(bool hasTradableInput, bool hasDeliveredReward)
        {
            return hasTradableInput || hasDeliveredReward;
        }

        internal static string SerializeUniqueIds(IEnumerable<int>? ids)
        {
            if (ids == null) return "";
            var sorted = new List<int>();
            foreach (int id in ids)
                if (id > 0 && !sorted.Contains(id)) sorted.Add(id);
            sorted.Sort();
            return string.Join(",", sorted);
        }

        internal static HashSet<int> ParseUniqueIds(string? raw)
        {
            var result = new HashSet<int>();
            if (string.IsNullOrWhiteSpace(raw)) return result;
            foreach (string part in raw!.Split(','))
            {
                if (int.TryParse(part.Trim(), System.Globalization.NumberStyles.Integer,
                        System.Globalization.CultureInfo.InvariantCulture, out int id) && id > 0)
                    result.Add(id);
            }
            return result;
        }

        /// <summary>
        /// How many Accept loops to run for one barter when the daily limit is bypassed.
        /// Caller supplies whether another full set is still present after each accept.
        /// </summary>
        internal static int CountAcceptsWhilePresent(bool bypassDailyLimit, bool canAcceptOnce, Func<bool> stillPresent)
        {
            if (stillPresent == null) return 0;
            if (!bypassDailyLimit)
                return canAcceptOnce && stillPresent() ? 1 : 0;

            int count = 0;
            while (count < MaxAcceptsPerBarter && stillPresent())
                count++;
            return count;
        }
    }
}