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
        /// Extra appointment IDs discovered from official Supplier phone contacts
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
