using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace NextOpeningVisitors
{
    internal static class TradeTabletUI
    {
        // Official BuildSelling / BuildBuying place buttons on buttonHost with
        // these X values, which are TabletStyle.BUTTON_*_X minus 32.
        private const float ButtonHostXOffset = 32f;
        private const float OfficialSingleButtonX = TabletStyle.BUTTON_SINGLE_X - ButtonHostXOffset; // 153
        private const float OfficialLeftButtonX = TabletStyle.BUTTON_LEFT_X - ButtonHostXOffset;     // 19
        private const float OfficialRightButtonX = TabletStyle.BUTTON_RIGHT_X - ButtonHostXOffset;   // 287
        private const int BuyingMode = 1;

        private static readonly FieldInfo FrameField =
            AccessTools.Field(typeof(NegociationUIManager), "frame");
        private static readonly FieldInfo ModeField =
            AccessTools.Field(typeof(NegociationUIManager), "mode");
        private static readonly FieldInfo PrimaryButtonField =
            AccessTools.Field(typeof(NegociationUIManager), "primaryButton");

        private static Vector2? _footerPosition;
        private static Vector2? _footerSize;
        private static Vector2? _separatorPosition;
        private static Vector2? _separatorSize;
        private static bool _profitRowAdded;
        private static TabletButton? _stockButton;

        internal static void BeginRebuild()
        {
            _profitRowAdded = false;
        }

        internal static void NotifySettingsChanged()
        {
            if (NegociationUIManager.Instance != null && NegociationUIManager.Instance.IsOpen)
                NegociationUIManager.Instance.RefreshUI();
            if (!FeatureSettings.IsEnabled(ModFeature.TradeProfitRow))
                RestoreOfficialChromeIfNeeded();
        }

        internal static void AfterBuildBuying(NegociationUIManager ui, StoreClient storeClient, bool locked)
        {
            if (ui == null || storeClient == null) return;

            NegotiationTabletFrame? frame = GetFrame(ui);
            if (frame == null) return;

            int intent = (int)storeClient.clientIntent;
            bool buying = GetMode(ui) == BuyingMode;
            string locale = SafeLocale();

            if (FeatureSettings.IsEnabled(ModFeature.TradeProfitRow))
            {
                long sale = OneClickStockingAdapter.OfficialSaleTotal(storeClient);
                long cost = OneClickStockingAdapter.OfficialCostTotal();
                long profit = TradeDealValueRules.Profit(sale, cost);
                float totalY = storeClient.useClientBudget ? TabletStyle.FOOTER_ROW_H : TabletStyle.FOOTER_SINGLE_ROW_Y;
                Color? color = TradeDealValueRules.IsLoss(profit) ? new Color?(TabletStyle.RED) : null;
                TabletUI.FooterLine(
                    frame,
                    frame.footer,
                    totalY + TabletStyle.FOOTER_ROW_H,
                    TradeTabletLocalization.ProfitRow(locale),
                    TabletUI.Credits(profit),
                    color);
                _profitRowAdded = true;
            }

            if (OneClickStockingRules.MayShowStockButton(
                    intent,
                    buying,
                    FeatureSettings.IsEnabled(ModFeature.OneClickStocking)))
            {
                // Same size as Sell, official wholesale two-button placement:
                // 256x42, left x=19, right x=287, 12px gap, pair centered on buttonHost.
                // Leave the official Sell button at x=153 when this button is hidden.
                MovePrimaryButton(ui, OfficialRightButtonX);
                _stockButton = TabletUI.BigButton(
                    frame,
                    frame.buttonHost,
                    OfficialLeftButtonX,
                    0f,
                    TradeTabletLocalization.StockButton(locale),
                    OnStockClick,
                    TabletStyle.BUTTON_W);
                ApplyStockButtonInteractable(storeClient, locked);
            }
            else
            {
                _stockButton = null;
            }
        }

        internal static void AfterRefreshNow(NegociationUIManager ui)
        {
            // Official RefreshNow only Rebuilds when BuildSignature changes.
            // That signature omits unitCount, and GetNegociatedValue() does
            // not multiply stack size, so taking items back off the counter
            // can leave the last disabled stock button in place. Recompute
            // the shared interactable on every official sale-UI refresh.
            if (ui == null || _stockButton == null) return;
            if (!TryGetBuyingStoreClient(ui, out StoreClient? storeClient) || storeClient == null)
                return;
            if (!OneClickStockingRules.MayShowStockButton(
                    (int)storeClient.clientIntent,
                    GetMode(ui) == BuyingMode,
                    FeatureSettings.IsEnabled(ModFeature.OneClickStocking)))
                return;
            ApplyStockButtonInteractable(storeClient, NegociationUIManager.IsTradeLocked());
        }

        private static void ApplyStockButtonInteractable(StoreClient storeClient, bool locked)
        {
            if (_stockButton == null || storeClient == null) return;
            bool interactable = OneClickStockingRules.StockButtonInteractable(
                locked,
                NegociationUIManager.IsTradeLocked(),
                storeClient.isBusinessComplete,
                OneClickStockingAdapter.CanStockMore());
            _stockButton.SetInteractable(interactable);
        }

        private static bool TryGetBuyingStoreClient(NegociationUIManager ui, out StoreClient? storeClient)
        {
            storeClient = null;
            if (ui == null) return false;
            if (!OneClickStockingAdapter.TryGetBuyingClient(out storeClient, out _) || storeClient == null)
                return false;
            return GetMode(ui) == BuyingMode;
        }

        internal static void AfterRebuild(NegociationUIManager ui)
        {
            NegotiationTabletFrame? frame = GetFrame(ui);
            if (frame == null || frame.footer == null) return;
            RememberOfficialChrome(frame);
            RestoreOfficialChrome(frame);
            if (!_profitRowAdded || !FeatureSettings.IsEnabled(ModFeature.TradeProfitRow))
            {
                _profitRowAdded = false;
                return;
            }

            float infoHeight = 0f;
            if (frame.infoHost != null && frame.infoHost.gameObject.activeSelf)
                infoHeight = frame.infoHost.sizeDelta.y;
            bool withSeparator = frame.separatorTop != null && frame.separatorTop.gameObject.activeSelf;
            TabletUI.LayoutSection(frame, infoHeight, withSeparator, TabletStyle.BODY_BOTTOM - TabletStyle.FOOTER_ROW_H);
            ExpandTotalsBlockForProfitRow(frame);
        }

        internal static void Cleanup()
        {
            _profitRowAdded = false;
            _stockButton = null;
            RestoreOfficialChromeIfNeeded();
        }

        private static void OnStockClick()
        {
            if (!FeatureSettings.IsEnabled(ModFeature.OneClickStocking)) return;
            OneClickStockingAdapter.StockOnce();
        }

        private static void MovePrimaryButton(NegociationUIManager ui, float x)
        {
            if (PrimaryButtonField?.GetValue(ui) is not TabletButton button || button == null) return;
            if (button.transform is not RectTransform rect || rect == null) return;
            WildNetworkUI.SetRect(rect, x, 0f, TabletStyle.BUTTON_W, TabletStyle.BUTTON_H);
        }

        private static void RememberOfficialChrome(NegotiationTabletFrame frame)
        {
            if (frame.footer != null && !_footerPosition.HasValue)
            {
                _footerPosition = frame.footer.anchoredPosition;
                _footerSize = frame.footer.sizeDelta;
            }
            if (frame.separatorBottom != null && !_separatorPosition.HasValue)
            {
                _separatorPosition = frame.separatorBottom.rectTransform.anchoredPosition;
                _separatorSize = frame.separatorBottom.rectTransform.sizeDelta;
            }
        }

        private static void RestoreOfficialChrome(NegotiationTabletFrame frame)
        {
            if (frame.footer != null && _footerPosition.HasValue && _footerSize.HasValue)
            {
                frame.footer.anchoredPosition = _footerPosition.Value;
                frame.footer.sizeDelta = _footerSize.Value;
            }
            if (frame.separatorBottom != null && _separatorPosition.HasValue && _separatorSize.HasValue)
            {
                frame.separatorBottom.rectTransform.anchoredPosition = _separatorPosition.Value;
                frame.separatorBottom.rectTransform.sizeDelta = _separatorSize.Value;
            }
        }

        private static void RestoreOfficialChromeIfNeeded()
        {
            if (NegociationUIManager.Instance == null) return;
            NegotiationTabletFrame? frame = GetFrame(NegociationUIManager.Instance);
            if (frame != null)
                RestoreOfficialChrome(frame);
        }

        private static void ExpandTotalsBlockForProfitRow(NegotiationTabletFrame frame)
        {
            // Official section coordinates (TabletStyle, 0.46D):
            // BODY_BOTTOM=432, SEPARATOR_BOTTOM_Y=448, FOOTER_Y=466, FOOTER_H=70.
            // Shifting the bottom separator and footer up together by one row
            // keeps the 16px gap above 顾客预算, so that label no longer sits
            // on the divider under the item breakdown.
            if (frame.separatorBottom != null)
                ShiftRect(frame.separatorBottom.rectTransform, TabletStyle.FOOTER_ROW_H, 0f);
            if (frame.footer != null)
                ShiftRect(frame.footer, TabletStyle.FOOTER_ROW_H, TabletStyle.FOOTER_ROW_H);
        }

        private static void ShiftRect(RectTransform rect, float up, float extraHeight)
        {
            // WildNetworkUI.SetRect uses a top-left origin: anchoredPosition = (x, -y).
            float x = rect.anchoredPosition.x;
            float y = -rect.anchoredPosition.y;
            WildNetworkUI.SetRect(rect, x, y - up, rect.sizeDelta.x, rect.sizeDelta.y + extraHeight);
        }

        private static NegotiationTabletFrame? GetFrame(NegociationUIManager ui)
        {
            return FrameField?.GetValue(ui) as NegotiationTabletFrame;
        }

        private static int GetMode(NegociationUIManager ui)
        {
            object? mode = ModeField?.GetValue(ui);
            return mode == null ? 0 : Convert.ToInt32(mode);
        }

        // Prefer the saved locale. Do not call GetCurrentLocaleCode() or read
        // LocalizationSettings.SelectedLocale during OnEnable; this method is
        // only used while the official trade tablet is already open.
        private static string SafeLocale()
        {
            return LocHelper.ResolveStartupLocale();
        }
    }

    [HarmonyPatch(typeof(NegociationUIManager), "BuildBuying")]
    internal static class NegociationBuildBuyingPatch
    {
        private static void Postfix(NegociationUIManager __instance, StoreClient storeClient, bool locked)
        {
            try
            {
                TradeTabletUI.AfterBuildBuying(__instance, storeClient, locked);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Trade tablet stocking/profit UI was skipped to keep the official panel working. " +
                    exception);
            }
        }
    }

    [HarmonyPatch(typeof(NegociationUIManager), "Rebuild")]
    internal static class NegociationRebuildPatch
    {
        private static void Prefix()
        {
            TradeTabletUI.BeginRebuild();
        }

        private static void Postfix(NegociationUIManager __instance)
        {
            try
            {
                TradeTabletUI.AfterRebuild(__instance);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Trade tablet footer layout adjustment was skipped. " + exception);
            }
        }
    }

    [HarmonyPatch(typeof(NegociationUIManager), "RefreshNow")]
    internal static class NegociationRefreshNowPatch
    {
        private static void Postfix(NegociationUIManager __instance)
        {
            try
            {
                TradeTabletUI.AfterRefreshNow(__instance);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Trade tablet stock button refresh was skipped to keep the official panel working. " +
                    exception);
            }
        }
    }
}
