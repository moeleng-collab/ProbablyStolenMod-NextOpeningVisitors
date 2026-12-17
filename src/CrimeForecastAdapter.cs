using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class CrimeForecastAdapter
    {
        private const string ProficiencyModId = "prof.system";
        private const string WildeFixer4Id = "RK_WILD_FIXER_4";
        private const string WildeAlcoholWholesaleId = "RK_ALCOHOL_WHOLESALE";
        private const string WildeWaterReligionId = "RK_WATER_RELIGION";
        private const string WildeMasterBrewer2Id = "RK_MASTER_BREWER_2";

        internal static TradeForecastResult? ForecastCurrentTrade(NegociationUIManager manager)
        {
            PlayerStore? store = PlayerStore.Instance;
            if (store?.secData == null || store.currentClientInstance == null || manager == null) return null;
            StoreClient? client = store.currentClientInstance.GetClientBlueprint();
            if (client == null) return null;

            List<GameItem> sellable = manager.GetSellableItem();
            if (sellable == null || sellable.Count == 0) return null;

            var input = new TradeForecastInput
            {
                EvidenceLevel = store.secData.evidenceLevel,
                ClientFaction = client.clientFaction ?? "",
                ClientDoesNotContributeToEvidence = client.isNoContributeToEvidence,
                LowerLevelTightLips = StoreReputation.IsPerkUnlocked("LLTIGHTLIPS"),
                Intimidating = StartingPerk.IsIntimidating(),
                Blabbermouth = StartingPerk.IsBlabbermouth()
            };
            CopyAmounts(store.secData.crimeAmount, input.CurrentCrimeAmounts);
            ApplyProficiencyTradeCompat(input);

            foreach (GameItem item in sellable)
            {
                if (item == null) continue;
                AddItem(input.Items, item);
                List<GameItem> children = item.FindAllChildItems();
                if (children == null) continue;
                foreach (GameItem child in children)
                {
                    if (child != null && !child.IsTag("ITEM_BEHIND_LOCK_TAG")) AddItem(input.Items, child);
                }
            }

            TradeForecastResult result = CrimeForecastRules.ForecastTrade(input);
            if (input.ProficiencyWhitewashPercent > 0
                || input.ProficiencySmuggleLinePercent > 0
                || input.ProficiencyWeaponLinePercent > 0)
            {
                DebugLog.Log(() =>
                    "[CrimeForecast] trade compat wash=" + input.ProficiencyWhitewashPercent
                    + "% smuggle=" + input.ProficiencySmuggleLinePercent
                    + "% weapon=" + input.ProficiencyWeaponLinePercent
                    + "% added=" + result.AddedCrimeTotal);
            }
            return result;
        }

        internal static NightForecastResult? ForecastCurrentNight()
        {
            PlayerStore? store = PlayerStore.Instance;
            if (store?.secData == null) return null;
            bool useFixer = StoreService.GetWildFixerService()?.isUsing ?? false;
            bool useFixer4 = false;
            try
            {
                useFixer4 = NetworkUpgrade.IsUnlocked(WildeFixer4Id);
            }
            catch (Exception)
            {
                useFixer4 = false;
            }

            var input = new NightForecastInput
            {
                EvidenceLevel = store.secData.evidenceLevel,
                UseFixer = useFixer,
                FixerTier = NetworkUpgrade.GetWildFixerTier(),
                UseWildFixer4 = useFixer && useFixer4,
                SecTrusted = StoreReputation.IsPerkUnlocked("SEC_TRUSTED"),
                SecPriority = StoreReputation.IsPerkUnlocked("SEC_PRIORITY"),
                SecWatchlist = StoreReputation.IsPerkUnlocked("SEC_WATCHLIST"),
                UlPetition = StoreReputation.IsPerkUnlocked("UL_PETITION")
            };
            CopyAmounts(store.secData.crimeAmount, input.CurrentCrimeAmounts);
            NightForecastResult result = CrimeForecastRules.ForecastNight(input);
            if (input.UseWildFixer4)
            {
                DebugLog.Log(() =>
                    "[CrimeForecast] night Wilde fixer IV "
                    + input.CurrentCrimeAmounts.Count + " records: "
                    + result.CurrentCrimeTotal + " → " + result.AfterFixerCrimeTotal);
            }
            return result;
        }

        private static void ApplyProficiencyTradeCompat(TradeForecastInput input)
        {
            try
            {
                if (!ModLoader.IsModEnabled(ProficiencyModId)) return;

                int smuggleRank = ReadProficiencyInt("u.contraband");
                int weaponRank = ReadProficiencyInt("u.weapon");
                input.ProficiencySmuggleLinePercent = CrimeForecastCompatRules.LinePercentFromRank(smuggleRank);
                input.ProficiencyWeaponLinePercent = CrimeForecastCompatRules.LinePercentFromRank(weaponRank);

                int choice10 = ReadProficiencyInt("c10.contraband");
                int ability = ReadProficiencyInt("a10.contraband");
                if (choice10 == 3 && ability == 1)
                {
                    input.ProficiencyWhitewashPercent = CrimeForecastCompatRules.ClampWhitewashPercent(
                        ReadProficiencyWhitewashPercent());
                }
            }
            catch (Exception ex)
            {
                DebugLog.Log(() => "[CrimeForecast] proficiency compat skipped: " + ex.Message);
            }
        }

        private static int ReadProficiencyInt(string key)
        {
            try
            {
                if (!ModHelper.HasModData(ProficiencyModId, key)) return 0;
                return ModHelper.GetModDataInt(ProficiencyModId, key, 0);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        private static int ReadProficiencyWhitewashPercent()
        {
            try
            {
                ModConfig? config = ModConfig.Find(ProficiencyModId);
                ConfigEntry? entry = config?.Get("specWhitewashPct");
                if (entry != null)
                {
                    return CrimeForecastCompatRules.ParsePercentConfig(
                        entry.Serialize(),
                        CrimeForecastCompatRules.DefaultWhitewashPercent);
                }
            }
            catch (Exception)
            {
            }
            return CrimeForecastCompatRules.DefaultWhitewashPercent;
        }

        private static void AddItem(ICollection<TradeItemForecastInput> target, GameItem item)
        {
            int negotiated = ReadForecastNegotiatedValue(item);
            target.Add(new TradeItemForecastInput
            {
                NegotiatedValue = negotiated,
                IsStolen = item.IsTag("STOLEN_TAG"),
                StolenHeat = item.IsTag("STOLEN_TAG") ? item.GetTagReadonly("STOLEN_VALUE_INT").GetInt() : 0,
                ContrabandKind = GetContrabandKind(item),
                MatchesWeaponCategory = ItemMatchesWeaponCategory(item)
            });
        }

        private static int ReadForecastNegotiatedValue(GameItem item)
        {
            long value = item.GetNegociatedValue();
            try
            {
                // During real SellItem Wilde sets PriceContext.Selling=true so children get bonuses
                // even without IS_OWNED_TAG. Forecast refresh does not, so patch only that gap.
                if (!item.IsTag("IS_OWNED_TAG"))
                {
                    int bonus = ComputeWildeSaleBonusPercent(item);
                    if (bonus != 0)
                    {
                        long before = value;
                        value = CrimeForecastCompatRules.ApplySalePriceBonus(value, bonus);
                        DebugLog.Log(() =>
                            "[CrimeForecast] Wilde child price bonus +" + bonus
                            + "% " + before + " → " + value
                            + " id=" + (item.identifier ?? "?"));
                    }
                }
            }
            catch (Exception ex)
            {
                DebugLog.Log(() => "[CrimeForecast] Wilde price bonus skipped: " + ex.Message);
            }
            return (int)value;
        }

        private static int ComputeWildeSaleBonusPercent(GameItem item)
        {
            int bonus = 0;
            try
            {
                if (NetworkUpgrade.IsUnlocked(WildeAlcoholWholesaleId)
                    && CrimeForecastCompatRules.IsAlcoholOrTobacco(
                        item.IsGameItemType("ALCOHOL"),
                        item.IsTag("CIGARETTE_TAG"),
                        item.identifier))
                {
                    bonus += CrimeForecastCompatRules.WildeAlcoholTobaccoBonusPercent(true);
                }
                if (NetworkUpgrade.IsUnlocked(WildeWaterReligionId)
                    && CrimeForecastCompatRules.IsWaterItem(
                        item.IsGameItemType("WATER_RATION"),
                        item.IsGameItemType("WATER"),
                        item.identifier))
                {
                    bonus += CrimeForecastCompatRules.WildeWaterBonusPercent(true);
                }
                if (NetworkUpgrade.IsUnlocked(WildeMasterBrewer2Id)
                    && IsHandmadeWineItem(item))
                {
                    bonus += CrimeForecastCompatRules.WildeHandmadeWineBonusPercent(true);
                }
            }
            catch (Exception)
            {
                return 0;
            }
            return bonus;
        }

        private static bool IsHandmadeWineItem(GameItem item)
        {
            try
            {
                if (!item.IsTag("WINE_CONTAINER_STATE")) return false;
                if (item.IsTag("WINE_COUNTERFEIT_TAG")) return false;
                int state = item.GetTagReadonly("WINE_CONTAINER_STATE").GetInt();
                return CrimeForecastCompatRules.IsHandmadeWine(true, false, state);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static bool ItemMatchesWeaponCategory(GameItem item)
        {
            try
            {
                return CrimeForecastCompatRules.MatchesWeaponCategory(
                    item.IsGameItemType("WEAPON"),
                    item.IsGameItemType("FIREARM"),
                    item.IsGameItemType("GUN_MOD"),
                    item.IsTag("MELEE_WEAPON_TAG"),
                    item.IsTag("MELEE_SHARP_WEAPON_TAG"),
                    item.IsTag("MELEE_BLUNT_WEAPON_TAG"),
                    item.IsTag("ANTIQUE_FIREARM_TAG"),
                    item.IsTag("ADV_GUN_TAG"),
                    item.IsTag("WEAPON_MOD_TAG"),
                    item.IsTag("GUN_FRAME_TAG"));
            }
            catch (Exception)
            {
                return item.IsGameItemType("WEAPON");
            }
        }

        private static TradeContrabandKind GetContrabandKind(GameItem item)
        {
            if (!item.IsTag("CONTRABAND_ITEM_TAG")) return TradeContrabandKind.None;
            if (item.IsGameItemType("SUBSTANCE")) return TradeContrabandKind.Substance;
            if (item.IsGameItemType("WEAPON")) return TradeContrabandKind.Weapon;
            if (item.IsGameItemType("ACCESS_CARD")) return TradeContrabandKind.AccessCard;
            return TradeContrabandKind.Other;
        }

        private static void CopyAmounts(IEnumerable<int>? source, ICollection<int> target)
        {
            if (source == null) return;
            foreach (int amount in source) target.Add(amount);
        }
    }
}

