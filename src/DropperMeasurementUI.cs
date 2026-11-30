using System;
using UnityEngine;

namespace NextOpeningVisitors
{
    internal static class DropperMeasurementUI
    {
        private const string WindowId = "nextopeningvisitors.dropper_measurement";
        private static bool _registered;
        private static CustomUIWindow? _window;
        private static GameItem? _item;
        private static string _locale = "en";

        internal static void Register()
        {
            if (_registered) return;
            ModHook.OnCreateTooltipLate += CreateTooltip;
            _registered = true;
        }

        internal static void Unregister()
        {
            if (_registered) ModHook.OnCreateTooltipLate -= CreateTooltip;
            _registered = false;
            CloseWindow();
        }

        internal static void SetEnabled(bool enabled)
        {
            if (!enabled) CloseWindow();
        }

        internal static void Cleanup() => CloseWindow();

        internal static void Open(GameItem item)
        {
            if (item == null || !DropperMeasurementRules.MayActivate(
                    FeatureSettings.IsEnabled(ModFeature.DropperMeasurement), item.identifier)) return;
            if (CustomUIManager.Instance == null)
                throw new InvalidOperationException("The native custom UI manager is not ready.");

            CloseWindow();
            _item = item;
            _locale = DropperMeasurementLocalization.CurrentLocale();
            CustomUIBuilder? builder = CustomUIManager.Window(
                WindowId, DropperMeasurementLocalization.WindowTitle(_locale), "overlay");
            if (builder == null)
            {
                _item = null;
                throw new InvalidOperationException("The native dropper window could not be created.");
            }

            CustomUIWindow window = builder.Handle;
            _window = window;
            int selected = DropperMeasurementAdapter.GetSelectedUl(item);
            window.onClose = delegate
            {
                _window = null;
                _item = null;
            };

            builder.SetSize(500f, 260f)
                .SetPosition(new Vector2(0f, 180f))
                .SetDraggable(true)
                .SetCloseOnEscape(true);
            builder.AddLabel(DropperMeasurementLocalization.DoseValue(_locale, selected), "doseLabel");
            builder.AddSlider(
                DropperMeasurementRules.MinAmountUl,
                DropperMeasurementRules.MaxAmountUl,
                selected,
                delegate(float value)
                {
                    ApplyAmount(Mathf.RoundToInt(value), syncSlider: false, syncInput: true);
                },
                wholeNumbers: true,
                "doseSlider");
            builder.AddInput(
                DropperMeasurementLocalization.InputPlaceholder(_locale),
                selected.ToString(),
                OnInputCommitted,
                "doseInput");
            builder.AddLabel(DropperMeasurementLocalization.Hint(_locale), "hint");

            window.Get("doseLabel")?.SetPreferredSize(450f, 30f);
            window.Get("doseSlider")?.SetPreferredSize(450f, 34f);
            window.Get("doseInput")?.SetPreferredSize(450f, 38f);
            window.Get("hint")?.SetPreferredSize(450f, 64f);
            AppraisalAssistantUI.ApplyItemFontToWindow(window, _locale);
            CustomUIBuilder.RebuildLayout(window.Rect);
            window.Show();
            CustomUIBuilder.RebuildLayout(window.Rect);

            NextOpeningVisitorsMod.Log?.Log(
                "1 ml dropper measurement window opened: amount=" + selected +
                " µl, alive=" + window.IsAlive + ", visible=" + window.IsVisible);
        }

        private static void OnInputCommitted(string text)
        {
            if (_item == null) return;
            if (DropperMeasurementRules.TryParseAmount(text, out int amount))
            {
                ApplyAmount(amount, syncSlider: true, syncInput: true);
                return;
            }
            int current = DropperMeasurementAdapter.GetSelectedUl(_item);
            _window?.Get("doseInput")?.SetString(current.ToString());
        }

        private static void ApplyAmount(int amountUl, bool syncSlider, bool syncInput)
        {
            GameItem? item = _item;
            if (item == null || _window == null) return;
            int value = DropperMeasurementRules.ClampAmount(amountUl);
            DropperMeasurementAdapter.SetSelectedUl(item, value);
            _window.Get("doseLabel")?.SetText(DropperMeasurementLocalization.DoseValue(_locale, value));
            if (syncSlider) _window.Get("doseSlider")?.SetFloat(value);
            if (syncInput) _window.Get("doseInput")?.SetString(value.ToString());
        }

        private static void CreateTooltip(RichTextBuilder builder, GameItem item)
        {
            if (builder == null || item == null ||
                !FeatureSettings.IsEnabled(ModFeature.DropperMeasurement) ||
                !DropperMeasurementRules.IsSupported(item.identifier)) return;
            try
            {
                int selected = DropperMeasurementAdapter.GetSelectedUl(item);
                builder.AddLine(
                    DropperMeasurementLocalization.Tooltip(
                        DropperMeasurementLocalization.CurrentLocale(), selected),
                    ignoreEmpty: true,
                    RenderHandler.ColorPalette.LightCyan);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not create the 1 ml dropper measurement tooltip. " + exception.Message);
            }
        }

        internal static bool TryCreatePreciseCapacityTooltip(RichTextBuilder builder, GameItem item)
        {
            if (builder == null || item == null ||
                !FeatureSettings.IsEnabled(ModFeature.DropperMeasurement) ||
                !DropperMeasurementRules.IsSupported(item.identifier) ||
                item.IsTag("WINE_CONTAINER_TAG") || !item.IsTag("LIQUID_CONTAINER_TAG")) return false;

            int totalUl = WaterHelper.GetTotalCapacity(item);
            int currentUl = WaterHelper.GetCurrentCapacityUL(item);
            if (item.IsTag("GRADUATED_CONTAINER_TAG") || StartingPerk.IsExperiencedChemist())
            {
                float ratio = totalUl > 0 ? currentUl / (float)totalUl : 0f;
                builder.AddProgressBar(ratio, 10, RenderHandler.ColorPalette.LightCyan,
                    RenderHandler.ColorPalette.VeryDarkCyan, null, " ");
                builder.AddLine(DropperMeasurementRules.FormatCapacity(currentUl, totalUl),
                    ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
            }
            else
            {
                builder.AddLine(
                    WaterHelper.GetEstimatedVolume(currentUl, totalUl) + ", Capacity:" +
                    DropperMeasurementRules.FormatVolume(totalUl),
                    ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
            }

            if (item.IsTag("LAST_SCAN_RESULT_TAG"))
            {
                string scan = item.GetTagReadonly("LAST_SCAN_RESULT_TAG").GetString();
                if (!string.IsNullOrEmpty(scan))
                    builder.AddLine(scan, ignoreEmpty: true, RenderHandler.ColorPalette.LightYellow);
            }
            if (PlayerStore.Instance.devMode)
            {
                ItemFeature waterFeature = WaterFeatureHelper.GetWaterFeature(item);
                builder.AddLine("[Debug]Real Condition: " + waterFeature.GetBaseRealDisplay());
                builder.AddLine("[Debug]Fake Condition: " + waterFeature.GetBaseFakeDisplay());
                builder.AddLine("Liquid Base: " + Liquid.GetColorBase(WaterHelper.GetLiquidContainerColor(item)));
            }
            return true;
        }

        private static void CloseWindow()
        {
            CustomUIWindow? window = _window;
            _window = null;
            _item = null;
            if (window == null) return;
            try
            {
                window.onClose = null;
                if (window.IsAlive) window.Close();
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not close the 1 ml dropper measurement window. " + exception.Message);
            }
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(WaterHelper), nameof(WaterHelper.CreateWaterContainerTooltip))]
    internal static class WaterHelperDropperCapacityTooltipPatch
    {
        private static bool Prefix(RichTextBuilder builder, GameItem item)
        {
            try
            {
                return !DropperMeasurementUI.TryCreatePreciseCapacityTooltip(builder, item);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not show the precise 1 ml dropper capacity; using the vanilla tooltip. " +
                    exception.GetType().Name + ": " + exception.Message);
                return true;
            }
        }
    }
}
