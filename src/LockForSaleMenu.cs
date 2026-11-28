using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace NextOpeningVisitors
{
    internal static class LockForSaleMenu
    {
        private const string ButtonObjectName = "nodeButtonLockStocking";

        private static readonly FieldInfo? ContextWindowField =
            AccessTools.Field(typeof(ItemContextHandler), "contextWindow");
        private static readonly FieldInfo? CurrentItemField =
            AccessTools.Field(typeof(ItemContextHandler), "currentItem");
        private static readonly FieldInfo? ButtonOpenField =
            AccessTools.Field(typeof(ItemContextHandler), "buttonOpen");
        private static readonly FieldInfo? ButtonUseField =
            AccessTools.Field(typeof(ItemContextHandler), "buttonUse");
        private static readonly FieldInfo? ButtonEquipField =
            AccessTools.Field(typeof(ItemContextHandler), "buttonEquip");
        private static readonly FieldInfo? ButtonActivateField =
            AccessTools.Field(typeof(ItemContextHandler), "buttonActivate");
        private static readonly FieldInfo? ButtonToggleField =
            AccessTools.Field(typeof(ItemContextHandler), "buttonToggle");
        private static readonly FieldInfo? ButtonUnloadField =
            AccessTools.Field(typeof(ItemContextHandler), "buttonUnload");
        private static readonly FieldInfo? ButtonPinField =
            AccessTools.Field(typeof(ItemContextHandler), "buttonPin");

        private static ItemContextHandler? _owner;
        private static PixelWindow? _officialWindow;
        private static PixelWindow? _lockWindow;
        private static RichTextElement? _lockButton;
        private static bool _ready;
        private static bool _busy;
        private static bool _loggedPreparationFailure;
        private static string? _lastError;
        private static int _suppressedErrors;

        internal static void Cleanup()
        {
            if (!LockForSaleHookRules.TryEnter(ref _busy)) return;
            try
            {
                HideLockWindow();
            }
            catch (Exception exception)
            {
                LogOnce("Could not hide the standalone lock-stocking window. ", exception);
            }
            finally
            {
                LockForSaleHookRules.Exit(ref _busy);
            }
        }

        internal static void OnOfficialMenuInitialized(ItemContextHandler handler)
        {
            if (!LockForSaleHookRules.TryEnter(ref _busy)) return;
            try
            {
                HideLockWindow();
                _ready = false;
                _owner = handler;
                _officialWindow = ContextWindow(handler);
                _lockWindow = null;
                _lockButton = null;
                if (_officialWindow == null)
                {
                    LogPreparationFailure("The official item context window is missing; 锁定出售 is disabled.");
                    return;
                }

                RichTextElement button = new RichTextElement();
                button.handler.gameObject.name = ButtonObjectName;
                string locale = LocHelper.ResolveStartupLocale();
                button.SetText(TradeTabletLocalization.LockStocking(locale), 10000,
                    RenderHandler.ColorPalette.LightGray);
                TagContextNode(button);

                PixelWindow lockWindow = new PixelWindow();
                lockWindow.forceRaycast = true;
                lockWindow.handler.SetParent(RenderHandler.current.overlayRoot);
                lockWindow.xPadding = _officialWindow.xPadding;
                lockWindow.yPadding = _officialWindow.yPadding;
                lockWindow.handler.gameObject.name = "LockStockingContextMenuNode";
                lockWindow.handler.gameObject.tag = "ContextMenuNode";
                lockWindow.Attach(button);
                foreach (Transform transform in lockWindow.handler.GetComponentsInChildren<Transform>(true))
                {
                    transform.gameObject.tag = "ContextMenuNode";
                }
                lockWindow.Hide();

                _lockButton = button;
                _lockWindow = lockWindow;
                _ready = true;
                NextOpeningVisitorsMod.Log?.Log(
                    "锁定出售 standalone window prepared without changing the official context grid.");
            }
            catch (Exception exception)
            {
                _ready = false;
                HideLockWindow();
                LogOnce("Could not prepare the standalone lock-stocking window; the official menu is unchanged. ", exception);
            }
            finally
            {
                LockForSaleHookRules.Exit(ref _busy);
            }
        }

        internal static void OnOfficialWindowShown(
            PixelWindow window, Vector2 mousePosition, Vector2 worldTranslation)
        {
            if (!LockForSaleHookRules.TryEnter(ref _busy)) return;
            try
            {
                if (!ReferenceEquals(window, _officialWindow)) return;
                if (!ShouldShow())
                {
                    HideLockWindow();
                    return;
                }

                RenderLockText(null);
                (float x, float y) = LockForSaleHookRules.LockWindowTranslation(
                    worldTranslation.x, worldTranslation.y, window.heightPixels);
                _lockWindow!.Validate();
                _lockWindow.Show(mousePosition, new Vector2(x, y));
                NextOpeningVisitorsMod.Log?.Log(
                    "锁定出售 standalone row shown below the official menu: " +
                    "width=" + _lockWindow.widthPixels +
                    ", height=" + _lockWindow.heightPixels +
                    ", active=" + _lockWindow.handler.gameObject.activeSelf);
            }
            catch (Exception exception)
            {
                LogOnce("Could not show the standalone lock-stocking window. ", exception);
            }
            finally
            {
                LockForSaleHookRules.Exit(ref _busy);
            }
        }

        internal static void OnOfficialWindowHidden(PixelWindow window)
        {
            if (!LockForSaleHookRules.TryEnter(ref _busy)) return;
            try
            {
                if (ReferenceEquals(window, _officialWindow)) HideLockWindow();
            }
            catch (Exception exception)
            {
                LogOnce("Could not hide the standalone lock-stocking window with the official menu. ", exception);
            }
            finally
            {
                LockForSaleHookRules.Exit(ref _busy);
            }
        }

        internal static void SyncLockRow(ItemContextHandler handler, RichTextElement? selectedButton)
        {
            if (!LockForSaleHookRules.TryEnter(ref _busy)) return;
            try
            {
                EnsureOfficialPinVisible(handler);
                if (!ReferenceEquals(handler, _owner)) return;
                if (!ShouldShow() || _officialWindow == null || !_officialWindow.IsVisible())
                {
                    HideLockWindow();
                    return;
                }
                RenderLockText(selectedButton);
            }
            catch (Exception exception)
            {
                LogOnce("Could not update the standalone lock-stocking row. ", exception);
            }
            finally
            {
                LockForSaleHookRules.Exit(ref _busy);
            }
        }

        internal static void EqualizeWithOfficial(ItemContextHandler handler)
        {
            if (!LockForSaleHookRules.TryEnter(ref _busy)) return;
            try
            {
                if (!ReferenceEquals(handler, _owner) || !ShouldShow()) return;

                RichTextElement?[] official = OfficialButtons(handler);
                _lockButton!.SetFixedSize(-1, -1);
                int width = _lockButton.widthPixels;
                foreach (RichTextElement? button in official)
                {
                    if (IsAlive(button) && button!.widthPixels > width)
                        width = button.widthPixels;
                }
                if (width <= 0) return;
                foreach (RichTextElement? button in official)
                {
                    if (IsAlive(button)) button!.SetFixedSize(width, -1);
                }
                _lockButton.SetFixedSize(width, -1);
                _lockWindow!.Validate();
            }
            catch (Exception exception)
            {
                LogOnce("Could not equalize the standalone lock-stocking row. ", exception);
            }
            finally
            {
                LockForSaleHookRules.Exit(ref _busy);
            }
        }

        internal static bool TryTrigger(ItemContextHandler handler, RichTextElement? button)
        {
            if (!ReferenceEquals(handler, _owner) || !ReferenceEquals(button, _lockButton)) return false;
            if (!ShouldShow()) return false;
            GameItem? item = CurrentItem(handler);
            if (item == null) return false;
            LockForSaleStore.Toggle(item.identifier);
            handler.Stop();
            return true;
        }

        private static bool ShouldShow()
        {
            if (!_ready || _owner == null || !IsAlive(_lockWindow) || !IsAlive(_lockButton)) return false;
            if (IsOfficialButton(_owner, _lockButton)) return false;
            GameItem? item = CurrentItem(_owner);
            return LockForSaleRules.MayShowMenuRow(
                FeatureSettings.IsEnabled(ModFeature.OneClickStocking),
                item == null ? null : item.identifier);
        }

        private static void RenderLockText(RichTextElement? selectedButton)
        {
            if (!IsAlive(_lockButton) || _owner == null) return;
            GameItem? item = CurrentItem(_owner);
            bool locked = LockForSaleStore.IsTypeLocked(item == null ? null : item.identifier);
            bool selected = selectedButton != null && ReferenceEquals(selectedButton, _lockButton);
            RenderHandler.ColorPalette color = selected
                ? RenderHandler.ColorPalette.VeryLightGray
                : RenderHandler.ColorPalette.LightGray;
            string locale = LocHelper.ResolveStartupLocale();
            string text = locked
                ? TradeTabletLocalization.UnlockStocking(locale)
                : TradeTabletLocalization.LockStocking(locale);
            _lockButton!.SetText(text, 10000, color);
        }

        private static void HideLockWindow()
        {
            if (IsAlive(_lockWindow)) _lockWindow!.Hide();
        }

        private static bool IsOurLockButton(RichTextElement? button)
        {
            return IsAlive(button) && LockForSaleHookRules.MayHideOrRelabel(ObjectName(button));
        }

        private static bool IsOfficialButton(ItemContextHandler handler, RichTextElement? button)
        {
            if (!IsAlive(button)) return false;
            if (LockForSaleHookRules.IsOfficialContextButtonName(ObjectName(button))) return true;
            foreach (RichTextElement? official in OfficialButtons(handler))
            {
                if (official != null && ReferenceEquals(button, official)) return true;
            }
            return false;
        }

        private static string? ObjectName(RichTextElement? button)
        {
            if (button?.handler == null) return null;
            UnityEngine.Object gameObject = button.handler.gameObject;
            return gameObject == null ? null : button.handler.gameObject.name;
        }

        private static void EnsureOfficialPinVisible(ItemContextHandler handler)
        {
            RichTextElement? pin = Button(ButtonPinField, handler);
            if (!IsAlive(pin) || pin!.handler == null) return;
            UnityEngine.Object gameObject = pin.handler.gameObject;
            if (gameObject != null && !pin.handler.gameObject.activeSelf)
                pin.handler.gameObject.SetActive(true);
        }

        private static void TagContextNode(RichTextElement? button)
        {
            if (button?.handler == null) return;
            button.handler.tag = "ContextMenuNode";
            if (button.handler.gameObject != null)
                button.handler.gameObject.tag = "ContextMenuNode";
        }

        private static bool IsAlive(RichTextElement? button)
        {
            if (button == null || button.handler == null) return false;
            UnityEngine.Object gameObject = button.handler.gameObject;
            return gameObject != null;
        }

        private static bool IsAlive(PixelWindow? window)
        {
            if (window == null || window.handler == null) return false;
            UnityEngine.Object gameObject = window.handler.gameObject;
            return gameObject != null;
        }

        private static void LogPreparationFailure(string message)
        {
            if (_loggedPreparationFailure) return;
            _loggedPreparationFailure = true;
            NextOpeningVisitorsMod.Log?.Warning(message);
        }

        private static void LogOnce(string prefix, Exception exception)
        {
            string detail = exception.GetType().Name + ": " + exception.Message;
            if (string.Equals(_lastError, detail, StringComparison.Ordinal))
            {
                _suppressedErrors++;
                return;
            }
            if (_suppressedErrors > 0)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Suppressed " + _suppressedErrors + " identical lock-stocking hook error(s).");
                _suppressedErrors = 0;
            }
            _lastError = detail;
            NextOpeningVisitorsMod.Log?.Warning(prefix + detail);
        }

        private static PixelWindow? ContextWindow(ItemContextHandler handler)
        {
            return ContextWindowField == null ? null : ContextWindowField.GetValue(handler) as PixelWindow;
        }

        private static GameItem? CurrentItem(ItemContextHandler handler)
        {
            return CurrentItemField == null ? null : CurrentItemField.GetValue(handler) as GameItem;
        }

        private static RichTextElement?[] OfficialButtons(ItemContextHandler handler)
        {
            return new[]
            {
                Button(ButtonOpenField, handler),
                Button(ButtonUseField, handler),
                Button(ButtonEquipField, handler),
                Button(ButtonActivateField, handler),
                Button(ButtonToggleField, handler),
                Button(ButtonUnloadField, handler),
                Button(ButtonPinField, handler)
            };
        }

        private static RichTextElement? Button(FieldInfo? field, ItemContextHandler handler)
        {
            return field == null ? null : field.GetValue(handler) as RichTextElement;
        }
    }

    [HarmonyPatch(typeof(ItemContextHandler), "OnEventInit")]
    internal static class ItemContextHandlerOnEventInitPatch
    {
        private static void Postfix(ItemContextHandler __instance)
        {
            LockForSaleMenu.OnOfficialMenuInitialized(__instance);
        }
    }

    [HarmonyPatch(typeof(ItemContextHandler), "UpdateSelectButtonColor")]
    internal static class ItemContextHandlerUpdateSelectButtonColorPatch
    {
        private static void Postfix(ItemContextHandler __instance, RichTextElement selectedButton)
        {
            LockForSaleMenu.SyncLockRow(__instance, selectedButton);
        }
    }

    [HarmonyPatch(typeof(ItemContextHandler), "ResetButtonColor")]
    internal static class ItemContextHandlerResetButtonColorPatch
    {
        private static void Postfix(ItemContextHandler __instance)
        {
            LockForSaleMenu.SyncLockRow(__instance, null);
        }
    }

    [HarmonyPatch(typeof(ItemContextHandler), "EqualizeButtonWidths")]
    internal static class ItemContextHandlerEqualizeButtonWidthsPatch
    {
        private static void Prefix(ItemContextHandler __instance)
        {
            LockForSaleMenu.SyncLockRow(__instance, null);
        }

        private static void Postfix(ItemContextHandler __instance)
        {
            LockForSaleMenu.EqualizeWithOfficial(__instance);
        }
    }

    [HarmonyPatch(typeof(ItemContextHandler), "TriggerButton")]
    internal static class ItemContextHandlerTriggerButtonPatch
    {
        private static bool Prefix(ItemContextHandler __instance, RichTextElement button)
        {
            try
            {
                if (LockForSaleMenu.TryTrigger(__instance, button)) return false;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not toggle lock-stocking; the official menu action was not changed. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(PixelWindow), nameof(PixelWindow.Show),
        typeof(Vector2), typeof(Vector2), typeof(bool))]
    internal static class PixelWindowShowLockRowPatch
    {
        private static void Postfix(
            PixelWindow __instance, Vector2 mousePosition, Vector2 worldTranslation)
        {
            LockForSaleMenu.OnOfficialWindowShown(__instance, mousePosition, worldTranslation);
        }
    }

    [HarmonyPatch(typeof(PixelWindow), nameof(PixelWindow.Hide))]
    internal static class PixelWindowHideLockRowPatch
    {
        private static void Postfix(PixelWindow __instance)
        {
            LockForSaleMenu.OnOfficialWindowHidden(__instance);
        }
    }
}
