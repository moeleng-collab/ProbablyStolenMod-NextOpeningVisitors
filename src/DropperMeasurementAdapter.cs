using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;

namespace NextOpeningVisitors
{
    internal static class DropperMeasurementAdapter
    {
        private sealed class ActivationAttachment
        {
        }

        private static readonly ConditionalWeakTable<GameItem, ActivationAttachment> Attached =
            new ConditionalWeakTable<GameItem, ActivationAttachment>();

        private static readonly MethodInfo? VanillaMinMethod = AccessTools.Method(
            typeof(Math), nameof(Math.Min), new[] { typeof(int), typeof(int) });

        private static readonly MethodInfo? LimitMethod = AccessTools.Method(
            typeof(DropperMeasurementAdapter), nameof(LimitTransferAmount));

        internal static int GetSelectedUl(GameItem item)
        {
            if (!DropperMeasurementRules.IsSupported(item.identifier) ||
                !item.IsTag(DropperMeasurementRules.AmountTag))
                return DropperMeasurementRules.DefaultAmountUl;
            return DropperMeasurementRules.ClampAmount(
                item.GetTagReadonly(DropperMeasurementRules.AmountTag).GetInt());
        }

        internal static void SetSelectedUl(GameItem item, int amountUl)
        {
            if (!DropperMeasurementRules.IsSupported(item.identifier)) return;
            int value = DropperMeasurementRules.ClampAmount(amountUl);
            item.ModifyTag(DropperMeasurementRules.AmountTag, delegate(TagState state)
            {
                state.Enable().SetInt(value);
            });
        }

        internal static void AttachActivation(GameItem item, bool isDropper)
        {
            if (!isDropper || !DropperMeasurementRules.IsSupported(item.identifier)) return;
            if (Attached.TryGetValue(item, out _)) return;

            item.mayActivateSlotItemFunc = (Func<GameItem, GameInventory, SlotMarker, bool>)Delegate.Combine(
                item.mayActivateSlotItemFunc,
                new Func<GameItem, GameInventory, SlotMarker, bool>(MayActivate));
            item.canActivateSlotItemFunc = (Func<GameItem, GameInventory, SlotMarker, bool>)Delegate.Combine(
                item.canActivateSlotItemFunc,
                new Func<GameItem, GameInventory, SlotMarker, bool>(MayActivate));
            item.onActivateSlotItemFunc = (Action<GameItem, GameInventory, SlotMarker>)Delegate.Combine(
                item.onActivateSlotItemFunc,
                new Action<GameItem, GameInventory, SlotMarker>(OnActivate));
            Attached.Add(item, new ActivationAttachment());
        }

        private static bool MayActivate(GameItem item, GameInventory inventory, SlotMarker marker)
        {
            return DropperMeasurementRules.MayActivate(
                FeatureSettings.IsEnabled(ModFeature.DropperMeasurement), item.identifier);
        }

        private static void OnActivate(GameItem item, GameInventory inventory, SlotMarker marker)
        {
            if (!DropperMeasurementRules.MayActivate(
                    FeatureSettings.IsEnabled(ModFeature.DropperMeasurement), item.identifier)) return;
            try
            {
                DropperMeasurementUI.Open(item);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not open the 1 ml dropper measurement window. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }

        internal static int LimitTransferAmount(
            int targetFreeUl,
            int sourceAvailableUl,
            GameItem sourceContainer,
            GameItem targetContainer)
        {
            string? sourceId = sourceContainer == null ? null : sourceContainer.identifier;
            string? targetId = targetContainer == null ? null : targetContainer.identifier;
            int sourceSelected = sourceContainer != null && DropperMeasurementRules.IsSupported(sourceId)
                ? GetSelectedUl(sourceContainer)
                : DropperMeasurementRules.DefaultAmountUl;
            int targetSelected = targetContainer != null && DropperMeasurementRules.IsSupported(targetId)
                ? GetSelectedUl(targetContainer)
                : DropperMeasurementRules.DefaultAmountUl;
            return DropperMeasurementRules.ResolveTransferAmount(
                FeatureSettings.IsEnabled(ModFeature.DropperMeasurement),
                sourceId,
                targetId,
                sourceSelected,
                targetSelected,
                targetFreeUl,
                sourceAvailableUl);
        }

        internal static IEnumerable<CodeInstruction> LimitTransferTranspiler(
            IEnumerable<CodeInstruction> instructions)
        {
            var original = new List<CodeInstruction>(instructions);
            if (VanillaMinMethod == null || LimitMethod == null)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Dropper measurement was not patched: the transfer min method is unavailable.");
                return original;
            }

            int matches = 0;
            foreach (CodeInstruction instruction in original)
                if (instruction.Calls(VanillaMinMethod)) matches++;
            if (matches != 1)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Dropper measurement was not patched: expected one transfer min call, found " + matches + ".");
                return original;
            }

            var output = new List<CodeInstruction>(original.Count + 2);
            foreach (CodeInstruction instruction in original)
            {
                if (!instruction.Calls(VanillaMinMethod))
                {
                    output.Add(instruction);
                    continue;
                }

                var loadSource = new CodeInstruction(OpCodes.Ldarg_0);
                loadSource.labels.AddRange(instruction.labels);
                loadSource.blocks.AddRange(instruction.blocks);
                instruction.labels.Clear();
                instruction.blocks.Clear();
                output.Add(loadSource);
                output.Add(new CodeInstruction(OpCodes.Ldarg_1));
                output.Add(new CodeInstruction(OpCodes.Call, LimitMethod));
            }
            return output;
        }
    }

    [HarmonyPatch(typeof(WaterHelper), nameof(WaterHelper.InitLiquidContainerItem))]
    internal static class WaterHelperInitDropperMeasurementPatch
    {
        private static void Postfix(GameItem item, bool isDropper)
        {
            try
            {
                DropperMeasurementAdapter.AttachActivation(item, isDropper);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not attach the 1 ml dropper measurement action. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(WaterHelper), nameof(WaterHelper.TransferLiquid))]
    internal static class WaterHelperTransferDropperMeasurementPatch
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return DropperMeasurementAdapter.LimitTransferTranspiler(instructions);
        }
    }
}
