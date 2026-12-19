using System;
using System.Collections.Generic;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NextOpeningVisitors
{
    internal static partial class PrinterChipConfigUI
    {
        private const string WindowId = "nextopeningvisitors.printer_chip_config";
        private const string CloneName = "NOI_PrinterChipConfigPanel";
        private const int ListWidth = 360;
        private static GameObject? _officialPanel;
        private static Transform? _officialLayout;
        private static PixelWindow? _machineryWindow;
        private static CustomUIWindow? _fallbackWindow;
        private static GameItem? _printer;
        private static string _locale = "en";
        private static bool _closing;
        private static bool _suppressOfficialHideHook;
        private static readonly HashSet<int> OurElements = new HashSet<int>();

        internal static bool OwnsElement(ChemFinishElement? element)
        {
            return element != null && OurElements.Contains(element.GetInstanceID());
        }

        internal static void Close()
        {
            CloseWindow();
        }

        internal static void ResetSession()
        {
            _closing = false;
            PrinterChipConfigAdapter.InvalidateRowCache("reset-session");
            _suppressOfficialHideHook = false;
            try
            {
                CloseWindow();
            }
            catch
            {
                _officialPanel = null;
                _officialLayout = null;
                _machineryWindow = null;
                _fallbackWindow = null;
                _printer = null;
                OurElements.Clear();
                _closing = false;
            }
        }

        internal static void SetEnabled(bool enabled)
        {
            if (!enabled)
            {
                CloseWindow();
                PrinterChipConfigAdapter.InvalidateRowCache("feature-disabled");
            }
        }

        internal static void RefreshIfOpen()
        {
            if (_printer == null)
                return;
            if (_officialPanel == null && _machineryWindow == null && _fallbackWindow == null)
                return;
            GameItem printer = _printer;
            CloseWindow();
            _preserveSelectedTab = true;
            try
            {
                Open(printer);
            }
            finally
            {
                _preserveSelectedTab = false;
            }
        }

        internal static void Open(GameItem printer)
        {
            if (printer == null || !PrinterChipConfigAdapter.IsPrinter(printer))
                return;
            if (!PrinterChipConfigAdapter.IsFreeSelectActive())
                return;

            CloseWindow();
            if (!_preserveSelectedTab)
            {
                _selectedTab = PrinterChipConfigTabRules.AllTabId;
                // 2026-12-19 perf: a real (re)open recomputes rows; a rebuild that keeps the tab may reuse the cache.
                PrinterChipConfigAdapter.InvalidateRowCache("panel-open");
            }
            _printer = printer;
            _locale = PrinterChipConfigLocalization.CurrentLocale();
            if (TryOpenOfficialPanel())
                return;
            if (TryOpenMachineryWindow())
                return;
            OpenFallbackWindow();
        }

        internal static void HandleOfficialHide()
        {
            if (_suppressOfficialHideHook)
                return;
            CloseWindow();
        }

        internal static void HandleSelect(string? key)
        {
            if (string.IsNullOrEmpty(key))
                return;
            GameItem? printer = _printer;
            if (printer == null)
                return;
            try
            {
                if (PrinterChipConfigAdapter.TrySelect(printer, key!))
                    PrinterChipConfigAdapter.RefreshPrinterStatus(printer);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not select a 3D printer chip. " + exception.GetType().Name + ": " + exception.Message);
            }
        }

        private static bool TryOpenOfficialPanel()
        {
            ChemFinisherUIManager? manager = ChemFinisherUIManager.Instance;
            if (manager == null || manager.UIPanel == null || manager.LayoutGroup == null ||
                manager.ChemFinishElementPrefab == null)
                return false;

            try
            {
                if (manager.UIPanel.activeSelf)
                {
                    _suppressOfficialHideHook = true;
                    try
                    {
                        manager.HideUI();
                    }
                    finally
                    {
                        _suppressOfficialHideHook = false;
                    }
                }

                GameObject clone = UnityEngine.Object.Instantiate(
                    manager.UIPanel, manager.UIPanel.transform.parent);
                clone.name = CloneName;
                Transform? layout = FindCorresponding(
                    manager.UIPanel.transform, manager.LayoutGroup.transform, clone.transform);
                if (layout == null)
                {
                    UnityEngine.Object.Destroy(clone);
                    return false;
                }

                _officialPanel = clone;
                _officialLayout = layout;
                _officialRowPrefab = manager.ChemFinishElementPrefab;
                WireChromeButtons(clone, layout);
                TabContext tabContext = FillOfficialRows(manager.ChemFinishElementPrefab, layout);
                _openTabContext = tabContext;
                _openTabPath = "official";
                clone.SetActive(true);
                // Lay out card text width/height only once the clone is active, so rects,
                // TMP preferred sizes and the Select button edge are final.
                LayoutOfficialRows(layout);
                // 2026-12-19 tabs: fixed bar under the title; the list is pushed down below it.
                LayoutOfficialTabBar(clone, layout, tabContext);
                // Apply after SetActive so TMPLocalizer.Start/RefreshString cannot
                // overwrite the clone title with the official chem-finisher name.
                SetHeaderTitle(clone, layout, OfficialPrinterTitle());
                return true;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not reuse the official chemical-finisher configuration panel; a machinery-style list will be used instead. " +
                    exception.GetType().Name + ": " + exception.Message);
                DestroyOfficialPanel();
                return false;
            }
        }

        private static TabContext FillOfficialRows(GameObject prefab, Transform layout)
        {
            ClearLayout(layout);
            OurElements.Clear();
            TabContext context = BuildTabContext("official");
            FillOfficialRowCards(prefab, layout, context);
            return context;
        }

        private static void FillOfficialRowCards(GameObject prefab, Transform layout, TabContext context)
        {
            var rows = context.AllRows;
            if (rows.Count == 0)
            {
                ChemFinishElement? empty = CreateOfficialRow(
                    prefab, layout, "", PrinterChipConfigLocalization.EmptyHint(_locale), "", "");
                if (empty != null)
                {
                    Button[] buttons = empty.GetComponentsInChildren<Button>(true);
                    for (int i = 0; i < buttons.Length; i++)
                    {
                        buttons[i].interactable = false;
                        buttons[i].enabled = false;
                    }
                }
                return;
            }

            List<PrinterChipRowInfo> visible = RowsForSelectedTab(context);
            for (int i = 0; i < visible.Count; i++)
            {
                PrinterChipRowInfo row = visible[i];
                string volume = FirstNonEmpty(row.CountLine, row.MaterialsLine);
                string detail = RemainingDetail(row, volume);
                CreateOfficialRow(prefab, layout, row.Key, row.Title, volume, detail);
            }

            ResetOfficialScroll(layout);
        }

        private static ChemFinishElement? CreateOfficialRow(
            GameObject prefab, Transform layout, string key, string title, string volume, string detail)
        {
            ChemFinishElement element = UnityEngine.Object.Instantiate(prefab, layout).GetComponent<ChemFinishElement>();
            if (element == null)
                return null;
            element.identifier = key ?? "";
            if (element.displayTMP != null)
            {
                ApplyTmpWrap(element.displayTMP);
                element.displayTMP.text = title ?? "";
            }
            if (element.volumeTMP != null)
            {
                ApplyTmpWrap(element.volumeTMP);
                element.volumeTMP.text = volume ?? "";
            }
            if (element.dryTMP != null)
            {
                ApplyTmpWrap(element.dryTMP);
                element.dryTMP.text = detail ?? "";
            }
            OurElements.Add(element.GetInstanceID());
            return element;
        }


        // t309u: official chem-finisher card is 600x100 with three fixed TMP boxes
        // (about 288 / 234 / 234 wide, wrapping off, auto-size on). t308u only enabled
        // wrapping, so lines wrapped at the narrow box and the extra lines were drawn
        // below the box (overflow mode Overflow) outside the fixed-height card.
        private const float SelectButtonGap = 20f;
        private const float MinLabelWidth = 60f;
        private const int MachinerySelectWidth = 75;
        private const int MachineryStackGap = 4;
        private static readonly Vector3[] CornerBuffer = new Vector3[4];
        // Card instance id -> (prefab card height, prefab bottom padding under the last label).
        // Recorded on the first pass so later passes (after SetActive) stay idempotent.
        private static readonly Dictionary<int, Vector2> RowBaselines = new Dictionary<int, Vector2>();

        private static void LayoutOfficialRows(Transform layout)
        {
            if (layout == null)
                return;
            try
            {
                for (int i = 0; i < layout.childCount; i++)
                {
                    ChemFinishElement? element = layout.GetChild(i).GetComponent<ChemFinishElement>();
                    if (element == null || !OwnsElement(element))
                        continue;
                    LayoutOfficialRow(element);
                }
                if (layout is RectTransform layoutRect)
                    LayoutRebuilder.ForceRebuildLayoutImmediate(layoutRect);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not lay out the 3D printer chip configuration cards. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }

        private static void LayoutOfficialRow(ChemFinishElement element)
        {
            RectTransform card = (RectTransform)element.transform;
            RectTransform? button = FindSelectButton(element);
            if (button == null)
            {
                DebugLog.Log(() => "[printer-chip] card-wrap key=" + element.identifier + " no select button; row unchanged");
                return;
            }

            float cardHeightBefore = card.rect.height;
            int cardId = element.GetInstanceID();
            bool haveBaseline = RowBaselines.TryGetValue(cardId, out Vector2 baseline);
            Rect buttonRect = LocalRect(button, card);
            float targetRight = buttonRect.xMin - SelectButtonGap;

            var labels = new List<TextMeshProUGUI>();
            AddLabel(labels, element.displayTMP);
            AddLabel(labels, element.volumeTMP);
            AddLabel(labels, element.dryTMP);
            if (labels.Count == 0)
                return;
            // Top-to-bottom order by current top edge.
            labels.Sort((a, b) => LocalRect(b.rectTransform, card).yMax.CompareTo(LocalRect(a.rectTransform, card).yMax));
            if (!haveBaseline)
            {
                float originalLastBottom = LocalRect(labels[labels.Count - 1].rectTransform, card).yMin;
                baseline = new Vector2(cardHeightBefore, Mathf.Max(0f, originalLastBottom - card.rect.yMin));
                RowBaselines[cardId] = baseline;
            }
            float baseHeight = baseline.x;
            float bottomPad = baseline.y;

            var log = new System.Text.StringBuilder();
            float shift = 0f;
            float lastBottom = float.MaxValue;
            for (int i = 0; i < labels.Count; i++)
            {
                TextMeshProUGUI label = labels[i];
                RectTransform rt = label.rectTransform;
                Rect before = LocalRect(rt, card);
                float originalHeight = rt.rect.height;

                // Auto-size would shrink the font to the old box; keep the current size and wrap instead.
                label.enableAutoSizing = false;
                label.enableWordWrapping = true;
                label.overflowMode = TextOverflowModes.Overflow;

                float newWidth = Mathf.Max(MinLabelWidth, targetRight - before.xMin);
                SetWidthKeepingLeft(rt, newWidth);

                if (shift > 0f)
                    rt.anchoredPosition += new Vector2(0f, -shift);

                label.ForceMeshUpdate(true, true);
                float preferred = string.IsNullOrEmpty(label.text)
                    ? originalHeight
                    : label.GetPreferredValues(label.text, newWidth, 0f).y;
                float newHeight = Mathf.Max(originalHeight, Mathf.Ceil(preferred));
                SetHeightKeepingTop(rt, newHeight);
                shift += newHeight - originalHeight;

                Rect after = LocalRect(rt, card);
                lastBottom = after.yMin;
                int lines = label.textInfo != null ? label.textInfo.lineCount : 0;
                log.Append(" [").Append(label.name)
                   .Append(" left=").Append(before.xMin.ToString("F1"))
                   .Append(" width ").Append(before.width.ToString("F1")).Append("->").Append(newWidth.ToString("F1"))
                   .Append(" gapToButton=").Append((buttonRect.xMin - after.xMax).ToString("F1"))
                   .Append(" lines=").Append(lines)
                   .Append(" height ").Append(originalHeight.ToString("F1")).Append("->").Append(newHeight.ToString("F1"))
                   .Append("]");
            }

            // Card height = distance from the card top to the last label bottom + the prefab
            // bottom padding, never below the prefab height. Measured from the top edge because
            // the card pivot is centered, so growing moves both edges in local space.
            float topToLastBottom = card.rect.yMax - lastBottom;
            float required = Mathf.Max(baseHeight, Mathf.Ceil(topToLastBottom + bottomPad));
            if (!Mathf.Approximately(required, card.rect.height))
                card.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, required);

            float cardHeightAfter = card.rect.height;
            string key = element.identifier;
            float buttonLeft = buttonRect.xMin;
            string details = log.ToString();
            DebugLog.Log(() =>
                "[printer-chip] card-wrap key=" + key +
                " buttonLeft=" + buttonLeft.ToString("F1") +
                " targetRight=" + targetRight.ToString("F1") +
                " baseHeight=" + baseHeight.ToString("F1") +
                " bottomPad=" + bottomPad.ToString("F1") +
                " cardHeightBefore=" + cardHeightBefore.ToString("F1") +
                " cardHeightAfter=" + cardHeightAfter.ToString("F1") +
                details);
        }

        private static void AddLabel(List<TextMeshProUGUI> labels, TextMeshProUGUI? label)
        {
            if (label != null && !labels.Contains(label))
                labels.Add(label);
        }

        private static RectTransform? FindSelectButton(ChemFinishElement element)
        {
            Button[] buttons = element.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i] != null && buttons[i].transform is RectTransform rt)
                    return rt;
            }
            return null;
        }

        private static Rect LocalRect(RectTransform target, RectTransform space)
        {
            target.GetWorldCorners(CornerBuffer);
            Vector3 bl = space.InverseTransformPoint(CornerBuffer[0]);
            Vector3 tl = space.InverseTransformPoint(CornerBuffer[1]);
            Vector3 tr = space.InverseTransformPoint(CornerBuffer[2]);
            Vector3 br = space.InverseTransformPoint(CornerBuffer[3]);
            return Rect.MinMaxRect(
                Mathf.Min(bl.x, tl.x), Mathf.Min(bl.y, br.y),
                Mathf.Max(tr.x, br.x), Mathf.Max(tl.y, tr.y));
        }

        private static void SetWidthKeepingLeft(RectTransform rt, float width)
        {
            float delta = width - rt.rect.width;
            if (Mathf.Approximately(delta, 0f))
                return;
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            rt.anchoredPosition += new Vector2(delta * rt.pivot.x, 0f);
        }

        private static void SetHeightKeepingTop(RectTransform rt, float height)
        {
            float delta = height - rt.rect.height;
            if (Mathf.Approximately(delta, 0f))
                return;
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
            rt.anchoredPosition += new Vector2(0f, -delta * (1f - rt.pivot.y));
        }

        private static void ApplyTmpWrap(TextMeshProUGUI label)
        {
            if (label == null)
                return;
            label.enableWordWrapping = true;
            label.overflowMode = TextOverflowModes.Overflow;
            label.raycastTarget = false;
        }

        private static bool TryOpenMachineryWindow()
        {
            try
            {
                string title = PrinterChipConfigLocalization.WindowTitle(_locale);
                PixelWindow window = new PixelWindow(true, title, WindowStyle.Machinery);
                window.closeCallback = CloseWindow;
                PixelElement machineryContent = BuildMachineryContent();
                _machineryList = machineryContent as MachineryStack;
                window.Attach(machineryContent);
                window.Validate();
                window.Center();
                window.Show();
                _machineryWindow = window;
                return true;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not open a machinery-style 3D printer chip configuration window; a custom list will be used instead. " +
                    exception.GetType().Name + ": " + exception.Message);
                HideMachineryWindow();
                return false;
            }
        }

        private static PixelElement BuildMachineryContent()
        {
            var list = new MachineryStack();
            list.SetAlign(MachineryStack.Align.Start);
            list.SetMainAlign(MachineryStack.Align.Start);
            list.ResizePixels(ListWidth, 0);

            TabContext context = BuildTabContext("machinery");
            _openTabContext = context;
            _openTabPath = "machinery";
            _machineryRows.Clear();
            var rows = context.AllRows;
            if (rows.Count == 0)
            {
                list.Add(MakeText(PrinterChipConfigLocalization.EmptyHint(_locale)));
                return list;
            }
            AddMachineryTabs(list, context);
            rows = RowsForSelectedTab(context);
            AddMachineryRows(list, rows);
            return list;
        }

        private static void AddMachineryRows(MachineryStack list, List<PrinterChipRowInfo> rows)
        {
            // Leave room for the Select button (forced to 75 wide) plus the horizontal stack
            // gap (4) and a 20 pixel gap, so wrapped detail text stops 20 px before the button.
            int textWidth = Math.Max(120, ListWidth - MachinerySelectWidth - MachineryStackGap - (int)SelectButtonGap);
            DebugLog.Log(() => "[printer-chip] machinery-wrap textWidth=" + textWidth +
                " listWidth=" + ListWidth + " selectWidth=" + MachinerySelectWidth +
                " stackGap=" + MachineryStackGap + " buttonGap=" + SelectButtonGap);
            for (int i = 0; i < rows.Count; i++)
            {
                PrinterChipRowInfo row = rows[i];
                var details = new MachineryStack();
                details.SetAlign(MachineryStack.Align.Start);
                details.SetMainAlign(MachineryStack.Align.Start);
                details.Add(MakeText(PrinterChipConfigAdapter.WrapConfigLabel(row.Title, textWidth)));
                if (!string.IsNullOrEmpty(row.CountLine))
                    details.Add(MakeText(PrinterChipConfigAdapter.WrapConfigLabel(row.CountLine!, textWidth)));
                if (!string.IsNullOrEmpty(row.MaterialsLine))
                    details.Add(MakeText(PrinterChipConfigAdapter.WrapConfigLabel(row.MaterialsLine!, textWidth)));
                if (!string.IsNullOrEmpty(row.ModulesLine))
                    details.Add(MakeText(PrinterChipConfigAdapter.WrapConfigLabel(row.ModulesLine!, textWidth)));

                string captured = row.Key;
                MachineryButton select = new MachineryButton(
                    PrinterChipConfigLocalization.SelectButton(_locale),
                    () => HandleSelect(captured));
                select.SetSize(MachinerySelectWidth);

                MachineryStack line = MachineryStack.Horizontal(details, select);
                line.SetAlign(MachineryStack.Align.Center);
                line.SetMainAlign(MachineryStack.Align.Start);
                line.SetStretch(details);
                line.ResizePixels(ListWidth, 0);
                list.Add(line);
                _machineryRows.Add(line);
            }
        }

        private static MachineryText MakeText(string text)
        {
            MachineryText label = MachineryText.Status("", "");
            label.SetText(text ?? "");
            label.SetFillWidth(true);
            return label;
        }

        private static void OpenFallbackWindow()
        {
            if (CustomUIManager.Instance == null)
            {
                _printer = null;
                throw new InvalidOperationException("The native custom UI manager is not ready.");
            }

            CustomUIBuilder? builder = CustomUIManager.Window(
                WindowId, PrinterChipConfigLocalization.WindowTitle(_locale), "overlay");
            if (builder == null)
            {
                _printer = null;
                throw new InvalidOperationException("The 3D printer chip configuration window could not be created.");
            }

            CustomUIWindow window = builder.Handle;
            _fallbackWindow = window;
            window.onClose = delegate
            {
                _fallbackWindow = null;
                if (_officialPanel == null && _machineryWindow == null)
                    _printer = null;
            };

            builder.UseMachineryStyle(true)
                .SetSize(560f, 480f)
                .SetPosition(new Vector2(0f, 80f))
                .SetDraggable(true)
                .SetCloseOnEscape(true);

            TabContext context = BuildTabContext("fallback");
            _openTabContext = context;
            _openTabPath = "fallback";
            _fallbackRows.Clear();
            _fallbackTabs.Clear();
            var rows = context.AllRows;
            if (rows.Count == 0)
            {
                builder.AddLabel(PrinterChipConfigLocalization.EmptyHint(_locale), "emptyHint");
                window.Get("emptyHint")?.SetPreferredSize(520f, 80f);
            }
            else
            {
                AddFallbackTabs(builder, context);
                // 2026-12-19 perf: CustomUI cannot remove single rows, so every row is built once
                // and tab switches only show or hide rows.
                builder.BeginScroll(360f);
                for (int i = 0; i < rows.Count; i++)
                {
                    PrinterChipRowInfo row = rows[i];
                    string prefix = "row" + i + ".";
                    var rowElements = new List<CustomUIElement>();
                    builder.AddHeader(row.Title, prefix + "title");
                    if (!string.IsNullOrEmpty(row.CountLine))
                        builder.AddLabel(row.CountLine, prefix + "count");
                    if (!string.IsNullOrEmpty(row.MaterialsLine))
                        builder.AddLabel(row.MaterialsLine, prefix + "materials");
                    if (!string.IsNullOrEmpty(row.ModulesLine))
                        builder.AddLabel(row.ModulesLine, prefix + "modules");
                    string captured = row.Key;
                    builder.AddButton(
                        PrinterChipConfigLocalization.SelectButton(_locale),
                        () => HandleSelect(captured),
                        prefix + "select");
                    builder.AddSeparator(prefix + "sep", 6);
                    // Fallback rows stack the Select button below the text, so the text may use
                    // the full label width; the height grows to the wrapped preferred height.
                    ApplyFallbackLabelWrap(window, prefix + "title", 500f, 28f);
                    ApplyFallbackLabelWrap(window, prefix + "count", 500f, 40f);
                    ApplyFallbackLabelWrap(window, prefix + "materials", 500f, 56f);
                    ApplyFallbackLabelWrap(window, prefix + "modules", 500f, 40f);
                    window.Get(prefix + "select")?.SetPreferredSize(160f, 32f);
                    foreach (string suffix in new[] { "title", "count", "materials", "modules", "select", "sep" })
                    {
                        CustomUIElement? element = window.Get(prefix + suffix);
                        if (element != null)
                            rowElements.Add(element);
                    }
                    _fallbackRows.Add(new FallbackRow(row, rowElements));
                }
                builder.End();
                ApplyFallbackTabVisibility(context);
            }

            AppraisalAssistantUI.ApplyItemFontToWindow(window, _locale);
            CustomUIBuilder.RebuildLayout(window.Rect);
            window.Show();
            CustomUIBuilder.RebuildLayout(window.Rect);
        }

        private static void CloseWindow()
        {
            if (_closing)
                return;
            _closing = true;
            try
            {
                DestroyOfficialPanel();
                HideMachineryWindow();
                CustomUIWindow? fallback = _fallbackWindow;
                _fallbackWindow = null;
                _printer = null;
                if (fallback == null)
                    return;
                try
                {
                    if (fallback.IsAlive)
                        fallback.Hide();
                }
                catch (Exception exception)
                {
                    NextOpeningVisitorsMod.Log?.Warning(
                        "Could not close the 3D printer chip configuration window. " + exception.Message);
                }
            }
            finally
            {
                _closing = false;
                ClearTabSwitchState();
                PrinterChipConfigAdapter.InvalidateRowCache("panel-closed");
            }
        }

        private static void DestroyOfficialPanel()
        {
            GameObject? panel = _officialPanel;
            _officialPanel = null;
            _officialLayout = null;
            _officialRowPrefab = null;
            OurElements.Clear();
            RowBaselines.Clear();
            ScrollBaselines.Clear();
            if (panel == null)
                return;
            try
            {
                if (panel)
                    UnityEngine.Object.Destroy(panel);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not close the official-style 3D printer chip configuration panel. " + exception.Message);
            }
        }

        private static void HideMachineryWindow()
        {
            PixelWindow? window = _machineryWindow;
            _machineryWindow = null;
            _machineryList = null;
            if (window == null)
                return;
            try
            {
                window.closeCallback = null;
                window.Hide();
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not close the machinery-style 3D printer chip configuration window. " + exception.Message);
            }
        }

        private static void ClearLayout(Transform layout)
        {
            for (int i = layout.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(layout.GetChild(i).gameObject);
        }

        private static void ResetOfficialScroll(Transform layout)
        {
            ScrollRect? scroll = layout.GetComponentInParent<ScrollRect>(true);
            if (scroll == null)
                return;
            scroll.StopMovement();
            if (scroll.content == layout)
            {
                RectTransform rect = (RectTransform)layout;
                rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, 0f);
            }
        }

        private static void WireChromeButtons(GameObject clone, Transform layout)
        {
            Button[] buttons = clone.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                Button button = buttons[i];
                if (button == null || IsChildOrSelf(layout, button.transform))
                    continue;
                button.onClick.AddListener(CloseWindow);
            }
        }

        private static string OfficialPrinterTitle()
        {
            try
            {
                string name = LocHelper.GetLocalizedItem("item_printer_name");
                if (!string.IsNullOrWhiteSpace(name) && !LooksMissingLoc(name))
                    return name;
            }
            catch
            {
            }
            string locale = _locale ?? "";
            if (locale.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
                return "3D打印机";
            return "3D Printer";
        }

        private static bool LooksMissingLoc(string text)
        {
            return text.IndexOf("item_printer_name", StringComparison.OrdinalIgnoreCase) >= 0 ||
                text.IndexOf("No translation", StringComparison.OrdinalIgnoreCase) >= 0 ||
                text.StartsWith("[", StringComparison.Ordinal);
        }

        private static void SetHeaderTitle(GameObject clone, Transform layout, string title)
        {
            string? chemName = null;
            try
            {
                chemName = LocHelper.GetLocalizedItem("item_chem_finisher_name");
            }
            catch
            {
            }

            TextMeshProUGUI? matched = null;
            TextMeshProUGUI? fallback = null;
            TextMeshProUGUI[] labels = clone.GetComponentsInChildren<TextMeshProUGUI>(true);
            for (int i = 0; i < labels.Length; i++)
            {
                TextMeshProUGUI label = labels[i];
                if (label == null || IsChildOrSelf(layout, label.transform))
                    continue;
                string text = label.text ?? "";
                if (!string.IsNullOrEmpty(chemName) &&
                    (string.Equals(text, chemName, StringComparison.Ordinal) ||
                     text.IndexOf(chemName, StringComparison.Ordinal) >= 0))
                {
                    matched = label;
                    break;
                }
                if (text.IndexOf("化学制剂", StringComparison.Ordinal) >= 0 ||
                    text.IndexOf("Chem Finisher", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    matched = label;
                    break;
                }
                if (text.Length > 1 && fallback == null)
                    fallback = label;
            }

            TextMeshProUGUI? target = matched ?? fallback;
            if (target == null)
                return;
            DisableTitleLocalizers(target.gameObject);
            target.text = title ?? "";
        }

        private static void DisableTitleLocalizers(GameObject host)
        {
            if (host == null)
                return;
            MonoBehaviour[] behaviours = host.GetComponents<MonoBehaviour>();
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour behaviour = behaviours[i];
                if (behaviour == null)
                    continue;
                string name = behaviour.GetType().Name;
                if (name == "TMPLocalizer" || name == "LocalizeStringEvent" || name == "TMPInputFieldLocalizer")
                    behaviour.enabled = false;
            }
        }

        private static Transform? FindCorresponding(Transform officialRoot, Transform officialTarget, Transform cloneRoot)
        {
            if (officialRoot == officialTarget)
                return cloneRoot;
            var indexes = new Stack<int>();
            Transform current = officialTarget;
            while (current != null && current != officialRoot)
            {
                indexes.Push(current.GetSiblingIndex());
                current = current.parent;
            }
            if (current != officialRoot)
                return FindByName(cloneRoot, officialTarget.name);
            Transform cursor = cloneRoot;
            while (indexes.Count > 0)
            {
                int index = indexes.Pop();
                if (index < 0 || index >= cursor.childCount)
                    return FindByName(cloneRoot, officialTarget.name);
                cursor = cursor.GetChild(index);
            }
            return cursor;
        }

        private static Transform? FindByName(Transform root, string name)
        {
            if (root.name == name)
                return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform? match = FindByName(root.GetChild(i), name);
                if (match != null)
                    return match;
            }
            return null;
        }

        private static bool IsChildOrSelf(Transform root, Transform node)
        {
            Transform current = node;
            while (current != null)
            {
                if (current == root)
                    return true;
                current = current.parent;
            }
            return false;
        }


        private static void ApplyFallbackLabelWrap(CustomUIWindow window, string id, float width, float height)
        {
            CustomUIElement? element = window.Get(id);
            if (element == null)
                return;
            float grown = height;
            TextMeshProUGUI? main = element.text;
            if (main != null && !string.IsNullOrEmpty(main.text))
            {
                main.enableWordWrapping = true;
                grown = Mathf.Max(height, Mathf.Ceil(main.GetPreferredValues(main.text, width, 0f).y));
            }
            element.SetPreferredSize(width, grown);
            if (element.text != null)
                ApplyTmpWrap(element.text);
            if (element.root == null)
                return;
            TextMeshProUGUI[] labels = element.root.GetComponentsInChildren<TextMeshProUGUI>(true);
            for (int i = 0; i < labels.Length; i++)
                ApplyTmpWrap(labels[i]);
        }

        private static string FirstNonEmpty(string? first, string? second)
        {
            if (!string.IsNullOrEmpty(first))
                return first!;
            return second ?? "";
        }

        private static string RemainingDetail(PrinterChipRowInfo row, string volume)
        {
            var parts = new List<string>();
            if (!string.IsNullOrEmpty(row.CountLine) && !string.Equals(row.CountLine, volume, StringComparison.Ordinal))
                parts.Add(row.CountLine!);
            if (!string.IsNullOrEmpty(row.MaterialsLine) && !string.Equals(row.MaterialsLine, volume, StringComparison.Ordinal))
                parts.Add(row.MaterialsLine!);
            if (!string.IsNullOrEmpty(row.ModulesLine) && !string.Equals(row.ModulesLine, volume, StringComparison.Ordinal))
                parts.Add(row.ModulesLine!);
            return string.Join("  ", parts);
        }
    }

    internal readonly struct PrinterChipRowInfo
    {
        internal PrinterChipRowInfo(string key, string title, string? countLine, string? materialsLine, string? modulesLine, string[]? outputTypes = null)
        {
            Key = key;
            Title = title;
            CountLine = countLine;
            MaterialsLine = materialsLine;
            ModulesLine = modulesLine;
            OutputTypes = outputTypes ?? new string[0];
        }

        internal string Key { get; }
        internal string Title { get; }
        internal string? CountLine { get; }
        internal string? MaterialsLine { get; }
        internal string? ModulesLine { get; }
        /// <summary>Raw tooltip types of the output item (GameItem.GetGameItemType), 2026-12-19 tabs.</summary>
        internal string[] OutputTypes { get; }
    }

    [HarmonyPatch(typeof(ChemFinishElement), nameof(ChemFinishElement.OnButtonClick))]
    internal static class PrinterChipConfigChemSelectPatch
    {
        private static bool Prefix(ChemFinishElement __instance)
        {
            if (!PrinterChipConfigUI.OwnsElement(__instance))
                return true;
            PrinterChipConfigUI.HandleSelect(__instance.identifier);
            return false;
        }
    }

    [HarmonyPatch(typeof(ChemFinisherUIManager), nameof(ChemFinisherUIManager.HideUI))]
    internal static class PrinterChipConfigChemHidePatch
    {
        private static void Prefix()
        {
            PrinterChipConfigUI.HandleOfficialHide();
        }
    }

    [HarmonyPatch(typeof(ChemFinisherUIManager), nameof(ChemFinisherUIManager.OpenUI))]
    internal static class PrinterChipConfigChemOpenPatch
    {
        private static void Prefix()
        {
            PrinterChipConfigUI.Close();
        }
    }

    [HarmonyPatch(typeof(EmporiumEntry), nameof(EmporiumEntry.OnLeaveStore))]
    internal static class PrinterChipConfigLeaveStorePatch
    {
        private static void Prefix()
        {
            PrinterChipConfigUI.Close();
        }
    }
}
