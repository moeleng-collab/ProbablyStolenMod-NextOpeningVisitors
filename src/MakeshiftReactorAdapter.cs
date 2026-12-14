using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace NextOpeningVisitors
{
    internal static class MakeshiftReactorAdapter
    {
        private static readonly FieldInfo? PerksField =
            AccessTools.Field(typeof(StartingPerkList), "Perks");

        internal static bool IsFeatureEnabled()
        {
            return FeatureSettings.IsEnabled(ModFeature.MakeshiftReactorEnhancements);
        }

        internal static void Apply(bool enabled)
        {
            int cost = MakeshiftReactorRules.ResolvePerkCost(enabled);
            SyncPerkCostInList(cost);
            DebugLog.Log(
                "Makeshift reactor feature enabled=" + enabled +
                " perkCost=" + cost +
                " chargeMode=" + MakeshiftReactorRules.ChargeModeLabel(enabled) +
                " chargePhase=" + MakeshiftReactorRules.ChargePhaseLabel(enabled) +
                " uncapped=" + enabled);
        }

        internal static void SyncPerkCostInList(int cost)
        {
            try
            {
                if (PerksField?.GetValue(null) is not List<StartingPerk> perks)
                {
                    DebugLog.Log("Makeshift reactor perk cost sync skipped: Perks list unavailable.");
                    return;
                }

                int updated = 0;
                for (int i = 0; i < perks.Count; i++)
                {
                    StartingPerk perk = perks[i];
                    if (perk == null || perk.id != MakeshiftReactorRules.PerkId)
                        continue;
                    int before = perk.cost;
                    perk.cost = cost;
                    updated++;
                    DebugLog.Log(
                        "Makeshift reactor perk cost applied: id=" + perk.id +
                        " before=" + before + " after=" + perk.cost);
                }

                if (updated == 0)
                    DebugLog.Log("Makeshift reactor perk cost applied: no list entry yet; factory postfix will set cost=" + cost);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Makeshift reactor perk cost sync failed: " + ex.Message);
            }
        }

        private static int ReadBatteryEnergy(GameItem battery)
        {
            try
            {
                return battery.GetTagReadonly(PowerHelper.POWER_SOURCE_ITEM_ENERGY).GetInt();
            }
            catch
            {
                return -1;
            }
        }

        private static string ItemLabel(GameItem item)
        {
            if (item == null) return "null";
            string name = item.name ?? item.identifier ?? "?";
            return name + "#" + item.uniqueId;
        }

        private static bool TryChargeBattery(
            GameItem battery,
            int amount,
            string kind,
            string host,
            HashSet<int> chargedIds,
            ref int chargedCount,
            ref int skippedCount)
        {
            if (battery == null)
            {
                skippedCount++;
                DebugLog.Log(
                    "Makeshift reactor charge target skip: kind=" + kind +
                    " host=" + host + " reason=null-battery");
                return false;
            }

            int id = battery.uniqueId;
            if (!chargedIds.Add(id))
            {
                skippedCount++;
                DebugLog.Log(
                    "Makeshift reactor charge target skip: kind=" + kind +
                    " host=" + host + " item=" + ItemLabel(battery) +
                    " reason=already-charged-this-pass");
                return false;
            }

            if (!battery.IsTag(PowerHelper.POWER_SOURCE_ITEM_TAG))
            {
                skippedCount++;
                DebugLog.Log(
                    "Makeshift reactor charge target skip: kind=" + kind +
                    " host=" + host + " item=" + ItemLabel(battery) +
                    " reason=not-power-source");
                return false;
            }

            int before = ReadBatteryEnergy(battery);
            PowerHelper.ChargeBattery(battery, amount);
            int after = ReadBatteryEnergy(battery);
            chargedCount++;
            DebugLog.Log(
                "Makeshift reactor charge target: kind=" + kind +
                " host=" + host +
                " item=" + ItemLabel(battery) +
                " amount=" + amount +
                " before=" + before +
                " after=" + after +
                " delta=" + (after >= 0 && before >= 0 ? (after - before).ToString() : "?"));
            return true;
        }

        private static void ChargeMachineBattery(
            GameItem machine,
            int amount,
            HashSet<int> chargedIds,
            ref int machineHosts,
            ref int chargedCount,
            ref int skippedCount)
        {
            machineHosts++;
            bool hasWindow = machine.contentWindow != null;
            GameSlotInventory? slot = null;
            try { slot = MachineHelper.GetBatterySlot(machine); }
            catch (Exception ex)
            {
                DebugLog.Log(
                    "Makeshift reactor charge target skip: kind=machine host=" + ItemLabel(machine) +
                    " reason=get-battery-slot-failed err=" + ex.Message +
                    " contentWindow=" + hasWindow);
            }

            if (slot != null && slot.childItem != null)
            {
                TryChargeBattery(
                    slot.childItem,
                    amount,
                    "battery-inside-machine",
                    ItemLabel(machine),
                    chargedIds,
                    ref chargedCount,
                    ref skippedCount);
                return;
            }

            // Fallback: walk nested items under the machine (content window graph).
            List<GameItem>? nested = null;
            try { nested = machine.FindAllChildItems(); }
            catch (Exception ex)
            {
                DebugLog.Log(
                    "Makeshift reactor charge target skip: kind=machine host=" + ItemLabel(machine) +
                    " reason=find-children-failed err=" + ex.Message +
                    " contentWindow=" + hasWindow +
                    " slotNull=" + (slot == null) +
                    " slotEmpty=" + (slot != null && slot.childItem == null));
                skippedCount++;
                return;
            }

            int nestedCharged = 0;
            if (nested != null)
            {
                for (int i = 0; i < nested.Count; i++)
                {
                    GameItem child = nested[i];
                    if (child == null || !child.IsTag(PowerHelper.POWER_SOURCE_ITEM_TAG))
                        continue;
                    if (TryChargeBattery(
                        child,
                        amount,
                        "battery-inside-machine-fallback",
                        ItemLabel(machine),
                        chargedIds,
                        ref chargedCount,
                        ref skippedCount))
                    {
                        nestedCharged++;
                    }
                }
            }

            if (nestedCharged == 0)
            {
                skippedCount++;
                DebugLog.Log(
                    "Makeshift reactor charge target skip: kind=machine host=" + ItemLabel(machine) +
                    " reason=no-battery-in-slot-or-nested" +
                    " contentWindow=" + hasWindow +
                    " slotNull=" + (slot == null) +
                    " slotEmpty=" + (slot != null && slot.childItem == null));
            }
        }

        private static bool IsBatteryInsideListedMachine(GameItem battery, List<GameItem> items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                GameItem host = items[i];
                if (host == null || !host.IsTag(MachineHelper.MACHINE_RECHARGABLE_TAG))
                    continue;
                try
                {
                    GameSlotInventory slot = MachineHelper.GetBatterySlot(host);
                    if (slot?.childItem != null && ReferenceEquals(slot.childItem, battery))
                        return true;
                }
                catch
                {
                    // ignore lookup failures for classification
                }
            }
            return false;
        }

        private static void ChargeAll(GameItem reactor, string phase)
        {
            int chargePerNight = ReactorHelper.GetChargePerNight(reactor);
            bool powered = ReactorHelper.ProvidesPower(reactor);
            if (chargePerNight <= 0 || !powered)
            {
                DebugLog.Log(
                    "Makeshift reactor charge: mode=global phase=" + phase +
                    " reactor=" + ItemLabel(reactor) +
                    " skipped charge=" + chargePerNight +
                    " powered=" + powered);
                return;
            }

            if (EmporiumEntry.Instance == null)
            {
                DebugLog.Log(
                    "Makeshift reactor charge: mode=global phase=" + phase +
                    " aborted, EmporiumEntry missing.");
                return;
            }

            List<GameItem> items;
            try { items = EmporiumEntry.Instance.GetAllItems(); }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Makeshift reactor GetAllItems failed: " + ex.Message);
                return;
            }

            if (items == null)
                return;

            var chargedIds = new HashSet<int>();
            int chargedCount = 0;
            int skippedCount = 0;
            int looseBatteries = 0;
            int machineHosts = 0;

            DebugLog.Log(
                "Makeshift reactor charge: mode=global phase=" + phase +
                " reactor=" + ItemLabel(reactor) +
                " charge=" + chargePerNight +
                " powered=True itemsScanned=" + items.Count);

            for (int i = 0; i < items.Count; i++)
            {
                GameItem item = items[i];
                if (item == null || ReferenceEquals(item, reactor))
                    continue;

                if (item.IsTag(PowerHelper.POWER_SOURCE_ITEM_TAG))
                {
                    bool insideMachine = IsBatteryInsideListedMachine(item, items);
                    if (insideMachine)
                    {
                        // Machine pass below owns these so before/after logs stay with the host.
                        continue;
                    }

                    looseBatteries++;
                    TryChargeBattery(
                        item,
                        chargePerNight,
                        "loose-battery",
                        "store",
                        chargedIds,
                        ref chargedCount,
                        ref skippedCount);
                }
                else if (item.IsTag(MachineHelper.MACHINE_RECHARGABLE_TAG))
                {
                    ChargeMachineBattery(
                        item,
                        chargePerNight,
                        chargedIds,
                        ref machineHosts,
                        ref chargedCount,
                        ref skippedCount);
                }
            }

            DebugLog.Log(
                "Makeshift reactor charge: mode=global phase=" + phase +
                " reactor=" + ItemLabel(reactor) +
                " charge=" + chargePerNight +
                " looseBatteries=" + looseBatteries +
                " machines=" + machineHosts +
                " charged=" + chargedCount +
                " skipped=" + skippedCount);
        }

        private static void ChargeAllPoweredReactorsAfterMachineDraw()
        {
            if (!IsFeatureEnabled())
                return;
            if (EmporiumEntry.Instance == null)
            {
                DebugLog.Log("Makeshift reactor deferred charge aborted: EmporiumEntry missing.");
                return;
            }

            List<GameItem> items;
            try { items = EmporiumEntry.Instance.GetAllItems(); }
            catch (Exception ex)
            {
                Debug.LogWarning("[NextOpeningVisitors] Makeshift reactor deferred GetAllItems failed: " + ex.Message);
                return;
            }

            if (items == null)
                return;

            int reactors = 0;
            for (int i = 0; i < items.Count; i++)
            {
                GameItem item = items[i];
                if (item == null || !ReactorHelper.IsReactor(item))
                    continue;
                reactors++;
                ChargeAll(item, MakeshiftReactorRules.ChargePhaseAfterDraw);
            }

            DebugLog.Log(
                "Makeshift reactor deferred charge pass complete: reactors=" + reactors +
                " phase=" + MakeshiftReactorRules.ChargePhaseAfterDraw);
        }

        internal static int ReadEffectiveUpgrades(GameItem reactor)
        {
            int decay = ReactorHelper.GetUpgrades(reactor);
            int points = ReactorUpgradeGraph.GetPoints(reactor);
            int charge = 0;
            int other = 0;
            foreach (ReactorUpgradeGraph.Node node in ReactorUpgradeGraph.Nodes)
            {
                if (node == null) continue;
                int level = ReactorUpgradeGraph.GetLevel(reactor, node);
                if (node.effect == ReactorUpgradeGraph.Effect.Decay)
                    continue;
                if (node.effect == ReactorUpgradeGraph.Effect.Charge)
                    charge += level;
                else
                    other += level;
            }
            bool converted = reactor.IsTag("REACTOR_LEGACY_CONVERTED_TAG");
            int legacy = reactor.ReadTagInt("REACTOR_UPGRADES_INT");
            return MakeshiftReactorRules.ResolveEffectiveUpgrades(
                converted, legacy, decay, points, charge, other);
        }

        private static void WriteEnhancedTooltip(RichTextBuilder builder, GameItem item)
        {
            string locale = LocHelper.GetCurrentLocaleCode();
            int integrity = ReactorHelper.GetIntegrity(item);
            RenderHandler.ColorPalette color =
                integrity <= ReactorHelper.POWER_THRESHOLD
                    ? RenderHandler.ColorPalette.LightRed
                    : (integrity <= ReactorHelper.WARNING_INTEGRITY
                        ? RenderHandler.ColorPalette.LightOrange
                        : RenderHandler.ColorPalette.LightGreen);
            builder.AddLine(" ");
            builder.AddLine(
                LocHelper.GetLocalizedMechanic(
                    "mech_reactor_tooltip_integrity",
                    integrity,
                    ReactorHelper.GetMaxIntegrity(item)),
                ignoreEmpty: true,
                color);
            if (!ReactorHelper.ProvidesPower(item))
            {
                builder.AddLine(
                    LocHelper.GetLocalizedMechanic("mech_nightlog_reactor_no_power"),
                    ignoreEmpty: true,
                    RenderHandler.ColorPalette.LightRed);
            }
            if (ReactorHelper.WillExplodeNextNight(item))
            {
                builder.AddLine(
                    LocHelper.GetLocalizedMechanic("mech_nightlog_reactor_critical"),
                    ignoreEmpty: true,
                    RenderHandler.ColorPalette.Red);
            }
            builder.AddLine(
                LocHelper.GetLocalizedMechanic("mech_reactor_tooltip_decay", ReactorHelper.GetDecay(item)),
                ignoreEmpty: true,
                RenderHandler.ColorPalette.LightCyan);

            int upgrades = ReadEffectiveUpgrades(item);
            int points = ReactorUpgradeGraph.GetPoints(item);
            string upgradesLine = MakeshiftReactorLocalization.UpgradesLine(upgrades, locale);
            builder.AddLine(upgradesLine, ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
            if (points > 0)
            {
                builder.AddLine(
                    ReactorHelper.PointsText(item),
                    ignoreEmpty: true,
                    RenderHandler.ColorPalette.LightGreen);
            }

            int chargePerNight = ReactorHelper.GetChargePerNight(item);
            if (chargePerNight > 0)
            {
                string chargeLine = MakeshiftReactorLocalization.ChargeLine(chargePerNight, locale);
                builder.AddLine(chargeLine, ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
            }

            builder.AddLine(ReactorHelper.EnergyText(item), ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
            builder.AddLine(ReactorHelper.GenerationText(item), ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
            int junkMaxLoss = ReactorHelper.GetJunkMaxLoss(item);
            if (junkMaxLoss != 5)
            {
                builder.AddLine(
                    LocHelper.GetLocalizedMechanicOrDefault(
                        "mech_reactor_tooltip_junk_loss",
                        "Maximum integrity lost per junk repair: {0}",
                        junkMaxLoss),
                    ignoreEmpty: true,
                    RenderHandler.ColorPalette.LightCyan);
            }
            if (ReactorUpgradeGraph.GetEffectTotal(item, ReactorUpgradeGraph.Effect.PowerOutput) > 0)
            {
                builder.AddLine(
                    ReactorUpgradeGraph.PowerOutputText(),
                    ignoreEmpty: true,
                    RenderHandler.ColorPalette.LightCyan);
            }

            DebugLog.Log(
                "Makeshift reactor tooltip: upgrades=" + upgrades +
                " points=" + points +
                " decay=" + ReactorHelper.GetUpgrades(item) +
                " charge=" + chargePerNight +
                " uncapped=yes global=yes locale=" + locale);
        }

        [HarmonyPatch(typeof(StartingPerkList), nameof(StartingPerkList.MakeshiftReactor))]
        private static class MakeshiftReactorFactoryPatch
        {
            private static void Postfix(ref StartingPerk __result)
            {
                if (__result == null) return;
                try
                {
                    bool enabled = IsFeatureEnabled();
                    int cost = MakeshiftReactorRules.ResolvePerkCost(enabled);
                    __result.cost = cost;
                    DebugLog.Log(
                        "Makeshift reactor perk factory: enabled=" + enabled +
                        " cost=" + __result.cost);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[NextOpeningVisitors] Makeshift reactor perk factory patch failed: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Vanilla charges in onCycleEndEarly, before machines draw in onCycleEnd.
        /// When the feature is on we skip that early adjacent charge and apply store-wide
        /// charge after EndNight finishes machine draws, so a full battery still nets demand-charge.
        /// </summary>
        [HarmonyPatch(typeof(ReactorHelper), "ChargeAdjacent")]
        private static class ChargeAdjacentPatch
        {
            private static bool Prefix(GameItem reactor)
            {
                try
                {
                    if (!IsFeatureEnabled())
                    {
                        DebugLog.Log("Makeshift reactor charge: mode=adjacent phase=early-before-machine-draw (feature off)");
                        return true;
                    }

                    DebugLog.Log(
                        "Makeshift reactor charge: mode=global deferred skip-early reactor=" +
                        ItemLabel(reactor) +
                        " reason=charge-after-machine-draw");
                    return false;
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[NextOpeningVisitors] Makeshift reactor ChargeAdjacent patch failed: " + ex.Message);
                    return true;
                }
            }
        }

        [HarmonyPatch(typeof(PlayerStore), nameof(PlayerStore.EndNight))]
        private static class EndNightDeferredChargePatch
        {
            private static void Postfix()
            {
                try
                {
                    if (!MakeshiftReactorRules.ShouldDeferGlobalChargeUntilAfterMachineDraw(IsFeatureEnabled()))
                        return;
                    ChargeAllPoweredReactorsAfterMachineDraw();
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[NextOpeningVisitors] Makeshift reactor EndNight deferred charge failed: " + ex.Message);
                }
            }
        }

        [HarmonyPatch(typeof(ReactorHelper), nameof(ReactorHelper.CanUpgrade))]
        private static class CanUpgradePatch
        {
            private static void Postfix(GameItem target, ref bool __result)
            {
                try
                {
                    bool enabled = IsFeatureEnabled();
                    bool isReactor = ReactorHelper.IsReactor(target);
                    int upgrades = isReactor ? ReactorHelper.GetUpgrades(target) : -1;
                    bool vanillaReject = MakeshiftReactorRules.WouldVanillaRejectUpgrade(isReactor, upgrades);
                    bool allow = MakeshiftReactorRules.ShouldAllowUpgrade(enabled, isReactor, upgrades);
                    if (enabled && isReactor)
                        __result = allow;
                    DebugLog.Log(
                        "Makeshift reactor CanUpgrade: enabled=" + enabled +
                        " isReactor=" + isReactor +
                        " upgrades=" + upgrades +
                        " allow=" + __result +
                        " vanillaWouldReject=" + vanillaReject);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[NextOpeningVisitors] Makeshift reactor CanUpgrade patch failed: " + ex.Message);
                }
            }
        }

        [HarmonyPatch(typeof(ReactorHelper), nameof(ReactorHelper.Upgrade))]
        private static class UpgradePatch
        {
            private static void Prefix(GameItem reactor, GameItem electronic, ref int __state)
            {
                __state = -1;
                try
                {
                    if (ReactorHelper.IsReactor(reactor))
                        __state = ReadEffectiveUpgrades(reactor);
                }
                catch
                {
                    __state = -1;
                }
            }

            private static void Postfix(GameItem reactor, GameItem electronic, int __state)
            {
                try
                {
                    if (!ReactorHelper.IsReactor(reactor)) return;
                    int after = ReadEffectiveUpgrades(reactor);
                    int charge = ReactorHelper.GetChargePerNight(reactor);
                    int points = ReactorUpgradeGraph.GetPoints(reactor);
                    bool vanillaReject = MakeshiftReactorRules.WouldVanillaRejectUpgrade(true, __state);
                    bool changed = after != __state && __state >= 0;
                    DebugLog.Log(
                        "Makeshift reactor upgrade: before=" + __state +
                        " after=" + after +
                        " points=" + points +
                        " charge=" + charge +
                        " material=electronic unchanged=yes" +
                        " applied=" + changed +
                        " vanillaWouldReject=" + vanillaReject +
                        " feature=" + IsFeatureEnabled());
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[NextOpeningVisitors] Makeshift reactor Upgrade patch failed: " + ex.Message);
                }
            }
        }

        [HarmonyPatch(typeof(ReactorHelper), nameof(ReactorHelper.GetChargePerNight))]
        private static class GetChargePerNightPatch
        {
            private static void Postfix(GameItem reactor, ref int __result)
            {
                try
                {
                    if (!IsFeatureEnabled()) return;
                    if (!ReactorHelper.IsReactor(reactor)) return;
                    int upgrades = ReadEffectiveUpgrades(reactor);
                    if (upgrades <= MakeshiftReactorRules.VanillaMaxUpgrades)
                        return;
                    int resolved = MakeshiftReactorRules.ResolveChargePerNight(true, upgrades);
                    if (resolved != __result)
                    {
                        DebugLog.Log(
                            "Makeshift reactor charge formula: upgrades=" + upgrades +
                            " points=" + ReactorUpgradeGraph.GetPoints(reactor) +
                            " vanillaResult=" + __result + " enhanced=" + resolved);
                        __result = resolved;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[NextOpeningVisitors] Makeshift reactor GetChargePerNight patch failed: " + ex.Message);
                }
            }
        }

        [HarmonyPatch(typeof(ReactorHelper), nameof(ReactorHelper.CreateTooltip))]
        private static class CreateTooltipPatch
        {
            private static bool Prefix(RichTextBuilder builder, GameItem item)
            {
                try
                {
                    bool isReactor = ReactorHelper.IsReactor(item);
                    if (!MakeshiftReactorRules.ShouldReplaceTooltip(IsFeatureEnabled(), isReactor))
                        return true;
                    WriteEnhancedTooltip(builder, item);
                    return false;
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[NextOpeningVisitors] Makeshift reactor CreateTooltip patch failed: " + ex.Message);
                    return true;
                }
            }
        }
    }
}
