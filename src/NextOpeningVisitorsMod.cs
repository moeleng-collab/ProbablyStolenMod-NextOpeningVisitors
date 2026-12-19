using System;
using System.Collections.Generic;
using HarmonyLib;

namespace NextOpeningVisitors
{
    public sealed class NextOpeningVisitorsMod : IMod
    {
        internal static ModLog? Log { get; private set; }

        public void Init(ModManifest manifest)
        {
            Log = new ModLog(manifest);
        }

        public void OnEnable()
        {
            NightOwlController.Register();
            FeatureSettings.SetModActive(true);
            FeatureSettings.RegisterConfig();
            AmmoItemRegistration.EnsureDirectoryHook();
            SelectiveAdsorbentRegistration.EnsureDirectoryHook();
            LargeChemJarRegistration.EnsureDirectoryHook();
            BackpackUpgradeUI.Register();
            DropperMeasurementUI.Register();
            SeedGeneEditorUI.Register();
            PrinterChipConfigAdapter.Register();
            FeatureSettings.ApplyAll();
            ModHook.OnGameLoadedLate += HandleGameLoaded;
            ModHook.OnNewGameStarted += HandleNewGame;
            ModHook.OnWakingUpLate += AutoEvidenceCallController.OnWakingUp;
            Log?.Log("Initialized: Probably Managed / 经营有方 v1.9.0");
        }

        public void OnDisable()
        {
            NightOwlController.Unregister();
            AmmoItemRegistration.Release();
            SelectiveAdsorbentRegistration.Release();
            LargeChemJarRegistration.Release();
            BackpackUpgradeUI.Unregister();
            DropperMeasurementUI.Unregister();
            SeedGeneEditorUI.Unregister();
            PrinterChipConfigAdapter.Unregister();
            FeatureSettings.SetModActive(false);
            FeatureSettings.ApplyAll();
            TradeTabletUI.Cleanup();
            LockForSaleMenu.Cleanup();
            DropperMeasurementUI.Cleanup();
            SeedGeneEditorUI.Cleanup();
            PrinterChipConfigUI.Close();
            UndergroundExchangeAdapter.SetEnabled(false);
            ChemistryGuideLayoutAdapter.RestoreAll();
            ModHook.OnGameLoadedLate -= HandleGameLoaded;
            ModHook.OnNewGameStarted -= HandleNewGame;
            ModHook.OnWakingUpLate -= AutoEvidenceCallController.OnWakingUp;
            Log?.Log("Disabled: Next Opening Visitors");
        }

        private static void HandleGameLoaded()
        {
            FeatureSettings.IgnoreLegacySaveData();
            PrinterChipConfigAdapter.ResetSessionCaches();
            LargeChemJarAdapter.ResetSessionCaches();
            FeatureSettings.ApplyAll();
            LockForSaleStore.Reload();
            AutoEvidenceCallController.OnGameLoaded();
            BerryQualityUI.OnGameLoaded();
            PrinterChipConfigAdapter.OnStoreLoaded();
            LargeChemJarAdapter.OnStoreLoaded();
        }

        private static void HandleNewGame(string scenarioId)
        {
            FeatureSettings.IgnoreLegacySaveData();
            PrinterChipConfigAdapter.ResetSessionCaches();
            LargeChemJarAdapter.ResetSessionCaches();
            FeatureSettings.ApplyAll();
            LockForSaleStore.Reload();
            AutoEvidenceCallController.OnNewGame();
            BerryQualityUI.OnGameLoaded();
            PrinterChipConfigAdapter.OnStoreLoaded();
            LargeChemJarAdapter.OnStoreLoaded();
        }
    }

    [HarmonyPatch(typeof(PlayerStore), nameof(PlayerStore.HandleFutureClientQueue))]
    internal static class HandleFutureClientQueuePatch
    {
        private static void Prefix(PlayerStore __instance)
        {
            try
            {
                VisitorRules.SetExtraExpeditedIds(CollectPhoneAppointmentAliases(__instance));
                int duplicates = VisitorRules.RemoveDuplicateAppointments(
                    __instance.futurStoreClientIdQueue,
                    __instance.futurStoreClientDayQueue);
                if (duplicates > 0)
                    NextOpeningVisitorsMod.Log?.Log($"Removed {duplicates} duplicate supplier/Odin appointment(s); kept the earliest.");

                if (FeatureSettings.IsEnabled(ModFeature.VisitorPriority))
                {
                    int changed = VisitorRules.NormalizeDelays(
                        __instance.futurStoreClientIdQueue,
                        __instance.futurStoreClientDayQueue);
                    if (changed > 0)
                        NextOpeningVisitorsMod.Log?.Log($"Scheduled {changed} supplier/Odin visit(s) for the next opening.");
                }
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not normalize future visits; vanilla scheduling will continue. " + exception.Message);
            }
        }

        private static void Postfix(PlayerStore __instance)
        {
            try
            {
                if (!FeatureSettings.IsEnabled(ModFeature.VisitorPriority)) return;
                try
                {
                    // Re-apply extras in case another mod mutated phone contacts mid-queue.
                    VisitorRules.SetExtraExpeditedIds(CollectPhoneAppointmentAliases(__instance));
                    StoreClientManager? manager = __instance.storeClientManager;
                    if (manager?.clientStack == null) return;

                    int prioritized = VisitorRules.Prioritize(
                        manager.clientStack,
                        client => client == null ? null : client.identifier);
                    if (prioritized > 0)
                        NextOpeningVisitorsMod.Log?.Log($"Prioritized {prioritized} supplier/Odin visitor(s) at the front of the opening queue.");
                }
                catch (Exception exception)
                {
                    NextOpeningVisitorsMod.Log?.Warning("Could not prioritize the opening queue; vanilla order will continue. " + exception.Message);
                }
            }
            finally
            {
                VisitorRules.ClearExtraExpeditedIds();
            }
        }

        /// <summary>
        /// Collect visit IDs advertised on any official phone contact's <c>alias</c>
        /// list. Fridge Overhaul uses Supplier + aliases; Gabrielle's Vista / Duke
        /// contacts publish aliases without setting <c>PhoneClientType.Supplier</c>.
        /// Filtering to Supplier only skipped those contacts. Empty-alias Suppliers
        /// (Legal / Illegal medicine phone buyers) are covered by
        /// <see cref="VisitorRules"/> third-party phone visit IDs instead.
        /// </summary>
        private static List<string> CollectPhoneAppointmentAliases(PlayerStore store)
        {
            var aliases = new List<string>();
            try
            {
                if (store?.PhoneClientDict == null) return aliases;
                foreach (KeyValuePair<long, StorePhoneClient> pair in store.PhoneClientDict)
                {
                    StorePhoneClient? client = pair.Value;
                    if (client?.alias == null) continue;
                    foreach (string alias in client.alias)
                    {
                        if (!string.IsNullOrWhiteSpace(alias))
                            aliases.Add(alias);
                    }
                }
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not read phone contact aliases for visit priority; built-in and compat IDs still apply. " +
                    exception.Message);
            }
            return aliases;
        }
    }
}
