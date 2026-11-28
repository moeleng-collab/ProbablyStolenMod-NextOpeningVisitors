using System;
using System.Reflection;
using HarmonyLib;

namespace NextOpeningVisitors
{
    internal static class AmmoStock
    {
        private static bool FeatureActive => FeatureSettings.IsEnabled(ModFeature.AmmoManufacturing);

        internal static void Offer(string id, bool stolen = false)
        {
            PlayerStore? store = PlayerStore.Instance;
            if (store == null || string.IsNullOrEmpty(id))
                return;
            store.AddDirectSellingItemToTable(id, isOwend: false, isStolen: stolen);
        }

        internal static void OfferMany(string id, int count, bool stolen = false)
        {
            for (int i = 0; i < count; i++)
                Offer(id, stolen);
        }

        internal static void AppendEndAction(Dialogue? root, Action extra)
        {
            if (root == null || extra == null)
                return;

            Dialogue? lastWithAction = null;
            Dialogue? current = root;
            while (current != null)
            {
                if (current.endAction != null)
                    lastWithAction = current;
                current = current.nextDialogue;
            }

            if (lastWithAction == null)
            {
                NextOpeningVisitorsMod.Log?.Warning("No existing dialogue end action to wrap; skipped adding mod stock to this visitor.");
                return;
            }

            Action original = lastWithAction.endAction;
            lastWithAction.endAction = () =>
            {
                original();
                extra();
            };
        }

        internal static int ScavMaterialChance()
        {
            return 25 + Math.Max(-15, StoreReputation.GetLLReputation() / 2);
        }

        internal static bool RollScavChance()
        {
            return RNG.Roll(ScavMaterialChance());
        }

        internal static bool CrateLuckRoll(int chance, float luckMult)
        {
            MethodInfo? method = AccessTools.Method(typeof(PreBuiltItemHelper), "LuckRoll", new Type[] { typeof(int), typeof(float) });
            if (method != null)
                return (bool)method.Invoke(null, new object[] { chance, luckMult })!;
            return RNG.Roll((float)chance * luckMult);
        }

        internal static void TryAddToCrate(GameItem crate, string id)
        {
            GameItem item = DirectoryMaster.Item(id);
            MethodInfo? method = AccessTools.Method(typeof(PreBuiltItemHelper), "TryAdd", new Type[] { typeof(GameItem), typeof(GameItem) });
            if (method != null)
            {
                method.Invoke(null, new object[] { crate, item });
                return;
            }

            if (item != null)
                GraphUtils.TryAcceptAll(crate, item);
        }

        internal static void AddGunpowderToRetiredGunsmith()
        {
            if (!FeatureActive) return;
            Offer(AmmoItemIds.Gunpowder);
            if (RNG.Roll(AmmoItemIds.GunpowderRetiredSecondChance))
                Offer(AmmoItemIds.Gunpowder);
        }

        internal static void AddAmmoChipsToRetiredGunsmith()
        {
            if (!FeatureActive) return;
            foreach (ChipSpec chip in AmmoItemIds.Chips)
            {
                if (RNG.Roll(chip.StockChance))
                    Offer(chip.Id);
            }
        }

        internal static void AddGunpowderScavRolls()
        {
            if (!FeatureActive) return;
            for (int i = 0; i < AmmoItemIds.GunpowderScavRolls; i++)
            {
                if (RollScavChance())
                    Offer(AmmoItemIds.Gunpowder);
            }
        }

        internal static void AddStolenGunpowder()
        {
            if (!FeatureActive) return;
            if (RNG.Roll(AmmoItemIds.ThiefGunpowderChance * StoreClientList.GetBMRepStockMult()))
                Offer(AmmoItemIds.Gunpowder, stolen: true);
        }

        internal static void AddGunsmithNewAmmo()
        {
            if (!FeatureActive) return;
            foreach (string id in AmmoItemIds.NewCommonAmmoIds)
            {
                for (int i = 0; i < AmmoItemIds.GunsmithCommonCopies; i++)
                {
                    if (RNG.Roll(AmmoItemIds.GunsmithCommonChance))
                        Offer(id);
                }
            }
        }

        internal static void AddEvidenceAmmo(GameItem crate, float luckMult)
        {
            if (!FeatureActive) return;
            foreach (AmmoSpec ammo in AmmoItemIds.Ammo)
            {
                if (CrateLuckRoll(AmmoItemIds.EvidenceAmmoLuck, luckMult))
                    TryAddToCrate(crate, ammo.Id);
            }
        }

        internal static void AddSecurityShotgunAmmo(GameItem crate, float luckMult)
        {
            if (!FeatureActive) return;
            for (int copy = 0; copy < AmmoItemIds.SecurityShotgunCopies; copy++)
            {
                foreach (string id in AmmoItemIds.ShotgunAmmoIds)
                {
                    if (CrateLuckRoll(AmmoItemIds.SecurityShotgunLuck, luckMult))
                        TryAddToCrate(crate, id);
                }
            }
        }
    }

    [HarmonyPatch(typeof(StoreClientListSpec), nameof(StoreClientListSpec.CreateRetiredGunsmith))]
    internal static class RetiredGunsmithStockPatch
    {
        private static void Postfix(StoreClient __result)
        {
            try
            {
                if (!FeatureSettings.IsEnabled(ModFeature.AmmoManufacturing)) return;
                if (__result?.mainDialogue == null) return;
                AmmoStock.AppendEndAction(__result.mainDialogue, () =>
                {
                    AmmoStock.AddGunpowderToRetiredGunsmith();
                    AmmoStock.AddAmmoChipsToRetiredGunsmith();
                });
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not add gunpowder or ammo chips to the retired gunsmith. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(StoreClientList), nameof(StoreClientList.AddScavGeneralStock))]
    internal static class ScavGeneralGunpowderPatch
    {
        private static void Postfix()
        {
            try
            {
                if (!FeatureSettings.IsEnabled(ModFeature.AmmoManufacturing)) return;
                AmmoStock.AddGunpowderScavRolls();
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not add gunpowder to scavenger general stock. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(StoreClientListSupplier), nameof(StoreClientListSupplier.AddScavMaterialStock))]
    internal static class ScavMaterialGunpowderPatch
    {
        private static void Postfix()
        {
            try
            {
                if (!FeatureSettings.IsEnabled(ModFeature.AmmoManufacturing)) return;
                AmmoStock.AddGunpowderScavRolls();
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not add gunpowder to scavenger material stock. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(StoreClientList), nameof(StoreClientList.CreateThief))]
    internal static class ThiefGunpowderPatch
    {
        private static void Postfix(StoreClient __result)
        {
            try
            {
                if (!FeatureSettings.IsEnabled(ModFeature.AmmoManufacturing)) return;
                if (__result?.mainDialogue == null) return;
                AmmoStock.AppendEndAction(__result.mainDialogue, () => AmmoStock.AddStolenGunpowder());
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not add gunpowder to the thief. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(StoreClientList), nameof(StoreClientList.CreatePettyThief))]
    internal static class PettyThiefGunpowderPatch
    {
        private static void Postfix(StoreClient __result)
        {
            try
            {
                if (!FeatureSettings.IsEnabled(ModFeature.AmmoManufacturing)) return;
                if (__result?.mainDialogue == null) return;
                AmmoStock.AppendEndAction(__result.mainDialogue, () => AmmoStock.AddStolenGunpowder());
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not add gunpowder to the petty thief. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(StoreClientList), nameof(StoreClientList.CreateGunsmith))]
    internal static class LowerLevelGunsmithAmmoPatch
    {
        private static void Postfix(StoreClient __result)
        {
            try
            {
                if (!FeatureSettings.IsEnabled(ModFeature.AmmoManufacturing)) return;
                if (__result?.mainDialogue == null) return;
                AmmoStock.AppendEndAction(__result.mainDialogue, AmmoStock.AddGunsmithNewAmmo);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not add new ammo to the lower-level gunsmith. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(PreBuiltItemHelper), "FillEvidence")]
    internal static class EvidenceCrateAmmoPatch
    {
        private static void Postfix(GameItem gameItem, float luckMult)
        {
            try
            {
                if (!FeatureSettings.IsEnabled(ModFeature.AmmoManufacturing)) return;
                AmmoStock.AddEvidenceAmmo(gameItem, luckMult);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not add new ammo to an evidence crate. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(PreBuiltItemHelper), "FillSecurity")]
    internal static class SecurityCrateShotgunAmmoPatch
    {
        private static void Postfix(GameItem gameItem, float luckMult)
        {
            try
            {
                if (!FeatureSettings.IsEnabled(ModFeature.AmmoManufacturing)) return;
                AmmoStock.AddSecurityShotgunAmmo(gameItem, luckMult);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning("Could not add 12 gauge ammo to a security crate. " + exception.Message);
            }
        }
    }
}
