using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class VisitorRules
    {
        internal const int NextOpeningDelay = 1;

        /// <summary>
        /// Vanilla phone-order IDs that were always expedited. Kept as a baseline
        /// so behavior stays correct before PhoneClientDict is available.
        /// </summary>
        private static readonly HashSet<string> BuiltInExpeditedClientIds = new HashSet<string>(StringComparer.Ordinal)
        {
            "courrierRedImp",
            "courrierRedImpFree",
            "courrierChem",
            "courrierChemFree",
            "courrierMining",
            "courrierMiningFree",
            "courrierPharma",
            "courrierPharmaFree",
            "wanted4Normal"
        };

        /// <summary>
        /// Phone-booked visit IDs from known third-party mods that register a
        /// StorePhoneClient but never publish alias and never call QueueFuturClient.
        /// They schedule via private day flags and AddClient during GenerateClient,
        /// which runs before HandleFutureClientQueue Postfix, so listing them here
        /// still lets prioritization move them to the front of that morning's stack.
        /// Same-opening arrival also needs their private next-day flags pulled in a
        /// GenerateClient Prefix when called during MORNING (see
        /// ThirdPartyPhoneBookingPullAdapter). Delay normalization on the future
        /// queue does not apply (they are not in that queue).
        /// </summary>
        private static readonly HashSet<string> ThirdPartyPhoneVisitIds = new HashSet<string>(StringComparer.Ordinal)
        {
            // Legal Medicine Expansion — Victoria / Pharma Manager phone wholesale
            "biondo_lm_pharma_mgr_buyer",
            // Illegal Drug Expansion — Stamp Enthusiast phone buy
            "biondo_id_stamp_buyer",
            // Gabrielle's Workshop — phone in-person visit and courier delivery
            "chip_slot_expansion.gabriel",
            "chip_slot_expansion.gabriel_delivery"
        };

        /// <summary>
        /// Extra appointment IDs discovered from official phone contacts
        /// (their <c>alias</c> lists). Cleared/replaced per queue-processing pass.
        /// </summary>
        private static HashSet<string> _extraExpeditedIds =
            new HashSet<string>(StringComparer.Ordinal);

        internal static void SetExtraExpeditedIds(IEnumerable<string>? aliases)
        {
            _extraExpeditedIds = new HashSet<string>(StringComparer.Ordinal);
            if (aliases == null) return;
            foreach (string alias in aliases)
            {
                if (!string.IsNullOrWhiteSpace(alias))
                    _extraExpeditedIds.Add(alias);
            }
        }

        internal static void ClearExtraExpeditedIds()
        {
            _extraExpeditedIds = new HashSet<string>(StringComparer.Ordinal);
        }

        internal static bool IsExpedited(string? identifier)
        {
            if (identifier == null) return false;
            if (BuiltInExpeditedClientIds.Contains(identifier)) return true;
            if (ThirdPartyPhoneVisitIds.Contains(identifier)) return true;
            return _extraExpeditedIds.Contains(identifier);
        }

        /// <summary>
        /// Map free-sample / first-contact variants onto the paid appointment key
        /// so duplicates collapse. Supports vanilla <c>*Free</c> and common mod
        /// <c>*_free</c> suffixes when the paid id is also expedited.
        /// </summary>
        internal static string? GetAppointmentKey(string? identifier)
        {
            if (!IsExpedited(identifier) || identifier == null) return null;

            switch (identifier)
            {
                case "courrierRedImpFree": return "courrierRedImp";
                case "courrierChemFree": return "courrierChem";
                case "courrierMiningFree": return "courrierMining";
                case "courrierPharmaFree": return "courrierPharma";
            }

            if (identifier.EndsWith("_free", StringComparison.Ordinal))
            {
                string paid = identifier.Substring(0, identifier.Length - 5);
                if (paid.Length > 0 && IsExpedited(paid))
                    return paid;
            }
            else if (identifier.EndsWith("Free", StringComparison.Ordinal) &&
                     !identifier.EndsWith("_free", StringComparison.Ordinal))
            {
                string paid = identifier.Substring(0, identifier.Length - 4);
                if (paid.Length > 0 && IsExpedited(paid))
                    return paid;
            }

            return identifier;
        }

        internal static int RemoveDuplicateAppointments(IList<string> identifiers, IList<int> delays)
        {
            if (identifiers == null) throw new ArgumentNullException(nameof(identifiers));
            if (delays == null) throw new ArgumentNullException(nameof(delays));
            if (identifiers.Count != delays.Count)
                throw new ArgumentException("Future client identifiers and delays must have equal lengths.");

            var seen = new HashSet<string>(StringComparer.Ordinal);
            int removed = 0;
            for (int i = 0; i < identifiers.Count; i++)
            {
                string? appointmentKey = GetAppointmentKey(identifiers[i]);
                if (appointmentKey == null || seen.Add(appointmentKey)) continue;
                identifiers.RemoveAt(i);
                delays.RemoveAt(i);
                removed++;
                i--;
            }
            return removed;
        }

        internal static int NormalizeDelays(IList<string> identifiers, IList<int> delays)
        {
            if (identifiers == null) throw new ArgumentNullException(nameof(identifiers));
            if (delays == null) throw new ArgumentNullException(nameof(delays));
            if (identifiers.Count != delays.Count)
                throw new ArgumentException("Future client identifiers and delays must have equal lengths.");

            int changed = 0;
            for (int i = 0; i < identifiers.Count; i++)
            {
                if (!IsExpedited(identifiers[i]) || delays[i] == NextOpeningDelay) continue;
                delays[i] = NextOpeningDelay;
                changed++;
            }
            return changed;
        }


        /// <summary>
        /// Third-party phone bookings that store a private "tomorrow" day flag.
        /// When the player calls before raising the shutter (MORNING), pull a booking
        /// whose due day is exactly tomorrow so the visitor joins this opening.
        /// Bookings further out, already-due days, and non-morning calls are left alone.
        /// </summary>
        internal static bool ShouldPullNextDayBooking(
            bool priorityEnabled,
            bool isMorning,
            int currentDay,
            int dueDay)
        {
            if (!priorityEnabled || !isMorning) return false;
            if (dueDay <= 0) return false;
            return dueDay == currentDay + 1;
        }

        /// <summary>
        /// Gabrielle's Workshop also writes <c>gabriel.nextDay</c> for some phone bookings,
        /// but that key is shared with non-phone scheduled visits. Only advance it when it
        /// still equals the phone booking's tomorrow value.
        /// </summary>
        internal static bool ShouldAlsoPullLinkedNextDay(
            int phoneDayDue,
            int linkedNextDay,
            int currentDay)
        {
            if (phoneDayDue <= 0 || linkedNextDay <= 0) return false;
            return phoneDayDue == currentDay + 1 && linkedNextDay == phoneDayDue;
        }

        internal static int Prioritize<T>(List<T> queue, Func<T, string?> getIdentifier)
        {
            if (queue == null) throw new ArgumentNullException(nameof(queue));
            if (getIdentifier == null) throw new ArgumentNullException(nameof(getIdentifier));

            List<T> expedited = queue.FindAll(item => IsExpedited(getIdentifier(item)));
            if (expedited.Count == 0) return 0;

            queue.RemoveAll(item => IsExpedited(getIdentifier(item)));
            queue.InsertRange(0, expedited);
            return expedited.Count;
        }
    }
}
