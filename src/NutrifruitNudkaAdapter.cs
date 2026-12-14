using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace NextOpeningVisitors
{
    internal static class NutrifruitNudkaAdapter
    {
        internal static bool IsFeatureEnabled()
        {
            return FeatureSettings.IsEnabled(ModFeature.NutrifruitNudkaBrewing);
        }

        internal static void Apply(bool enabled)
        {
            DebugLog.Log("Nutrifruit nudka brewing feature enabled=" + enabled);
            try
            {
                SyncLoadedNutrifruitTags(enabled);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Nutrifruit tag sync failed: " + ex.Message);
            }
        }

        internal static void SyncNutrifruitTags(GameItem item, bool enabled)
        {
            if (item == null || !NutrifruitNudkaRules.IsNutrifruitIdentifier(item.identifier))
                return;

            bool shouldTag = NutrifruitNudkaRules.ShouldTagNutrifruit(enabled);
            bool hasTag = item.IsTag(NutrifruitNudkaRules.WineIngredientTag);
            if (shouldTag && !hasTag)
            {
                item.EnableTag(NutrifruitNudkaRules.WineIngredientTag);
                DebugLog.Log(
                    "Nutrifruit wine-ingredient tag applied: item=" + ItemLabel(item));
            }
            else if (!shouldTag && hasTag)
            {
                item.DisableTag(NutrifruitNudkaRules.WineIngredientTag);
                DebugLog.Log(
                    "Nutrifruit wine-ingredient tag removed: item=" + ItemLabel(item));
            }
        }

        private static void SyncLoadedNutrifruitTags(bool enabled)
        {
            int seen = 0;
            EmporiumEntry? entry = EmporiumEntry.Instance;
            if (entry == null) return;
            var roots = new List<GraphNodeStorage?>
            {
                entry.invElement,
                entry.backInvinvElement
            };
            foreach (GraphNodeStorage? root in roots)
            {
                if (root == null) continue;
                foreach (GameItem item in GraphUtils.FindAllChildrenType<GameItem>(root))
                {
                    if (item == null || !NutrifruitNudkaRules.IsNutrifruitIdentifier(item.identifier))
                        continue;
                    seen++;
                    SyncNutrifruitTags(item, enabled);
                }
            }
            DebugLog.Log("Nutrifruit tag sync scanned=" + seen + " enabled=" + enabled);
        }

        internal static bool HasNutrifruitChild(GameItem bottle)
        {
            if (bottle == null) return false;
            foreach (GameItem child in GraphUtils.FindAllChildrenType<GameItem>(bottle))
            {
                if (NutrifruitNudkaRules.IsNutrifruitIdentifier(child?.identifier))
                    return true;
            }
            return false;
        }

        internal static void MarkNudkaBrewIfNeeded(GameItem bottle)
        {
            if (bottle == null) return;
            bool hasNutri = HasNutrifruitChild(bottle);
            if (!NutrifruitNudkaRules.ShouldMarkNudkaBrew(IsFeatureEnabled(), hasNutri))
                return;
            bottle.EnableTag(NutrifruitNudkaRules.NudkaBrewTag);
            int yeast = 1;
            try
            {
                if (bottle.IsTag("WINE_YEAST_POWER_INT"))
                    yeast = bottle.GetTagReadonly("WINE_YEAST_POWER_INT").GetInt();
            }
            catch
            {
                yeast = 1;
            }
            int remaining = NutrifruitNudkaRules.BaseFermentationPeriod;
            DebugLog.Log(
                "Nudka brew marked on start: bottle=" + ItemLabel(bottle) +
                " yeastPower(beforeStartFinalize)=" + yeast +
                " baseRemaining=" + remaining +
                " estDaysWithYeast2=" + NutrifruitNudkaRules.ResolveDaysRemaining(remaining, 2));
        }

        internal static bool TryFinishAsNudka(GameItem bottle)
        {
            if (bottle == null) return false;
            bool tagged = false;
            try { tagged = bottle.IsTag(NutrifruitNudkaRules.NudkaBrewTag); }
            catch { tagged = false; }
            if (!NutrifruitNudkaRules.ShouldFinishAsNudka(tagged))
                return false;

            GameInventory? parent = bottle.parentInventory;
            string bottleLabel = ItemLabel(bottle);
            GameItem? nudka = null;
            try
            {
                nudka = DirectoryMaster.Item(NutrifruitNudkaRules.NudkaId);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Nudka create failed: " + ex.Message);
                return true; // swallow vanilla wine finish to avoid wrong product
            }

            if (nudka == null)
            {
                DebugLog.Log("Nudka brew finish failed: DirectoryMaster returned null nudka; bottle=" + bottleLabel);
                return true;
            }

            try { GeneralHelper.SetItemOwned(nudka, true); }
            catch { }

            // t311u: no empty bottle at brew completion. Mark the nudka as brewed by this feature so that
            // using it later (alcohol-addiction drink, or pouring) returns one wine bottle.
            bool brewedMarked = false;
            try
            {
                nudka.EnableTag(NutrifruitNudkaRules.BrewedNudkaTag);
                brewedMarked = nudka.IsTag(NutrifruitNudkaRules.BrewedNudkaTag);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Could not mark brewed nudka: " + ex.Message);
            }
            RememberBrewedNudka(nudka);
            EnsureNudkaUseHooks(nudka);
            DebugLog.Log(
                "Nudka brew completion: bottle kept until nudka is used; brewedNudkaMarked=" + brewedMarked +
                " bottle=" + bottleLabel +
                " nudka=" + ItemLabel(nudka));

            bool placed = false;
            string place = "none";
            try
            {
                if (parent != null && GraphUtils.TryAcceptAll(parent, nudka) == 0)
                {
                    placed = true;
                    place = "parent";
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Nudka parent place failed: " + ex.Message);
            }

            if (!placed)
            {
                try
                {
                    GraphUtils.EmporiumTryAdd(nudka);
                    placed = nudka.parentInventory != null;
                    place = placed ? "emporium" : "emporium-unplaced";
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[NextOpeningVisitors] Nudka emporium place failed: " + ex.Message);
                }
            }

            if (!placed)
            {
                try { nudka.Destroy(); } catch { }
                DebugLog.Log("Nudka brew finish failed to place nudka; bottle kept unchanged, bottleWas=" + bottleLabel);
                return true;
            }

            bool bottleRemoved = false;
            if (NutrifruitNudkaRules.ShouldRemoveBottleAfterNudkaFinish(tagged, placed))
            {
                try
                {
                    bottle.Destroy();
                    bottleRemoved = bottle is GameItemElement bottleElement
                        ? bottleElement.IsDestroyed()
                        : bottle.parentInventory == null;
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[NextOpeningVisitors] Could not remove wine bottle after nudka finish: " + ex.Message);
                }
            }
            DebugLog.Log(
                "Nudka brew finished: bottleWas=" + bottleLabel +
                " nudka=" + ItemLabel(nudka) +
                " placed=" + place +
                " brewedNudkaMarked=" + brewedMarked +
                " bottleRemoved=" + bottleRemoved +
                " (t311u: bottle returns when the nudka is used)");
            return true;
        }

        // ---------------- t311u: return a wine bottle when a brewed nudka is used ----------------

        private static readonly ConditionalWeakTable<GameItem, object> HookedNudka =
            new ConditionalWeakTable<GameItem, object>();

        /// <summary>
        /// Wraps the brewed nudka's own use callbacks once per instance:
        /// drink (onActivateSlotItemFunc, only usable while alcohol addicted: HealthData.CanUseAlcohol)
        /// and pour into a container (onItemTargetItemFunc). Generic Destroy is not hooked, so selling,
        /// serving or discarding never returns a bottle.
        /// </summary>
        internal static void EnsureNudkaUseHooks(GameItem? item)
        {
            if (item == null) return;
            if (!string.Equals(item.identifier, NutrifruitNudkaRules.NudkaId, StringComparison.Ordinal)) return;
            RestoreBrewedNudkaMark(item);
            // t315u: every nudka can return one bottle while the feature is on, including vanilla nudka.
            // Drink return is handled only by the ActivateSlotItem postfix, so the drink wrapper must not return a bottle.
            if (HookedNudka.TryGetValue(item, out _)) return;
            HookedNudka.Add(item, item);

            Action<GameItem, GameItem>? pour = item.onItemTargetItemFunc;
            item.onItemTargetItemFunc = (src, target) =>
            {
                GameInventory? before = src?.parentInventory;
                try
                {
                    pour?.Invoke(src!, target);
                }
                catch (Exception ex)
                {
                    DebugLog.Log("Nudka pour callback threw: " + ex.GetType().Name + " " + ex.Message + " nudka=" + ItemLabel(src!) + " target=" + ItemLabel(target!));
                    throw;
                }
                TryReturnBottleAfterUse(src, before, "pour");
            };
            DebugLog.Log("Nudka use hooks attached: nudka=" + ItemLabel(item) + " feature=" + IsFeatureEnabled());
        }

        private static void TryReturnBottleAfterUse(GameItem? nudka, GameInventory? parentBefore, string usePath)
        {
            if (nudka == null) return;
            try
            {
                bool isNudka = string.Equals(nudka.identifier, NutrifruitNudkaRules.NudkaId, StringComparison.Ordinal);
                RestoreBrewedNudkaMark(nudka);
                bool brewed = false;
                try { brewed = nudka.IsTag(NutrifruitNudkaRules.BrewedNudkaTag) || IsRememberedBrewedNudka(nudka); }
                catch { brewed = IsRememberedBrewedNudka(nudka); }
                bool consumed = nudka is GameItemElement element
                    ? element.IsDestroyed()
                    : nudka.parentInventory == null;
                bool alreadyReturned = HasReturnedBottle(nudka);
                if (!NutrifruitNudkaRules.ShouldReturnBottleAfterNudkaUse(isNudka, IsFeatureEnabled(), brewed, consumed, alreadyReturned))
                {
                    DebugLog.Log(
                        "Nudka use: path=" + usePath +
                        " returned=False consumed=" + consumed +
                        " brewed=" + brewed +
                        " feature=" + IsFeatureEnabled() +
                        " alreadyReturned=" + alreadyReturned +
                        " nudka=" + ItemLabel(nudka));
                    return;
                }

                // Mark returned before creating the bottle. Clearing the source tag is not reliable after the nudka is destroyed,
                // and the drink wrapper plus ActivateSlotItem postfix previously both returned a bottle.
                MarkReturnedBottle(nudka);
                try { nudka.DisableTag(NutrifruitNudkaRules.BrewedNudkaTag); } catch { }
                ForgetBrewedNudka(nudka);

                GameItem? bottle = DirectoryMaster.Item(NutrifruitNudkaRules.WineBottleId);
                if (bottle == null)
                {
                    DebugLog.Log("Nudka use: path=" + usePath + " returned=False reason=DirectoryMaster null wine_bottle");
                    return;
                }
                try { GeneralHelper.SetItemOwned(bottle, true); } catch { }

                string place = "none";
                try
                {
                    if (parentBefore != null && GraphUtils.TryAcceptAll(parentBefore, bottle) == 0)
                        place = "parent";
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[NextOpeningVisitors] Returned wine bottle parent place failed: " + ex.Message);
                }
                if (place == "none")
                {
                    try
                    {
                        GraphUtils.EmporiumTryAdd(bottle);
                        place = bottle.parentInventory != null ? "emporium" : "emporium-unplaced";
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning("[NextOpeningVisitors] Returned wine bottle emporium place failed: " + ex.Message);
                    }
                }
                DebugLog.Log(
                    "Nudka use: path=" + usePath +
                    " returned=" + (place != "none" && place != "emporium-unplaced") +
                    " bottle=" + ItemLabel(bottle) +
                    " placed=" + place +
                    " nudka=" + ItemLabel(nudka));
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Nudka use bottle return failed: " + ex.Message);
            }
        }


        // t314u: the source tag was present at brew time, but save_26 written after brewing
        // did not contain NEXTOPENING_BREWED_NUDKA_TAG. Remember the nudka uniqueId in mod data
        // so a reload can still recognize it when it is drunk.
        private const string BrewedNudkaIdsKey = "nutrifruit.brewed_nudka_ids.v1";

        private static int ReadNudkaUniqueId(GameItem? item)
        {
            if (item == null) return 0;
            try
            {
                int id = item.GetUniqueID();
                return id;
            }
            catch
            {
                try { return item.uniqueId; }
                catch { return 0; }
            }
        }

        private static HashSet<int> LoadBrewedNudkaIds()
        {
            var ids = new HashSet<int>();
            try
            {
                string raw = ModHelper.GetModData(FeatureSettings.ModId, BrewedNudkaIdsKey, "") ?? "";
                foreach (string part in raw.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (int.TryParse(part.Trim(), out int id) && id != 0) ids.Add(id);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Could not read brewed nudka ids: " + ex.Message);
            }
            return ids;
        }

        private static void SaveBrewedNudkaIds(HashSet<int> ids)
        {
            try
            {
                var parts = new List<string>();
                foreach (int id in ids) parts.Add(id.ToString());
                parts.Sort(StringComparer.Ordinal);
                ModHelper.SetModData(FeatureSettings.ModId, BrewedNudkaIdsKey, string.Join(",", parts));
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Could not save brewed nudka ids: " + ex.Message);
            }
        }

        private static void RememberBrewedNudka(GameItem? nudka)
        {
            int id = ReadNudkaUniqueId(nudka);
            if (id == 0)
            {
                DebugLog.Log("Brewed nudka id not remembered: uniqueId=0 nudka=" + ItemLabel(nudka!));
                return;
            }
            HashSet<int> ids = LoadBrewedNudkaIds();
            if (ids.Add(id)) SaveBrewedNudkaIds(ids);
            DebugLog.Log("Brewed nudka id remembered: uniqueId=" + id + " nudka=" + ItemLabel(nudka!));
        }

        private static bool IsRememberedBrewedNudka(GameItem? nudka)
        {
            if (nudka == null) return false;
            if (!string.Equals(nudka.identifier, NutrifruitNudkaRules.NudkaId, StringComparison.Ordinal)) return false;
            int id = ReadNudkaUniqueId(nudka);
            if (id == 0) return false;
            return LoadBrewedNudkaIds().Contains(id);
        }

        private static void RestoreBrewedNudkaMark(GameItem? nudka)
        {
            if (nudka == null) return;
            if (!IsRememberedBrewedNudka(nudka)) return;
            try
            {
                if (!nudka.IsTag(NutrifruitNudkaRules.BrewedNudkaTag))
                {
                    nudka.EnableTag(NutrifruitNudkaRules.BrewedNudkaTag);
                    DebugLog.Log("Brewed nudka source tag restored from saved id: nudka=" + ItemLabel(nudka));
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Could not restore brewed nudka tag: " + ex.Message);
            }
        }

        private static void ForgetBrewedNudka(GameItem? nudka)
        {
            int id = ReadNudkaUniqueId(nudka);
            if (id == 0) return;
            HashSet<int> ids = LoadBrewedNudkaIds();
            if (ids.Remove(id)) SaveBrewedNudkaIds(ids);
        }


        private static readonly ConditionalWeakTable<GameItem, object> ReturnedBottleNudka =
            new ConditionalWeakTable<GameItem, object>();
        private static readonly HashSet<int> ReturnedBottleIds = new HashSet<int>();

        private static bool HasReturnedBottle(GameItem? nudka)
        {
            if (nudka == null) return false;
            if (ReturnedBottleNudka.TryGetValue(nudka, out _)) return true;
            int id = ReadNudkaUniqueId(nudka);
            return id != 0 && ReturnedBottleIds.Contains(id);
        }

        private static void MarkReturnedBottle(GameItem? nudka)
        {
            if (nudka == null) return;
            if (!ReturnedBottleNudka.TryGetValue(nudka, out _))
                ReturnedBottleNudka.Add(nudka, nudka);
            int id = ReadNudkaUniqueId(nudka);
            if (id != 0) ReturnedBottleIds.Add(id);
        }

        private static readonly Dictionary<GameItem, GameInventory?> DrinkParentBefore =
            new Dictionary<GameItem, GameInventory?>();

        internal static void NoteDrinkAttempt(GameItem? item)
        {
            if (item == null) return;
            if (!string.Equals(item.identifier, NutrifruitNudkaRules.NudkaId, StringComparison.Ordinal)) return;
            RestoreBrewedNudkaMark(item);
            bool tagged = false;
            try { tagged = item.IsTag(NutrifruitNudkaRules.BrewedNudkaTag); } catch { tagged = false; }
            DrinkParentBefore[item] = item.parentInventory;
            DebugLog.Log("Nudka drink attempt noted: nudka=" + ItemLabel(item) + " tagged=" + tagged + " remembered=" + IsRememberedBrewedNudka(item) + " feature=" + IsFeatureEnabled());
        }

        internal static void FinishDrinkAttempt(GameItem? item)
        {
            if (item == null) return;
            if (!DrinkParentBefore.TryGetValue(item, out GameInventory? before)) return;
            DrinkParentBefore.Remove(item);
            TryReturnBottleAfterUse(item, before, "drink");
        }

        private static string ItemLabel(GameItem item)
        {
            if (item == null) return "null";
            string name = item.name ?? item.identifier ?? "?";
            return name + "#" + item.uniqueId + "(" + (item.identifier ?? "?") + ")";
        }
    }

    [HarmonyPatch(typeof(GameItemElement), nameof(GameItemElement.Validate))]
    internal static class NutrifruitNudkaValidatePatch
    {
        private static void Postfix(GameItemElement __instance)
        {
            try
            {
                if (__instance == null) return;
                NutrifruitNudkaAdapter.SyncNutrifruitTags(__instance, NutrifruitNudkaAdapter.IsFeatureEnabled());
                NutrifruitNudkaAdapter.EnsureNudkaUseHooks(__instance);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Nutrifruit validate tag sync failed: " + ex.Message);
            }
        }
    }

    [HarmonyPatch(typeof(WineHelper), nameof(WineHelper.StartFermentation))]
    internal static class NutrifruitNudkaStartFermentationPatch
    {
        private static void Prefix(GameItem item)
        {
            try
            {
                NutrifruitNudkaAdapter.MarkNudkaBrewIfNeeded(item);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Nudka brew mark failed: " + ex.Message);
            }
        }

        private static void Postfix(GameItem item)
        {
            try
            {
                if (item == null || !item.IsTag(NutrifruitNudkaRules.NudkaBrewTag))
                    return;
                int yeast = 1;
                int remaining = 0;
                try
                {
                    yeast = item.GetTagReadonly("WINE_YEAST_POWER_INT").GetInt();
                    remaining = item.GetTagReadonly("FERMENTATION_TIME_REMAINING_INT").GetInt();
                }
                catch { }
                DebugLog.Log(
                    "Nudka brew start finalized: bottle=" + (item.name ?? "?") + "#" + item.uniqueId +
                    " yeastPower=" + yeast +
                    " remaining=" + remaining +
                    " estDays=" + NutrifruitNudkaRules.ResolveDaysRemaining(remaining, yeast));
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Nudka brew start log failed: " + ex.Message);
            }
        }
    }

    [HarmonyPatch(typeof(WineHelper), nameof(WineHelper.FinishFermentation))]
    internal static class NutrifruitNudkaFinishFermentationPatch
    {
        private static bool Prefix(GameItem item)
        {
            try
            {
                return !NutrifruitNudkaAdapter.TryFinishAsNudka(item);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Nudka finish patch failed: " + ex.Message);
                return true;
            }
        }
    }

    [HarmonyPatch(typeof(GameItem), nameof(GameItem.ActivateSlotItem))]
    internal static class NutrifruitNudkaActivatePatch
    {
        private static void Prefix(GameItem __instance)
        {
            try
            {
                NutrifruitNudkaAdapter.EnsureNudkaUseHooks(__instance);
                NutrifruitNudkaAdapter.NoteDrinkAttempt(__instance);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Nudka drink hook failed: " + ex.Message);
            }
        }

        private static void Postfix(GameItem __instance)
        {
            try
            {
                NutrifruitNudkaAdapter.FinishDrinkAttempt(__instance);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Nudka drink return failed: " + ex.Message);
            }
        }
    }

    [HarmonyPatch(typeof(GameItem), nameof(GameItem.Target))]
    internal static class NutrifruitNudkaTargetPatch
    {
        private static void Prefix(GameItem __instance)
        {
            try
            {
                NutrifruitNudkaAdapter.EnsureNudkaUseHooks(__instance);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Nudka pour hook failed: " + ex.Message);
            }
        }
    }
}
