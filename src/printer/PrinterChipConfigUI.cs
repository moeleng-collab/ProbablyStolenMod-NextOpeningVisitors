using System;
using System.Collections.Generic;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NextOpeningVisitors
{
    internal static class PrinterChipConfigUI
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
                CloseWindow();
        }

        internal static void RefreshIfOpen()
        {
            if (_printer == null)
                return;
            if (_officialPanel == null && _machineryWindow == null && _fallbackWindow == null)
                return;
            GameItem printer = _printer;
            CloseWindow();
            Open(printer);
        }

        internal static void Open(GameItem printer)
        {
            if (printer == null || !PrinterChipConfigAdapter.IsPrinter(printer))
                return;
            if (!PrinterChipConfigRules.ShouldUseFeatureUi(
                    FeatureSettings.IsEnabled(ModFeature.PrinterChipConfig)))
                return;

            CloseWindow();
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
                WireChromeButtons(clone, layout);
                FillOfficialRows(manager.ChemFinishElementPrefab, layout);
                clone.SetActive(true);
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

        private static void FillOfficialRows(GameObject prefab, Transform layout)
        {
            ClearLayout(layout);
            OurElements.Clear();
            var rows = PrinterChipConfigAdapter.VisibleRowInfo(_locale);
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

            for (int i = 0; i < rows.Count; i++)
            {
                PrinterChipRowInfo row = rows[i];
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
                element.displayTMP.text = title ?? "";
            if (element.volumeTMP != null)
                element.volumeTMP.text = volume ?? "";
            if (element.dryTMP != null)
                element.dryTMP.text = detail ?? "";
            OurElements.Add(element.GetInstanceID());
            return element;
        }

        private static bool TryOpenMachineryWindow()
        {
            try
            {
                string title = PrinterChipConfigLocalization.WindowTitle(_locale);
                PixelWindow window = new PixelWindow(true, title, WindowStyle.Machinery);
                window.closeCallback = CloseWindow;
                window.Attach(BuildMachineryContent());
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

            var rows = PrinterChipConfigAdapter.VisibleRowInfo(_locale);
            if (rows.Count == 0)
            {
                list.Add(MakeText(PrinterChipConfigLocalization.EmptyHint(_locale)));
                return list;
            }

            for (int i = 0; i < rows.Count; i++)
            {
                PrinterChipRowInfo row = rows[i];
                var details = new MachineryStack();
                details.SetAlign(MachineryStack.Align.Start);
                details.SetMainAlign(MachineryStack.Align.Start);
                details.Add(MakeText(row.Title));
                if (!string.IsNullOrEmpty(row.CountLine))
                    details.Add(MakeText(row.CountLine!));
                if (!string.IsNullOrEmpty(row.MaterialsLine))
                    details.Add(MakeText(row.MaterialsLine!));
                if (!string.IsNullOrEmpty(row.ModulesLine))
                    details.Add(MakeText(row.ModulesLine!));

                string captured = row.Key;
                MachineryButton select = new MachineryButton(
                    PrinterChipConfigLocalization.SelectButton(_locale),
                    () => HandleSelect(captured));
                select.SetSize(75);

                MachineryStack line = MachineryStack.Horizontal(details, select);
                line.SetAlign(MachineryStack.Align.Center);
                line.SetMainAlign(MachineryStack.Align.Start);
                line.SetStretch(details);
                line.ResizePixels(ListWidth, 0);
                list.Add(line);
            }

            return list;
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

            var rows = PrinterChipConfigAdapter.VisibleRowInfo(_locale);
            if (rows.Count == 0)
            {
                builder.AddLabel(PrinterChipConfigLocalization.EmptyHint(_locale), "emptyHint");
                window.Get("emptyHint")?.SetPreferredSize(520f, 80f);
            }
            else
            {
                builder.BeginScroll(360f);
                for (int i = 0; i < rows.Count; i++)
                {
                    PrinterChipRowInfo row = rows[i];
                    string prefix = "row" + i + ".";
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
                    window.Get(prefix + "title")?.SetPreferredSize(500f, 24f);
                    window.Get(prefix + "count")?.SetPreferredSize(500f, 22f);
                    window.Get(prefix + "materials")?.SetPreferredSize(500f, 22f);
                    window.Get(prefix + "modules")?.SetPreferredSize(500f, 22f);
                    window.Get(prefix + "select")?.SetPreferredSize(160f, 32f);
                }
                builder.End();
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
            }
        }

        private static void DestroyOfficialPanel()
        {
            GameObject? panel = _officialPanel;
            _officialPanel = null;
            _officialLayout = null;
            OurElements.Clear();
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
        internal PrinterChipRowInfo(string key, string title, string? countLine, string? materialsLine, string? modulesLine)
        {
            Key = key;
            Title = title;
            CountLine = countLine;
            MaterialsLine = materialsLine;
            ModulesLine = modulesLine;
        }

        internal string Key { get; }
        internal string Title { get; }
        internal string? CountLine { get; }
        internal string? MaterialsLine { get; }
        internal string? ModulesLine { get; }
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
