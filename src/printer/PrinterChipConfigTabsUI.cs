using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace NextOpeningVisitors
{
    // 2026-12-19: type tabs for the 3D printer chip configuration list.
    internal static partial class PrinterChipConfigUI
    {
        private const string TabBarName = "NOI_PrinterChipTabBar";
        private const float TabHeight = 34f;
        private const float TabGapX = 6f;
        private const float TabGapY = 4f;
        private const float TabPadX = 14f;
        private const float TabMinWidth = 64f;
        private const float TabTextPad = 28f;
        private const float TabSideInset = 26f;
        private const float TabBelowHeader = 4f;
        private const float TabAboveList = 6f;

        // 2026-12-19 perf: state kept while the panel is open so a tab click can replace only the list.
        private static TabContext? _openTabContext;
        private static string _openTabPath = "";
        private static string? _openRowState;
        private static MachineryStack? _machineryList;
        private static readonly List<PixelElement> _machineryRows = new List<PixelElement>();
        private static readonly List<MachineryTabButton> _machineryTabButtons = new List<MachineryTabButton>();
        private static readonly List<OfficialTabButton> _officialTabButtons = new List<OfficialTabButton>();
        private static readonly List<FallbackRow> _fallbackRows = new List<FallbackRow>();
        private static readonly List<FallbackTabButton> _fallbackTabs = new List<FallbackTabButton>();

        private sealed class MachineryTabButton
        {
            internal MachineryTabButton(string id, MachineryButton button, string label)
            {
                Id = id;
                Button = button;
                Label = label;
            }

            internal string Id { get; }
            internal MachineryButton Button { get; }
            internal string Label { get; }
        }

        private sealed class OfficialTabButton
        {
            internal OfficialTabButton(string id, GameObject go, string label)
            {
                Id = id;
                Go = go;
                Label = label;
            }

            internal string Id { get; }
            internal GameObject Go { get; }
            internal string Label { get; }
        }

        private sealed class FallbackTabButton
        {
            internal FallbackTabButton(string id, CustomUIElement? element, string label)
            {
                Id = id;
                Element = element;
                Label = label;
            }

            internal string Id { get; }
            internal CustomUIElement? Element { get; }
            internal string Label { get; }
        }

        private sealed class FallbackRow
        {
            internal FallbackRow(PrinterChipRowInfo row, List<CustomUIElement> elements)
            {
                Row = row;
                Elements = elements;
            }

            internal PrinterChipRowInfo Row { get; }
            internal List<CustomUIElement> Elements { get; }
        }

        private static string _selectedTab = PrinterChipConfigTabRules.AllTabId;
        private static bool _preserveSelectedTab;
        private static GameObject? _officialRowPrefab;
        // Scroll instance id -> original (sizeDelta, anchoredPosition) before the tab bar reserved space.
        private static readonly Dictionary<int, Vector4> ScrollBaselines = new Dictionary<int, Vector4>();

        private sealed class TabContext
        {
            internal readonly List<PrinterChipRowInfo> AllRows = new List<PrinterChipRowInfo>();
            internal readonly List<PrinterChipTab> Tabs = new List<PrinterChipTab>();
            internal string Selected = PrinterChipConfigTabRules.AllTabId;
            internal bool ShowTabs => AllRows.Count > 0 && Tabs.Count > 1;
        }

        private static TabContext BuildTabContext(string path)
        {
            var context = new TabContext();
            context.AllRows.AddRange(PrinterChipConfigAdapter.VisibleRowInfo(_locale));
            var rowTypes = new List<IReadOnlyList<string>>(context.AllRows.Count);
            for (int i = 0; i < context.AllRows.Count; i++)
                rowTypes.Add(context.AllRows[i].OutputTypes ?? new string[0]);
            context.Tabs.AddRange(PrinterChipConfigTabRules.BuildTabs(rowTypes));
            _selectedTab = PrinterChipConfigTabRules.ResolveSelected(_selectedTab, context.Tabs);
            context.Selected = _selectedTab;
            _openRowState = PrinterChipConfigAdapter.RowCacheState(_locale);
            LogTabs(context, path);
            return context;
        }

        private static List<PrinterChipRowInfo> RowsForSelectedTab(TabContext context)
        {
            var visible = new List<PrinterChipRowInfo>();
            for (int i = 0; i < context.AllRows.Count; i++)
            {
                PrinterChipRowInfo row = context.AllRows[i];
                if (PrinterChipConfigTabRules.RowMatches(context.Selected, row.OutputTypes))
                    visible.Add(row);
            }
            return visible;
        }

        private static void LogTabs(TabContext context, string path)
        {
            string locale = _locale;
            List<PrinterChipTab> tabs = context.Tabs;
            string selected = context.Selected;
            int rows = context.AllRows.Count;
            DebugLog.Log(() =>
            {
                var text = new System.Text.StringBuilder();
                text.Append("[printer-chip] tabs path=").Append(path)
                    .Append(" rows=").Append(rows)
                    .Append(" selected=").Append(selected)
                    .Append(" tabs=[");
                for (int i = 0; i < tabs.Count; i++)
                {
                    if (i > 0)
                        text.Append(", ");
                    text.Append(tabs[i].Id).Append(':')
                        .Append(PrinterChipConfigAdapter.TabLabel(tabs[i].Id, locale))
                        .Append('=').Append(tabs[i].Count);
                }
                text.Append(']');
                return text.ToString();
            });
        }

        private static void HandleTabClick(string? tabId)
        {
            if (string.IsNullOrEmpty(tabId) || _printer == null)
                return;
            if (string.Equals(tabId, _selectedTab, StringComparison.Ordinal))
                return;
            string previous = _selectedTab;
            _selectedTab = tabId!;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            string mode = "in-place";
            try
            {
                // Replace only the list cards. Selection and scan memory are not touched.
                if (!TrySwitchTabInPlace())
                {
                    mode = "rebuild";
                    RefreshIfOpen();
                }
                watch.Stop();
                long elapsed = watch.ElapsedMilliseconds;
                string selected = _selectedTab;
                string path = _openTabPath;
                string usedMode = mode;
                DebugLog.Log(() => "[printer-chip] tab-switch from=" + previous + " to=" + selected +
                    " path=" + path + " mode=" + usedMode + " ms=" + elapsed);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not switch the 3D printer chip configuration tab. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }


        /// <summary>Drops references kept for in-place tab switching. Called when the panel closes.</summary>
        private static void ClearTabSwitchState()
        {
            _openTabContext = null;
            _openTabPath = "";
            _openRowState = null;
            _machineryList = null;
            _machineryRows.Clear();
            _machineryTabButtons.Clear();
            _officialTabButtons.Clear();
            _fallbackRows.Clear();
            _fallbackTabs.Clear();
        }

        // 2026-12-19 perf: switch tabs without closing and reopening the whole panel.
        // Returns false when the panel must be rebuilt the old way.
        private static bool TrySwitchTabInPlace()
        {
            TabContext? context = _openTabContext;
            if (context == null || context.AllRows.Count == 0)
                return false;
            try
            {
                string locale = PrinterChipConfigLocalization.CurrentLocale();
                if (!string.Equals(locale, _locale, StringComparison.Ordinal))
                    return false;
                // Scan memory changed, cache invalidated, or language changed: rebuild so the list is current.
                string state = PrinterChipConfigAdapter.RowCacheState(locale);
                if (_openRowState == null || !string.Equals(state, _openRowState, StringComparison.Ordinal))
                    return false;

                string resolved = PrinterChipConfigTabRules.ResolveSelected(_selectedTab, context.Tabs);
                if (!string.Equals(resolved, _selectedTab, StringComparison.Ordinal))
                    return false;
                context.Selected = _selectedTab;

                if (_officialPanel != null && _officialLayout != null)
                    return SwitchOfficialTab(context);
                if (_machineryWindow != null && _machineryList != null)
                    return SwitchMachineryTab(context);
                if (_fallbackWindow != null && _fallbackWindow.IsAlive)
                    return SwitchFallbackTab(context);
                return false;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not switch the 3D printer chip configuration tab in place; the panel will be rebuilt. " +
                    exception.GetType().Name + ": " + exception.Message);
                return false;
            }
        }

        private static bool SwitchOfficialTab(TabContext context)
        {
            GameObject? panel = _officialPanel;
            Transform? layout = _officialLayout;
            GameObject? prefab = _officialRowPrefab;
            if (panel == null || layout == null || prefab == null)
                return false;
            if (context.ShowTabs && _officialTabButtons.Count != context.Tabs.Count)
                return false;

            // Remove old cards now: Destroy is delayed, so deactivate and unparent first
            // so the removed cards do not take part in this frame's layout.
            for (int i = layout.childCount - 1; i >= 0; i--)
            {
                Transform child = layout.GetChild(i);
                ChemFinishElement? element = child.GetComponent<ChemFinishElement>();
                if (element != null)
                {
                    int id = element.GetInstanceID();
                    OurElements.Remove(id);
                    RowBaselines.Remove(id);
                }
                child.gameObject.SetActive(false);
                child.SetParent(null, false);
                UnityEngine.Object.Destroy(child.gameObject);
            }
            OurElements.Clear();

            FillOfficialRowCards(prefab, layout, context);
            if (!panel.activeSelf)
                panel.SetActive(true);
            LayoutOfficialRows(layout);
            UpdateOfficialTabButtons(context);
            return true;
        }

        private static void UpdateOfficialTabButtons(TabContext context)
        {
            for (int i = 0; i < _officialTabButtons.Count; i++)
            {
                OfficialTabButton tab = _officialTabButtons[i];
                if (tab.Go == null)
                    continue;
                bool selected = string.Equals(tab.Id, context.Selected, StringComparison.Ordinal);
                Button? button = tab.Go.GetComponent<Button>();
                if (button != null)
                    button.interactable = !selected;
                TextMeshProUGUI? text = tab.Go.GetComponentInChildren<TextMeshProUGUI>(true);
                if (text != null)
                    text.text = TabButtonText(tab.Label ?? "", selected);
            }
        }

        private static bool SwitchMachineryTab(TabContext context)
        {
            MachineryStack? list = _machineryList;
            PixelWindow? window = _machineryWindow;
            if (list == null || window == null)
                return false;
            if (context.ShowTabs && _machineryTabButtons.Count != context.Tabs.Count)
                return false;

            var old = new List<PixelElement>(_machineryRows);
            _machineryRows.Clear();
            for (int i = 0; i < old.Count; i++)
            {
                PixelElement row = old[i];
                if (row == null)
                    continue;
                list.Detach(row);
                try
                {
                    if (row.handler != null && row.handler.gameObject != null)
                        UnityEngine.Object.Destroy(row.handler.gameObject);
                }
                catch
                {
                }
            }
            AddMachineryRows(list, RowsForSelectedTab(context));

            for (int i = 0; i < _machineryTabButtons.Count; i++)
            {
                MachineryTabButton tab = _machineryTabButtons[i];
                bool selected = string.Equals(tab.Id, context.Selected, StringComparison.Ordinal);
                tab.Button.SetText(TabButtonText(tab.Label ?? "", selected));
            }
            list.Validate();
            window.Validate();
            return true;
        }

        private static bool SwitchFallbackTab(TabContext context)
        {
            CustomUIWindow? window = _fallbackWindow;
            if (window == null || !window.IsAlive)
                return false;
            if (_fallbackRows.Count != context.AllRows.Count)
                return false;
            ApplyFallbackTabVisibility(context);
            for (int i = 0; i < _fallbackTabs.Count; i++)
            {
                FallbackTabButton tab = _fallbackTabs[i];
                if (tab.Element == null)
                    continue;
                bool selected = string.Equals(tab.Id, context.Selected, StringComparison.Ordinal);
                tab.Element.SetText(TabButtonText(tab.Label ?? "", selected));
                tab.Element.SetInteractable(!selected);
            }
            if (window.Rect != null)
                CustomUIBuilder.RebuildLayout(window.Rect);
            return true;
        }

        private static void ApplyFallbackTabVisibility(TabContext context)
        {
            int shown = 0;
            for (int i = 0; i < _fallbackRows.Count; i++)
            {
                FallbackRow row = _fallbackRows[i];
                bool visible = PrinterChipConfigTabRules.RowMatches(context.Selected, row.Row.OutputTypes);
                if (visible)
                    shown++;
                for (int j = 0; j < row.Elements.Count; j++)
                    row.Elements[j].SetVisible(visible);
            }
            int loggedShown = shown;
            DebugLog.Log(() => "[printer-chip] fallback-tab-visibility selected=" + context.Selected +
                " shown=" + loggedShown + " rows=" + _fallbackRows.Count);
        }

        private static string TabButtonText(string label, bool selected)
        {
            string safe = (label ?? "").Replace("<", "\u2039").Replace(">", "\u203a");
            return selected ? "<u>" + safe + "</u>" : safe;
        }

        // ---------------- official panel clone ----------------

        private static void LayoutOfficialTabBar(GameObject clone, Transform layout, TabContext context)
        {
            try
            {
                if (!(clone.transform is RectTransform panel))
                    return;
                _officialTabButtons.Clear();
                Transform? old = clone.transform.Find(TabBarName);
                if (old != null)
                {
                    old.SetParent(null, false);
                    UnityEngine.Object.Destroy(old.gameObject);
                }
                ScrollRect? scroll = layout.GetComponentInParent<ScrollRect>(true);
                RectTransform? scrollRect = null;
                if (scroll != null)
                    scrollRect = scroll.transform as RectTransform;
                if (scrollRect == null && layout.parent is RectTransform parentRect)
                    scrollRect = parentRect;

                if (!context.ShowTabs)
                {
                    RestoreScroll(panel, scrollRect);
                    return;
                }

                RectTransform bar = CreateRect(TabBarName, panel);
                bar.anchorMin = new Vector2(0f, 1f);
                bar.anchorMax = new Vector2(1f, 1f);
                bar.pivot = new Vector2(0.5f, 1f);
                bar.sizeDelta = new Vector2(-2f * TabSideInset, TabHeight);
                float headerBottom = FindHeaderBottom(clone, layout, panel);
                float barTop = headerBottom + TabBelowHeader;
                bar.anchoredPosition = new Vector2(0f, -barTop);
                bar.SetAsLastSibling();

                var contentGo = new GameObject("Content", typeof(RectTransform));
                RectTransform content = (RectTransform)contentGo.transform;
                content.SetParent(bar, false);
                content.anchorMin = new Vector2(0f, 1f);
                content.anchorMax = new Vector2(1f, 1f);
                content.pivot = new Vector2(0.5f, 1f);
                content.sizeDelta = new Vector2(0f, TabHeight);
                content.anchoredPosition = Vector2.zero;

                LayoutRebuilder.ForceRebuildLayoutImmediate(panel);
                float width = bar.rect.width;
                if (width < 100f)
                    width = panel.rect.width - 2f * TabSideInset;

                GameObject? template = FindSelectTemplate(layout);
                int rows = PlaceOfficialTabs(content, template, context, width);
                float contentHeight = rows * TabHeight + (rows - 1) * TabGapY;
                // All wrapped rows stay visible; the list below is pushed down by the full bar height.
                float barHeight = contentHeight;
                content.sizeDelta = new Vector2(0f, contentHeight);
                bar.sizeDelta = new Vector2(-2f * TabSideInset, barHeight);

                float shrink = 0f;
                float scrollTopBefore = float.NaN;
                float newTop = barTop + barHeight + TabAboveList;
                if (scrollRect != null)
                {
                    int id = scrollRect.GetInstanceID();
                    if (!ScrollBaselines.TryGetValue(id, out Vector4 baseline))
                    {
                        baseline = new Vector4(scrollRect.sizeDelta.x, scrollRect.sizeDelta.y,
                            scrollRect.anchoredPosition.x, scrollRect.anchoredPosition.y);
                        ScrollBaselines[id] = baseline;
                    }
                    // Always start from the original geometry so repeated layouts are idempotent.
                    scrollRect.sizeDelta = new Vector2(baseline.x, baseline.y);
                    scrollRect.anchoredPosition = new Vector2(baseline.z, baseline.w);
                    Rect sr = LocalRect(scrollRect, panel);
                    scrollTopBefore = panel.rect.yMax - sr.yMax;
                    shrink = Mathf.Max(0f, newTop - scrollTopBefore);
                    if (shrink > 0f)
                    {
                        float height = scrollRect.rect.height;
                        scrollRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Max(80f, height - shrink));
                        float moved = height - scrollRect.rect.height;
                        // Keep the bottom edge where it was, whatever the pivot.
                        scrollRect.anchoredPosition += new Vector2(0f, -moved * scrollRect.pivot.y);
                    }
                }

                float loggedTop = scrollTopBefore;
                float loggedShrink = shrink;
                int loggedRows = rows;
                float loggedBar = barHeight;
                bool hasTemplate = template != null;
                DebugLog.Log(() =>
                    "[printer-chip] tab-bar rows=" + loggedRows +
                    " height=" + loggedBar.ToString("F1") +
                    " barTop=" + barTop.ToString("F1") +
                    " headerBottom=" + headerBottom.ToString("F1") +
                    " scrollTopBefore=" + loggedTop.ToString("F1") +
                    " scrollShrink=" + loggedShrink.ToString("F1") +
                    " buttonTemplate=" + hasTemplate);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not lay out the 3D printer chip configuration tabs. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }

        private static void RestoreScroll(RectTransform panel, RectTransform? scrollRect)
        {
            if (scrollRect == null)
                return;
            if (ScrollBaselines.TryGetValue(scrollRect.GetInstanceID(), out Vector4 baseline))
            {
                scrollRect.sizeDelta = new Vector2(baseline.x, baseline.y);
                scrollRect.anchoredPosition = new Vector2(baseline.z, baseline.w);
            }
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            RectTransform rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.localScale = Vector3.one;
            return rt;
        }

        private static float FindHeaderBottom(GameObject clone, Transform layout, RectTransform panel)
        {
            Transform? header = clone.transform.Find("HeaderTMP");
            if (header is RectTransform headerRect)
            {
                Rect r = LocalRect(headerRect, panel);
                return panel.rect.yMax - r.yMin;
            }
            TextMeshProUGUI[] labels = clone.GetComponentsInChildren<TextMeshProUGUI>(true);
            float best = float.NaN;
            for (int i = 0; i < labels.Length; i++)
            {
                TextMeshProUGUI label = labels[i];
                if (label == null || IsChildOrSelf(layout, label.transform) || !(label.transform is RectTransform rt))
                    continue;
                Rect r = LocalRect(rt, panel);
                float bottom = panel.rect.yMax - r.yMin;
                if (bottom < 80f && (float.IsNaN(best) || bottom > best))
                    best = bottom;
            }
            return float.IsNaN(best) ? 30f : best;
        }

        private static GameObject? FindSelectTemplate(Transform layout)
        {
            for (int i = 0; i < layout.childCount; i++)
            {
                ChemFinishElement? element = layout.GetChild(i).GetComponent<ChemFinishElement>();
                if (element == null || !OwnsElement(element))
                    continue;
                RectTransform? button = FindSelectButton(element);
                if (button != null)
                    return button.gameObject;
            }
            if (_officialRowPrefab != null)
            {
                ChemFinishElement? prefabElement = _officialRowPrefab.GetComponent<ChemFinishElement>();
                if (prefabElement != null)
                {
                    RectTransform? button = FindSelectButton(prefabElement);
                    if (button != null)
                        return button.gameObject;
                }
            }
            return null;
        }

        private static int PlaceOfficialTabs(RectTransform content, GameObject? template, TabContext context, float width)
        {
            float x = 0f;
            int row = 0;
            for (int i = 0; i < context.Tabs.Count; i++)
            {
                PrinterChipTab tab = context.Tabs[i];
                bool selected = string.Equals(tab.Id, context.Selected, StringComparison.Ordinal);
                string label = PrinterChipConfigAdapter.TabLabel(tab.Id, _locale);
                RectTransform? rt = CreateOfficialTabButton(content, template, tab.Id, label, selected, width);
                if (rt == null)
                    continue;
                float w = rt.rect.width;
                if (x > 0f && x + w > width + 0.5f)
                {
                    row++;
                    x = 0f;
                }
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(x, -row * (TabHeight + TabGapY));
                x += w + TabGapX;
            }
            return row + 1;
        }

        private static RectTransform? CreateOfficialTabButton(
            RectTransform content, GameObject? template, string tabId, string label, bool selected, float maxWidth)
        {
            GameObject go;
            if (template != null)
            {
                go = UnityEngine.Object.Instantiate(template, content);
            }
            else
            {
                go = new GameObject("Tab", typeof(RectTransform), typeof(Image), typeof(Button));
                go.transform.SetParent(content, false);
                var textGo = new GameObject("Text", typeof(RectTransform));
                textGo.transform.SetParent(go.transform, false);
                RectTransform textRect = (RectTransform)textGo.transform;
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.sizeDelta = Vector2.zero;
                textGo.AddComponent<TextMeshProUGUI>();
            }
            go.name = "NOI_PrinterChipTab_" + tabId;
            go.SetActive(true);
            _officialTabButtons.Add(new OfficialTabButton(tabId, go, label ?? ""));
            if (!(go.transform is RectTransform rt))
                return null;
            rt.localScale = Vector3.one;

            // Drop persistent calls copied from the card's Select button.
            foreach (MonoBehaviour behaviour in go.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (behaviour == null)
                    continue;
                string typeName = behaviour.GetType().Name;
                if (typeName == "TMPLocalizer" || typeName == "LocalizeStringEvent" || typeName == "TMPInputFieldLocalizer")
                    behaviour.enabled = false;
            }

            Button? button = go.GetComponent<Button>();
            if (button == null)
                button = go.AddComponent<Button>();
            button.onClick = new Button.ButtonClickedEvent();
            string captured = tabId;
            button.onClick.AddListener((UnityAction)(() => HandleTabClick(captured)));
            button.interactable = !selected;

            TextMeshProUGUI? text = go.GetComponentInChildren<TextMeshProUGUI>(true);
            float textWidth = 60f;
            if (text != null)
            {
                text.enableAutoSizing = false;
                text.overflowMode = TextOverflowModes.Overflow;
                text.enableWordWrapping = false;
                text.text = TabButtonText(label ?? "", false);
                text.ForceMeshUpdate(true, true);
                textWidth = text.GetPreferredValues(label ?? "").x;
            }
            float w = Mathf.Max(TabMinWidth, Mathf.Ceil(textWidth) + TabTextPad);
            bool tooWide = w > maxWidth;
            if (tooWide)
                w = maxWidth;
            if (text != null)
            {
                text.enableWordWrapping = tooWide;
                text.text = TabButtonText(label ?? "", selected);
            }
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, w);
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, TabHeight);
            return rt;
        }

        // ---------------- machinery fallback ----------------

        private static void AddMachineryTabs(MachineryStack list, TabContext context)
        {
            _machineryTabButtons.Clear();
            if (!context.ShowTabs)
                return;
            var column = new MachineryStack();
            column.SetAlign(MachineryStack.Align.Start);
            column.SetMainAlign(MachineryStack.Align.Start);
            MachineryStack? line = null;
            float used = 0f;
            for (int i = 0; i < context.Tabs.Count; i++)
            {
                PrinterChipTab tab = context.Tabs[i];
                bool selected = string.Equals(tab.Id, context.Selected, StringComparison.Ordinal);
                string label = PrinterChipConfigAdapter.TabLabel(tab.Id, _locale);
                float estimate = EstimateTextWidth(label) + TabTextPad;
                if (line == null || used + estimate > ListWidth)
                {
                    line = new MachineryStack(false);
                    // horizontal row
                    line.SetAlign(MachineryStack.Align.Start);
                    line.SetMainAlign(MachineryStack.Align.Start);
                    column.Add(line);
                    used = 0f;
                }
                string captured = tab.Id;
                var button = new MachineryButton(TabButtonText(label ?? "", selected), () => HandleTabClick(captured));
                _machineryTabButtons.Add(new MachineryTabButton(tab.Id, button, label ?? ""));
                line.Add(button);
                used += estimate + TabGapX;
            }
            list.Add(column);
        }

        private static float EstimateTextWidth(string? text)
        {
            float w = 0f;
            if (text != null)
            {
                foreach (char c in text)
                    w += c > 0x2E80 ? 16f : 8.5f;
            }
            return w;
        }

        // ---------------- custom fallback ----------------

        private static void AddFallbackTabs(CustomUIBuilder builder, TabContext context)
        {
            _fallbackTabs.Clear();
            if (!context.ShowTabs)
                return;
            for (int i = 0; i < context.Tabs.Count; i++)
            {
                PrinterChipTab tab = context.Tabs[i];
                bool selected = string.Equals(tab.Id, context.Selected, StringComparison.Ordinal);
                string label = PrinterChipConfigAdapter.TabLabel(tab.Id, _locale);
                string captured = tab.Id;
                builder.AddButton(TabButtonText(label ?? "", selected), () => HandleTabClick(captured), "tab" + i);
                _fallbackTabs.Add(new FallbackTabButton(tab.Id, builder.Last, label ?? ""));
            }
            builder.AddSeparator("tabs.sep", 6);
        }
    }
}
