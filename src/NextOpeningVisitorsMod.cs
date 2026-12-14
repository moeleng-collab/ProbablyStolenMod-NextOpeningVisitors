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
            PrinterChipConfigAdapter.Register();
            FeatureSettings.ApplyAll();
            ModHook.OnGameLoadedLate += HandleGameLoaded;
            ModHook.OnNewGameStarted += HandleNewGame;
            ModHook.OnWakingUpLate += AutoEvidenceCallController.OnWakingUp;
            Log?.Log("Initialized: Probably Managed / 经营有方 v1.8.6");
        }

        public void OnDisable()
        {
            NightOwlController.Unregister();
            AmmoItemRegistration.Release();
            SelectiveAdsorbentRegistration.Release();
            LargeChemJarRegistration.Release();
            BackpackUpgradeUI.Unregister();
            DropperMeasurementUI.Unregister();
            PrinterChipConfigAdapter.Unregister();
            FeatureSettings.SetModActive(false);
            FeatureSettings.ApplyAll();
            TradeTabletUI.Cleanup();
            LockForSaleMenu.Cleanup();
            DropperMeasurementUI.Cleanup();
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
                VisitorRules.SetExtraExpeditedIds(CollectSupplierAppointmentAliases(__instance));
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
                    VisitorRules.SetExtraExpeditedIds(CollectSupplierAppointmentAliases(__instance));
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
        /// Official phone suppliers advertise their visit IDs in <c>alias</c>.
        /// Third-party mods that use StorePhoneClient + Supplier + aliases
        /// (e.g. beverage wholesaler couriers) are picked up here without a
        /// hardcoded allowlist.
        /// </summary>
        private static List<string> CollectSupplierAppointmentAliases(PlayerStore store)
        {
            var aliases = new List<string>();
            try
            {
                if (store?.PhoneClientDict == null) return aliases;
                foreach (KeyValuePair<long, StorePhoneClient> pair in store.PhoneClientDict)
                {
                    StorePhoneClient? client = pair.Value;
                    if (client == null) continue;
                    if (client.phoneClientType != StorePhoneClient.PhoneClientType.Supplier)
                        continue;
                    if (client.alias == null) continue;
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
                    "Could not read supplier phone aliases for visit priority; built-in IDs still apply. " +
                    exception.Message);
            }
            return aliases;
        }
    }
}
