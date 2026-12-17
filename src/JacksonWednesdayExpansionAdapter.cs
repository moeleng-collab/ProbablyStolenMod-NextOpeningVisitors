using System;
using System.Linq;
using HarmonyLib;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Before Monday Special Stock is unlocked, force Dr. Jackson's expansion sale
    /// visit every Wednesday with one storage bay and one machine bay.
    /// Uses a dedicated client id so vanilla inventorStorage cooldown is untouched.
    /// </summary>
    internal static class JacksonWednesdayExpansionAdapter
    {
        internal static bool IsFeatureEnabled()
        {
            return FeatureSettings.IsEnabled(ModFeature.JacksonWednesdayExpansion);
        }

        internal static void Apply(bool enabled)
        {
            DebugLog.Log(() =>
                "Jackson Wednesday expansion feature enabled=" + enabled +
                (enabled
                    ? " (Prefix HandleInventorClient when day%7==3 and JACKSON_SPECIAL_STOCK locked)"
                    : " skip=feature_off (vanilla HandleInventorClient)"));
        }

        internal static StoreClient CreateWednesdayClient()
        {
            StoreClient storeClient = new StoreClient();
            storeClient.identifier = JacksonWednesdayExpansionRules.ClientId;
            storeClient.displayName = LocHelper.GetLocalizedClientName("name_dr._jackson");
            storeClient.spriteName = SpriteDict.GetInventorSpriteName();
            storeClient.clientFaction = "FACTION_LOWER_LEVEL";
            storeClient.nonShootable = true;
            storeClient.cooldown = 0;
            storeClient.clientIntent = StoreClient.ClientIntent.SELL;
            storeClient.isBargainAvailable = false;
            storeClient.mainDialogue
                .SetText(storeClient.displayName, LocHelper.GetLocalizedDialogue("dialog_inventor_storage_1"))
                .NextDialogue()
                .SetText(storeClient.displayName, LocHelper.GetLocalizedDialogue("dialog_inventor_storage_2"))
                .NextDialogue()
                .SetText(storeClient.displayName, LocHelper.GetLocalizedDialogue("dialog_inventor_storage_3"))
                .NextDialogue()
                .SetText(storeClient.displayName, LocHelper.GetLocalizedDialogue("dialog_inventor_storage_4"))
                .SetStartAction(delegate
                {
                    PlayerStore.Instance.AddDirectSellingItemToTable(
                        JacksonWednesdayExpansionRules.StorageBayId);
                    PlayerStore.Instance.AddDirectSellingItemToTable(
                        JacksonWednesdayExpansionRules.MachineBayId);
                    DebugLog.Log(() =>
                        "Jackson Wednesday expansion stocked " +
                        JacksonWednesdayExpansionRules.StorageBayId + " + " +
                        JacksonWednesdayExpansionRules.MachineBayId);
                });
            storeClient.onItemAddedToWeighted = delegate(GameItem item)
            {
                if (!GeneralHelper.IsItemOwned(item) && StoreReputation.IsPerkUnlocked("LLPILLAR"))
                {
                    item.AddItemFeature(ItemFeatureList.DiscountBuy15());
                }
            };
            storeClient.CompleteClientCreation();
            return storeClient;
        }

        internal static bool QueueAlreadyHasClient(StoreClientManager manager)
        {
            if (manager?.clientStack == null)
                return false;
            return manager.clientStack.Any(c =>
                c != null &&
                string.Equals(
                    c.identifier,
                    JacksonWednesdayExpansionRules.ClientId,
                    StringComparison.Ordinal));
        }
    }

    [HarmonyPatch(typeof(StoreClientManager), nameof(StoreClientManager.HandleInventorClient))]
    internal static class JacksonWednesdayExpansionHandleInventorPatch
    {
        private static bool Prefix(StoreClientManager __instance)
        {
            try
            {
                bool featureEnabled = JacksonWednesdayExpansionAdapter.IsFeatureEnabled();
                bool specialStock = false;
                bool llAvoided = false;
                int day = 0;

                try
                {
                    specialStock = NetworkUpgrade.IsUnlocked(
                        JacksonWednesdayExpansionRules.SpecialStockUpgradeId);
                }
                catch (Exception)
                {
                    specialStock = false;
                }

                try
                {
                    llAvoided = StoreReputation.IsPerkUnlocked(
                        JacksonWednesdayExpansionRules.LlAvoidedPerkId);
                }
                catch (Exception)
                {
                    llAvoided = false;
                }

                if (StoreStation.Instance != null)
                    day = StoreStation.Instance.dayCounter;

                bool offer = JacksonWednesdayExpansionRules.ShouldOfferWednesday(
                    featureEnabled, specialStock, llAvoided, day);

                DebugLog.Log(() => JacksonWednesdayExpansionRules.DescribeDecision(
                    featureEnabled, specialStock, llAvoided, day));

                if (!offer)
                    return true;

                if (JacksonWednesdayExpansionAdapter.QueueAlreadyHasClient(__instance))
                {
                    DebugLog.Log(() =>
                        "Jackson Wednesday expansion already queued; skip vanilla HandleInventorClient");
                    return false;
                }

                __instance.AddClient(JacksonWednesdayExpansionAdapter.CreateWednesdayClient());
                DebugLog.Log(() =>
                    "Jackson Wednesday expansion AddClient id=" +
                    JacksonWednesdayExpansionRules.ClientId + " day=" + day);
                return false;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Jackson Wednesday expansion failed; falling back to vanilla. " +
                    exception.Message);
                return true;
            }
        }
    }
}
