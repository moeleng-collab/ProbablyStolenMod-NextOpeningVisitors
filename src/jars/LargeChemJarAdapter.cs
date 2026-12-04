using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace NextOpeningVisitors
{
    internal static class LargeChemJarAdapter
    {
        private const string AddedButtonMark = "NOI_LARGE_JAR_BATCH";
        private static readonly Dictionary<GameItem, Attachment> Attached = new Dictionary<GameItem, Attachment>();

        private sealed class Attachment
        {
            internal GameItem Machine = null!;
            internal GameGridInventory? Output;
            internal GameSlotInventory? Container;
            internal MachineryStack? Control;
            internal MachineryButton? OfficialBatch;
            internal MachineryButton? AddedBatch;
            internal Action? OfficialBatchOriginal;
            internal bool OfficialWrapped;
        }

        internal static bool IsFeatureEnabled()
        {
            return FeatureSettings.IsEnabled(ModFeature.LargeChemJars);
        }

        internal static void SetEnabled(bool enabled)
        {
            if (enabled)
                AttachAll();
            foreach (KeyValuePair<GameItem, Attachment> pair in new List<KeyValuePair<GameItem, Attachment>>(Attached))
            {
                if (enabled)
                    EnsureOfficialWrap(pair.Value);
                else
                    DetachAddedUi(pair.Value);
                RefreshAttachment(pair.Value);
            }
        }

        internal static void OnStoreLoaded()
        {
            AttachAll();
            SetEnabled(IsFeatureEnabled());
        }

        internal static void ResetSessionCaches()
        {
            Attached.Clear();
        }

        internal static GameItem CreateItem(string id)
        {
            GameItem item = ItemDirectory.CreateEmptyItem(id)
                .SetSpriteAndShapeFromMod(LargeChemJarRules.ManifestId, id);
            item.SetShape(new GridShapeBuilder().SetData(new byte[] { 1, 1, 1, 1 }, 2));
            item.name = LargeChemJarLocalization.ItemName(id);
            item.shortDescription = LargeChemJarLocalization.ItemDescription(id);
            item.unitValue = LargeChemJarRules.UnitValue(id);
            GeneralHelper.SetItemOwned(item, true);
            ChemicalHelper.InitChemItem(item, isBlendable: false, isSoluble: false);
            string? recipeId = LargeChemJarRules.RecipeIdForJar(id);
            if (recipeId == LargeChemJarRules.DreamDustId)
            {
                item.SetGameItemType("MEDICAL");
                item.SetGameItemType("NARCOTIC");
                item.SetGameItemType("SUBSTANCE");
                ContrabandHelper.InitContrabandItem(item, 2);
                // Official loose dream dust sets street-standard composition
                // before InitChemicalProduct. GradeProduct on an empty jar is
                // 淀粉级; 熟练度系统「量产」hooks that first grade to add the
                // extra street-standard copy.
                if (LargeChemJarRules.ShouldApplyStreetStandardBeforeFirstGrade(true, id))
                    ChemFinisherRecipe.SetCompositionStreetStandard(item, recipeId);
                ChemicalProductHelper.InitChemicalProduct(item, "dream_cap_extract");
                ChemicalFeedbackHelper.InitChemicalIntentItem(item, ChemicalFeedbackHelper.ChemicalIntent.NARCOTIC);
            }
            else if (recipeId == LargeChemJarRules.CaffeinePillId)
            {
                item.SetGameItemType("MEDICAL");
                item.SetGameItemType("HOUSEHOLD_GOOD");
                item.EnableManufacturer("spacer");
                if (LargeChemJarRules.ShouldApplyStreetStandardBeforeFirstGrade(true, id))
                    ChemFinisherRecipe.SetCompositionStreetStandard(item, recipeId);
                ChemicalProductHelper.InitChemicalProduct(item, "caffeine");
                ChemicalFeedbackHelper.InitChemicalIntentItem(item, ChemicalFeedbackHelper.ChemicalIntent.MEDICAL);
            }
            return item;
        }

        internal static void AttachAll()
        {
            foreach (GameItem machine in EnumerateChemFinishers())
                Attach(machine);
        }

        internal static void Attach(GameItem? machine)
        {
            if (machine == null || machine.identifier != LargeChemJarRules.ChemFinisherId)
                return;
            if (Attached.TryGetValue(machine, out Attachment? existing) && existing != null && IsAttachmentValid(existing))
            {
                RefreshAttachment(existing);
                return;
            }

            if (!(machine.contentWindow?.childElement is MachineryPanelRow row))
                return;
            MachineryPanel? outputPanel = row.GetPanel("output");
            MachineryPanel? containerPanel = row.GetPanel("container");
            MachineryPanel? controlPanel = row.GetPanel("control");
            GameGridInventory? output = Unwrap(outputPanel?.content) as GameGridInventory;
            GameSlotInventory? container = Unwrap(containerPanel?.content) as GameSlotInventory;
            MachineryStack? control = Unwrap(controlPanel?.content) as MachineryStack;
            if (output == null || container == null || control == null)
                return;

            var attachment = new Attachment
            {
                Machine = machine,
                Output = output,
                Container = container,
                Control = control,
                OfficialBatch = FindOfficialBatchButton(control)
            };
            Attached[machine] = attachment;
            if (IsFeatureEnabled())
                EnsureOfficialWrap(attachment);
            RefreshAttachment(attachment);
        }

        private static void EnsureOfficialWrap(Attachment attachment)
        {
            if (attachment.OfficialBatch == null || attachment.OfficialWrapped || !IsFeatureEnabled())
                return;
            Action? original = GetButtonCallback(attachment.OfficialBatch);
            attachment.OfficialBatchOriginal = original;
            attachment.OfficialBatch.SetCallback(() =>
            {
                if (LargeChemJarRules.ShouldHandleOfficialBatchClick(IsFeatureEnabled(), GetSelectedRecipe(attachment.Machine)))
                    TryBatchProduce(attachment);
                else
                    original?.Invoke();
            });
            attachment.OfficialWrapped = true;
        }

        private static bool IsAttachmentValid(Attachment attachment)
        {
            return attachment.Machine != null &&
                attachment.Output != null &&
                attachment.Container != null &&
                attachment.Control != null;
        }

        private static void RefreshAttachment(Attachment attachment)
        {
            if (!IsAttachmentValid(attachment))
                return;
            bool showAdded = attachment.OfficialBatch == null &&
                LargeChemJarRules.ShouldShowAddedBatchButton(
                    IsFeatureEnabled(), GetSelectedRecipe(attachment.Machine));
            if (showAdded)
            {
                if (attachment.AddedBatch == null)
                {
                    var button = new MachineryButton(LargeChemJarLocalization.BatchButton());
                    button.SetDescription(AddedButtonMark);
                    button.SetCallback(() => TryBatchProduce(attachment));
                    attachment.Control!.Add(button);
                    attachment.AddedBatch = button;
                }
                else
                {
                    attachment.AddedBatch.SetText(LargeChemJarLocalization.BatchButton());
                }
            }
            else
            {
                DetachAddedButton(attachment);
            }
        }

        private static void DetachAddedUi(Attachment attachment)
        {
            if (attachment.OfficialWrapped && attachment.OfficialBatch != null)
            {
                attachment.OfficialBatch.SetCallback(attachment.OfficialBatchOriginal);
                attachment.OfficialWrapped = false;
            }
            DetachAddedButton(attachment);
        }

        private static void DetachAddedButton(Attachment attachment)
        {
            if (attachment.AddedBatch == null || attachment.Control == null)
                return;
            attachment.Control.Detach(attachment.AddedBatch);
            attachment.AddedBatch = null;
        }

        private static MachineryButton? FindOfficialBatchButton(MachineryStack stack)
        {
            string addedZh = "批量产出";
            string addedEn = "Batch Produce";
            foreach (PixelElement element in stack.elements)
            {
                if (!(element is MachineryButton button) || string.IsNullOrEmpty(button.text))
                    continue;
                if (button.description == AddedButtonMark)
                    continue;
                string text = button.text;
                if (text.IndexOf(addedZh, StringComparison.Ordinal) >= 0 ||
                    string.Equals(text, addedEn, StringComparison.OrdinalIgnoreCase) ||
                    text.IndexOf("Batch", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    text.IndexOf("Produ", StringComparison.OrdinalIgnoreCase) >= 0)
                    return button;
            }
            return null;
        }

        private static readonly System.Reflection.FieldInfo? ButtonCallbackField =
            AccessTools.Field(typeof(MachineryButton), "callback");

        private static Action? GetButtonCallback(MachineryButton button)
        {
            if (button == null || ButtonCallbackField == null)
                return null;
            return ButtonCallbackField.GetValue(button) as Action;
        }

        private static IEnumerable<GameItem> EnumerateChemFinishers()
        {
            EmporiumEntry? emporium = EmporiumEntry.Instance;
            if (emporium == null)
                yield break;
            List<GameItem>? items = null;
            try
            {
                items = emporium.GetAllItems();
            }
            catch
            {
                yield break;
            }
            if (items == null)
                yield break;
            foreach (GameItem item in items)
            {
                if (item != null && item.identifier == LargeChemJarRules.ChemFinisherId)
                    yield return item;
            }
        }

        private static PixelElement? Unwrap(PixelElement? element)
        {
            PixelElement? current = element;
            while (current is MachineryIntake intake)
                current = intake.content;
            return current;
        }

        private static string? GetSelectedRecipe(GameItem machine)
        {
            try
            {
                if (machine == null || !machine.IsTag(MachineChemFinisher.SELECTED_CHEM_ID_TAG))
                    return null;
                return machine.GetTagReadonly(MachineChemFinisher.SELECTED_CHEM_ID_TAG).GetString();
            }
            catch
            {
                return null;
            }
        }

        private static void TryBatchProduce(Attachment? attachment)
        {
            if (attachment == null || !IsFeatureEnabled())
                return;
            try
            {
                GameItem machine = attachment.Machine;
                GameSlotInventory? containerSlot = attachment.Container;
                GameGridInventory? output = attachment.Output;
                if (containerSlot?.childItem == null || output == null)
                    return;
                string? recipeId = GetSelectedRecipe(machine);
                string? jarId = LargeChemJarRules.JarIdForRecipe(recipeId);
                if (jarId == null)
                    return;
                GameItem container = containerSlot.childItem;
                bool wet = WaterHelper.IsWet(container);
                int volume = WaterHelper.GetTotalVolume(container);
                ChemFinisherRecipe? recipe = ChemFinisherRecipe.GetRecipeById(recipeId);
                bool requireDry = recipe != null && recipe.isRequireDry;
                if (!LargeChemJarRules.CanBatchOutput(
                        true, recipeId, volume, wet, requireDry, outputCanAcceptJar: true))
                    return;

                GameItem jar = DirectoryMaster.Item(jarId);
                if (jar == null)
                    return;
                GeneralHelper.SetItemOwned(jar, true);
                if (GraphUtils.TryAcceptAll(output, jar) != 0)
                {
                    try { jar.Destroy(); } catch { }
                    return;
                }

                int batchVolume = LargeChemJarRules.BatchVolumeUl(recipeId);
                ChemicalHelper.RemoveAllLiquid(jar);
                ChemicalHelper.TransferLiquidToChem(container, jar, batchVolume);
                MachineChemFinisher.IntroduceImpurity(jar, MachineChemFinisher.GetLoss(machine));
                ChemicalProductHelper.GradeProduct(jar);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not batch-produce a large chem jar; vanilla output is unchanged. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }

        // Overload used when we only have the machine (official button hook).
        internal static void TryBatchProduce(GameItem machine)
        {
            if (machine != null && Attached.TryGetValue(machine, out Attachment? attachment))
                TryBatchProduce(attachment);
            else
            {
                Attach(machine);
                if (machine != null && Attached.TryGetValue(machine, out attachment))
                    TryBatchProduce(attachment);
            }
        }

        internal static bool TrySplit(GameItem? jar)
        {
            if (jar == null || !IsFeatureEnabled() || !LargeChemJarRules.IsJarId(jar.identifier))
                return false;
            try
            {
                GameInventory? inventory = jar.parentInventory;
                if (!(inventory is GameGridInventory grid))
                    return true; // consume the double-click but do not split
                int free = CountFreeCells(grid);
                if (!LargeChemJarRules.CanSplit(true, jar.identifier, free, CountOccupiedCells(jar)))
                    return true;

                string? looseId = LargeChemJarRules.RecipeIdForJar(jar.identifier);
                if (looseId == null)
                    return true;
                Dictionary<string, int> parts = ReadParts(jar);
                List<Dictionary<string, int>> shares = LargeChemJarRules.SplitComposition(parts, LargeChemJarRules.SplitCount);
                var created = new List<GameItem>();
                bool prepared = true;
                for (int i = 0; i < LargeChemJarRules.SplitCount; i++)
                {
                    GameItem loose = DirectoryMaster.Item(looseId);
                    if (loose == null)
                    {
                        prepared = false;
                        break;
                    }
                    GeneralHelper.SetItemOwned(loose, true);
                    ChemicalHelper.RemoveAllLiquid(loose);
                    WriteParts(loose, shares[i]);
                    ChemicalProductHelper.GradeProduct(loose);
                    created.Add(loose);
                }
                if (!prepared)
                {
                    DestroyAll(created);
                    return true;
                }

                string jarId = jar.identifier;
                Dictionary<string, int> jarParts = parts;
                GameInventory parent = grid;
                try { jar.Destroy(); } catch { DestroyAll(created); return true; }

                var placed = new List<GameItem>();
                bool allPlaced = true;
                foreach (GameItem loose in created)
                {
                    if (GraphUtils.TryAcceptAll(parent, loose) != 0)
                    {
                        allPlaced = false;
                        break;
                    }
                    placed.Add(loose);
                }
                if (allPlaced)
                    return true;

                foreach (GameItem loose in created)
                {
                    try
                    {
                        if (loose != null)
                            loose.Destroy();
                    }
                    catch
                    {
                    }
                }
                try
                {
                    GameItem restored = DirectoryMaster.Item(jarId);
                    if (restored != null)
                    {
                        GeneralHelper.SetItemOwned(restored, true);
                        ChemicalHelper.RemoveAllLiquid(restored);
                        WriteParts(restored, jarParts);
                        ChemicalProductHelper.GradeProduct(restored);
                        if (GraphUtils.TryAcceptAll(parent, restored) != 0)
                            restored.Destroy();
                    }
                }
                catch (Exception restoreException)
                {
                    NextOpeningVisitorsMod.Log?.Warning(
                        "Could not restore a large jar after a failed split. " + restoreException.Message);
                }
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not place every loose unit after splitting a large jar; the jar was kept if possible.");
                return true;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not split a large chem jar. " + exception.GetType().Name + ": " + exception.Message);
                return true;
            }
        }

        private static int CountFreeCells(GameGridInventory inventory)
        {
            GridShape? shape = inventory.inventoryShape;
            if (shape == null)
                return 0;
            var occupied = new HashSet<long>();
            foreach (GameItem child in inventory.childItems)
            {
                if (child == null)
                    continue;
                SlotMarker? slot = inventory.GetIncompleteItemInventorySlot(child);
                GridShape? itemShape = slot?.itemGridShape ?? child.modifiedShape ?? child.shape;
                if (itemShape == null)
                    continue;
                for (int y = 0; y < itemShape.height; y++)
                {
                    for (int x = 0; x < itemShape.width; x++)
                    {
                        if (itemShape.GetLocal(x, y) == 0)
                            continue;
                        (int gx, int gy) = itemShape.ForwardTransform(x, y);
                        occupied.Add(((long)gx << 32) ^ (uint)gy);
                    }
                }
            }
            int free = 0;
            for (int y = 0; y < shape.height; y++)
            {
                for (int x = 0; x < shape.width; x++)
                {
                    if (shape.Get(x, y) != 0)
                        continue;
                    if (occupied.Contains(((long)x << 32) ^ (uint)y))
                        continue;
                    free++;
                }
            }
            return free;
        }

        private static int CountOccupiedCells(GameItem item)
        {
            GridShape? shape = item.modifiedShape ?? item.shape;
            if (shape == null)
                return LargeChemJarRules.JarOccupiedCells;
            int count = 0;
            for (int y = 0; y < shape.height; y++)
            {
                for (int x = 0; x < shape.width; x++)
                {
                    if (shape.GetLocal(x, y) != 0)
                        count++;
                }
            }
            return count > 0 ? count : LargeChemJarRules.JarOccupiedCells;
        }

        internal static Dictionary<string, int> ReadParts(GameItem item)
        {
            var parts = new Dictionary<string, int>(StringComparer.Ordinal);
            if (item == null || Liquid.Liquids == null)
                return parts;
            foreach (Liquid liquid in Liquid.Liquids)
            {
                if (liquid == null || string.IsNullOrEmpty(liquid.identifier) || string.IsNullOrEmpty(liquid.currentPart))
                    continue;
                int volume = Math.Max(0, item.GetTagReadonly(liquid.currentPart).GetInt());
                if (volume > 0)
                    parts[liquid.identifier] = volume;
            }
            return parts;
        }

        private static void WriteParts(GameItem item, Dictionary<string, int> parts)
        {
            if (item == null || parts == null)
                return;
            foreach (KeyValuePair<string, int> pair in parts)
            {
                if (string.IsNullOrEmpty(pair.Key) || pair.Value <= 0)
                    continue;
                ChemicalHelper.SetChemContentUL(item, pair.Key, pair.Value);
            }
        }

        private static void DestroyAll(List<GameItem> items)
        {
            foreach (GameItem item in items)
            {
                try
                {
                    if (item != null && item.parentInventory == null)
                        item.Destroy();
                }
                catch
                {
                }
            }
        }
    }

    [HarmonyPatch(typeof(MachineChemFinisher), nameof(MachineChemFinisher.ChemFinisher))]
    internal static class LargeChemJarChemFinisherPatch
    {
        private static void Postfix(GameItem __result)
        {
            try
            {
                LargeChemJarAdapter.Attach(__result);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not attach large-jar batch production to a chemical finisher. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(ItemMouseDoubleClickHandler), "DoubleClickAction")]
    internal static class LargeChemJarDoubleClickPatch
    {
        private static bool Prefix(GameItem newItem)
        {
            try
            {
                if (newItem != null && LargeChemJarRules.IsJarId(newItem.identifier) &&
                    LargeChemJarAdapter.IsFeatureEnabled())
                {
                    LargeChemJarAdapter.TrySplit(newItem);
                    return false;
                }
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not handle a large-jar double-click. " + exception.Message);
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(MachineChemFinisher), nameof(MachineChemFinisher.CanOutput))]
    internal static class LargeChemJarRefreshPatch
    {
        // Used only as a frequent official hook to refresh added-button visibility.
        // Does not change CanOutput / 输出 behavior.
        private static void Postfix(GameItem machine, GameSlotInventory containerSlot)
        {
            try
            {
                if (machine != null)
                    LargeChemJarAdapter.Attach(machine);
            }
            catch
            {
            }
        }
    }
}
