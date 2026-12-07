using System;
using HarmonyLib;

namespace NextOpeningVisitors
{
    internal static class CommissaryNightAccessAdapter
    {
        internal static bool IsFeatureEnabled()
        {
            return FeatureSettings.IsEnabled(ModFeature.CommissaryNightAccess);
        }
    }

    [HarmonyPatch(typeof(CommissaryLocation), nameof(CommissaryLocation.IsDiscovered))]
    internal static class CommissaryNightAccessDiscoveredPatch
    {
        private static void Postfix(ref bool __result)
        {
            try
            {
                if (!CommissaryNightAccessAdapter.IsFeatureEnabled())
                    return;

                bool bannedPerk = false;
                bool stamp = false;
                bool afterhours = false;
                if (PlayerStore.Instance != null)
                {
                    try
                    {
                        bannedPerk = StartingPerk.IsPerkActive(
                            CommissaryNightAccessRules.BannedCommissaryPerkId);
                    }
                    catch (Exception)
                    {
                        bannedPerk = false;
                    }
                    stamp = PlayerStore.Instance.isStampIntroduced;
                    afterhours = PlayerStore.Instance.isAfterhoursIntroduced;
                }

                __result = CommissaryNightAccessRules.ShouldExposeCommissary(
                    featureEnabled: true,
                    vanillaDiscovered: __result,
                    hasBannedCommissaryPerk: bannedPerk,
                    stampIntroduced: stamp,
                    afterhoursIntroduced: afterhours);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not restore commissary night access. " + exception.Message);
            }
        }
    }
}
