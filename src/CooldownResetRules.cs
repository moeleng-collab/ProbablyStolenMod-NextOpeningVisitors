using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal readonly struct CooldownResetResult
    {
        internal CooldownResetResult(int resetCount, int skippedCount)
        {
            ResetCount = resetCount;
            SkippedCount = skippedCount;
        }

        internal int ResetCount { get; }
        internal int SkippedCount { get; }
    }

    internal static class CooldownResetRules
    {
        // Only the original IDs need a fallback map. Target discovery itself is
        // dynamic: any Supplier or any contact with a non-empty alias is eligible.
        private static readonly IReadOnlyDictionary<long, string[]> LegacyAppointmentIds =
            new Dictionary<long, string[]>
            {
                { StorePhoneClient.RED_IMP_REP_NUMBER, new[] { "courrierRedImp", "courrierRedImpFree" } },
                { StorePhoneClient.MINING_NUMBER, new[] { "courrierMining", "courrierMiningFree" } },
                { StorePhoneClient.PHARMA_NUMBER, new[] { "courrierPharma", "courrierPharmaFree" } },
                { StorePhoneClient.CHEM_NUMBER, new[] { "courrierChem", "courrierChemFree" } },
                { StorePhoneClient.REV_MERCHANT_NUMBER, new[] { "wanted4Normal" } }
            };

        internal static bool IsResetTarget(bool isSupplier, int validAliasCount)
        {
            return isSupplier || validAliasCount > 0;
        }

        internal static bool HasUnknownAppointmentMapping(long number, IEnumerable<string>? aliases)
        {
            return !LegacyAppointmentIds.ContainsKey(number) && CountValidAliases(aliases) == 0;
        }

        internal static bool HasPendingAppointment(
            long number,
            IList<string> futureAppointments,
            IEnumerable<string>? aliases)
        {
            if (futureAppointments == null) throw new ArgumentNullException(nameof(futureAppointments));

            var identifiers = new HashSet<string>(StringComparer.Ordinal);
            if (LegacyAppointmentIds.TryGetValue(number, out string[]? legacy))
            {
                foreach (string identifier in legacy) identifiers.Add(identifier);
            }
            if (aliases != null)
            {
                foreach (string identifier in aliases)
                {
                    if (!string.IsNullOrWhiteSpace(identifier)) identifiers.Add(identifier);
                }
            }

            foreach (string appointment in futureAppointments)
            {
                if (identifiers.Contains(appointment)) return true;
            }
            return false;
        }

        internal static CooldownResetResult ResetCooldowns<T>(
            IReadOnlyDictionary<long, T> contacts,
            IList<string> futureAppointments,
            Func<T, bool> isCoolingDown,
            Func<T, bool> isMerchant,
            Func<T, IEnumerable<string>?> getAliases,
            Action<T> reset)
        {
            if (contacts == null) throw new ArgumentNullException(nameof(contacts));
            if (futureAppointments == null) throw new ArgumentNullException(nameof(futureAppointments));
            if (isCoolingDown == null) throw new ArgumentNullException(nameof(isCoolingDown));
            if (isMerchant == null) throw new ArgumentNullException(nameof(isMerchant));
            if (getAliases == null) throw new ArgumentNullException(nameof(getAliases));
            if (reset == null) throw new ArgumentNullException(nameof(reset));

            int resetCount = 0;
            int skippedCount = 0;
            foreach (KeyValuePair<long, T> entry in contacts)
            {
                T contact = entry.Value;
                IEnumerable<string>? aliases = getAliases(contact);
                if (!IsResetTarget(isMerchant(contact), CountValidAliases(aliases))) continue;

                bool pending = HasPendingAppointment(entry.Key, futureAppointments, aliases);
                bool unverified = futureAppointments.Count > 0 &&
                    HasUnknownAppointmentMapping(entry.Key, aliases);
                if (pending || unverified)
                {
                    skippedCount++;
                    continue;
                }
                if (!isCoolingDown(contact)) continue;
                reset(contact);
                resetCount++;
            }
            return new CooldownResetResult(resetCount, skippedCount);
        }

        private static int CountValidAliases(IEnumerable<string>? aliases)
        {
            if (aliases == null) return 0;
            int count = 0;
            foreach (string identifier in aliases)
            {
                if (!string.IsNullOrWhiteSpace(identifier)) count++;
            }
            return count;
        }
    }
}
