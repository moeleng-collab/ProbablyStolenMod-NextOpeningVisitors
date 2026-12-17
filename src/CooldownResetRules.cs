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

        // Gabrielle (珈百莉, ChipSlotExpansion / 珈百莉的工坊) is neither a Supplier nor
        // aliased, so she is the only extra contact accepted by name. Her cooldown still
        // lives in the vanilla phoneState/currentCooldown fields.
        internal const long GabriellePhoneNumber = 81625L;
        internal const string GabrielleDialogFuncId = "chip_slot_expansion.gabrielle_phone";

        internal static bool IsResetTarget(bool isSupplier, int validAliasCount)
        {
            return isSupplier || validAliasCount > 0;
        }

        /// <summary>
        /// Gabrielle is recognized by her dialog id. The phone number is only a fallback
        /// when the dialog id is missing, so another contact reusing 81625 is not included.
        /// </summary>
        internal static bool IsGabrielleContact(long number, string? dialogFuncId)
        {
            if (!string.IsNullOrWhiteSpace(dialogFuncId))
            {
                return string.Equals(dialogFuncId!.Trim(), GabrielleDialogFuncId, StringComparison.Ordinal);
            }
            return number == GabriellePhoneNumber;
        }

        /// <summary>
        /// Gabrielle keeps her booked visit day in chip_slot_expansion/gabriel.phoneDay.
        /// Her mod treats the booking as pending while that value parses to a day above 0,
        /// and writes "0" once the booked visit has happened.
        /// </summary>
        internal static bool IsGabrielleBookingPending(string? phoneDay)
        {
            return phoneDay != null &&
                int.TryParse(phoneDay.Trim(), out int day) &&
                day > 0;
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
            return ResetCooldowns(contacts, futureAppointments, isCoolingDown, isMerchant, getAliases, reset,
                getDialogFuncId: null, gabrielleBookingPending: false, trace: null);
        }

        /// <param name="getDialogFuncId">Dialog id reader used to recognize Gabrielle; null disables the Gabrielle exception.</param>
        /// <param name="gabrielleBookingPending">True when Gabrielle has a booked visit (gabriel.phoneDay &gt; 0).</param>
        /// <param name="trace">Optional diagnostic sink; the caller routes it through the debug-log switch.</param>
        internal static CooldownResetResult ResetCooldowns<T>(
            IReadOnlyDictionary<long, T> contacts,
            IList<string> futureAppointments,
            Func<T, bool> isCoolingDown,
            Func<T, bool> isMerchant,
            Func<T, IEnumerable<string>?> getAliases,
            Action<T> reset,
            Func<T, string?>? getDialogFuncId,
            bool gabrielleBookingPending,
            Action<string>? trace)
        {
            if (contacts == null) throw new ArgumentNullException(nameof(contacts));
            if (futureAppointments == null) throw new ArgumentNullException(nameof(futureAppointments));
            if (isCoolingDown == null) throw new ArgumentNullException(nameof(isCoolingDown));
            if (isMerchant == null) throw new ArgumentNullException(nameof(isMerchant));
            if (getAliases == null) throw new ArgumentNullException(nameof(getAliases));
            if (reset == null) throw new ArgumentNullException(nameof(reset));

            int resetCount = 0;
            int skippedCount = 0;
            bool gabrielleSeen = false;
            foreach (KeyValuePair<long, T> entry in contacts)
            {
                T contact = entry.Value;
                IEnumerable<string>? aliases = getAliases(contact);
                int aliasCount = CountValidAliases(aliases);
                bool supplier = isMerchant(contact);
                bool gabrielle = getDialogFuncId != null &&
                    IsGabrielleContact(entry.Key, getDialogFuncId(contact));
                if (gabrielle) gabrielleSeen = true;
                if (!IsResetTarget(supplier, aliasCount) && !gabrielle)
                {
                    if (gabrielle == false && entry.Key == GabriellePhoneNumber)
                    {
                        trace?.Invoke("Cooldown reset: number " + entry.Key +
                            " is not treated as Gabrielle (dialogFuncId='" +
                            (getDialogFuncId == null ? "<none>" : getDialogFuncId(contact)) + "').");
                    }
                    continue;
                }

                bool pending = HasPendingAppointment(entry.Key, futureAppointments, aliases);
                bool unverified = futureAppointments.Count > 0 &&
                    HasUnknownAppointmentMapping(entry.Key, aliases);
                if (gabrielle)
                {
                    // Her booking is stored in her own mod data, never in the future queue,
                    // so the unknown-mapping guard does not apply to her. A real booking
                    // keeps the same protection other pending contacts get.
                    // A booked visit is stored in gabriel.phoneDay and is not cancelled by
                    // clearing the phone cooldown. Her cooldown starts when she is booked and
                    // lasts 3 days, so skipping while phoneDay > 0 would leave the reported
                    // cooldown uncleared until after the visit. Clear it and leave the booking.
                    bool queuePending = pending;
                    unverified = false;
                    trace?.Invoke("Cooldown reset: Gabrielle number=" + entry.Key +
                        " supplier=" + supplier + " aliases=" + aliasCount +
                        " cooling=" + isCoolingDown(contact) +
                        " bookingPending=" + gabrielleBookingPending +
                        " queuePending=" + queuePending +
                        " futureQueue=" + futureAppointments.Count + ".");
                }
                if (pending || unverified)
                {
                    skippedCount++;
                    if (gabrielle) trace?.Invoke("Cooldown reset: Gabrielle skipped by future-queue pending; booking kept.");
                    continue;
                }
                if (!isCoolingDown(contact))
                {
                    if (gabrielle) trace?.Invoke("Cooldown reset: Gabrielle not cooling down; unchanged.");
                    continue;
                }
                reset(contact);
                resetCount++;
                if (gabrielle) trace?.Invoke("Cooldown reset: Gabrielle cooldown cleared; aliases and gabriel.phoneDay not modified.");
            }
            if (getDialogFuncId != null && !gabrielleSeen)
            {
                trace?.Invoke("Cooldown reset: Gabrielle phone contact not found in PhoneClientDict.");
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
