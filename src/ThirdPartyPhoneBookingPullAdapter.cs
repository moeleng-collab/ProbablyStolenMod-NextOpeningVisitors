using System;
using HarmonyLib;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Pulls known third-party phone tomorrow day flags forward to today when the
    /// player booked during MORNING (before raising the shutter). Runs as a Prefix on
    /// StoreClientManager.GenerateClient so it executes before that method body and
    /// therefore before ModHook OnGenerateCustomerVeryEarly/Early/VeryLate,
    /// which is where those mods AddClient for the day.
    /// </summary>
    internal static class ThirdPartyPhoneBookingPullAdapter
    {
        private const string LegalMedicineModId = "biondo_legal_medicine";
        private const string IllegalDrugModId = "biondo_illegal_drug";
        private const string ChipSlotModId = "chip_slot_expansion";

        private const string PharmaBuyDayKey = "pharma_mgr_buy_day";
        private const string StampBuyDayKey = "stamp_buy_day";
        private const string DukeDueKey = "duke.due";
        private const string GabrielPhoneDayKey = "gabriel.phoneDay";
        private const string GabrielNextDayKey = "gabriel.nextDay";
        private const string VistaPhoneDayKey = "gabriel.vistaPhoneDay";

        internal static void PullIfNeeded()
        {
            if (!FeatureSettings.IsEnabled(ModFeature.VisitorPriority)) return;
            if (!PlayerStore.HasInstance || PlayerStore.Instance == null) return;
            if (PlayerStore.Instance.storeState != PlayerStore.StoreState.MORNING) return;
            if (StoreStation.Instance == null) return;

            int currentDay = StoreStation.Instance.dayCounter;

            TryPullIntDay(LegalMedicineModId, PharmaBuyDayKey, "Victoria / Pharma Manager", currentDay);
            TryPullIntDay(IllegalDrugModId, StampBuyDayKey, "Stamp Enthusiast", currentDay);
            TryPullChipDay(DukeDueKey, "Star Duke", currentDay);
            TryPullGabrielPhone(currentDay);
            TryPullChipDay(VistaPhoneDayKey, "Vista", currentDay);
        }

        private static void TryPullGabrielPhone(int currentDay)
        {
            if (!TryReadChipDay(GabrielPhoneDayKey, out int phoneDue, out bool phoneAsString))
                return;

            if (!VisitorRules.ShouldPullNextDayBooking(
                    priorityEnabled: true,
                    isMorning: true,
                    currentDay: currentDay,
                    dueDay: phoneDue))
                return;

            bool hasLinked = TryReadChipDay(GabrielNextDayKey, out int linkedNextDay, out bool linkedAsString);
            WriteChipDay(GabrielPhoneDayKey, currentDay, phoneAsString);
            DebugLog.Log(() =>
                "Pulled Gabrielle phoneDay from " + phoneDue + " to " + currentDay + " (same-opening priority).");

            if (hasLinked &&
                VisitorRules.ShouldAlsoPullLinkedNextDay(phoneDue, linkedNextDay, currentDay))
            {
                WriteChipDay(GabrielNextDayKey, currentDay, linkedAsString);
                DebugLog.Log(() =>
                    "Also pulled Gabrielle nextDay from " + linkedNextDay + " to " + currentDay +
                    " (matched phone booking).");
            }
            else if (hasLinked && linkedNextDay > 0)
            {
                DebugLog.Log(() =>
                    "Left Gabrielle nextDay=" + linkedNextDay +
                    " unchanged (not the same phone tomorrow booking).");
            }
        }

        private static void TryPullIntDay(string modId, string key, string label, int currentDay)
        {
            if (!TryReadIntDay(modId, key, out int dueDay)) return;
            if (!VisitorRules.ShouldPullNextDayBooking(true, true, currentDay, dueDay)) return;

            try
            {
                ModHelper.SetModDataInt(modId, key, currentDay);
                DebugLog.Log(() =>
                    "Pulled " + label + " " + modId + "/" + key + " from " + dueDay +
                    " to " + currentDay + " (same-opening priority).");
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not pull " + label + " booking day; leaving third-party schedule unchanged. " +
                    exception.Message);
            }
        }

        private static void TryPullChipDay(string key, string label, int currentDay)
        {
            if (!TryReadChipDay(key, out int dueDay, out bool asString)) return;
            if (!VisitorRules.ShouldPullNextDayBooking(true, true, currentDay, dueDay)) return;

            try
            {
                WriteChipDay(key, currentDay, asString);
                DebugLog.Log(() =>
                    "Pulled " + label + " " + ChipSlotModId + "/" + key + " from " + dueDay +
                    " to " + currentDay + " (same-opening priority).");
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not pull " + label + " booking day; leaving third-party schedule unchanged. " +
                    exception.Message);
            }
        }

        private static bool TryReadIntDay(string modId, string key, out int dueDay)
        {
            dueDay = 0;
            try
            {
                if (!ModHelper.HasModData(modId, key)) return false;
                dueDay = ModHelper.GetModDataInt(modId, key, 0);
                return true;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not read " + modId + "/" + key + " for same-opening pull. " + exception.Message);
                return false;
            }
        }

        /// <summary>
        /// ChipSlotExpansion stores some day flags as strings (e.g. duke.due "0") and may
        /// store others as ints. Prefer string when it parses; otherwise fall back to int.
        /// </summary>
        private static bool TryReadChipDay(string key, out int dueDay, out bool asString)
        {
            dueDay = 0;
            asString = true;
            try
            {
                if (!ModHelper.HasModData(ChipSlotModId, key)) return false;

                string raw = ModHelper.GetModData(ChipSlotModId, key, "") ?? "";
                if (!string.IsNullOrWhiteSpace(raw) && int.TryParse(raw.Trim(), out dueDay))
                {
                    asString = true;
                    if (dueDay == 0) return false;
                    return true;
                }

                dueDay = ModHelper.GetModDataInt(ChipSlotModId, key, 0);
                asString = false;
                if (dueDay == 0) return false;
                return true;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not read " + ChipSlotModId + "/" + key + " for same-opening pull. " +
                    exception.Message);
                return false;
            }
        }

        private static void WriteChipDay(string key, int day, bool asString)
        {
            if (asString)
                ModHelper.SetModData(ChipSlotModId, key, day.ToString());
            else
                ModHelper.SetModDataInt(ChipSlotModId, key, day);
        }
    }

    [HarmonyPatch(typeof(StoreClientManager), nameof(StoreClientManager.GenerateClient))]
    internal static class ThirdPartyPhoneBookingPullPatch
    {
        private static void Prefix()
        {
            try
            {
                ThirdPartyPhoneBookingPullAdapter.PullIfNeeded();
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not pull third-party phone bookings for same-opening priority; vanilla/third-party scheduling continues. " +
                    exception.Message);
            }
        }
    }
}
