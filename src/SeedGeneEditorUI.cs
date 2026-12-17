using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Persistent CustomUI seed gene editor opened by double-clicking an editable seed.
    /// Uses the "paper" layer like vanilla ProgrammableChipHelper.OpenWindow so CustomUIManager
    /// attaches StoreUI (isPaperUI) + PaperPanelFocusStamp. StoreUIManager.hoveringStoreUI then
    /// suppresses some world-item hover/select/drag paths. Item tooltips still need
    /// SeedGeneEditorTooltipBlockPatch because ItemTooltipHandler ignores hoveringStoreUI. The "overlay" layer
    /// never attaches StoreUI (ResolveAnchor returns null), which is why earlier overlay builds
    /// still hovered items underneath.
    /// Does not use BeginRow/TextAnchor (Scanner refuses TextRenderingModule via that path).
    /// </summary>
    internal static class SeedGeneEditorUI
    {
        private const string WindowId = "nextopeningvisitors.seed_gene_editor";
        private const string LayerId = "paper";

        private static bool _registered;
        private static CustomUIWindow? _window;
        private static GameItem? _seed;
        private static string _locale = "en";
        private static bool _pickerOpen;
        private static bool _rebuilding;
        private static string? _statusMessage;
        private static bool _preserveLayout;
        private static Vector2? _preservePosition;
        private static Vector2? _preserveScrollContent;
        private static RectTransform? _listContent;

        internal static GameItem? CurrentSeed => _seed;

        internal static void Register()
        {
            if (_registered) return;
            ModHook.OnCreateTooltipLate += OnTooltipLate;
            _registered = true;
        }

        internal static void Unregister()
        {
            if (_registered)
                ModHook.OnCreateTooltipLate -= OnTooltipLate;
            _registered = false;
            CloseWindow();
        }

        internal static void SetEnabled(bool enabled)
        {
            if (!enabled) CloseWindow();
        }

        internal static void Cleanup() => CloseWindow();

        internal static bool MayEdit(GameItem? item)
        {
            if (item == null) return false;
            bool featureOn = FeatureSettings.IsEnabled(ModFeature.SeedGeneEditor);
            bool scannerOn = PlantGeneticsHelper.IsScannerOn();
            bool isSeed = item.IsTag("SEED_ITEM_TAG");
            bool hasPlant = HydroponicHelper.GetPlant(item) != null;
            return SeedGeneEditorRules.ShouldShowEditor(featureOn, scannerOn, isSeed, hasPlant);
        }

        internal static void Open(GameItem seed)
        {
            if (seed == null || !MayEdit(seed))
            {
                CloseWindow();
                return;
            }
            if (CustomUIManager.Instance == null)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "[SeedGeneEditor] CustomUIManager is not ready; cannot open gene editor.");
                return;
            }

            bool keepPicker = _pickerOpen && _seed == seed;
            bool preserve = _window != null && _window.IsAlive;
            CloseWindowForRebuild(preserve);
            _seed = seed;
            _pickerOpen = keepPicker;
            _locale = SeedGeneEditorLocalization.CurrentLocale();
            BuildWindow(seed);
            DebugLog.Log(() =>
                "[SeedGeneEditor] opened seed=" + seed.identifier +
                " layer=" + LayerId +
                " picker=" + _pickerOpen +
                " traits=" + PlantGeneticsHelper.GetTraits(seed).Count);
        }

        private static void BuildWindow(GameItem seed)
        {
            string title = SeedGeneEditorLocalization.WindowTitle(_locale);
            try
            {
                string seedName = seed.GetDisplayName(preferCustomName: true);
                if (!string.IsNullOrEmpty(seedName))
                    title = title + " — " + seedName;
            }
            catch
            {
            }

            // paper layer: attachStoreUI + isPaperUI (ProgrammableChipHelper path).
            // overlay layer: ResolveAnchor null → no StoreUI → item hover still fires underneath.
            CustomUIBuilder? builder = CustomUIManager.Window(WindowId, title, LayerId);
            if (builder == null)
            {
                _seed = null;
                _pickerOpen = false;
                NextOpeningVisitorsMod.Log?.Warning(
                    "[SeedGeneEditor] CustomUI window could not be created.");
                return;
            }

            CustomUIWindow window = builder.Handle;
            _window = window;
            window.onClose = HandleNativeClose;

            builder.SetSize(540f, 560f)
                .SetDraggable(true)
                .SetCloseOnEscape(true);

            builder.AddLabel(SeedGeneEditorLocalization.Hint(_locale), "hint");
            window.Get("hint")?.SetPreferredSize(500f, 64f);

            if (!string.IsNullOrEmpty(_statusMessage))
            {
                builder.AddWarning(_statusMessage, "status");
                window.Get("status")?.SetPreferredSize(500f, 48f);
            }

            List<(PlantTrait trait, int rank)> traits = PlantGeneticsHelper.GetTraits(seed);
            // Same scroll API family as ProgrammableChipHelper (BeginScrollFlexible).
            builder.BeginScrollFlexible(280f);
            _listContent = builder.CurrentContainer;

            if (traits.Count == 0)
            {
                builder.AddLabel(SeedGeneEditorLocalization.Empty(_locale), "empty");
                window.Get("empty")?.SetPreferredSize(480f, 28f);
            }
            else
            {
                for (int i = 0; i < traits.Count; i++)
                {
                    PlantTrait trait = traits[i].trait;
                    int rank = traits[i].rank;
                    if (trait == null || string.IsNullOrEmpty(trait.id)) continue;
                    string traitId = trait.id;
                    string prefix = "gene" + i + ".";
                    builder.AddLabel(FormatTraitLine(trait, rank), prefix + "label");
                    builder.AddButton("+", () => OnPlus(traitId), prefix + "plus");
                    builder.AddButton("-", () => OnMinus(traitId), prefix + "minus");
                    builder.AddSeparator(prefix + "sep", 4);
                }
            }

            builder.AddButton(
                SeedGeneEditorLocalization.AddButton(_locale),
                TogglePicker,
                "addGene");
            window.Get("addGene")?.SetPreferredSize(220f, 34f);

            if (_pickerOpen)
                BuildPicker(builder, window, seed);

            builder.End();

            builder.AddSeparator("footerSep", 8);
            builder.AddButton(
                SeedGeneEditorLocalization.Close(_locale),
                CloseWindow,
                "close");
            window.Get("close")?.SetPreferredSize(140f, 34f);

            if (_preserveLayout && _preservePosition.HasValue)
                builder.SetPosition(_preservePosition.Value);
            else
                builder.SetPosition(new Vector2(0f, 60f));

            AppraisalAssistantUI.ApplyItemFontToWindow(window, _locale);
            ArrangeGeneRows(window, traits.Count);
            CustomUIBuilder.RebuildLayout(window.Rect);
            window.Show();
            CustomUIBuilder.RebuildLayout(window.Rect);

            if (_preserveLayout && _preserveScrollContent.HasValue && _listContent != null)
            {
                // Sync restore after layout (Scanner refuses StartCoroutine on foreign MonoBehaviours).
                // Same data as ProgrammableChipHelper: scroll content anchoredPosition.
                RestoreScrollContentNow(_listContent, _preserveScrollContent.Value);
                CustomUIBuilder.RebuildLayout(window.Rect);
                RestoreScrollContentNow(_listContent, _preserveScrollContent.Value);
            }

            ClearPreserveLayout();
            _statusMessage = null;
            DebugLog.Log(() =>
                "[SeedGeneEditor] paper CustomUI shown storeUI=" +
                (window.root != null && window.root.GetComponent<StoreUI>() != null));
        }

        private const float PlusMinusWidth = 36f;
        private const float PlusMinusHeight = 30f;
        private const float GeneLabelMaxWidth = 380f;
        private const float GeneRowSpacing = 6f;

        private static void ArrangeGeneRows(CustomUIWindow window, int traitCount)
        {
            int arranged = 0;
            for (int i = 0; i < traitCount; i++)
            {
                string prefix = "gene" + i + ".";
                CustomUIElement? label = window.Get(prefix + "label");
                CustomUIElement? plus = window.Get(prefix + "plus");
                CustomUIElement? minus = window.Get(prefix + "minus");
                if (label == null || plus == null || minus == null) continue;
                RectTransform? labelRt = label.Rect;
                RectTransform? plusRt = plus.Rect;
                RectTransform? minusRt = minus.Rect;
                if (labelRt == null || plusRt == null || minusRt == null) continue;
                Transform parent = labelRt.parent;
                if (parent == null) continue;

                int index = labelRt.GetSiblingIndex();
                GameObject row = new GameObject("geneRow" + i, typeof(RectTransform));
                RectTransform rowRt = (RectTransform)row.transform;
                rowRt.SetParent(parent, false);
                rowRt.SetSiblingIndex(index);

                HorizontalLayoutGroup group = row.AddComponent<HorizontalLayoutGroup>();
                group.spacing = GeneRowSpacing;
                group.childControlWidth = true;
                group.childControlHeight = true;
                group.childForceExpandWidth = false;
                group.childForceExpandHeight = false;

                LayoutElement rowLayout = row.AddComponent<LayoutElement>();
                rowLayout.flexibleWidth = 1f;
                rowLayout.minHeight = PlusMinusHeight;

                labelRt.SetParent(rowRt, false);
                plusRt.SetParent(rowRt, false);
                minusRt.SetParent(rowRt, false);
                labelRt.SetSiblingIndex(0);
                plusRt.SetSiblingIndex(1);
                minusRt.SetSiblingIndex(2);

                float labelWidth = 80f;
                if (label.text != null)
                {
                    label.text.ForceMeshUpdate();
                    labelWidth = Mathf.Ceil(label.text.preferredWidth) + 8f;
                }
                labelWidth = Mathf.Clamp(labelWidth, 24f, GeneLabelMaxWidth);
                label.SetPreferredSize(labelWidth, 28f);
                label.SetFlexible(0f, 0f);
                plus.SetFixedWidth(PlusMinusWidth);
                plus.SetPreferredSize(PlusMinusWidth, PlusMinusHeight);
                minus.SetFixedWidth(PlusMinusWidth);
                minus.SetPreferredSize(PlusMinusWidth, PlusMinusHeight);
                arranged++;
            }
            DebugLog.Log(() => "[SeedGeneEditor] arranged same-row gene controls rows=" + arranged);
        }

        private static void BuildPicker(CustomUIBuilder builder, CustomUIWindow window, GameItem seed)
        {
            builder.AddHeader(SeedGeneEditorLocalization.AddPlaceholder(_locale), "pickerHeader");
            window.Get("pickerHeader")?.SetPreferredSize(480f, 28f);

            List<SeedGeneEditorRules.GenePresence> existing = BuildPresenceList(seed);
            int index = 0;
            int offered = 0;
            foreach (PlantTrait trait in PlantTraitRegistry.All)
            {
                if (trait == null || string.IsNullOrEmpty(trait.id)) continue;
                if (!SeedGeneEditorRules.ShouldOfferInAddList(
                        trait.id,
                        trait.exclusiveGroup ?? string.Empty,
                        trait.incompatibleTraits,
                        existing))
                    continue;

                string traitId = trait.id;
                string label = string.IsNullOrEmpty(trait.displayName) ? trait.id : trait.displayName;
                string id = "pick" + index;
                builder.AddButton(label, () => OnPick(traitId), id);
                window.Get(id)?.SetPreferredSize(480f, 30f);
                index++;
                offered++;
            }

            if (offered == 0)
            {
                builder.AddLabel(SeedGeneEditorLocalization.Empty(_locale), "pickerEmpty");
                window.Get("pickerEmpty")?.SetPreferredSize(480f, 28f);
            }
        }

        private static string FormatTraitLine(PlantTrait trait, int rank)
        {
            string name = string.IsNullOrEmpty(trait.displayName) ? trait.id : trait.displayName;
            string label = trait.maxRank > 1
                ? PlantGeneticsText.TraitWithRank(name, PlantGeneticsHelper.RankLabel(rank))
                : name;
            try
            {
                string effect = PlantGeneticsHelper.DescribeEffect(trait, rank);
                if (!string.IsNullOrEmpty(effect))
                    return label + ": " + effect;
            }
            catch
            {
            }
            return label;
        }

        private static void TogglePicker()
        {
            if (!EnsureEditable()) return;
            _pickerOpen = !_pickerOpen;
            _statusMessage = null;
            DebugLog.Log(() => "[SeedGeneEditor] picker=" + _pickerOpen);
            RefreshOpenWindow();
        }

        private static void OnPlus(string traitId)
        {
            GameItem? item = _seed;
            if (item == null || !EnsureEditable()) return;
            PlantTrait? trait = PlantTraitRegistry.Get(traitId);
            if (trait == null) return;
            int current = PlantGeneticsHelper.GetTraitRank(item, traitId);
            int next = SeedGeneEditorRules.RankAfterPlus(current, trait.maxRank, trait.IsUnlimited);
            if (next == current)
            {
                DebugLog.Log(() => "[SeedGeneEditor] plus no-op trait=" + traitId + " rank=" + current);
                return;
            }
            if (!TryApplyTraitRank(item, trait, current, next))
                return;
            DebugLog.Log(() => "[SeedGeneEditor] plus trait=" + traitId + " " + current + "->" + next);
            RefreshOpenWindow();
        }

        private static void OnMinus(string traitId)
        {
            GameItem? item = _seed;
            if (item == null || !EnsureEditable()) return;
            PlantTrait? trait = PlantTraitRegistry.Get(traitId);
            if (trait == null) return;
            int current = PlantGeneticsHelper.GetTraitRank(item, traitId);
            int next = SeedGeneEditorRules.RankAfterMinus(current);
            PlantGeneticsHelper.SetTraitRank(item, traitId, next);
            _statusMessage = null;
            DebugLog.Log(() =>
                "[SeedGeneEditor] minus trait=" + traitId + " " + current + "->" + next +
                (SeedGeneEditorRules.IsRemoveRank(next) ? " (removed)" : ""));
            RefreshOpenWindow();
        }

        private static void OnPick(string traitId)
        {
            GameItem? item = _seed;
            if (item == null || !EnsureEditable()) return;
            PlantTrait? trait = PlantTraitRegistry.Get(traitId);
            if (trait == null) return;
            int existing = PlantGeneticsHelper.GetTraitRank(item, traitId);
            int next = SeedGeneEditorRules.RankAfterAdd(existing, trait.maxRank, trait.IsUnlimited);
            if (next == existing && existing > 0)
            {
                DebugLog.Log(() => "[SeedGeneEditor] add no-op at max trait=" + traitId);
                _pickerOpen = false;
                _statusMessage = null;
                RefreshOpenWindow();
                return;
            }
            if (!TryApplyTraitRank(item, trait, existing, next))
                return;
            _pickerOpen = false;
            DebugLog.Log(() =>
                "[SeedGeneEditor] add trait=" + traitId + " " + existing + "->" + next);
            RefreshOpenWindow();
        }

        private static bool TryApplyTraitRank(GameItem item, PlantTrait trait, int currentRank, int nextRank)
        {
            if (!SeedGeneEditorRules.ShouldCheckConflictOnRankChange(currentRank, nextRank))
            {
                PlantGeneticsHelper.SetTraitRank(item, trait.id, nextRank);
                _statusMessage = null;
                return true;
            }

            List<SeedGeneEditorRules.GenePresence> existing = BuildPresenceList(item);
            SeedGeneEditorRules.GeneConflictKind kind = SeedGeneEditorRules.FindApplyConflict(
                trait.id,
                trait.exclusiveGroup ?? string.Empty,
                trait.incompatibleTraits,
                existing,
                out string blockingId);

            if (kind != SeedGeneEditorRules.GeneConflictKind.None)
            {
                PlantTrait? blocking = PlantTraitRegistry.Get(blockingId);
                string blockingName = blocking != null && !string.IsNullOrEmpty(blocking.displayName)
                    ? blocking.displayName
                    : blockingId;
                string traitName = string.IsNullOrEmpty(trait.displayName) ? trait.id : trait.displayName;
                _statusMessage = kind == SeedGeneEditorRules.GeneConflictKind.Incompatible
                    ? PlantGeneticsText.BlockIncompatible(traitName, blockingName)
                    : PlantGeneticsText.BlockExclusive(blockingName, traitName);
                DebugLog.Log(() =>
                    "[SeedGeneEditor] refused " + trait.id + " kind=" + kind +
                    " blockedBy=" + blockingId);
                RefreshOpenWindow();
                return false;
            }

            PlantGeneticsHelper.SetTraitRank(item, trait.id, nextRank);
            _statusMessage = null;
            return true;
        }

        private static List<SeedGeneEditorRules.GenePresence> BuildPresenceList(GameItem item)
        {
            List<SeedGeneEditorRules.GenePresence> list = new List<SeedGeneEditorRules.GenePresence>();
            foreach (var pair in PlantGeneticsHelper.GetTraits(item))
            {
                PlantTrait carried = pair.trait;
                if (carried == null || string.IsNullOrEmpty(carried.id)) continue;
                list.Add(new SeedGeneEditorRules.GenePresence(
                    carried.id,
                    carried.exclusiveGroup ?? string.Empty,
                    carried.incompatibleTraits));
            }
            return list;
        }

        private static bool EnsureEditable()
        {
            GameItem? item = _seed;
            if (item != null && MayEdit(item) && WindowIsAlive())
                return true;
            DebugLog.Log(() => "[SeedGeneEditor] conditions failed; closing");
            CloseWindow();
            return false;
        }

        private static bool WindowIsAlive()
        {
            return _window != null && _window.IsAlive;
        }

        private static void RefreshOpenWindow()
        {
            GameItem? seed = _seed;
            if (seed == null || !MayEdit(seed))
            {
                CloseWindow();
                return;
            }
            bool picker = _pickerOpen;
            _rebuilding = true;
            try
            {
                CloseWindowForRebuild(preserveLayout: true);
                _seed = seed;
                _pickerOpen = picker;
                _locale = SeedGeneEditorLocalization.CurrentLocale();
                BuildWindow(seed);
            }
            finally
            {
                _rebuilding = false;
            }
        }

        private static void HandleNativeClose()
        {
            if (_rebuilding) return;
            _window = null;
            _seed = null;
            _pickerOpen = false;
            _statusMessage = null;
            _listContent = null;
            ClearPreserveLayout();
            DebugLog.Log(() => "[SeedGeneEditor] closed");
        }

        private static void CloseWindowForRebuild(bool preserveLayout)
        {
            if (preserveLayout)
                CaptureLayoutForRebuild();
            else
                ClearPreserveLayout();

            CustomUIWindow? window = _window;
            _window = null;
            _listContent = null;
            if (window == null) return;
            try
            {
                window.onClose = null;
                if (window.IsAlive) window.Close();
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "[SeedGeneEditor] rebuild close failed. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }

        private static void CaptureLayoutForRebuild()
        {
            _preserveLayout = false;
            _preservePosition = null;
            _preserveScrollContent = null;
            CustomUIWindow? window = _window;
            if (window == null || !window.IsAlive || window.Rect == null) return;
            _preservePosition = window.Rect.anchoredPosition;
            if (_listContent != null)
                _preserveScrollContent = _listContent.anchoredPosition;
            _preserveLayout = true;
            DebugLog.Log(() =>
                "[SeedGeneEditor] capture layout pos=" + _preservePosition +
                " scrollContent=" + _preserveScrollContent);
        }

        /// <summary>
        /// Restores scroll content position like ProgrammableChipHelper, but synchronously.
        /// Scanner refuses StartCoroutine on another MonoBehaviour (threads hard-flag).
        /// </summary>
        private static void RestoreScrollContentNow(RectTransform content, Vector2 position)
        {
            if (content == null) return;
            content.anchoredPosition = position;
            ScrollRect? scroll = content.GetComponentInParent<ScrollRect>();
            if (scroll != null)
                scroll.velocity = Vector2.zero;
            DebugLog.Log(() => "[SeedGeneEditor] restore scroll content=" + position);
        }

        private static void ClearPreserveLayout()
        {
            _preserveLayout = false;
            _preservePosition = null;
            _preserveScrollContent = null;
        }

        internal static void CloseWindow()
        {
            _pickerOpen = false;
            _seed = null;
            _statusMessage = null;
            _listContent = null;
            ClearPreserveLayout();
            CustomUIWindow? window = _window;
            _window = null;
            if (window == null) return;
            try
            {
                window.onClose = null;
                if (window.IsAlive) window.Close();
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "[SeedGeneEditor] close failed. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
            DebugLog.Log(() => "[SeedGeneEditor] closed");
        }


        /// <summary>
        /// Suppress item detail tooltips while this editor is open and the pointer is over
        /// StoreUI (paper layer). ItemTooltipHandler ignores hoveringStoreUI; we honor it here.
        /// Avoids UnityEngine.Input / InputLegacyModule (Scanner HardFlag).
        /// </summary>
        internal static bool ShouldSuppressItemTooltips()
        {
            if (_window == null || !_window.IsAlive)
                return false;
            StoreUIManager? storeUi = StoreUIManager.Instance;
            if (storeUi == null)
                return false;
            return storeUi.hoveringStoreUI;
        }

        private static void OnTooltipLate(RichTextBuilder builder, GameItem item)
        {
            if (_window == null) return;
            if (_seed != null && MayEdit(_seed) && WindowIsAlive()) return;
            CloseWindow();
        }
    }

    [HarmonyPatch(typeof(ItemMouseDoubleClickHandler), "DoubleClickAction")]
    internal static class SeedGeneEditorDoubleClickPatch
    {
        private static bool Prefix(GameItem newItem)
        {
            try
            {
                if (newItem != null && SeedGeneEditorAdapter.TryHandleDoubleClick(newItem))
                    return false;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Seed gene editor double-click failed. " +
                    exception.GetType().Name + ": " + exception.Message);
                try { SeedGeneEditorUI.CloseWindow(); }
                catch { }
            }
            return true;
        }
    }

    // ItemTooltipHandler does not read StoreUIManager.hoveringStoreUI; paper/StoreUI alone
    // cannot stop item detail tooltips under this window. Prefix skips OnEventUpdate while
    // the pointer is over our editor and hides any existing tooltip.
    [HarmonyPatch(typeof(ItemTooltipHandler), "OnEventUpdate")]
    internal static class SeedGeneEditorTooltipBlockPatch
    {
        private static bool Prefix()
        {
            try
            {
                if (!SeedGeneEditorUI.ShouldSuppressItemTooltips())
                    return true;
                if (OverlayHandler.current != null)
                    OverlayHandler.current.HideTooltip();
                return false;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Seed gene editor tooltip block failed. " +
                    exception.GetType().Name + ": " + exception.Message);
                return true;
            }
        }
    }
}
