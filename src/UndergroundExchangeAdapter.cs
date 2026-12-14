using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace NextOpeningVisitors
{
    internal static class UndergroundExchangeAdapter
    {
        private static bool _enabled;
        private static bool _hooksRegistered;
        private static bool _highlightPending;
        private static bool _openedTradeListByMod;
        private static bool _trashWasOpen;
        private static bool _trashVisibilityKnown;
        private static bool _acknowledgedThisMorning;
        private static TrashExchangeHighlightHost? _host;
        private static readonly HashSet<int> _deliveredUniqueIds = new HashSet<int>();
        private static Dictionary<int, int>? _trashBeforeTransfer;
        private const string DeliveredDataKey = "underground_exchange.delivered_unique_ids";

        internal static bool IsFeatureEnabled()
        {
            return FeatureSettings.IsEnabled(ModFeature.UndergroundExchangeEnhancements);
        }

        internal static void SetEnabled(bool enabled)
        {
            _enabled = enabled;
            if (!enabled)
            {
                ClearHighlight();
                CloseTradeListIfOwned();
                UnregisterHooks();
                DestroyHost();
                return;
            }

            RegisterHooks();
            ReloadDeliveredFromSave();
            EnsureHost();
        }

        private static void RegisterHooks()
        {
            if (_hooksRegistered) return;
            ModHook.OnShutterOpenedLate += HandleShutterOpened;
            ModHook.OnWakingUpLate += HandleMorningStarted;
            ModHook.OnGameLoadedLate += HandleGameLoaded;
            ModHook.OnNewGameStarted += HandleNewGameStarted;
            _hooksRegistered = true;
        }

        private static void UnregisterHooks()
        {
            if (!_hooksRegistered) return;
            ModHook.OnShutterOpenedLate -= HandleShutterOpened;
            ModHook.OnWakingUpLate -= HandleMorningStarted;
            ModHook.OnGameLoadedLate -= HandleGameLoaded;
            ModHook.OnNewGameStarted -= HandleNewGameStarted;
            _hooksRegistered = false;
        }

        private static void HandleShutterOpened()
        {
            EvaluateTrashHighlight("shutter opened", newMorning: false);
        }

        /// <summary>
        /// Fired from StartOfDayUIManager.OpenUI after the nightly janitorial exchange and
        /// TransferBuffer. The store is MORNING here, before the player raises the shutter.
        /// </summary>
        private static void HandleMorningStarted()
        {
            EvaluateTrashHighlight("morning started", newMorning: true);
        }

        private static void HandleGameLoaded()
        {
            ReloadDeliveredFromSave();
            _acknowledgedThisMorning = false;
            _highlightPending = false;
            try
            {
                if (!PlayerStore.HasInstance) return;
                bool isMorning = PlayerStore.Instance.storeState == PlayerStore.StoreState.MORNING;
                if (UndergroundExchangeRules.ShouldEvaluateTrashHighlightOnLoad(isMorning))
                    EvaluateTrashHighlight("save loaded in morning", newMorning: true);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not evaluate trash exchange highlight after load. " + exception.Message);
            }
        }

        private static void EvaluateTrashHighlight(string trigger, bool newMorning)
        {
            try
            {
                if (newMorning)
                    _acknowledgedThisMorning = false;
                if (!_enabled || !IsFeatureEnabled()) return;
                if (!PlayerStore.HasInstance) return;
                bool unlocked = PlayerStore.Instance.exchangeManager != null &&
                    PlayerStore.Instance.exchangeManager.isExchangeUnlocked;
                if (!UndergroundExchangeRules.ShouldEvaluateTrashHighlight(true, unlocked))
                {
                    ClearHighlight("feature off or exchange locked (" + trigger + ")");
                    return;
                }

                bool hasInput = TrashContainsCurrentTradable();
                bool hasDelivered = TrashStillHasDeliveredReward();
                bool condition = UndergroundExchangeRules.ShouldHighlightTrashContents(hasInput, hasDelivered);
                if (UndergroundExchangeRules.ShouldActivateTrashHighlight(condition, _acknowledgedThisMorning))
                {
                    _highlightPending = true;
                    DebugLog.Log(
                        "Trash exchange highlight (" + trigger + "): pending=True, inputs=" + hasInput +
                        ", exchangeDeliveries=" + hasDelivered + ".");
                }
                else
                {
                    ClearHighlight(!condition
                        ? "no exchange items in trash (" + trigger + ")"
                        : "trash already opened this morning (" + trigger + ")");
                    if (!condition)
                    {
                        DebugLog.Log(
                            "Trash exchange highlight (" + trigger + "): pending=False, inputs=" + hasInput +
                            ", exchangeDeliveries=" + hasDelivered + ".");
                    }
                }
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not evaluate trash exchange highlight. " + exception.Message);
            }
        }

        internal static void Tick()
        {
            // PlayerStore.Instance constructs a new PlayerStore when none exists (menu / scene
            // reset), and that constructor can throw. Skip the tick instead.
            if (!PlayerStore.HasInstance)
            {
                _host?.HideFrame("no player store");
                _trashWasOpen = false;
                _trashVisibilityKnown = false;
                return;
            }

            if (!_enabled || !IsFeatureEnabled())
            {
                ClearHighlight();
                CloseTradeListIfOwned();
                _trashWasOpen = false;
                return;
            }

            EmporiumEntry? emporium = EmporiumEntry.Instance;
            // Explicit == so Unity's destroyed-object check applies (?. would skip it).
            GameItem? trash = emporium == null ? null : emporium.trashcan;
            PixelWindow? trashWindow = trash == null ? null : trash.contentWindow;
            bool trashOpen = trashWindow != null && trashWindow.handler != null && trashWindow.IsVisible();
            bool unlocked = PlayerStore.Instance?.exchangeManager != null &&
                PlayerStore.Instance.exchangeManager.isExchangeUnlocked;

            // Only a closed->open transition acknowledges the reminder. Checking the level
            // (is the window visible right now) would clear it every frame if the window
            // reported visible while the player had not opened the trash.
            // The first sample after a store appears only records the current state, so a
            // window that is already open at that moment is not treated as "just opened".
            bool trashJustOpened = _trashVisibilityKnown &&
                UndergroundExchangeRules.TrashJustOpened(_trashWasOpen, trashOpen);
            _trashVisibilityKnown = true;
            if (trashJustOpened)
            {
                _acknowledgedThisMorning = true;
                if (_highlightPending)
                    ClearHighlight("trash content window opened");
            }

            if (UndergroundExchangeRules.ShouldShowTradeListOnTrash(true, unlocked))
            {
                if (trashOpen && !_trashWasOpen)
                    OpenTradeList(trash);
                else if (!trashOpen && _trashWasOpen)
                    CloseTradeListIfOwned();
            }
            else
            {
                CloseTradeListIfOwned();
            }

            _trashWasOpen = trashOpen;
            UpdateHighlightVisual(trash);
        }

        private static void OpenTradeList(GameItem? trash)
        {
            try
            {
                ExchangeUIManager? ui = ExchangeUIManager.Instance;
                if (ui == null || trash == null) return;
                if (ui.panel != null && ui.panel.activeSelf)
                {
                    // Already open (e.g. exchange_directive); do not claim ownership.
                    _openedTradeListByMod = false;
                    return;
                }

                ui.OpenPanel(trash);
                _openedTradeListByMod = true;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not open exchange list from trashcan. " + exception.Message);
                _openedTradeListByMod = false;
            }
        }

        private static void CloseTradeListIfOwned()
        {
            if (!_openedTradeListByMod) return;
            _openedTradeListByMod = false;
            try
            {
                ExchangeUIManager? ui = ExchangeUIManager.Instance;
                if (ui != null && ui.panel != null && ui.panel.activeSelf)
                    ui.ClosePanel();
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not close exchange list opened from trashcan. " + exception.Message);
            }
        }

        private static void ClearHighlight()
        {
            ClearHighlight(null);
        }

        private static void ClearHighlight(string? reason)
        {
            bool wasPending = _highlightPending;
            _highlightPending = false;
            if (wasPending && reason != null)
                DebugLog.Log("Trash exchange highlight cleared: " + reason + ".");
            _host?.HideFrame(reason ?? "not pending");
        }

        private static void UpdateHighlightVisual(GameItem? trash)
        {
            if (!_highlightPending)
            {
                _host?.HideFrame("not pending");
                return;
            }
            if (trash == null)
            {
                _host?.HideFrame("trashcan unavailable");
                return;
            }

            EnsureHost();
            if (trash is GameItemElement element)
                _host?.ShowFrame(element);
            else
                _host?.HideFrame("trashcan is not a GameItemElement");
        }

        private static void EnsureHost()
        {
            if (_host != null) return;
            var go = new GameObject("NextOpeningVisitors.TrashExchangeHighlightHost");
            UnityEngine.Object.DontDestroyOnLoad(go);
            _host = go.AddComponent<TrashExchangeHighlightHost>();
        }

        private static void DestroyHost()
        {
            if (_host == null) return;
            UnityEngine.Object.Destroy(_host.gameObject);
            _host = null;
        }

        internal static bool TrashContainsCurrentTradable()
        {
            EmporiumEntry? emporium = EmporiumEntry.Instance;
            PlayerStore? store = PlayerStore.Instance;
            if (emporium == null || emporium.trashcan == null || store == null || store.exchangeManager == null)
                return false;

            List<GameItem> items =
                GraphUtils.FindAllChildrenType<GameItem>(emporium.trashcan) ?? new List<GameItem>();
            List<Func<GameItem, bool>> matchers = BuildConditionMatchers(store.exchangeManager);
            return UndergroundExchangeRules.TrashContainsTradable(items, matchers);
        }

        private static List<Func<GameItem, bool>> BuildConditionMatchers(ExchangeManager manager)
        {
            var matchers = new List<Func<GameItem, bool>>();
            void AddBarter(ExchangeBarter? barter)
            {
                if (barter?.conditions == null) return;
                foreach (BarterCondition condition in barter.conditions)
                {
                    if (condition == null) continue;
                    BarterCondition captured = condition;
                    matchers.Add(item => item != null && captured.IsItemValid(item));
                }
            }

            if (manager.activeBarter != null)
            {
                foreach (ExchangeBarter barter in manager.activeBarter)
                    AddBarter(barter);
            }

            if (manager.promotionalBarter != null && manager.activePromotionalBarterIds != null)
            {
                foreach (ExchangeBarter barter in manager.promotionalBarter)
                {
                    if (barter == null) continue;
                    if (!manager.activePromotionalBarterIds.Contains(barter.identifier)) continue;
                    AddBarter(barter);
                }
            }

            return matchers;
        }

        private static bool TryGetTrashItems(out List<GameItem> items)
        {
            items = new List<GameItem>();
            if (!PlayerStore.HasInstance) return false;
            EmporiumEntry? emporium = EmporiumEntry.Instance;
            if (emporium == null) return false;
            GameItem? trash = emporium.trashcan;
            if (trash == null) return false;
            items = GraphUtils.FindAllChildrenType<GameItem>(trash) ?? new List<GameItem>();
            return true;
        }

        /// <summary>uniqueId -> total unitCount for every item inside the trash (nested included).</summary>
        private static Dictionary<int, int> SnapshotTrashUnits(List<GameItem> items)
        {
            var units = new Dictionary<int, int>();
            foreach (GameItem item in items)
            {
                if (item == null) continue;
                int id = item.GetUniqueID();
                if (id <= 0) continue;
                units.TryGetValue(id, out int count);
                units[id] = count + Math.Max(0, item.unitCount);
            }
            return units;
        }

        internal static void CaptureTrashBeforeTransfer()
        {
            _trashBeforeTransfer = null;
            try
            {
                if (!TryGetTrashItems(out List<GameItem> items)) return;
                _trashBeforeTransfer = SnapshotTrashUnits(items);
            }
            catch (Exception exception)
            {
                _trashBeforeTransfer = null;
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not snapshot trash before exchange delivery. " + exception.Message);
            }
        }

        internal static void RecordTrashAfterTransfer()
        {
            Dictionary<int, int>? before = _trashBeforeTransfer;
            _trashBeforeTransfer = null;
            try
            {
                if (before == null) return;
                if (!TryGetTrashItems(out List<GameItem> items)) return;
                Dictionary<int, int> after = SnapshotTrashUnits(items);
                HashSet<int> newly = UndergroundExchangeRules.DetectDeliveredUniqueIds(before, after);
                HashSet<int> merged = UndergroundExchangeRules.MergeDeliveredRecords(
                    _deliveredUniqueIds, after.Keys, newly);
                _deliveredUniqueIds.Clear();
                foreach (int id in merged) _deliveredUniqueIds.Add(id);
                PersistDelivered();
                DebugLog.Log(
                    "Exchange delivery recorded: " + newly.Count + " new/stacked item(s); " +
                    _deliveredUniqueIds.Count + " delivered item(s) tracked in trash.");
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not record exchange delivery for trash highlight. " + exception.Message);
            }
        }

        private static bool TrashStillHasDeliveredReward()
        {
            if (_deliveredUniqueIds.Count == 0) return false;
            if (!TryGetTrashItems(out List<GameItem> items)) return false;
            var ids = new List<int>();
            foreach (GameItem item in items)
                if (item != null) ids.Add(item.GetUniqueID());
            return UndergroundExchangeRules.TrashStillHasDelivered(ids, _deliveredUniqueIds);
        }

        private static void PersistDelivered()
        {
            try
            {
                if (!PlayerStore.HasInstance) return;
                ModHelper.SetModData(
                    FeatureSettings.ModId,
                    DeliveredDataKey,
                    UndergroundExchangeRules.SerializeUniqueIds(_deliveredUniqueIds));
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not save delivered exchange items; highlight may be lost after reload. " +
                    exception.Message);
            }
        }

        internal static void ReloadDeliveredFromSave()
        {
            _deliveredUniqueIds.Clear();
            _trashBeforeTransfer = null;
            try
            {
                if (!PlayerStore.HasInstance) return;
                string raw = ModHelper.GetModData(FeatureSettings.ModId, DeliveredDataKey, "") ?? "";
                foreach (int id in UndergroundExchangeRules.ParseUniqueIds(raw))
                    _deliveredUniqueIds.Add(id);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not load delivered exchange items. " + exception.Message);
            }
        }

        private static void HandleNewGameStarted(string scenarioId)
        {
            _deliveredUniqueIds.Clear();
            _trashBeforeTransfer = null;
            _acknowledgedThisMorning = false;
            _highlightPending = false;
        }

        internal static void RunUnlimitedHandleExchange(ExchangeManager manager)
        {
            Debug.Log("HandlingExchange (NextOpeningVisitors unlimited)");
            int num = 0;
            var list = new List<ExchangeBarter>();
            if (manager.activeBarter != null)
                list.AddRange(manager.activeBarter);
            if (manager.promotionalBarter != null && manager.activePromotionalBarterIds != null)
            {
                foreach (ExchangeBarter item in manager.promotionalBarter)
                {
                    if (item != null && manager.activePromotionalBarterIds.Contains(item.identifier))
                        list.Add(item);
                }
            }

            list.Sort((x, y) => y.priority.CompareTo(x.priority));
            foreach (ExchangeBarter barter in list)
            {
                if (barter == null) continue;
                int guard = 0;
                int acceptedHere = 0;
                while (guard < UndergroundExchangeRules.MaxAcceptsPerBarter)
                {
                    guard++;
                    // 0.46D 之后 Accept 在 currentBarterCounter <= 0 时直接失败，
                    // 但 IsRequiredItemPresent 不看次数，所以不能再用它当循环条件。
                    if (barter.currentBarterCounter <= 0)
                        barter.currentBarterCounter = 1;
                    if (!barter.TryAccept(true))
                        break;
                    acceptedHere++;
                    num++;
                    try
                    {
                        StoreReputation.GetBMFaction().ModProgressReputation(75);
                    }
                    catch (Exception exception)
                    {
                        NextOpeningVisitorsMod.Log?.Warning(
                            "Exchange accepted but BM reputation could not be updated. " +
                            exception.Message);
                    }
                }
                DebugLog.Log(
                    "Underground exchange barter " + barter.identifier +
                    " accepted=" + acceptedHere +
                    " counter=" + barter.currentBarterCounter);
            }

            Debug.Log(num + " barter(s) accepted");
        }
    }

    [HarmonyPatch(typeof(ExchangeManager), nameof(ExchangeManager.HandleExchange))]
    internal static class UndergroundExchangeHandleExchangePatch
    {
        private static bool Prefix(ExchangeManager __instance)
        {
            try
            {
                if (!UndergroundExchangeAdapter.IsFeatureEnabled() ||
                    !UndergroundExchangeRules.ShouldBypassDailyBarterLimit(true))
                    return true;

                UndergroundExchangeAdapter.RunUnlimitedHandleExchange(__instance);
                return false;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Unlimited exchange failed; falling back to vanilla HandleExchange. " +
                    exception.Message);
                return true;
            }
        }
    }

    [HarmonyPatch(typeof(ExchangeManager), nameof(ExchangeManager.TransferBuffer))]
    internal static class UndergroundExchangeTransferBufferPatch
    {
        private static void Prefix()
        {
            UndergroundExchangeAdapter.CaptureTrashBeforeTransfer();
        }

        private static void Postfix()
        {
            UndergroundExchangeAdapter.RecordTrashAfterTransfer();
        }
    }

    /// <summary>
    /// Draws the trash exchange reminder as a rainbow silhouette glow: a crisp line hugging the
    /// visible trashcan sprite outline (including the slanted lid and the angled lower-right side)
    /// plus a soft outer halo. The mask is generated at runtime from the sprite's alpha; no
    /// vanilla texture is shipped. The glow node sits directly behind the sprite node
    /// (`background` under `rotator`), so the trash art itself is not tinted.
    /// </summary>
    internal sealed class TrashExchangeHighlightHost : MonoBehaviour
    {
        private const float RainbowSaturation = 0.72f;
        private const float RainbowValue = 1f;
        private const string GlowNodeName = "NextOpeningVisitors.TrashExchangeSilhouetteGlow";

        private TreeNodeRender? _glowNode;
        private Texture2D? _maskTexture;
        private Sprite? _maskSprite;
        private Sprite? _sourceSprite;
        private string _maskInfo = "mask not built";
        private bool _maskFailed;
        private string? _lastVisualState;

        private void Update()
        {
            try { UndergroundExchangeAdapter.Tick(); }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Trash exchange highlight tick failed. " + exception.Message);
            }
        }

        internal void ShowFrame(GameItemElement element)
        {
            if (element == null || element.middle == null)
            {
                HideFrame(element == null ? "trashcan element missing" : "trashcan middle node missing");
                return;
            }

            TreeNodeRender? rotator = element.rotator;
            TreeNodeRender? background = element.background;
            if (rotator == null || rotator.rectTransform == null ||
                background == null || background.rectTransform == null || background.image == null)
            {
                HideFrame("trashcan sprite node missing");
                return;
            }

            Sprite? sprite = background.image.sprite;
            if (sprite == null || sprite.texture == null)
            {
                HideFrame("trashcan sprite missing");
                return;
            }

            if (_maskFailed && ReferenceEquals(sprite, _sourceSprite))
            {
                HideGlowNode();
                return;
            }

            if (_maskSprite == null || !ReferenceEquals(sprite, _sourceSprite))
            {
                _sourceSprite = sprite;
                _maskFailed = false;
                if (!TryBuildMask(sprite, out string failure))
                {
                    _maskFailed = true;
                    HideGlowNode();
                    LogVisualState("hidden: silhouette mask failed (" + failure + ")");
                    return;
                }
            }

            if (!EnsureGlowNode(rotator))
            {
                LogVisualState("hidden: glow node could not be created");
                return;
            }

            TreeNodeRender glow = _glowNode!;
            AlignToSpriteNode(glow.rectTransform, background.rectTransform);
            PlaceBehindSpriteNode(glow.rectTransform, background.rectTransform);

            if (glow.image.sprite != _maskSprite)
                glow.image.sprite = _maskSprite;
            glow.image.color = RainbowColor(Time.unscaledTime);
            glow.image.enabled = true;
            if (!glow.gameObject.activeSelf)
                glow.gameObject.SetActive(true);

            LogVisualState(DescribeShown(rotator, background, sprite));
        }

        internal void HideFrame(string reason)
        {
            bool wasShown = HideGlowNode();

            // Log only a visible -> hidden transition, never the idle "not pending" state.
            if (wasShown || (_lastVisualState != null && _lastVisualState.StartsWith("shown", StringComparison.Ordinal)))
                LogVisualState("hidden: " + reason);
        }

        private bool HideGlowNode()
        {
            TreeNodeRender? glow = _glowNode;
            if (glow == null || glow.image == null) return false;
            bool wasShown = glow.image.enabled;
            glow.image.enabled = false;
            return wasShown;
        }

        private static Color RainbowColor(float timeSeconds)
        {
            Color color = Color.HSVToRGB(
                TrashSilhouetteOutlineRules.RainbowHue(timeSeconds), RainbowSaturation, RainbowValue);
            color.a = 1f;
            return color;
        }

        private bool TryBuildMask(Sprite sprite, out string failure)
        {
            failure = "";
            ReleaseMask();
            try
            {
                Rect rect = sprite.rect;
                int width = Mathf.RoundToInt(rect.width);
                int height = Mathf.RoundToInt(rect.height);
                if (width <= 0 || height <= 0)
                {
                    failure = "empty sprite rect";
                    return false;
                }

                if (!TryReadSpriteAlpha(sprite, width, height, out byte[] alpha, out string readSource, out failure))
                    return false;

                var rgba = new byte[width * height * 4];
                TrashSilhouetteOutlineRules.OutlineStats stats =
                    TrashSilhouetteOutlineRules.BuildOutlineMask(width, height, alpha, rgba);
                if (stats.LinePixels == 0)
                {
                    failure = "sprite has no silhouette outline (opaque=" + stats.OpaquePixels + ")";
                    return false;
                }

                var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
                {
                    name = "NextOpeningVisitors.TrashSilhouetteGlowMask",
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp,
                    hideFlags = HideFlags.HideAndDontSave
                };
                var colors = new Color32[width * height];
                for (int i = 0; i < colors.Length; i++)
                {
                    int o = i * 4;
                    colors[i] = new Color32(rgba[o], rgba[o + 1], rgba[o + 2], rgba[o + 3]);
                }
                texture.SetPixels32(colors);
                texture.Apply(false, true);

                // Same rect size, pivot and pixels-per-unit as the trash sprite, so the mask
                // maps 1:1 onto the sprite when both nodes share a RectTransform.
                // Sprite.pivot is normalized (trashcan sprites report 0.5, 0.5).
                Vector2 pivot = sprite.pivot;
                Sprite maskSprite = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, width, height),
                    pivot,
                    sprite.pixelsPerUnit,
                    0,
                    SpriteMeshType.FullRect);
                maskSprite.name = "NextOpeningVisitors.TrashSilhouetteGlowMask";
                maskSprite.hideFlags = HideFlags.HideAndDontSave;

                _maskTexture = texture;
                _maskSprite = maskSprite;
                _maskInfo = "sprite=" + sprite.name +
                    ", rect=" + width + "x" + height +
                    ", alpha=" + readSource +
                    ", opaque=" + stats.OpaquePixels +
                    ", line=" + stats.LinePixels +
                    ", glow=" + stats.GlowPixels;
                return true;
            }
            catch (Exception exception)
            {
                failure = exception.GetType().Name + ": " + exception.Message;
                ReleaseMask();
                return false;
            }
        }

        /// <summary>
        /// Reads the alpha of the sprite's area in its texture, laid out like <c>sprite.rect</c>
        /// (trimmed atlas padding stays transparent). Uses GetPixels32 when the texture is
        /// readable, otherwise blits the texture through a RenderTexture.
        /// </summary>
        private static bool TryReadSpriteAlpha(
            Sprite sprite, int width, int height, out byte[] alpha, out string readSource, out string failure)
        {
            alpha = new byte[width * height];
            readSource = "";
            failure = "";
            Texture2D source = sprite.texture;
            Color32[]? pixels = null;
            int pixelsWidth = source.width;
            int pixelsHeight = source.height;

            if (source.isReadable)
            {
                try
                {
                    pixels = source.GetPixels32();
                    readSource = "readable";
                }
                catch (Exception)
                {
                    pixels = null;
                }
            }

            if (pixels == null)
            {
                RenderTexture? rt = null;
                RenderTexture previous = RenderTexture.active;
                Texture2D? copy = null;
                try
                {
                    rt = RenderTexture.GetTemporary(
                        source.width, source.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
                    Graphics.Blit(source, rt);
                    RenderTexture.active = rt;
                    copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
                    copy.ReadPixels(new Rect(0f, 0f, source.width, source.height), 0, 0, false);
                    copy.Apply(false, false);
                    pixels = copy.GetPixels32();
                    readSource = "rendertexture";
                }
                catch (Exception exception)
                {
                    failure = "could not read sprite texture (" + exception.GetType().Name + ": " + exception.Message + ")";
                    return false;
                }
                finally
                {
                    RenderTexture.active = previous;
                    if (rt != null) RenderTexture.ReleaseTemporary(rt);
                    if (copy != null) UnityEngine.Object.Destroy(copy);
                }
            }

            if (pixels == null || pixels.Length < pixelsWidth * pixelsHeight)
            {
                failure = "sprite texture pixels unavailable";
                return false;
            }

            Rect textureRect = sprite.textureRect;
            int texX = Mathf.RoundToInt(textureRect.x);
            int texY = Mathf.RoundToInt(textureRect.y);
            Vector2 offset = sprite.textureRectOffset;
            int offX = Mathf.RoundToInt(offset.x);
            int offY = Mathf.RoundToInt(offset.y);
            int copyWidth = Mathf.Min(Mathf.RoundToInt(textureRect.width), width - offX);
            int copyHeight = Mathf.Min(Mathf.RoundToInt(textureRect.height), height - offY);

            for (int y = 0; y < copyHeight; y++)
            {
                int sy = texY + y;
                int dy = offY + y;
                if (sy < 0 || sy >= pixelsHeight || dy < 0 || dy >= height) continue;
                for (int x = 0; x < copyWidth; x++)
                {
                    int sx = texX + x;
                    int dx = offX + x;
                    if (sx < 0 || sx >= pixelsWidth || dx < 0 || dx >= width) continue;
                    alpha[dy * width + dx] = pixels[sy * pixelsWidth + sx].a;
                }
            }

            return true;
        }

        private bool EnsureGlowNode(TreeNodeRender rotator)
        {
            TreeNodeRender? glow = _glowNode;
            if (glow != null && (glow.rectTransform == null || glow.image == null))
                glow = null;

            if (glow == null)
            {
                glow = TreeNodeRender.Instantiate().SetParent(rotator);
                if (glow == null || glow.rectTransform == null || glow.image == null) return false;
                glow.gameObject.name = GlowNodeName;
                glow.image.raycastTarget = false;
                glow.image.enabled = false;
                _glowNode = glow;
            }
            else if (glow.rectTransform.parent != rotator.rectTransform)
            {
                glow.SetParent(rotator);
            }

            return true;
        }

        /// <summary>Copies the sprite node's RectTransform so the mask stays registered to the art.</summary>
        private static void AlignToSpriteNode(RectTransform glow, RectTransform spriteNode)
        {
            glow.anchorMin = spriteNode.anchorMin;
            glow.anchorMax = spriteNode.anchorMax;
            glow.pivot = spriteNode.pivot;
            glow.sizeDelta = spriteNode.sizeDelta;
            glow.anchoredPosition = spriteNode.anchoredPosition;
            glow.localScale = spriteNode.localScale;
            glow.localRotation = spriteNode.localRotation;
        }

        /// <summary>Keeps the glow directly before the sprite node among its siblings (drawn behind it).</summary>
        private static void PlaceBehindSpriteNode(RectTransform glow, RectTransform spriteNode)
        {
            if (glow.parent != spriteNode.parent) return;
            int glowIndex = glow.GetSiblingIndex();
            int spriteIndex = spriteNode.GetSiblingIndex();
            if (glowIndex == spriteIndex - 1) return;
            if (glowIndex < spriteIndex)
                glow.SetSiblingIndex(spriteIndex - 1);
            else
                glow.SetSiblingIndex(spriteIndex);
        }

        private string DescribeShown(TreeNodeRender rotator, TreeNodeRender background, Sprite sprite)
        {
            string behind = "unknown";
            string rotatorState = "unknown";
            try
            {
                TreeNodeRender? glow = _glowNode;
                if (glow != null && glow.rectTransform != null)
                {
                    behind = glow.rectTransform.parent == background.rectTransform.parent &&
                        glow.rectTransform.GetSiblingIndex() < background.rectTransform.GetSiblingIndex()
                        ? "yes"
                        : "no";
                }
                rotatorState = rotator.gameObject.activeInHierarchy ? "active" : "inactive";
                RectTransform s = background.rectTransform;
                return "shown: silhouette glow, " + _maskInfo +
                    ", spriteNodeSize=" + Format(s.rect.width) + "x" + Format(s.rect.height) +
                    ", behindSprite=" + behind +
                    ", rotator=" + rotatorState +
                    ", cycle=" + Format(TrashSilhouetteOutlineRules.RainbowCycleSeconds) + "s";
            }
            catch (Exception)
            {
                return "shown: silhouette glow, " + _maskInfo + ", sprite=" + sprite.name;
            }
        }

        private static string Format(float value)
        {
            return value.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        }

        private void LogVisualState(string state)
        {
            if (string.Equals(_lastVisualState, state, StringComparison.Ordinal)) return;
            _lastVisualState = state;
            DebugLog.Log("Trash exchange highlight " + state + ".");
        }

        private void ReleaseMask()
        {
            if (_maskSprite != null)
            {
                UnityEngine.Object.Destroy(_maskSprite);
                _maskSprite = null;
            }
            if (_maskTexture != null)
            {
                UnityEngine.Object.Destroy(_maskTexture);
                _maskTexture = null;
            }
        }

        private void OnDestroy()
        {
            if (_glowNode != null)
            {
                UnityEngine.Object.Destroy(_glowNode.gameObject);
                _glowNode = null;
            }
            ReleaseMask();
        }
    }
}
