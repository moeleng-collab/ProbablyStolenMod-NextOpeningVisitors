using System;
using System.Collections.Generic;
using NextOpeningVisitors;
using NextOpeningVisitors.Tests;

internal static class RulesTests
{
    private static int _assertions;

    private static void Main()
    {
        TestAllSupportedVisitors();
        TestThirdPartySameOpeningPullRules();
        TestUnrelatedVisitorsUntouched();
        TestBeforeOpeningAndAfterClosingBothUseNextOpening();
        TestStablePriorityOrder();
        TestEmptyQueue();
        TestMismatchedQueuesRejected();
        TestCooldownReset();
        TestPhoneDialogueText();
        TestInvestigationThresholds();
        TestTradeFactionsAndCrimeTypes();
        TestTradePerksAndReadOnlyCases();
        TestNightFixerAndDecay();
        TestNightPerkOrderAndCap();
        CrimeForecastCompatRulesTests.Run(Assert);
        TestAutomaticOfferDailyRules();
        TestAutomaticOfferPersistence();
        TestAutomaticAcceptanceRules();
        TestForecastLocalization();
        TestDemandHighlightRules();
        DemandHighlightShapeTests.Run(Assert);
        TestAppraisalAssistantRules();
        TestFeatureSettingsState();
        TestAmmoManufacturingToggle();
        TestGlobalFeatureSettings();
        BackpackUpgradeRulesTests.Run(Assert);
        DropperMeasurementRulesTests.Run(Assert);
        PrinterChipConfigRulesTests.Run(Assert);
        SelectiveAdsorbentRulesTests.Run(Assert);
        PitcherFilterSwapRulesTests.Run(Assert);
        LargeChemJarRulesTests.Run(Assert);
        LockedCrateAutoUnlockRulesTests.Run(Assert);
        CommissaryNightAccessRulesTests.Run(Assert);
        UndergroundExchangeRulesTests.Run(Assert);
        MakeshiftReactorRulesTests.Run(Assert);
        NutrifruitNudkaRulesTests.Run(Assert);
        ChemicalReactionSpeedRulesTests.Run(Assert);
        JacksonWednesdayExpansionRulesTests.Run(Assert);
        SeedGeneEditorRulesTests.Run(Assert);
        CompactorFullPackAutoMoveRulesTests.Run(Assert);
        AdvancedChemistRulesTests.Run(Assert);
        ChemistryGuideTextRulesTests.Run(Assert);
        ChemistryGuideLayoutRulesTests.Run(Assert);
        DebugLogRulesTests.Run(Assert);
        OneClickStockingRulesTests.Run(Assert);
        LockForSaleRulesTests.Run(Assert);
        TestAssistantLocalization();
        TestNightOwlRulesAndLocalization();
        AmmoItemRulesTests.Run(Assert);
        Console.WriteLine($"PASS: {_assertions} assertions; visitor, forecast, automatic offer, highlighting, appraisal, night owl, ammo, stocking, dropper, profit and localization rules verified.");
    }

    private static void TestNightOwlRulesAndLocalization()
    {
        Assert(NightOwlRules.PerkCost == 2, "Night Owl costs two perk points");
        Assert(NightOwlRules.PerkId == "nextopeningvisitors_night_owl", "Night Owl has a stable mod-prefixed ID");
        Assert(!NightOwlRules.HasVisitedToday("mod.place", 0, 8, 8), "A new location is not marked visited on day zero/default state");
        Assert(NightOwlRules.HasVisitedToday("mod.place", 1, 8, 8), "A location visited on the current day is blocked");
        Assert(!NightOwlRules.HasVisitedToday("mod.place", 1, 7, 8), "The previous night's visit does not block a new night");
        Assert(!NightOwlRules.HasVisitedToday("", 1, 8, 8), "An empty location ID is never treated as a valid visited location");
        Assert(NightOwlRules.CanVisit(false, "mod.place", 1, 8, 8), "Without Night Owl the added per-location restriction does not apply");
        Assert(!NightOwlRules.CanVisit(true, "mod.place", 1, 8, 8), "Night Owl blocks a repeated location");
        Assert(NightOwlRules.CanVisit(true, "mod.other", 1, 7, 8), "Night Owl permits a different or not-yet-visited location");

        var locations = new List<string> { "other_mod.alpha", "other_mod.beta", "other_mod.gamma" };
        var visits = new Dictionary<string, int> { ["other_mod.alpha"] = 1, ["other_mod.beta"] = 0, ["other_mod.gamma"] = 2 };
        var days = new Dictionary<string, int> { ["other_mod.alpha"] = 8, ["other_mod.beta"] = 0, ["other_mod.gamma"] = 7 };
        Func<string, string> id = value => value;
        Func<string, int> visitCount = value => visits[value];
        Func<string, int> lastDay = value => days[value];
        Assert(NightOwlRules.HasUnvisited(locations, id, visitCount, lastDay, 8),
            "Dynamically supplied third-party location IDs are supported");
        visits["other_mod.beta"] = 1;
        days["other_mod.beta"] = 8;
        days["other_mod.gamma"] = 8;
        Assert(!NightOwlRules.HasUnvisited(locations, id, visitCount, lastDay, 8),
            "No outing remains after every discovered location was visited that night");
        Assert(NightOwlRules.HasUnvisited(locations, id, visitCount, lastDay, 9),
            "Every location becomes available on the following night");
        Assert(!NightOwlRules.HasUnvisited(new List<string> { "" }, id, value => 0, value => 0, 9),
            "Invalid empty third-party IDs do not unlock the door");
        Assert(!NightOwlRules.HasUnvisited<string>(null!, id, visitCount, lastDay, 9),
            "A missing dynamic location list fails closed");

        string[] locales = { "en", "zh", "ja", "de", "ru", "fr", "es", "pl", "ptBR", "ko", "it" };
        foreach (string locale in locales)
        {
            Assert(!string.IsNullOrWhiteSpace(NightOwlLocalization.Name(locale)), $"Night Owl name localized for {locale}");
            Assert(!string.IsNullOrWhiteSpace(NightOwlLocalization.Description(locale)), $"Night Owl description localized for {locale}");
            Assert(!string.IsNullOrWhiteSpace(NightOwlLocalization.RepeatVisit(locale)), $"Repeat-visit notice localized for {locale}");
            Assert(!string.IsNullOrWhiteSpace(NightOwlLocalization.AllLocationsVisited(locale)), $"All-visited notice localized for {locale}");
        }
        Assert(NightOwlLocalization.Name("zh") == "夜猫子", "Chinese perk name is exact");
        Assert(NightOwlLocalization.Name("nl") == NightOwlLocalization.Name("en"), "Unsupported locales use English");
    }

    private static void TestAllSupportedVisitors()
    {
        string[] ids = { "courrierRedImp", "courrierRedImpFree", "courrierChem", "courrierChemFree", "courrierMining", "courrierMiningFree", "courrierPharma", "courrierPharmaFree", "wanted4Normal" };
        foreach (string id in ids) Assert(VisitorRules.IsExpedited(id), $"target: {id}");
        Assert(!VisitorRules.IsExpedited("wanted4"), "story variant is not Odin's phone order");
        Assert(!VisitorRules.IsExpedited(null), "null is ignored");

        VisitorRules.SetExtraExpeditedIds(new[] { "fo_courier_beverage", "fo_courier_beverage_free" });
        try
        {
            Assert(VisitorRules.IsExpedited("fo_courier_beverage"), "Supplier alias from another mod is expedited");
            Assert(VisitorRules.IsExpedited("fo_courier_beverage_free"), "Free-sample alias from another mod is expedited");
            Assert(VisitorRules.GetAppointmentKey("fo_courier_beverage_free") == "fo_courier_beverage",
                "Mod free-sample IDs ending in _free map to the paid courier id");
            var modIds = new List<string> { "ordinary", "fo_courier_beverage", "fo_courier_beverage_free" };
            var modDays = new List<int> { 3, 4, 2 };
            Assert(VisitorRules.RemoveDuplicateAppointments(modIds, modDays) == 1,
                "Paid and free beverage courier appointments collapse");
            Assert(modIds.Count == 2 && modIds.Contains("fo_courier_beverage") && !modIds.Contains("fo_courier_beverage_free"),
                "Free beverage courier duplicate removed");
            Assert(VisitorRules.NormalizeDelays(modIds, modDays) >= 1,
                "Third-party supplier delay normalizes to next opening");
        }
        finally
        {
            VisitorRules.ClearExtraExpeditedIds();
        }
        Assert(!VisitorRules.IsExpedited("fo_courier_beverage"), "Extra expedited IDs do not leak after clear");

        // Third-party phone visits that never publish alias / never use QueueFuturClient
        Assert(VisitorRules.IsExpedited("biondo_lm_pharma_mgr_buyer"), "Legal Medicine phone buyer is expedited");
        Assert(VisitorRules.IsExpedited("biondo_id_stamp_buyer"), "Illegal Drug stamp phone buyer is expedited");
        Assert(VisitorRules.IsExpedited("chip_slot_expansion.gabriel"), "Gabrielle phone visit is expedited");
        Assert(VisitorRules.IsExpedited("chip_slot_expansion.gabriel_delivery"), "Gabrielle phone delivery is expedited");
        // Non-Supplier aliases (Vista / Duke style) still work through SetExtraExpeditedIds
        VisitorRules.SetExtraExpeditedIds(new[] { "chip_slot_expansion.upper_adult_vip", "chip_slot_expansion.duke_delivery" });
        try
        {
            Assert(VisitorRules.IsExpedited("chip_slot_expansion.upper_adult_vip"), "Vista phone alias is expedited when discovered");
            Assert(VisitorRules.IsExpedited("chip_slot_expansion.duke_delivery"), "Duke phone alias is expedited when discovered");
            var vistaQueue = new List<string> { "ordinary", "chip_slot_expansion.upper_adult_vip", "tourist" };
            Assert(VisitorRules.Prioritize(vistaQueue, value => value) == 1, "Vista phone visit is prioritized");
            Assert(vistaQueue[0] == "chip_slot_expansion.upper_adult_vip", "Vista moves to front");
        }
        finally
        {
            VisitorRules.ClearExtraExpeditedIds();
        }
    }


    private static void TestThirdPartySameOpeningPullRules()
    {
        const int day = 70;

        Assert(VisitorRules.ShouldPullNextDayBooking(true, true, day, day + 1),
            "morning + due tomorrow pulls");
        Assert(!VisitorRules.ShouldPullNextDayBooking(true, false, day, day + 1),
            "not morning does not pull");
        Assert(!VisitorRules.ShouldPullNextDayBooking(true, true, day, day),
            "already due today does not pull");
        Assert(!VisitorRules.ShouldPullNextDayBooking(false, true, day, day + 1),
            "disabled priority toggle does not pull");
        Assert(!VisitorRules.ShouldPullNextDayBooking(true, true, day, day + 2),
            "booking further out does not pull");
        Assert(!VisitorRules.ShouldPullNextDayBooking(true, true, day, 0),
            "zero/none due does not pull");
        Assert(!VisitorRules.ShouldPullNextDayBooking(true, true, day, -1),
            "negative due does not pull");

        Assert(VisitorRules.ShouldAlsoPullLinkedNextDay(day + 1, day + 1, day),
            "linked nextDay matching phone tomorrow is pulled");
        Assert(!VisitorRules.ShouldAlsoPullLinkedNextDay(day + 1, day + 3, day),
            "linked nextDay further out is left alone");
        Assert(!VisitorRules.ShouldAlsoPullLinkedNextDay(day + 1, 0, day),
            "missing linked nextDay is left alone");
    }

    private static void TestUnrelatedVisitorsUntouched()
    {
        string[] ids = { "landlord", "ordinary", "story" };
        int[] days = { 2, 0, 4 };
        int changed = VisitorRules.NormalizeDelays(ids, days);
        Assert(changed == 0, "unrelated schedules unchanged count");
        Assert(days[0] == 2 && days[1] == 0 && days[2] == 4, "unrelated schedules unchanged values");
    }

    private static void TestBeforeOpeningAndAfterClosingBothUseNextOpening()
    {
        string[] ids = { "courrierRedImp", "courrierMining", "wanted4Normal", "ordinary" };
        int[] days = { 3, 2, 2, 5 };
        int changed = VisitorRules.NormalizeDelays(ids, days);
        Assert(changed == 3, "three target schedules normalized");
        for (int i = 0; i < 3; i++)
        {
            days[i]--;
            Assert(days[i] == 0, $"arrives when opening handles queue: {ids[i]}");
        }
        Assert(days[3] == 5, "other visitor keeps original delay");
        Assert(VisitorRules.NormalizeDelays(ids, new[] { 1, 1, 1, 5 }) == 0, "already normalized is idempotent");
    }

    private static void TestStablePriorityOrder()
    {
        var queue = new List<string> { "ordinaryA", "courrierRedImp", "ordinaryB", "wanted4Normal", "courrierChem" };
        int count = VisitorRules.Prioritize(queue, value => value);
        Assert(count == 3, "three visitors prioritized");
        Assert(string.Join(",", queue) == "courrierRedImp,wanted4Normal,courrierChem,ordinaryA,ordinaryB", "stable target and non-target order");
        VisitorRules.Prioritize(queue, value => value);
        Assert(string.Join(",", queue) == "courrierRedImp,wanted4Normal,courrierChem,ordinaryA,ordinaryB", "priority is idempotent");
    }

    private static void TestEmptyQueue()
    {
        var queue = new List<string>();
        Assert(VisitorRules.Prioritize(queue, value => value) == 0, "empty queue ignored");
    }

    private static void TestMismatchedQueuesRejected()
    {
        bool threw = false;
        try { VisitorRules.NormalizeDelays(new[] { "courrierRedImp" }, Array.Empty<int>()); }
        catch (ArgumentException) { threw = true; }
        Assert(threw, "mismatched parallel queues rejected");
    }

    private static void TestCooldownReset()
    {
        var contacts = new Dictionary<long, FakeContact>
        {
            { StorePhoneClient.RED_IMP_REP_NUMBER, new FakeContact { Merchant = true, CoolingDown = true } },
            { StorePhoneClient.MINING_NUMBER, new FakeContact { Merchant = true, CoolingDown = false } },
            { StorePhoneClient.REV_MERCHANT_NUMBER, new FakeContact { Aliases = new[] { "wanted4Normal" }, CoolingDown = true } },
            { StorePhoneClient.WILD_CLIENT_NUMBER, new FakeContact { CoolingDown = true } }
        };
        var pending = new List<string> { "courrierRedImp" };
        CooldownResetResult result = CooldownResetRules.ResetCooldowns(
            contacts,
            pending,
            contact => contact.CoolingDown,
            contact => contact.Merchant,
            contact => contact.Aliases,
            contact => { contact.CoolingDown = false; contact.ResetCount++; });
        Assert(result.ResetCount == 1 && result.SkippedCount == 1, "pending supplier skipped while Odin resets");
        Assert(contacts[StorePhoneClient.RED_IMP_REP_NUMBER].CoolingDown, "pending supplier keeps cooldown");
        Assert(contacts[StorePhoneClient.RED_IMP_REP_NUMBER].ResetCount == 0, "pending supplier is not reset");
        Assert(!contacts[StorePhoneClient.REV_MERCHANT_NUMBER].CoolingDown, "Odin without pending appointment resets");
        Assert(contacts[StorePhoneClient.MINING_NUMBER].ResetCount == 0, "ready supplier untouched");
        Assert(contacts[StorePhoneClient.WILD_CLIENT_NUMBER].CoolingDown, "unrelated contact untouched");
        Assert(CooldownResetRules.HasPendingAppointment(
            StorePhoneClient.RED_IMP_REP_NUMBER, pending, Array.Empty<string>()), "regular supplier appointment detected");
        Assert(!CooldownResetRules.HasPendingAppointment(
            StorePhoneClient.MINING_NUMBER, pending, Array.Empty<string>()), "other supplier has no pending appointment");

        pending[0] = "courrierRedImpFree";
        Assert(CooldownResetRules.HasPendingAppointment(
            StorePhoneClient.RED_IMP_REP_NUMBER, pending, Array.Empty<string>()), "intro appointment belongs to same supplier");
        pending.Clear();
        result = CooldownResetRules.ResetCooldowns(
            contacts, pending, contact => contact.CoolingDown, contact => contact.Merchant,
            contact => contact.Aliases, contact => { contact.CoolingDown = false; contact.ResetCount++; });
        Assert(result.ResetCount == 1 && result.SkippedCount == 0, "supplier resets after appointment is gone");
        result = CooldownResetRules.ResetCooldowns(
            contacts, pending, contact => contact.CoolingDown, contact => contact.Merchant,
            contact => contact.Aliases, contact => contact.ResetCount++);
        Assert(result.ResetCount == 0, "second reset is idempotent for targets");
        Assert(CooldownResetRules.IsResetTarget(true, 0), "any Supplier is a reset target without a hardcoded number");
        Assert(CooldownResetRules.IsResetTarget(false, 1), "an alias-only third-party merchant is a reset target");
        Assert(!CooldownResetRules.IsResetTarget(false, 0), "Wild and other non-merchants are not reset targets");

        const long aliasMerchant = 9001L;
        const long supplierWithoutAlias = 9002L;
        const long nonMerchant = 9003L;
        var thirdParty = new Dictionary<long, FakeContact>
        {
            { aliasMerchant, new FakeContact { Aliases = new[] { "modMerchantFree" }, CoolingDown = true } },
            { supplierWithoutAlias, new FakeContact { Merchant = true, CoolingDown = true } },
            { nonMerchant, new FakeContact { CoolingDown = true } }
        };
        pending.Clear();
        result = CooldownResetRules.ResetCooldowns(
            thirdParty, pending, contact => contact.CoolingDown, contact => contact.Merchant,
            contact => contact.Aliases, contact => { contact.CoolingDown = false; contact.ResetCount++; });
        Assert(result.ResetCount == 2 && result.SkippedCount == 0,
            "third-party alias and Supplier contacts reset with an empty future queue");
        Assert(thirdParty[nonMerchant].CoolingDown, "third-party non-merchant remains untouched");

        thirdParty[aliasMerchant].CoolingDown = true;
        thirdParty[supplierWithoutAlias].CoolingDown = true;
        pending.Add("modMerchantFree");
        result = CooldownResetRules.ResetCooldowns(
            thirdParty, pending, contact => contact.CoolingDown, contact => contact.Merchant,
            contact => contact.Aliases, contact => contact.ResetCount++);
        Assert(result.ResetCount == 0 && result.SkippedCount == 2,
            "pending alias and unknown Supplier mapping are both protected");
        Assert(CooldownResetRules.HasPendingAppointment(aliasMerchant, pending, thirdParty[aliasMerchant].Aliases),
            "third-party alias maps its own appointment");
        Assert(CooldownResetRules.HasUnknownAppointmentMapping(
            supplierWithoutAlias, thirdParty[supplierWithoutAlias].Aliases),
            "a Supplier without aliases has unverified appointment mapping");

        pending.Clear();
        pending.Add("unrelatedVisitor");
        result = CooldownResetRules.ResetCooldowns(
            thirdParty, pending, contact => contact.CoolingDown, contact => contact.Merchant,
            contact => contact.Aliases, contact => { contact.CoolingDown = false; contact.ResetCount++; });
        Assert(result.ResetCount == 1 && result.SkippedCount == 1,
            "alias merchant resets independently while alias-less Supplier remains protected");
        Assert(!thirdParty[aliasMerchant].CoolingDown, "third-party alias merchant reset succeeded");
        Assert(thirdParty[supplierWithoutAlias].CoolingDown, "alias-less Supplier was not reset with unknown appointments");

        // Gabrielle (81625) is neither a Supplier nor aliased; only she is added by name.
        const long gabrielle = 81625L;
        const string gabrielleDialog = "chip_slot_expansion.gabrielle_phone";
        Assert(CooldownResetRules.IsGabrielleContact(gabrielle, gabrielleDialog), "Gabrielle recognized by dialog id");
        Assert(CooldownResetRules.IsGabrielleContact(1L, gabrielleDialog), "Gabrielle dialog id wins over number");
        Assert(CooldownResetRules.IsGabrielleContact(gabrielle, ""), "Gabrielle number fallback when dialog id missing");
        Assert(CooldownResetRules.IsGabrielleContact(gabrielle, null), "Gabrielle number fallback when dialog id null");
        Assert(!CooldownResetRules.IsGabrielleContact(gabrielle, "some_other_phone"), "same number with another dialog id is not Gabrielle");
        Assert(!CooldownResetRules.IsGabrielleContact(9003L, null), "other number without dialog id is not Gabrielle");
        Assert(CooldownResetRules.IsGabrielleBookingPending("73"), "Gabrielle phoneDay above 0 is a pending booking");
        Assert(CooldownResetRules.IsGabrielleBookingPending(" 73 "), "Gabrielle phoneDay trimmed");
        Assert(!CooldownResetRules.IsGabrielleBookingPending("0"), "Gabrielle phoneDay 0 is not pending");
        Assert(!CooldownResetRules.IsGabrielleBookingPending(""), "empty Gabrielle phoneDay is not pending");
        Assert(!CooldownResetRules.IsGabrielleBookingPending(null), "missing Gabrielle phoneDay is not pending");
        Assert(!CooldownResetRules.IsGabrielleBookingPending("abc"), "non-numeric Gabrielle phoneDay is not pending");

        var gabrielleContacts = new Dictionary<long, FakeContact>
        {
            { gabrielle, new FakeContact { DialogFuncId = gabrielleDialog, CoolingDown = true } },
            { nonMerchant, new FakeContact { CoolingDown = true } },
            { supplierWithoutAlias, new FakeContact { Merchant = true, CoolingDown = true } }
        };
        var traces = new List<string>();
        pending.Clear();
        pending.Add("unrelatedVisitor");
        result = CooldownResetRules.ResetCooldowns(
            gabrielleContacts, pending, contact => contact.CoolingDown, contact => contact.Merchant,
            contact => contact.Aliases, contact => { contact.CoolingDown = false; contact.ResetCount++; },
            contact => contact.DialogFuncId, false, traces.Add);
        Assert(result.ResetCount == 1 && result.SkippedCount == 1,
            "Gabrielle resets with a non-empty future queue while alias-less Supplier stays protected");
        Assert(!gabrielleContacts[gabrielle].CoolingDown && gabrielleContacts[gabrielle].ResetCount == 1,
            "cooling Gabrielle without booking is cleared");
        Assert(gabrielleContacts[nonMerchant].CoolingDown, "other non-merchant without alias still untouched");
        Assert(gabrielleContacts[supplierWithoutAlias].CoolingDown, "alias-less Supplier still protected by unknown mapping");
        Assert(gabrielleContacts[gabrielle].Aliases == null, "Gabrielle aliases are not added");
        Assert(traces.Exists(line => line.Contains("Gabrielle cooldown cleared")), "Gabrielle clear is traced");

        gabrielleContacts[gabrielle].CoolingDown = true;
        result = CooldownResetRules.ResetCooldowns(
            gabrielleContacts, pending, contact => contact.CoolingDown, contact => contact.Merchant,
            contact => contact.Aliases, contact => { contact.CoolingDown = false; contact.ResetCount++; },
            contact => contact.DialogFuncId, true, traces.Add);
        Assert(result.ResetCount == 1 && result.SkippedCount == 1,
            "Gabrielle with a booked visit is still cleared");
        Assert(!gabrielleContacts[gabrielle].CoolingDown && gabrielleContacts[gabrielle].ResetCount == 2,
            "Gabrielle cooldown is cleared even while her booked visit is pending");

        pending.Clear();
        gabrielleContacts[gabrielle].CoolingDown = false;
        result = CooldownResetRules.ResetCooldowns(
            gabrielleContacts, pending, contact => contact.CoolingDown, contact => contact.Merchant,
            contact => contact.Aliases, contact => contact.ResetCount++,
            contact => contact.DialogFuncId, false, null);
        Assert(gabrielleContacts[gabrielle].ResetCount == 2, "ready Gabrielle is not reset again");

        gabrielleContacts[gabrielle].CoolingDown = true;
        pending.Add("unrelatedVisitor");
        result = CooldownResetRules.ResetCooldowns(
            gabrielleContacts, pending, contact => contact.CoolingDown, contact => contact.Merchant,
            contact => contact.Aliases, contact => { contact.CoolingDown = false; contact.ResetCount++; });
        Assert(gabrielleContacts[gabrielle].CoolingDown && gabrielleContacts[gabrielle].ResetCount == 2,
            "legacy overload without dialog reader keeps previous behavior for Gabrielle");

        gabrielleContacts[gabrielle].DialogFuncId = "some_other_phone";
        result = CooldownResetRules.ResetCooldowns(
            gabrielleContacts, pending, contact => contact.CoolingDown, contact => contact.Merchant,
            contact => contact.Aliases, contact => { contact.CoolingDown = false; contact.ResetCount++; },
            contact => contact.DialogFuncId, false, null);
        Assert(gabrielleContacts[gabrielle].CoolingDown, "number 81625 with another dialog id is not cleared");
        var ids = new List<string> { "courrierRedImp", "ordinary", "courrierRedImpFree", "wanted4Normal", "courrierRedImp", "ordinaryB", "wanted4Normal" };
        var days = new List<int> { 2, 7, 1, 2, 1, 3, 1 };
        int removed = VisitorRules.RemoveDuplicateAppointments(ids, days);
        Assert(removed == 3, "all duplicate target appointments removed");
        Assert(string.Join(",", ids) == "courrierRedImp,ordinary,wanted4Normal,ordinaryB", "earliest appointments and unrelated visitors retained");
        Assert(string.Join(",", days) == "2,7,2,3", "parallel delays stay aligned after deduplication");
    }

    private static void TestPhoneDialogueText()
    {
        string[] keys =
        {
            "red_imp_order1", "red_imp_order2", "chem_order1", "chem_order2",
            "mining_order1", "mining_order2", "pharma_order1", "pharma_order2",
            "red_imp_rep4", "ashish_ready", "caulson_ready", "dale_ready",
            "red_imp_rep_intro4", "red_imp_rep_intro6", "ashish_intro4", "ashish_intro6",
            "caulson_intro5", "caulson_intro7", "dale_intro6", "dale_intro9", "odin_dropby"
        };
        string[] locales = { "en", "zh", "ja", "de", "ru", "fr", "es", "pl", "ptBR", "ko", "it" };
        foreach (string locale in locales)
        {
            foreach (string key in keys)
            {
                Assert(PhoneDialogueTextRules.TryRewrite(key, new object[] { 7, 2 }, locale, out string? localized),
                    $"Text mapped for {locale}: {key}");
                Assert(!string.IsNullOrWhiteSpace(localized), $"Text is nonempty for {locale}: {key}");
            }
            Assert(!string.IsNullOrWhiteSpace(ModLocalization.ResetButton(locale)), "Reset button localized: " + locale);
            string status = ModLocalization.ResetStatus(locale, 2, 3);
            Assert(status.Contains("2") && status.Contains("3"), "Reset status keeps counts: " + locale);
            Assert(!string.IsNullOrWhiteSpace(ModLocalization.ResetStatus(locale, 0, 0)), "Empty status localized: " + locale);
            Assert(!string.IsNullOrWhiteSpace(ModLocalization.ResetFailure(locale)), "Failure status localized: " + locale);
        }
        Assert(ModLocalization.NormalizeLocale("pt-BR") == "ptBR", "Brazilian Portuguese aliases normalized");
        Assert(ModLocalization.NormalizeLocale("zh-Hans") == "zh", "Chinese aliases normalized");

        PhoneDialogueTextRules.TryRewrite("red_imp_order1", new object[] { 8, 1 }, "zh", out string? zhOrder);
        Assert(zhOrder == "[订购8份啤酒（下次开店送达）]", "Chinese order keeps quantity and removes day delay");
        PhoneDialogueTextRules.TryRewrite("pharma_order2", new object[] { 9, 2 }, "en", out string? enOrder);
        Assert(enOrder == "[Order 9 Oxymore Injectors (Next Opening Delivery)]", "English order keeps quantity and removes day delay");
        PhoneDialogueTextRules.TryRewrite("red_imp_rep_intro6", null, "zh", out string? zhIntro);
        Assert(zhIntro != null && zhIntro.Contains("下次开店") && !zhIntro.Contains("明天"), "intro no longer promises tomorrow");
        PhoneDialogueTextRules.TryRewrite("odin_dropby", new object[] { 2 }, "en", out string? enOdin);
        Assert(enOdin == "I'll visit when you next open the shop.", "Odin text matches next opening");
        PhoneDialogueTextRules.TryRewrite("odin_dropby", new object[] { 2 }, "nl", out string? fallback);
        Assert(fallback == enOdin, "unsupported locale uses correct English fallback");
        Assert(!PhoneDialogueTextRules.TryRewrite("red_imp_order1", null, "zh", out _), "missing order quantity leaves original text untouched");
        Assert(!PhoneDialogueTextRules.TryRewrite("goodbye", null, "zh", out _), "unrelated phone text untouched");
        Assert(!PhoneDialogueTextRules.TryRewrite("red_imp_out2", new object[] { 4 }, "zh", out _), "cooldown text untouched");
    }

    private static void TestInvestigationThresholds()
    {
        (int value, int delta)[] cases =
        {
            (99, 0), (100, 2), (299, 2), (300, 6), (849, 6), (850, 9),
            (1199, 9), (1200, 12), (1499, 12), (1500, 20), (2499, 20), (2500, 33)
        };
        foreach ((int value, int delta) test in cases)
            Assert(CrimeForecastRules.GetBaseInvestigationDelta(test.value) == test.delta,
                $"Investigation threshold {test.value} => {test.delta}");
    }

    private static void TestTradeFactionsAndCrimeTypes()
    {
        (string faction, bool tightLips, int expected)[] cases =
        {
            ("FACTION_BLACK_MARKET", false, 60),
            ("FACTION_REVOLUTION", false, 40),
            ("FACTION_LOWER_LEVEL", false, 120),
            ("FACTION_LOWER_LEVEL", true, 60),
            ("FACTION_CARTEL", false, 0),
            ("FACTION_OTHER", false, 120)
        };
        foreach ((string faction, bool tightLips, int expected) test in cases)
        {
            TradeForecastResult result = Trade(new[]
            {
                new TradeItemForecastInput
                {
                    NegotiatedValue = 120,
                    ContrabandKind = TradeContrabandKind.Weapon
                }
            }, test.faction, test.tightLips);
            Assert(result.AddedCrimeTotal == test.expected, $"Faction modifier: {test.faction}, tightLips={test.tightLips}");
            Assert(result.CrimeIncreases[SecData.WEAPON_TRAFFICKING] == test.expected, "Weapon crime ID retained");
        }

        TradeForecastResult dual = Trade(new[]
        {
            new TradeItemForecastInput
            {
                NegotiatedValue = 200,
                IsStolen = true,
                StolenHeat = 50,
                ContrabandKind = TradeContrabandKind.Substance
            }
        });
        Assert(dual.CrimeIncreases[SecData.FENCING] == 100, "Stolen heat applied before faction and perks");
        Assert(dual.CrimeIncreases[SecData.DRUG_TRAFFICKING] == 200, "Contraband uses full negotiated value");
        Assert(dual.AddedCrimeTotal == 300, "Stolen and contraband labels both contribute");

        TradeForecastResult access = Trade(new[]
        {
            new TradeItemForecastInput { NegotiatedValue = 30, ContrabandKind = TradeContrabandKind.AccessCard },
            new TradeItemForecastInput { NegotiatedValue = 20, ContrabandKind = TradeContrabandKind.Other }
        });
        Assert(access.CrimeIncreases[SecData.CARD_TRAFFICKING] == 30, "Access card crime ID retained");
        Assert(access.CrimeIncreases[SecData.CONTRABAND_TRAFFICKING] == 20, "Other contraband crime ID retained");
    }

    private static void TestTradePerksAndReadOnlyCases()
    {
        TradeForecastResult perks = Trade(new[]
        {
            new TradeItemForecastInput { NegotiatedValue = 5, ContrabandKind = TradeContrabandKind.Other }
        }, intimidating: true, blabbermouth: true);
        Assert(perks.AddedCrimeTotal == 4, "Intimidating then Blabbermouth rounding matches CommitCrime");
        Assert(CrimeForecastRules.MultiplyAndRound(5, 1.5) == 8, "7.5 uses banker's rounding to 8");
        Assert(CrimeForecastRules.MultiplyAndRound(3, 1.5) == 4, "4.5 uses banker's rounding to 4");
        Assert(CrimeForecastRules.MultiplyAndRound(1, 0.5) == 0, "0.5 uses banker's rounding to 0");

        var legalInput = new TradeForecastInput { EvidenceLevel = 42 };
        legalInput.CurrentCrimeAmounts.Add(100);
        legalInput.Items.Add(new TradeItemForecastInput { NegotiatedValue = 500 });
        TradeForecastResult legal = CrimeForecastRules.ForecastTrade(legalInput);
        Assert(legal.AddedCrimeTotal == 0 && legal.ResultingCrimeTotal == 100, "Legal item predicts +0");
        Assert(legal.EvidenceLevel == 42 && legalInput.CurrentCrimeAmounts[0] == 100 && legalInput.Items.Count == 1,
            "Trade forecast does not mutate its input");

        var excluded = new TradeForecastInput { ClientDoesNotContributeToEvidence = true };
        excluded.Items.Add(new TradeItemForecastInput
        {
            NegotiatedValue = 900,
            IsStolen = true,
            StolenHeat = 100,
            ContrabandKind = TradeContrabandKind.Weapon
        });
        Assert(CrimeForecastRules.ForecastTrade(excluded).AddedCrimeTotal == 0,
            "No-evidence client zeroes all contributions");
    }

    private static void TestNightFixerAndDecay()
    {
        (int tier, int expected)[] tiers = { (1, 800), (2, 650), (3, 350) };
        foreach ((int tier, int expected) test in tiers)
        {
            NightForecastResult result = Night(new[] { 1000 }, evidence: 90, useFixer: true, fixerTier: test.tier);
            Assert(result.AfterFixerCrimeTotal == test.expected, $"Fixer tier {test.tier} percentage then flat fee");
            Assert(result.AfterDecayCrimeTotal == test.expected, "No decay at evidence 80 or above");
        }

        NightForecastResult below = Night(new[] { 100, 10, 0 }, evidence: 79);
        Assert(below.AfterDecayCrimeTotal == 80 && below.AfterDecayAmounts[0] == 80 && below.AfterDecayAmounts[1] == 0,
            "Below 80 decays every crime by 20 and clamps at zero");
        Assert(below.EvidenceDelta == 0 && below.NextEvidenceLevel == 79, "Decayed total below 100 adds no investigation");

        NightForecastResult atBoundary = Night(new[] { 100, 10, 0 }, evidence: 80);
        Assert(atBoundary.AfterDecayCrimeTotal == 110 && atBoundary.EvidenceDelta == 2 && atBoundary.NextEvidenceLevel == 82,
            "Evidence 80 does not decay and uses the resulting total");

        NightForecastResult clamped = Night(new[] { 10 }, evidence: 90, useFixer: true, fixerTier: 3);
        Assert(clamped.AfterFixerCrimeTotal == 0 && clamped.AfterDecayCrimeTotal == 0,
            "Fixer and decay never create negative crime values");
    }

    private static void TestNightPerkOrderAndCap()
    {
        NightForecastResult result = Night(new[] { 300 }, evidence: 95,
            secTrusted: true, secPriority: true, secWatchlist: true, ulPetition: true);
        Assert(result.BaseEvidenceDelta == 6 && result.EvidenceDelta == 6,
            "Trusted halves, priority wins over watchlist, then petition multiplies with banker's rounding");
        Assert(result.NextEvidenceLevel == 100 && result.ReachesInvestigationCap,
            "Forecast warns when the night reaches 100");

        NightForecastResult watchlist = Night(new[] { 1500 }, evidence: 80,
            secTrusted: true, secWatchlist: true, ulPetition: true);
        Assert(watchlist.BaseEvidenceDelta == 20 && watchlist.EvidenceDelta == 18,
            "Watchlist is applied after trusted and before petition");
        Assert(!watchlist.ReachesInvestigationCap && watchlist.NextEvidenceLevel == 98,
            "Below-cap forecast remains unclamped");
    }

    private static void TestAutomaticOfferDailyRules()
    {
        var state = new AutoEvidenceCallState();
        Assert(!state.BeginDay(1, 99, 1000) && !state.HasPendingOffer, "Below 100 does not create an offer");
        Assert(state.BeginDay(1, 100, 1000), "Investigation 100 creates the initial offer");
        Assert(state.OfferPrice == 1000 && state.OfferDay == 1 && state.LastOfferDay == 1, "Initial price and day locked");
        string first = state.Serialize();
        Assert(!state.BeginDay(1, 100, 1200) && state.Serialize() == first, "Same-day offer generation is idempotent");
        Assert(state.Reject(1) && !state.HasPendingOffer && state.LastOfferDay == 1, "Reject clears pending but keeps daily marker");
        Assert(!state.BeginDay(1, 100, 1000), "Rejected offer does not return on the same day");
        Assert(state.BeginDay(2, 100, 1000) && state.OfferDay == 2, "Rejected offer can return next day");

        state.CompleteAcceptance();
        Assert(!state.HasPendingOffer && !state.BeginDay(2, 100, 1200), "Accepted offer cannot be generated twice in one day");
        Assert(state.BeginDay(3, 100, 1200) && state.OfferPrice == 1200, "Accepted cleanup uses increased price next day");
        state.BeginDay(4, 99, 1440);
        Assert(!state.HasPendingOffer && state.LastOfferDay == 3, "Below-100 day cancels stale pending without a new offer");
    }

    private static void TestAutomaticOfferPersistence()
    {
        var state = new AutoEvidenceCallState();
        state.BeginDay(7, 100, 1200);
        string saved = state.Serialize();
        Assert(AutoEvidenceCallState.TryDeserialize(saved, out AutoEvidenceCallState? restored), "Pending state deserializes");
        Assert(restored.HasPendingOffer && restored.OfferDay == 7 && restored.OfferPrice == 1200 && restored.LastOfferDay == 7,
            "Pending price and day survive save/load");
        Assert(!restored.BeginDay(7, 100, 9999) && restored.OfferPrice == 1200,
            "Loading alone does not regenerate or reprice an existing offer");
        Assert(restored.BeginDay(8, 100, 1200) && restored.OfferDay == 8,
            "Cross-day pending offer expires before the new daily offer");
        Assert(!AutoEvidenceCallState.TryDeserialize("broken", out AutoEvidenceCallState? fallback) && !fallback.HasPendingOffer,
            "Malformed state falls back safely");
    }

    private static void TestAutomaticAcceptanceRules()
    {
        var state = new AutoEvidenceCallState();
        state.BeginDay(3, 100, 1000);
        Assert(AutoEvidenceCallRules.ValidateAcceptance(state, 3, 100, 1000) == AutoEvidenceAcceptanceStatus.Valid,
            "Exact cash is enough");
        Assert(AutoEvidenceCallRules.ValidateAcceptance(state, 3, 100, 999) == AutoEvidenceAcceptanceStatus.InsufficientCash,
            "Insufficient cash is rejected before mutation");
        Assert(state.HasPendingOffer && state.OfferPrice == 1000, "Insufficient cash keeps offer and price unchanged");
        Assert(AutoEvidenceCallRules.ValidateAcceptance(state, 3, 99, 1000) == AutoEvidenceAcceptanceStatus.InvestigationAlreadyClear,
            "Already-cleared investigation cannot be purchased");
        Assert(AutoEvidenceCallRules.ValidateAcceptance(state, 4, 100, 1000) == AutoEvidenceAcceptanceStatus.StaleOffer,
            "Cross-day acceptance is stale");

        state.CompleteAcceptance();
        Assert(AutoEvidenceCallRules.ValidateAcceptance(state, 3, 100, 1000) == AutoEvidenceAcceptanceStatus.NoPendingOffer,
            "Repeated acceptance succeeds only once");
        Assert(AutoEvidenceCallRules.GetNextPrice(1000) == 1200 && AutoEvidenceCallRules.GetNextPrice(1200) == 1440,
            "Accepted cleanup increases price by Math.Round(price * 1.2)");
        AssertThrows<OverflowException>(() => AutoEvidenceCallRules.GetNextPrice(int.MaxValue), "Price overflow rejected");
        AssertThrows<ArgumentOutOfRangeException>(() => AutoEvidenceCallRules.GetNextPrice(0), "Invalid price rejected");
    }

    private static void TestForecastLocalization()
    {
        string[] locales = { "en", "zh", "ja", "de", "ru", "fr", "es", "pl", "ptBR", "ko", "it" };
        foreach (string locale in locales)
        {
            for (int key = 0; key < CrimeForecastLocalization.KeyCount; key++)
            {
                string text = CrimeForecastLocalization.Get(key, locale, 1, 2, 3);
                Assert(!string.IsNullOrWhiteSpace(text), $"Forecast text {key} localized for {locale}");
            }
        }
        string fallback = CrimeForecastLocalization.Get(CrimeForecastLocalization.CallOffer, "nl", 1000);
        Assert(fallback == CrimeForecastLocalization.Get(CrimeForecastLocalization.CallOffer, "en", 1000),
            "Unsupported forecast locale uses English");
        string intro = CrimeForecastLocalization.Get(CrimeForecastLocalization.CallOffer, "zh", 1000);
        string price = CrimeForecastLocalization.Get(CrimeForecastLocalization.CallOfferPrice, "zh", 1000);
        string terms = CrimeForecastLocalization.Get(CrimeForecastLocalization.CallOfferTerms, "zh", 1000);
        Assert(intro != price && price != terms && intro != terms, "Automatic call body has three distinct pages");
        Assert(!intro.Contains("1000") && price.Contains("1000") && !terms.Contains("1000"),
            "Automatic call price appears only on the price page");
    }

    private static void TestDemandHighlightRules()
    {
        Assert(DemandHighlightRules.Classify(false, true, true) == DemandHighlightLevel.None,
            "Unmatched flagged item is not highlighted");
        Assert(DemandHighlightRules.Classify(true, false, false) == DemandHighlightLevel.Demand,
            "Ordinary demand is green");
        Assert(DemandHighlightRules.Classify(true, true, false) == DemandHighlightLevel.Stolen,
            "Stolen demand is amber");
        Assert(DemandHighlightRules.Classify(true, false, true) == DemandHighlightLevel.Contraband,
            "Contraband demand is red");
        Assert(DemandHighlightRules.Classify(true, true, true) == DemandHighlightLevel.Contraband,
            "Contraband wins over stolen");
        Assert(DemandHighlightRules.Merge(DemandHighlightLevel.Stolen, DemandHighlightLevel.Demand) == DemandHighlightLevel.Stolen,
            "Nested stolen risk overrides ordinary demand");
        Assert(DemandHighlightRules.Merge(DemandHighlightLevel.Contraband, DemandHighlightLevel.Stolen) == DemandHighlightLevel.Contraband,
            "Nested contraband has highest priority");
        Assert(DemandHighlightRules.Merge(DemandHighlightLevel.None, DemandHighlightLevel.Demand) == DemandHighlightLevel.Demand,
            "Container inherits a matching child");
        Assert(DemandHighlightRules.CanDescend(false, false, false, false), "Unlocked demand container can be searched");
        Assert(!DemandHighlightRules.CanDescend(false, true, false, false), "Item behind a lock is not traversed");
        Assert(!DemandHighlightRules.CanDescend(false, false, true, false), "Locked demand container stops recursion");
        Assert(DemandHighlightRules.CanDescend(false, false, false, true), "Search blocker does not hide ordinary demand");
        Assert(!DemandHighlightRules.CanDescend(true, false, false, true), "Inspection search blocker stops recursion");
        Assert(DemandHighlightRules.CanDescend(true, false, false, false), "Visible inspection container can be searched");
        Assert(DemandHighlightRules.ShouldInspectTrash(true, false), "Normal inspection includes the trashcan root");
        Assert(!DemandHighlightRules.ShouldInspectTrash(true, true), "Lazy inspector skips the trashcan like vanilla");
        Assert(!DemandHighlightRules.ShouldInspectTrash(false, false), "Demand mode does not treat trash as a sales inventory");
        Assert(DemandHighlightRules.IsGunsmithOrder(true, true),
            "A gunsmith order enables weapon demand highlighting");
        Assert(!DemandHighlightRules.IsGunsmithOrder(true, false),
            "A gunsmith client without order data does not scan weapons");
        Assert(!DemandHighlightRules.IsGunsmithOrder(false, true),
            "Ordinary purchases do not use the gunsmith branch");
        Assert(DemandHighlightRules.MatchesGunsmithWeapon(false, true, true),
            "A normal custom order highlights an advanced gun with accepted caliber");
        Assert(!DemandHighlightRules.MatchesGunsmithWeapon(false, true, false),
            "A fixed caliber requirement rejects other calibers");
        Assert(!DemandHighlightRules.MatchesGunsmithWeapon(false, false, true),
            "Gunsmith orders do not highlight non-gun items");
        Assert(!DemandHighlightRules.MatchesGunsmithWeapon(true, true, true),
            "Service orders do not highlight unrelated player guns");
        Assert(DemandHighlightRules.IsGunsmithRequirementPending(false),
            "An unmet order requirement keeps its related parts highlighted");
        Assert(!DemandHighlightRules.IsGunsmithRequirementPending(true),
            "A met order requirement stops highlighting its related parts");
        Assert(DemandHighlightRules.MatchesGunsmithStatPart(true, true, 5, 0),
            "Positive percentage stats satisfy a higher-stat request");
        Assert(DemandHighlightRules.MatchesGunsmithStatPart(true, true, 0, 2),
            "Positive flat stats satisfy a higher-stat request");
        Assert(!DemandHighlightRules.MatchesGunsmithStatPart(true, true, -5, 0),
            "Negative stats do not satisfy a higher-stat request");
        Assert(DemandHighlightRules.MatchesGunsmithStatPart(true, false, -5, 0),
            "Negative percentage stats satisfy a lower-stat request");
        Assert(DemandHighlightRules.MatchesGunsmithStatPart(true, false, 0, -2),
            "Negative flat stats satisfy a lower-stat request");
        Assert(!DemandHighlightRules.MatchesGunsmithStatPart(true, false, 5, 0),
            "Positive stats do not satisfy a lower-stat request");
        Assert(!DemandHighlightRules.MatchesGunsmithStatPart(false, true, 5, 0),
            "Non-mod items never use the weapon-part branch");
        Assert(DemandHighlightRules.MatchesGunsmithSizePart(true, true),
            "Weapon mods contribute to a larger-size request");
        Assert(!DemandHighlightRules.MatchesGunsmithSizePart(true, false),
            "Weapon mods do not contribute to a smaller-size request");
        Assert(DemandHighlightRules.MatchesGunsmithSuppressor(true, true, 2, 1),
            "A proper suppressor satisfies a proper-suppressor request");
        Assert(!DemandHighlightRules.MatchesGunsmithSuppressor(true, true, 1, 1),
            "A makeshift suppressor does not satisfy a proper-suppressor request");
        Assert(!DemandHighlightRules.MatchesGunsmithSuppressor(true, false, 2, 0),
            "Non-suppressor mods do not satisfy a suppressor request");
        Assert(DemandHighlightRules.MaximumDepth == 32, "Recursive traversal has a fixed depth limit");
        Assert(DemandHighlightRules.BorderWidth(48) == 3f, "Border uses the thinner grid-relative width");
        Assert(DemandHighlightRules.BorderWidth(64) == 4f, "Border scales with the native grid");
        Assert(DemandHighlightRules.BorderWidth(8) == 1f, "Border never becomes thinner than one unit");

        Assert(!DemandHighlightRules.ShouldScanHighlights(false, false, false, false, true, true),
            "Highlights do not scan when the store is unavailable");
        Assert(DemandHighlightRules.ShouldScanHighlights(true, false, false, false, true, true),
            "An open moddable gun panel keeps highlights scanning without a customer");
        Assert(!DemandHighlightRules.ShouldScanHighlights(true, false, false, false, true, false),
            "Without a customer or open panel the host hides all frames");
        Assert(!DemandHighlightRules.ShouldScanHighlights(true, false, false, false, false, true),
            "Open-panel part hints stay off when gunsmith highlighting is disabled");
        Assert(DemandHighlightRules.ShouldScanHighlights(true, true, false, false, false, false),
            "Inspection still scans without an open gun panel");
        Assert(DemandHighlightRules.ShouldScanHighlights(true, false, false, true, false, false),
            "Buying still scans without an open gun panel");

        Assert(DemandHighlightRules.ShouldHighlightOpenPanelParts(true, false, false, true),
            "Owned installable parts are highlighted when a moddable gun panel is open");
        Assert(!DemandHighlightRules.ShouldHighlightOpenPanelParts(true, false, false, false),
            "Closing every moddable gun panel clears panel-only part highlights");
        Assert(!DemandHighlightRules.ShouldHighlightOpenPanelParts(true, true, false, true),
            "Inspection stays exclusive and does not overlay panel part highlights");
        Assert(!DemandHighlightRules.ShouldHighlightOpenPanelParts(true, false, true, true),
            "A gunsmith customer does not spray empty-slot highlights from a different open gun");
        Assert(!DemandHighlightRules.ShouldHighlightOpenPanelParts(false, false, false, true),
            "Panel part highlights reuse the gunsmith feature flag");

        Assert(DemandHighlightRules.ShouldUseGunsmithItemScanRange(true, false),
            "Gunsmith orders keep the existing owned-item complement scan");
        Assert(DemandHighlightRules.ShouldUseGunsmithItemScanRange(false, true),
            "Open-panel part highlights use the same complement scan range");
        Assert(!DemandHighlightRules.ShouldUseGunsmithItemScanRange(false, false),
            "Ordinary buying and inspection keep their existing scan range");

        Assert(DemandHighlightRules.MatchesOpenPanelPart(true, false, true),
            "A free part that officially fits an empty open-panel slot is highlighted");
        Assert(!DemandHighlightRules.MatchesOpenPanelPart(true, true, true),
            "A part already sitting in an open gun slot is not suggested");
        Assert(!DemandHighlightRules.MatchesOpenPanelPart(true, false, false),
            "Filled or incompatible slots produce no panel part highlight");
        Assert(!DemandHighlightRules.MatchesOpenPanelPart(false, false, true),
            "Non-mod items are not treated as open-panel attachments");

        Assert(!DemandHighlightRules.ShouldHighlightGunsmithPart(true, false, true, false, true, true),
            "Gunsmith parts stay unhighlighted until the official order gun is resolved");
        Assert(DemandHighlightRules.ShouldHighlightGunsmithPart(true, true, true, false, true, true),
            "While mandatory requirements are unmet only pending mandatory-matching compatible parts are shown");
        Assert(!DemandHighlightRules.ShouldHighlightGunsmithPart(true, true, true, false, true, false),
            "Bonus-only or other usable parts wait until basic requirements are met");
        Assert(!DemandHighlightRules.ShouldHighlightGunsmithPart(true, true, false, false, true, true),
            "A pending mandatory part is not highlighted if it cannot officially install into an empty slot");
        Assert(!DemandHighlightRules.ShouldHighlightGunsmithPart(true, true, true, true, true, true),
            "Parts already installed on the resolved order gun are not suggested");
        Assert(DemandHighlightRules.ShouldHighlightGunsmithPart(true, true, true, false, false, false),
            "After mandatory requirements are met all remaining official empty-slot parts are shown");
        Assert(!DemandHighlightRules.ShouldHighlightGunsmithPart(true, true, false, false, false, false),
            "After mandatory requirements are met incompatible or filled-slot parts stay unhighlighted");
        Assert(!DemandHighlightRules.ShouldHighlightGunsmithPart(false, true, true, false, false, false),
            "Non-mod items still do not use the gunsmith part branch");

        Assert(DemandHighlightRules.ShouldIncludeOpenPanelForCompatibility(false, false),
            "Without a gunsmith customer every visible moddable panel is a compatibility target");
        Assert(DemandHighlightRules.ShouldIncludeOpenPanelForCompatibility(true, true),
            "A gunsmith customer's own open panel still uses the resolved order gun");
        Assert(!DemandHighlightRules.ShouldIncludeOpenPanelForCompatibility(true, false),
            "A different open gun is ignored while a gunsmith customer is present");

        Assert(DemandHighlightRules.UnionBuyingWithPanel(true, false),
            "Buying matches remain highlighted when a gun panel is also open");
        Assert(DemandHighlightRules.UnionBuyingWithPanel(false, true),
            "Installable open-panel parts union with buying highlights");
        Assert(!DemandHighlightRules.UnionBuyingWithPanel(false, false),
            "Unrelated items stay unhighlighted in the buying and panel union");
        Assert(DemandHighlightRules.MatchesGunsmithWeapon(false, true, true),
            "Custom-order advanced guns are still highlighted by caliber after the part-rule change");
        Assert(!DemandHighlightRules.MatchesGunsmithWeapon(true, true, true),
            "Service orders still do not highlight unrelated player guns after the part-rule change");
    }

    private static void TestAppraisalAssistantRules()
    {
        Assert(AppraisalAssistantRules.CanAutoFill(true, true, 125), "Valid appraisal service value can be filled");
        Assert(!AppraisalAssistantRules.CanAutoFill(false, true, 125), "Non-appraisal customer is untouched");
        Assert(!AppraisalAssistantRules.CanAutoFill(true, false, 125), "Non-appraisal item is untouched");
        Assert(!AppraisalAssistantRules.CanAutoFill(true, true, 0), "Missing correct value preserves original estimate");
        Assert(!AppraisalAssistantRules.CanAutoFill(true, true, -5), "Negative correct value preserves original estimate");

        Assert(AppraisalAssistantRules.DetectAug(false, true, true, true, 4) == AugDetectionReason.None,
            "Non-augmented customer never gets an aug reason");
        Assert(AppraisalAssistantRules.DetectAug(true, true, true, false, 2) == AugDetectionReason.VisibleModifications,
            "Visible portrait modifications are reported first");
        Assert(AppraisalAssistantRules.DetectAug(true, false, true, false, 2) == AugDetectionReason.Freeze,
            "Freeze tell is a detection reason");
        Assert(AppraisalAssistantRules.DetectAug(true, false, false, true, 2) == AugDetectionReason.Seizure,
            "Seizure tell is a detection reason");
        Assert(AppraisalAssistantRules.DetectAug(true, false, false, false, 4) == AugDetectionReason.SevereAnomaly,
            "Tier-four anomaly is a detection reason");
        Assert(AppraisalAssistantRules.DetectAug(true, false, false, false, 1) == AugDetectionReason.NoVisibleClue,
            "Disguised aug does not invent a visible clue");
        Assert(AppraisalAssistantRules.HasVisibleAugSprite("BM_Aug_01"), "Aug portrait is recognized case-insensitively");
        Assert(AppraisalAssistantRules.HasVisibleAugSprite("cyber_lower_2"), "Cyber portrait is recognized");
        Assert(AppraisalAssistantRules.HasVisibleAugSprite("android_upper_1"), "Android portrait is recognized");
        Assert(!AppraisalAssistantRules.HasVisibleAugSprite("ordinary"), "Ordinary portrait is not an aug clue");
        Assert(!AppraisalAssistantRules.HasVisibleAugSprite("laughing"), "Incidental aug letters are not an aug clue");
        Assert(!AppraisalAssistantRules.HasVisibleAugSprite(null), "Missing portrait is not an aug clue");

        Assert(AppraisalAssistantRules.ShouldAlertArrival(true, true, false), "Aug alert appears on arrival");
        Assert(AppraisalAssistantRules.ShouldAlertArrival(true, false, true), "Wanted alert appears on arrival");
        Assert(AppraisalAssistantRules.ShouldAlertArrival(true, true, true), "Combined customer alert appears on arrival");
        Assert(!AppraisalAssistantRules.ShouldAlertArrival(false, true, true), "No arrival alert before the customer arrives");
        Assert(!AppraisalAssistantRules.ShouldAlertArrival(true, false, false), "Ordinary customer has no arrival alert");

        object firstCustomer = new object();
        object secondCustomer = new object();
        var arrivalSession = new ArrivalAlertSession();
        Assert(!arrivalSession.ShouldShow(false, null, false, true), "No customer means no arrival window");
        Assert(arrivalSession.ShouldShow(true, firstCustomer, true, true), "Eligible customer gets one arrival window");
        Assert(arrivalSession.Dismiss(firstCustomer), "Manual close dismisses the current customer window");
        Assert(!arrivalSession.ShouldShow(true, firstCustomer, true, true), "Closed arrival window does not reopen");
        Assert(!arrivalSession.ShouldShow(true, firstCustomer, true, false), "UI becoming unavailable keeps the window closed");
        Assert(!arrivalSession.ShouldShow(true, firstCustomer, true, true), "UI readiness recovery does not reopen a dismissed window");
        Assert(!arrivalSession.Dismiss(secondCustomer), "Another customer cannot dismiss the current session");
        Assert(arrivalSession.ShouldShow(true, secondCustomer, true, true), "A new customer gets a fresh arrival window");
        Assert(!arrivalSession.Dismiss(firstCustomer), "A stale close callback does not dismiss the new customer");
        Assert(arrivalSession.ShouldShow(true, secondCustomer, true, true), "New customer window survives stale callbacks");
        Assert(arrivalSession.Dismiss(secondCustomer), "Second customer window can also be dismissed");
        Assert(!arrivalSession.ShouldShow(false, null, false, false), "Customer leaving resets the arrival session");
        Assert(arrivalSession.ShouldShow(true, secondCustomer, true, true), "A later arrival can show one new window");
        Assert(!arrivalSession.ShouldShow(true, secondCustomer, false, true), "Ordinary customer never opens the alert");

        Assert(AppraisalAssistantRules.GetBerryQuality(-2, 0) == BerryQuality.Moldy, "Berry mold mapping");
        Assert(AppraisalAssistantRules.GetBerryQuality(2, null) == BerryQuality.Small, "Small berry mapping");
        Assert(AppraisalAssistantRules.GetBerryQuality(0, 0) == BerryQuality.Normal, "Normal berry mapping");
        Assert(AppraisalAssistantRules.GetBerryQuality(1, 2) == BerryQuality.Normal, "Second normal berry mapping");
        Assert(AppraisalAssistantRules.GetBerryQuality(-1, 0) == BerryQuality.Unripe, "First unripe berry variant");
        Assert(AppraisalAssistantRules.GetBerryQuality(-1, 1) == BerryQuality.Unripe, "Second unripe berry variant");
        Assert(AppraisalAssistantRules.GetBerryQuality(-1, 2) == BerryQuality.Dry, "Dry berry mapping");
        Assert(AppraisalAssistantRules.GetBerryQuality(-1, null) == BerryQuality.Unknown, "Incomplete berry state stays unknown");
        Assert(AppraisalAssistantRules.GetBerryQuality(9, 0) == BerryQuality.Unknown, "Unexpected berry state stays unknown");

        AppraisalValueBreakdown? tactical = AppraisalAssistantRules.Hand(
            "CARBON_COMPOSITE", "EMG_PLUS", "NONE", "ARMORED", "BLADED");
        Assert(tactical != null && tactical.Total == 425 && tactical.MatchesNative(425),
            "Tactical hand includes every component and set bonus");
        AppraisalValueBreakdown? deluxeHand = AppraisalAssistantRules.Hand(
            "GOLD_PLATED", "NEURAL", "NONE", "NONE", "NONE");
        Assert(deluxeHand != null && deluxeHand.Total == 620, "Deluxe hand set bonus");
        AppraisalValueBreakdown? minimumHand = AppraisalAssistantRules.Hand(
            "ALUMINUM_ALLOY", "UNSPECIFIED", "DAMAGE", "NONE", "NONE");
        Assert(minimumHand != null && minimumHand.Total == 50 && minimumHand.Subtotal < 50,
            "Hand minimum value is enforced");
        Assert(AppraisalAssistantRules.Hand("UNKNOWN", "EMG", "NONE", "NONE", "NONE") == null,
            "Unknown hand material never produces a guessed breakdown");

        AppraisalValueBreakdown? ignition = AppraisalAssistantRules.Plasma(
            "NONE", "NONE", "NONE", "NONE", "HIGH_QUALITY", "IGNITION_LAB");
        Assert(ignition != null && ignition.Total == 1200, "Ignition Lab plasma breakdown");
        AppraisalValueBreakdown? wild = AppraisalAssistantRules.Plasma(
            "NONE", "NONE", "NONE", "NONE", "POOR1", "LL");
        Assert(wild != null && wild.Total == 210, "Wild bonus also applies to low-grade colors");
        AppraisalValueBreakdown? minimumPlasma = AppraisalAssistantRules.Plasma(
            "WEAR_HEAVY", "CRACK", "UNCOVERED", "NONE", "POOR1", "NONE");
        Assert(minimumPlasma != null && minimumPlasma.Total == 90 && minimumPlasma.Subtotal < 90,
            "Plasma minimum value is enforced");
        Assert(AppraisalAssistantRules.Plasma("NONE", "NONE", "NONE", "NONE", "UNKNOWN", "NONE") == null,
            "Unknown plasma color never produces a guessed breakdown");

        AppraisalValueBreakdown? ribwich = AppraisalAssistantRules.Ribwich(
            0, 1430, 1, 1, 1, 1, 425, 1, 0, -1, 0, 0);
        Assert(ribwich != null && ribwich.Total == 1430 && ribwich.Lines.Count == 6,
            "Ribwich authentic value includes meat, deluxe, date, run and facility components");
        AppraisalValueBreakdown? opened = AppraisalAssistantRules.Ribwich(
            1, 40, 0, 0, 0, 1, 425, 1, 0, -1, 0, 0);
        Assert(opened != null && opened.Total == 40 && opened.FixedLabel == "value.opened",
            "Opened Ribwich uses its fixed value");
        AppraisalValueBreakdown? fake = AppraisalAssistantRules.Ribwich(
            0, 40, 0, 0, 0, 1, 440, 1, 0, 0, 0, 0);
        Assert(fake != null && fake.Total == 40 && fake.Reasons.Count == 1 &&
            fake.Reasons[0].Label == "reason.invalidYear", "Counterfeit Ribwich explains its invalid year");
        Assert(AppraisalAssistantRules.Ribwich(
            0, 40, 0, 0, 0, 1, 425, 1, 0, -1, 0, 0) == null,
            "Native counterfeit state without a detected reason is not explained by guesswork");

        Assert(AppraisalAssistantRules.GetBerryMarkerStyle(BerryQuality.Moldy) == BerryMarkerStyle.Moldy,
            "Moldy berries use the red cross marker");
        Assert(AppraisalAssistantRules.GetBerryMarkerStyle(BerryQuality.Dry) == BerryMarkerStyle.Dry,
            "Dry berries use the purple exclamation marker");
        Assert(AppraisalAssistantRules.GetBerryMarkerStyle(BerryQuality.Normal) == BerryMarkerStyle.Normal,
            "Normal berries use the yellow minus marker");
        Assert(AppraisalAssistantRules.GetBerryMarkerStyle(BerryQuality.Small) == BerryMarkerStyle.Small,
            "Small berries use the green plus marker");
        Assert(AppraisalAssistantRules.GetBerryMarkerStyle(BerryQuality.Unknown) == BerryMarkerStyle.None,
            "Unknown berries have no quality marker");
        Assert(AppraisalAssistantRules.GetBerryMarkerStyle(BerryQuality.Unripe) == BerryMarkerStyle.None,
            "Unripe berries do not borrow a different quality marker");

        var berryState = new BerryAppraisalState();
        Assert(!berryState.TryGetQuality(101, out _), "Unappraised item has no stored quality");
        Assert(!berryState.Mark(0, BerryQuality.Normal), "Invalid item ID is not recorded");
        Assert(berryState.Mark(202, BerryQuality.Normal), "Normal appraisal is recorded");
        Assert(berryState.Mark(101, BerryQuality.Moldy), "Moldy appraisal is recorded");
        Assert(berryState.TryGetQuality(101, out BerryQuality storedQuality) && storedQuality == BerryQuality.Moldy,
            "Quality is associated with the exact item ID");
        Assert(!berryState.TryGetQuality(303, out _), "One appraisal never marks another item");
        Assert(berryState.Serialize() == "1|101:3,202:1", "Berry appraisal save is deterministic and sorted");
        Assert(berryState.Mark(202, BerryQuality.Dry), "Reappraisal updates the recorded quality");
        Assert(berryState.TryGetQuality(202, out storedQuality) && storedQuality == BerryQuality.Dry,
            "Reappraisal replaces the old quality");
        Assert(BerryAppraisalState.TryDeserialize(berryState.Serialize(), out BerryAppraisalState? restored),
            "Valid berry appraisal data deserializes");
        Assert(restored.Count == 2 && restored.TryGetQuality(202, out storedQuality) && storedQuality == BerryQuality.Dry,
            "Saved quality survives a round trip");
        Assert(BerryAppraisalState.TryDeserialize("1|", out restored) && restored.Count == 0,
            "Empty save data is valid");
        Assert(BerryAppraisalState.TryDeserialize("", out restored) && restored.Count == 0,
            "Missing save data starts unidentified");
        Assert(!BerryAppraisalState.TryDeserialize("2|101:3", out _), "Unsupported schema is rejected");
        Assert(!BerryAppraisalState.TryDeserialize("1|0:3", out _), "Invalid saved item ID is rejected");
        Assert(!BerryAppraisalState.TryDeserialize("1|101:99", out _), "Unknown saved quality is rejected");
        Assert(!BerryAppraisalState.TryDeserialize("1|101:3,101:1", out _), "Duplicate item IDs are rejected");
        Assert(!BerryAppraisalState.TryDeserialize("not-a-save", out _), "Malformed save data is rejected");
        Assert(berryState.Mark(101, BerryQuality.Unknown) && !berryState.TryGetQuality(101, out _),
            "Clearing an unknown quality removes the old marker");
    }

    private static void TestFeatureSettingsState()
    {
        Assert(FeatureCatalog.All.Length == 33, "Every optional mod feature and the debug logging toggle has an independent setting");
        Assert((int)ModFeature.AmmoManufacturing == 15 && AmmoManufacturingRules.FeatureId == 15,
            "Ammo manufacturing uses the unused feature id 15");
        Assert(Array.IndexOf(FeatureCatalog.All, ModFeature.AmmoManufacturing) >= 0,
            "Ammo manufacturing is included in the toggleable catalog");
        Assert((int)ModFeature.BackpackUpgrade == 18 &&
            Array.IndexOf(FeatureCatalog.All, ModFeature.BackpackUpgrade) >= 0,
            "Ordinary backpack upgrades use feature id 18 and have an independent toggle");
        Assert((int)ModFeature.DropperMeasurement == 19 &&
            Array.IndexOf(FeatureCatalog.All, ModFeature.DropperMeasurement) >= 0,
            "1 ml dropper precision measurement uses feature id 19 and has an independent toggle");
        Assert((int)ModFeature.PrinterChipConfig == 20 &&
            Array.IndexOf(FeatureCatalog.All, ModFeature.PrinterChipConfig) >= 0,
            "3D printer chip config uses feature id 20 and has an independent toggle");
        Assert((int)ModFeature.SelectiveContaminantAdsorbent == 21 &&
            Array.IndexOf(FeatureCatalog.All, ModFeature.SelectiveContaminantAdsorbent) >= 0,
            "Selective contaminant adsorbent uses feature id 21 and has an independent toggle");
        Assert((int)ModFeature.PitcherFilterSwap == 22 &&
            Array.IndexOf(FeatureCatalog.All, ModFeature.PitcherFilterSwap) >= 0,
            "Pitcher filter swap uses feature id 22 and has an independent toggle");
        Assert((int)ModFeature.LargeChemJars == 23 &&
            Array.IndexOf(FeatureCatalog.All, ModFeature.LargeChemJars) >= 0,
            "Large jars of dream dust and caffeine tablets use feature id 23 and have an independent toggle");
        Assert((int)ModFeature.LockedCrateAutoUnlock == 24 &&
            Array.IndexOf(FeatureCatalog.All, ModFeature.LockedCrateAutoUnlock) >= 0,
            "Locked crate auto-unlock uses feature id 24 and has an independent toggle");
        Assert((int)ModFeature.CommissaryNightAccess == 25 &&
            Array.IndexOf(FeatureCatalog.All, ModFeature.CommissaryNightAccess) >= 0,
            "Commissary night access uses feature id 25 and has an independent toggle");
        Assert((int)ModFeature.UndergroundExchangeEnhancements == 26 &&
                Array.IndexOf(FeatureCatalog.All, ModFeature.UndergroundExchangeEnhancements) >= 0,
                "Underground exchange enhancements uses feature id 26 and has an independent toggle");
        Assert((int)ModFeature.MakeshiftReactorEnhancements == 28 &&
                Array.IndexOf(FeatureCatalog.All, ModFeature.MakeshiftReactorEnhancements) >= 0,
                "Makeshift reactor enhancements uses feature id 28 and has an independent toggle");
        Assert((int)ModFeature.JacksonWednesdayExpansion == 32 &&
            Array.IndexOf(FeatureCatalog.All, ModFeature.JacksonWednesdayExpansion) >= 0,
            "Jackson Wednesday expansion uses feature id 32 and has an independent toggle");
        Assert(Array.IndexOf(FeatureCatalog.All, ModFeature.AppointmentDeduplication) < 0,
            "Appointment deduplication is always enabled instead of optional");
        Assert(Array.IndexOf(FeatureCatalog.All, ModFeature.PhoneDialogueText) < 0,
            "Phone dialogue rewriting is always enabled instead of optional");
        var state = new FeatureSettingsState();
        foreach (ModFeature feature in FeatureCatalog.All)
        {
            Assert(state.IsEnabled(feature), $"Feature defaults to enabled: {feature}");
            Assert(!string.IsNullOrWhiteSpace(FeatureCatalog.Label(feature, "zh")), $"Chinese feature label: {feature}");
            Assert(!string.IsNullOrWhiteSpace(FeatureCatalog.Label(feature, "en")), $"English feature label: {feature}");
        }
        string[] locales = { "en", "zh", "ja", "de", "ru", "fr", "es", "pl", "ptBR", "ko", "it" };
        ModFeature[] labeled =
        {
            ModFeature.VisitorPriority,
            ModFeature.AppointmentDeduplication,
            ModFeature.PhoneCooldownReset,
            ModFeature.PhoneDialogueText,
            ModFeature.TradeForecast,
            ModFeature.NightForecast,
            ModFeature.AutomaticEvidenceCleanup,
            ModFeature.CustomerDemandHighlight,
            ModFeature.SecurityInspectionHighlight,
            ModFeature.GunsmithHighlight,
            ModFeature.AutomaticAppraisalValue,
            ModFeature.AppraisalDetails,
            ModFeature.BerryQualityMarker,
            ModFeature.MagnifierAugDetection,
            ModFeature.ArrivalIdentityAlert,
            ModFeature.AmmoManufacturing,
            ModFeature.OneClickStocking,
            ModFeature.TradeProfitRow,
            ModFeature.BackpackUpgrade,
            ModFeature.DropperMeasurement,
            ModFeature.PrinterChipConfig,
            ModFeature.SelectiveContaminantAdsorbent,
            ModFeature.PitcherFilterSwap,
            ModFeature.LargeChemJars,
            ModFeature.LockedCrateAutoUnlock,
            ModFeature.CommissaryNightAccess,
            ModFeature.UndergroundExchangeEnhancements,
            ModFeature.DebugLogging,
            ModFeature.MakeshiftReactorEnhancements,
            ModFeature.NutrifruitNudkaBrewing,
            ModFeature.ChemicalReactionSpeed,
            ModFeature.JacksonWednesdayExpansion
        };
        foreach (string locale in locales)
        {
            foreach (string key in FeatureSettingsLocalization.AllKeys)
                Assert(!string.IsNullOrWhiteSpace(FeatureSettingsLocalization.Get(key, locale)),
                    $"Settings text {key} localized for {locale}");
            foreach (ModFeature feature in labeled)
                Assert(!string.IsNullOrWhiteSpace(FeatureCatalog.Label(feature, locale)),
                    $"Feature label localized for {locale}: {feature}");
        }
        Assert(FeatureSettingsLocalization.Get("ui.title", "nl") ==
            FeatureSettingsLocalization.Get("ui.title", "en"),
            "Unsupported settings locale uses English");
        Assert(FeatureCatalog.Label(ModFeature.ArrivalIdentityAlert, "nl") ==
            FeatureCatalog.Label(ModFeature.ArrivalIdentityAlert, "en"),
            "Unsupported feature-label locale uses English");
        Assert(FeatureSettingsLocalization.Get("ui.title", "zh") == "Next Opening：功能开关",
            "Chinese feature list title is unchanged");
        Assert(FeatureSettingsLocalization.Get("ui.intro", "en") ==
            "Each toggle is saved globally for all saves. Open this mod's Modding gear panel to change settings, restore defaults, or apply.",
            "English feature settings intro mentions the Modding gear panel only");
        Assert(FeatureCatalog.Label(ModFeature.VisitorPriority, "zh") == "供货商与奥丁下一次开店优先到访",
            "Chinese visitor-priority label is unchanged");
        Assert(FeatureCatalog.Label(ModFeature.AmmoManufacturing, "zh") == "弹药制造（已下线）",
            "Chinese ammo-manufacturing label marks retirement");
        Assert(FeatureCatalog.Label(ModFeature.AmmoManufacturing, "en") == "Ammo manufacturing (retired)",
            "English ammo-manufacturing label marks retirement");
        Assert(FeatureCatalog.Label(ModFeature.OneClickStocking, "zh") == "一键上货",
            "Chinese one-click stocking label is 一键上货");
        Assert(FeatureCatalog.Label(ModFeature.OneClickStocking, "en") == "One-click stocking",
            "English one-click stocking label is One-click stocking");
        Assert(FeatureCatalog.Label(ModFeature.TradeProfitRow, "zh") == "交易利润栏",
            "Chinese trade profit label is 交易利润栏");
        Assert(FeatureCatalog.Label(ModFeature.TradeProfitRow, "en") == "Trade profit row",
            "English trade profit label is Trade profit row");
        Assert(FeatureCatalog.Label(ModFeature.BackpackUpgrade, "zh") == "普通背包尺寸与页数升级",
            "Chinese backpack upgrade label is exact");
        Assert(FeatureCatalog.Label(ModFeature.BackpackUpgrade, "en") == "Ordinary backpack size and page upgrades",
            "English backpack upgrade label is exact");
        Assert(FeatureCatalog.Label(ModFeature.PrinterChipConfig, "zh") == "3D打印机芯片配置",
            "The 3D printer chip config label is shown in Chinese");
        Assert(FeatureCatalog.Label(ModFeature.PrinterChipConfig, "en") == "3D Printer Chip Config",
            "The 3D printer chip config label is shown in English");
        Assert(FeatureCatalog.Label(ModFeature.DropperMeasurement, "zh") == "1ml 滴管精准计量",
            "Chinese dropper measurement label is exact");
        Assert(FeatureCatalog.Label(ModFeature.DropperMeasurement, "en") == "1 ml dropper precision measurement",
            "English dropper measurement label is exact");
        Assert(FeatureCatalog.Label(ModFeature.SelectiveContaminantAdsorbent, "zh") == "污染物精准吸附",
            "Chinese selective adsorbent label is locked");
        Assert(FeatureCatalog.Label(ModFeature.SelectiveContaminantAdsorbent, "en") == "Selective Contaminant Adsorbent",
            "English selective adsorbent label is locked");
        Assert(FeatureCatalog.Label(ModFeature.PitcherFilterSwap, "zh") == "水壶滤芯直接替换",
            "Chinese pitcher filter swap label is locked");
        Assert(FeatureCatalog.Label(ModFeature.PitcherFilterSwap, "en") == "Pitcher Filter Swap",
            "English pitcher filter swap label is locked");
        Assert(GlobalFeatureSettings.Key(ModFeature.SelectiveContaminantAdsorbent) == "selectiveContaminantAdsorbent",
            "Selective adsorbent uses the locked config key");
        Assert(GlobalFeatureSettings.Key(ModFeature.PitcherFilterSwap) == "pitcherFilterSwap",
            "Pitcher filter swap uses the locked config key");
        Assert(FeatureCatalog.Label(ModFeature.LargeChemJars, "zh") == "大罐梦尘与咖啡因含片",
            "Chinese large-jar label is locked");
        Assert(FeatureCatalog.Label(ModFeature.LargeChemJars, "en") == "Large Jars of Dream Dust and Caffeine Tablets",
            "English large-jar label is locked");
        Assert(GlobalFeatureSettings.Key(ModFeature.LargeChemJars) == "feature.LargeChemJars",
            "Large chem jars use the default feature.LargeChemJars config key");
        Assert(FeatureSettingsLocalization.Get("ui.groupTrade", "zh") == "交易与柜台",
            "Chinese trade-and-counter group label is 交易与柜台");
        Assert(FeatureSettingsLocalization.Get("ui.stockingBudgetAllowance", "zh") == "一键上货总价值上限",
            "Chinese stocking cap option label is 一键上货总价值上限");
        Assert(FeatureSettingsLocalization.Get("ui.stockingCap.above10Percent", "zh") == "高于 10%",
            "Chinese 10% cap choice is 高于 10%");
        Assert(FeatureSettingsLocalization.Get("ui.title", "ja") !=
            FeatureSettingsLocalization.Get("ui.title", "en"),
            "Japanese feature list title is distinct");
        Assert(FeatureSettingsLocalization.Get("ui.enableAll", "zh-Hans") ==
            FeatureSettingsLocalization.Get("ui.enableAll", "zh"),
            "Chinese aliases use the Chinese settings table");
        Assert(FeatureSettingsLocalization.Get("ui.title", "pt-BR") ==
            FeatureSettingsLocalization.Get("ui.title", "ptBR"),
            "Portuguese aliases use the Brazilian Portuguese settings table");
        state.Set(ModFeature.VisitorPriority, false);
        state.Set(ModFeature.CustomerDemandHighlight, false);
        state.Set(ModFeature.ArrivalIdentityAlert, false);
        Assert(!state.IsEnabled(ModFeature.VisitorPriority), "One feature can be disabled independently");
        Assert(state.IsEnabled(ModFeature.AppointmentDeduplication), "Disabling one feature preserves unrelated settings");
        Assert(state.Serialize() == "1|0,7,14", "Disabled feature IDs serialize in stable order");
        Assert(FeatureSettingsState.TryDeserialize(state.Serialize(), out FeatureSettingsState? restored),
            "Valid feature settings deserialize");
        Assert(!restored.IsEnabled(ModFeature.CustomerDemandHighlight) &&
            !restored.IsEnabled(ModFeature.ArrivalIdentityAlert) && restored.IsEnabled(ModFeature.TradeForecast),
            "Feature toggles survive a save round trip");
        Assert(FeatureSettingsState.TryDeserialize("1|", out restored) && restored.IsEnabled(ModFeature.VisitorPriority) &&
            restored.IsEnabled(ModFeature.AmmoManufacturing),
            "Empty settings keep all defaults enabled, including ammo manufacturing");
        Assert(FeatureSettingsState.TryDeserialize("1|0,7,14", out restored) &&
            restored.IsEnabled(ModFeature.AmmoManufacturing) &&
            restored.IsEnabled(ModFeature.OneClickStocking) &&
            restored.IsEnabled(ModFeature.TradeProfitRow) &&
            restored.IsEnabled(ModFeature.BackpackUpgrade) &&
            restored.IsEnabled(ModFeature.DropperMeasurement) &&
            restored.IsEnabled(ModFeature.PrinterChipConfig) &&
            restored.IsEnabled(ModFeature.SelectiveContaminantAdsorbent) &&
            restored.IsEnabled(ModFeature.PitcherFilterSwap) &&
            restored.IsEnabled(ModFeature.LargeChemJars) &&
            !restored.IsEnabled(ModFeature.VisitorPriority),
            "Old saves that omit later feature ids leave those features enabled");
        Assert(!FeatureSettingsState.TryDeserialize("2|0", out _), "Unsupported settings schema is rejected");
        Assert(!FeatureSettingsState.TryDeserialize("1|99", out _), "Unknown feature ID is rejected");
        Assert(!FeatureSettingsState.TryDeserialize("1|0,0", out _), "Duplicate feature IDs are rejected");
        Assert(!FeatureSettingsState.TryDeserialize("all-off", out _), "Malformed feature settings are rejected");
        state.SetAll(false);
        bool allDisabled = true;
        foreach (ModFeature feature in FeatureCatalog.All) allDisabled &= !state.IsEnabled(feature);
        Assert(allDisabled && !state.IsEnabled(ModFeature.AmmoManufacturing),
            "Disable-all updates every feature, including ammo manufacturing");
        Assert(state.Serialize() == "1|0,2,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,31,32,33,34,35",
            "Disable-all serializes every toggleable feature id, including 16 through 29, 31 through 35 (30 unused)");
        Assert(FeatureSettingsState.TryDeserialize(state.Serialize(), out restored), "Disable-all serializes");
        bool restoredDisabled = true;
        foreach (ModFeature feature in FeatureCatalog.All) restoredDisabled &= !restored.IsEnabled(feature);
        Assert(restoredDisabled, "Disable-all survives a save round trip");
        state.SetAll(true);
        bool allEnabled = true;
        foreach (ModFeature feature in FeatureCatalog.All) allEnabled &= state.IsEnabled(feature);
        Assert(allEnabled && state.IsEnabled(ModFeature.AmmoManufacturing),
            "Enable-all restores every feature, including ammo manufacturing");
    }

    private static void TestAmmoManufacturingToggle()
    {
        Assert(AmmoManufacturingRules.ShouldRegisterCompatibilityItems(),
            "Compatibility item definitions stay registered after ammo manufacturing is retired");
        Assert(AmmoManufacturingRules.ShouldRegisterItems(false),
            "ShouldRegisterItems remains true for save-safe compatibility even when manufacturing is off");
        Assert(AmmoManufacturingRules.ShouldRegisterItems(true),
            "ShouldRegisterItems stays true when manufacturing is on");
        Assert(AmmoManufacturingRules.ShouldRunPrinterAndStockHooks(true), "Printer and stock hooks run when the feature is on");
        Assert(!AmmoManufacturingRules.ShouldRunPrinterAndStockHooks(false), "Printer and stock hooks no-op when the feature is off");
        Assert(AmmoManufacturingRules.ShouldAttachPrinterRecipes(true), "Printer recipes attach when manufacturing is on");
        Assert(!AmmoManufacturingRules.ShouldAttachPrinterRecipes(false), "Printer recipes stay off when manufacturing is retired/off");

        int registerCalls = 0;
        int unregisterCalls = 0;
        AmmoManufacturingRules.ApplyRegistration(false, () => registerCalls++, () => unregisterCalls++);
        Assert(registerCalls == 1 && unregisterCalls == 1,
            "Applying manufacturing off still refreshes compatibility registration");
        AmmoManufacturingRules.ApplyRegistration(true, () => registerCalls++, () => unregisterCalls++);
        Assert(registerCalls == 2 && unregisterCalls == 2,
            "Applying manufacturing on refreshes registration again so chip recipes can attach");

        var coordinator = new AmmoItemRegistrationCoordinator();
        int subscribe = 0;
        int unsubscribe = 0;
        int add = 0;
        int remove = 0;
        bool directoryReady = false;
        bool AddItems() { if (!directoryReady) return false; add++; return true; }
        void RemoveItems() { remove++; }

        coordinator.EnsureHooked(() => subscribe++);
        coordinator.EnsureHooked(() => subscribe++);
        Assert(subscribe == 1 && !coordinator.ItemsRegistered && !coordinator.WantRegistered,
            "The directory hook can be armed before save settings load without registering items");

        coordinator.Unregister(RemoveItems);
        Assert(remove == 0, "Unregister is safe when nothing is registered");

        coordinator.Register(() => subscribe++, AddItems);
        Assert(coordinator.WantRegistered && !coordinator.ItemsRegistered && add == 0,
            "Register waits for the item directory instead of double-subscribing");

        directoryReady = true;
        coordinator.OnDirectoryAvailable(AddItems, RemoveItems);
        Assert(coordinator.ItemsRegistered && add == 1, "Items register once the directory is available");

        coordinator.Register(() => subscribe++, AddItems);
        Assert(add == 1 && subscribe == 1, "Register is idempotent while items are already registered");

        coordinator.Unregister(RemoveItems);
        Assert(!coordinator.ItemsRegistered && remove == 1, "Disable unregisters previously registered items");
        coordinator.Unregister(RemoveItems);
        Assert(remove == 1, "A second unregister is a no-op");

        coordinator.Register(() => subscribe++, AddItems);
        Assert(coordinator.ItemsRegistered && add == 2, "Enable after disable registers again");

        int hookRuns = 0;
        if (AmmoManufacturingRules.ShouldRunPrinterAndStockHooks(false)) hookRuns++;
        Assert(hookRuns == 0, "Stock and printer hooks do not run while the feature is off");
        if (AmmoManufacturingRules.ShouldRunPrinterAndStockHooks(true)) hookRuns++;
        Assert(hookRuns == 1, "Stock and printer hooks run while the feature is on");

        coordinator.Release(() => unsubscribe++, RemoveItems);
        Assert(!coordinator.Hooked && !coordinator.WantRegistered && !coordinator.ItemsRegistered &&
            unsubscribe == 1 && remove == 2,
            "Release unregisters items and drops the directory hook");
    }


    private static void TestGlobalFeatureSettings()
    {
        var store = new MemoryFeatureStore();
        foreach (ModFeature feature in FeatureCatalog.All)
        {
            bool expected = GlobalFeatureSettings.DefaultEnabled(feature);
            Assert(GlobalFeatureSettings.Read(store, feature) == expected,
                $"Missing global keys use DefaultEnabled ({feature} => {expected})");
        }
        Assert(GlobalFeatureSettings.Key(ModFeature.AmmoManufacturing) == "feature.AmmoManufacturing.v2",
            "Retired ammo manufacturing uses a new config key so old true values do not carry over");
        Assert((int)ModFeature.SeedGeneEditor == 33 &&
            Array.IndexOf(FeatureCatalog.All, ModFeature.SeedGeneEditor) >= 0,
            "Seed gene editor uses feature id 33 and has an independent toggle");
        Assert(!GlobalFeatureSettings.DefaultEnabled(ModFeature.SeedGeneEditor),
            "SeedGeneEditor defaults off");
        Assert(!GlobalFeatureSettings.DefaultEnabled(ModFeature.AmmoManufacturing),
            "Ammo manufacturing defaults off after vanilla Ammo Reloading Press");
        Assert(!GlobalFeatureSettings.Read(store, ModFeature.AmmoManufacturing),
            "A store that does not mention ammo manufacturing leaves it off");

        GlobalFeatureSettings.Write(store, ModFeature.AmmoManufacturing, false);
        GlobalFeatureSettings.Write(store, ModFeature.VisitorPriority, false);
        Assert(store.Values[GlobalFeatureSettings.Key(ModFeature.AmmoManufacturing)] == false &&
            store.Values[GlobalFeatureSettings.Key(ModFeature.VisitorPriority)] == false,
            "Writes go to the same global store used by Modding settings");
        Assert(GlobalFeatureSettings.Read(store, ModFeature.AmmoManufacturing) == false &&
            GlobalFeatureSettings.Read(store, ModFeature.TradeForecast),
            "Reads from the shared store keep unrelated features on");

        var reread = new MemoryFeatureStore();
        foreach (var pair in store.Values) reread.Values[pair.Key] = pair.Value;
        FeatureSettingsState persisted = GlobalFeatureSettings.ToState(reread);
        Assert(!persisted.IsEnabled(ModFeature.AmmoManufacturing) &&
            !persisted.IsEnabled(ModFeature.VisitorPriority) &&
            persisted.IsEnabled(ModFeature.ArrivalIdentityAlert),
            "Global feature settings persist and apply to every save");

        GlobalFeatureSettings.WriteAll(store, false);
        FeatureSettingsState allOff = GlobalFeatureSettings.ToState(store);
        bool disabled = true;
        foreach (ModFeature feature in FeatureCatalog.All) disabled &= !allOff.IsEnabled(feature);
        Assert(disabled && !allOff.IsEnabled(ModFeature.AmmoManufacturing),
            "Disable-all writes every toggle, including ammo manufacturing, to the global store");
        GlobalFeatureSettings.WriteAll(store, true);
        FeatureSettingsState allOn = GlobalFeatureSettings.ToState(store);
        bool enabled = true;
        foreach (ModFeature feature in FeatureCatalog.All) enabled &= allOn.IsEnabled(feature);
        Assert(enabled && allOn.IsEnabled(ModFeature.AmmoManufacturing),
            "Enable-all writes every toggle, including ammo manufacturing, to the global store");

        var initStore = new MemoryFeatureStore();
        GlobalFeatureSettings.Write(initStore, ModFeature.AmmoManufacturing, false);
        var coordinator = new AmmoItemRegistrationCoordinator();
        bool directoryReady = true;
        int add = 0;
        int remove = 0;
        AmmoManufacturingRules.ApplyRegistration(
            GlobalFeatureSettings.Read(initStore, ModFeature.AmmoManufacturing),
            () => coordinator.Register(() => { }, () => { add++; return directoryReady; }),
            () => coordinator.Unregister(() => remove++));
        Assert(!GlobalFeatureSettings.Read(initStore, ModFeature.AmmoManufacturing) &&
            coordinator.ItemsRegistered && add == 1,
            "Ammo compatibility items still register when manufacturing is off at init or apply");
        Assert(!AmmoManufacturingRules.ShouldRunPrinterAndStockHooks(
            GlobalFeatureSettings.Read(initStore, ModFeature.AmmoManufacturing)),
            "Printer and stock hooks no-op when the global ammo toggle is off");
        Assert(!AmmoManufacturingRules.ShouldAttachPrinterRecipes(
            GlobalFeatureSettings.Read(initStore, ModFeature.AmmoManufacturing)),
            "Printer recipes stay detached when the global ammo toggle is off");

        AmmoManufacturingRules.ApplyRegistration(
            true,
            () => coordinator.Register(() => { }, () => { add++; return directoryReady; }),
            () => coordinator.Unregister(() => remove++));
        Assert(coordinator.ItemsRegistered && add == 2 && remove == 1,
            "Turning manufacturing on refreshes registration so recipes can attach");
        AmmoManufacturingRules.ApplyRegistration(
            false,
            () => coordinator.Register(() => { }, () => { add++; return directoryReady; }),
            () => coordinator.Unregister(() => remove++));
        Assert(coordinator.ItemsRegistered && add == 3 && remove == 2,
            "Turning manufacturing off keeps compatibility items registered after refresh");
    }

    private static void TestAssistantLocalization()
    {
        string[] locales = { "en", "zh", "ja", "de", "ru", "fr", "es", "pl", "ptBR", "ko", "it" };
        foreach (string locale in locales)
        {
            for (int key = 0; key < AssistantLocalization.KeyCount; key++)
                Assert(!string.IsNullOrWhiteSpace(AssistantLocalization.Get(key, locale)),
                    $"Assistant text {key} localized for {locale}");
        }
        Assert(AssistantLocalization.Get(AssistantLocalization.AugDetected, "nl") ==
            AssistantLocalization.Get(AssistantLocalization.AugDetected, "en"),
            "Unsupported assistant locale uses English");
        Assert(AssistantLocalization.ReasonKey(AugDetectionReason.Freeze) == AssistantLocalization.Freeze,
            "Freeze reason maps to its localized text");
        Assert(AssistantLocalization.ReasonKey(AugDetectionReason.Seizure) == AssistantLocalization.Seizure,
            "Seizure reason maps to its localized text");
        Assert(AssistantLocalization.ReasonKey(AugDetectionReason.NoVisibleClue) == AssistantLocalization.NoVisibleClue,
            "Hidden aug maps to the honest no-clue explanation");
        Assert(AssistantLocalization.ReasonKey(AugDetectionReason.None) == AssistantLocalization.NoAug,
            "Non-aug maps to the negative inspection result");
        foreach (string key in AssistantAppraisalLocalization.AllKeys)
        {
            foreach (string locale in locales)
                Assert(!string.IsNullOrWhiteSpace(AssistantAppraisalLocalization.Get(key, locale)),
                    $"Appraisal text {key} localized for {locale}");
        }
        Assert(AssistantAppraisalLocalization.Get("auth.counterfeit", "nl") ==
            AssistantAppraisalLocalization.Get("auth.counterfeit", "en"),
            "Unsupported appraisal locale uses English");
        Assert(AssistantAppraisalLocalization.Get("title.arrival", "nl") ==
            AssistantAppraisalLocalization.Get("title.arrival", "en"),
            "Unsupported arrival-title locale uses English");
        Assert(AssistantAppraisalLocalization.Get("auth.genuine", "zh") == "真伪鉴定：正品。",
            "Chinese genuine result is direct");
        Assert(AssistantAppraisalLocalization.Berry(BerryQuality.Dry, "zh") == "干枯",
            "Chinese berry quality is direct");
        Assert(AssistantAppraisalLocalization.Get("title.appraisal", "zh") == "鉴定详情",
            "Chinese appraisal window title is unchanged");
        Assert(AssistantAppraisalLocalization.Get("title.appraisal", "en") == "Appraisal Details",
            "English appraisal window title is unchanged");
        Assert(AssistantAppraisalLocalization.Get("title.arrival", "zh") == "顾客身份提醒",
            "Chinese arrival window title is unchanged");
        Assert(AssistantAppraisalLocalization.Get("title.arrival", "en") == "Customer Alert",
            "English arrival window title is unchanged");
        Assert(AssistantAppraisalLocalization.Get("title.appraisal", "ja") !=
            AssistantAppraisalLocalization.Get("title.appraisal", "en"),
            "Japanese appraisal title is distinct");
        Assert(AssistantAppraisalLocalization.Get("auth.genuine", "zh-Hant") ==
            AssistantAppraisalLocalization.Get("auth.genuine", "zh"),
            "Traditional Chinese aliases use the Simplified table");
        Assert(AssistantAppraisalLocalization.Get("arrival.name", "pt") ==
            AssistantAppraisalLocalization.Get("arrival.name", "ptBR"),
            "Portuguese aliases use the Brazilian Portuguese appraisal table");
        foreach (string locale in locales)
        {
            Assert(AssistantAppraisalLocalization.Get("value.title", locale, 321).Contains("321"),
                $"Appraisal value keeps amount for {locale}");
            Assert(AssistantAppraisalLocalization.Get("arrival.reward", locale, 250).Contains("250"),
                $"Arrival reward keeps amount for {locale}");
            Assert(AssistantAppraisalLocalization.Get("reason.serialRecalled", locale, "ABC").Contains("ABC"),
                $"Recalled batch keeps identifier for {locale}");
            Assert(AssistantAppraisalLocalization.Get("value.highFacility", locale, "12").Contains("12"),
                $"Facility line keeps identifier for {locale}");
        }
        AppraisalValueBreakdown sample = AppraisalAssistantRules.Hand(
            "CARBON_COMPOSITE", "EMG_PLUS", "NONE", "ARMORED", "BLADED")!;
        string formula = AssistantAppraisalLocalization.FormatBreakdown(sample, "zh");
        Assert(formula.Contains("基础 100") && formula.Contains("EMG+ 接口 45") &&
            formula.Contains("刀刃组件 80") && formula.EndsWith("425"),
            "Chinese value formula names and amounts every component");
    }

    private static TradeForecastResult Trade(TradeItemForecastInput[] items, string faction = "",
        bool tightLips = false, bool intimidating = false, bool blabbermouth = false)
    {
        var input = new TradeForecastInput
        {
            ClientFaction = faction,
            LowerLevelTightLips = tightLips,
            Intimidating = intimidating,
            Blabbermouth = blabbermouth
        };
        foreach (TradeItemForecastInput item in items) input.Items.Add(item);
        return CrimeForecastRules.ForecastTrade(input);
    }

    private static NightForecastResult Night(int[] amounts, int evidence, bool useFixer = false, int fixerTier = 1,
        bool secTrusted = false, bool secPriority = false, bool secWatchlist = false, bool ulPetition = false)
    {
        var input = new NightForecastInput
        {
            EvidenceLevel = evidence,
            UseFixer = useFixer,
            FixerTier = fixerTier,
            SecTrusted = secTrusted,
            SecPriority = secPriority,
            SecWatchlist = secWatchlist,
            UlPetition = ulPetition
        };
        foreach (int amount in amounts) input.CurrentCrimeAmounts.Add(amount);
        return CrimeForecastRules.ForecastNight(input);
    }

    private static void AssertThrows<T>(Action action, string name) where T : Exception
    {
        bool threw = false;
        try { action(); }
        catch (T) { threw = true; }
        Assert(threw, name);
    }

    private sealed class FakeContact
    {
        internal bool Merchant;
        internal string[]? Aliases;
        internal string? DialogFuncId;
        internal bool CoolingDown;
        internal int ResetCount;
    }

    private static void Assert(bool condition, string name)
    {
        _assertions++;
        if (!condition) throw new InvalidOperationException("FAIL: " + name);
    }
}

