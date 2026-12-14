using System;
using System.Collections.Generic;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Runtime layout fix for the 《化学入门指南》 pages (user report t269u: on page 4 「芬太片资料」 the
    /// second added 「准备」 line was covered by the orange 「反应」 header bar).
    /// Scene data (level1, BookChemistry): the 「准备」 text box bottom (21.2) is already 8 units below the
    /// top of the 「反应」 divider (29.2); the 「反应」 section is a later sibling of the 「准备」 section, so its
    /// opaque divider sprite is drawn on top of any 「准备」 text that reaches it. No mask clips either.
    /// Fix: measure the rendered text with TMP, and if it reaches the covering element, move the lower
    /// sibling elements (divider, body, warning, packaging) down by the overlap plus a small gap, limited
    /// by the free space above the page bottom. The 「准备」 text box is not enlarged: it has TMP auto-sizing,
    /// so a taller box would let the font grow and push the text down again. Wording is not changed.
    /// Always on with the text supplement (no gear toggle, t268u). Original positions are restored when the
    /// mod is disabled.
    /// </summary>
    internal static class ChemistryGuideLayoutAdapter
    {
        private const int ChemistryBookIndex = 3;

        private sealed class PageSpec
        {
            internal string Label = string.Empty;
            internal int PageIndex;
            /// <summary>Child index (on the page) of the section that holds the supplemented text.</summary>
            internal int SourceSectionIndex;
            /// <summary>Child index (inside the source section) of the supplemented text.</summary>
            internal int SourceTextIndex;
            /// <summary>Child index (on the page) of the element/section that covers the text.</summary>
            internal int CoverIndex;
            /// <summary>Child index inside the cover section of the covering bar; -1 when the cover is the page child itself.</summary>
            internal int CoverChildIndex;
            /// <summary>Page child indices moved down together with the cover.</summary>
            internal int[] MoveIndices = Array.Empty<int>();
        }

        // Sibling order verified from level1:
        // Page2: 3 Section2 (step 2, child 1 = body) | 4 note | 5 Section2 (1) (step 3, child 0 = divider) | 6 Section2 (2)
        // Page3: 5 Section2 (1) (step 3, child 1 = body) | 6 Section2 (2) (step 4, child 0 = divider)
        // Page4: 4 Section2 (准备, child 1 = body) | 5 Section2 (1) (反应, child 0 = divider) | 6 warning | 7 Section2 (2) (成型封装)
        private static readonly PageSpec[] Pages =
        {
            new PageSpec { Label = "page4 Fanta preparation", PageIndex = 3, SourceSectionIndex = 4, SourceTextIndex = 1, CoverIndex = 5, CoverChildIndex = 0, MoveIndices = new[] { 5, 6, 7 } },
            new PageSpec { Label = "page2 Dream Dust step 2", PageIndex = 1, SourceSectionIndex = 3, SourceTextIndex = 1, CoverIndex = 4, CoverChildIndex = -1, MoveIndices = new[] { 4, 5, 6 } },
            new PageSpec { Label = "page3 Caffeine step 3", PageIndex = 2, SourceSectionIndex = 5, SourceTextIndex = 1, CoverIndex = 6, CoverChildIndex = 0, MoveIndices = new[] { 6 } },
        };

        private sealed class RectState
        {
            internal RectTransform Rect = null!;
            internal Vector2 AnchoredPosition;
            internal Vector2 SizeDelta;
        }

        private static readonly Dictionary<RectTransform, RectState> Originals = new Dictionary<RectTransform, RectState>();
        private static readonly Dictionary<string, string> LastLog = new Dictionary<string, string>(StringComparer.Ordinal);
        private static string? _lastLocale;
        private static int _pendingChecks;

        [HarmonyPatch(typeof(MultiPageUIManager), "ShowPage")]
        private static class ShowPagePatch
        {
            private static void Postfix(MultiPageUIManager __instance)
            {
                try
                {
                    _pendingChecks = 3;
                    Transform? book = GetChemistryBook(__instance);
                    if (book == null) return;
                    EnsureHost();
                    ApplyAll(book, "show page");
                }
                catch (Exception exception)
                {
                    LogChange("error", "Chemistry guide layout adjustment failed; vanilla layout kept. " + exception.Message);
                }
            }
        }

        private static Transform? GetChemistryBook(MultiPageUIManager? manager)
        {
            if (manager == null || manager.books == null || manager.books.Count <= ChemistryBookIndex) return null;
            GameObject book = manager.books[ChemistryBookIndex];
            if (book == null || book.name != "BookChemistry") return null;
            return book.transform;
        }

        private static void CheckLocaleChange()
        {
            string? current;
            try
            {
                // LocHelper lives in Assembly-CSharp. Do not reference Unity.Localization:
                // the official scan refuses a DLL that lists that assembly.
                current = LocHelper.GetCurrentLocaleCode();
            }
            catch (Exception)
            {
                return;
            }
            if (_lastLocale == null)
            {
                _lastLocale = current;
                return;
            }
            if (!string.Equals(_lastLocale, current, StringComparison.Ordinal))
            {
                _lastLocale = current;
                // Re-check over a few frames: the localized text may be applied after the locale changes.
                _pendingChecks = 3;
            }
        }

        private static void EnsureHost()
        {
            if (ChemistryGuideLayoutHost.Instance != null) return;
            GameObject host = new GameObject("NextOpening_ChemistryGuideLayout");
            UnityEngine.Object.DontDestroyOnLoad(host);
            host.AddComponent<ChemistryGuideLayoutHost>();
        }

        internal static void Tick()
        {
            CheckLocaleChange();
            if (_pendingChecks <= 0) return;
            _pendingChecks--;
            try
            {
                Transform? book = GetChemistryBook(MultiPageUIManager.Instance);
                if (book == null) return;
                ApplyAll(book, "locale changed");
            }
            catch (Exception exception)
            {
                LogChange("error", "Chemistry guide layout adjustment failed; vanilla layout kept. " + exception.Message);
            }
        }

        internal static void RestoreAll()
        {
            foreach (RectState state in Originals.Values)
            {
                if (state.Rect == null) continue;
                state.Rect.anchoredPosition = state.AnchoredPosition;
                state.Rect.sizeDelta = state.SizeDelta;
            }
            Originals.Clear();
            LastLog.Clear();
        }

        private static void ApplyAll(Transform book, string reason)
        {
            // Text first so layout measures the supplemented TMP content (t288u: TMP write, not Localization patch).
            ChemistryGuideTextAdapter.ApplyToBook(book);

            foreach (PageSpec spec in Pages)
            {
                if (spec.PageIndex >= book.childCount) continue;
                RectTransform? page = book.GetChild(spec.PageIndex) as RectTransform;
                if (page == null) continue;
                ApplyPage(page, spec, reason);
            }
        }

        private static RectState Remember(RectTransform rect)
        {
            if (!Originals.TryGetValue(rect, out RectState? state) || state == null)
            {
                state = new RectState { Rect = rect, AnchoredPosition = rect.anchoredPosition, SizeDelta = rect.sizeDelta };
                Originals[rect] = state;
            }
            return state;
        }

        private static void Restore(RectTransform rect)
        {
            if (Originals.TryGetValue(rect, out RectState? state) && state != null)
            {
                rect.anchoredPosition = state.AnchoredPosition;
                rect.sizeDelta = state.SizeDelta;
            }
        }

        private static void ApplyPage(RectTransform page, PageSpec spec, string reason)
        {
            if (spec.SourceSectionIndex >= page.childCount || spec.CoverIndex >= page.childCount) return;
            Transform sourceSection = page.GetChild(spec.SourceSectionIndex);
            if (spec.SourceTextIndex >= sourceSection.childCount) return;
            TMP_Text? source = sourceSection.GetChild(spec.SourceTextIndex).GetComponent<TMP_Text>();
            if (source == null) return;

            Transform coverParent = page.GetChild(spec.CoverIndex);
            Transform coverTransform = coverParent;
            if (spec.CoverChildIndex >= 0)
            {
                if (spec.CoverChildIndex >= coverParent.childCount) return;
                coverTransform = coverParent.GetChild(spec.CoverChildIndex);
            }
            RectTransform? cover = coverTransform as RectTransform;
            if (cover == null) return;

            List<RectTransform> movers = new List<RectTransform>();
            foreach (int index in spec.MoveIndices)
            {
                if (index < page.childCount && page.GetChild(index) is RectTransform rt) movers.Add(rt);
            }
            if (movers.Count == 0) return;

            // Always start from the vanilla positions so repeated calls do not stack shifts.
            foreach (RectTransform mover in movers) { Remember(mover); Restore(mover); }

            source.ForceMeshUpdate();
            Bounds bounds = source.textBounds;
            if (bounds.size.y <= 0f) return;
            float textBottom = ToPageY(page, source.rectTransform, bounds.min.y);
            float coverTop = ToPageY(page, cover, cover.rect.yMax);

            float lowest = float.PositiveInfinity;
            foreach (RectTransform mover in movers)
            {
                lowest = Mathf.Min(lowest, LowestVisibleBottom(page, mover));
            }
            if (float.IsPositiveInfinity(lowest))
            {
                // Nothing visible below: fall back to the moved elements' own rect bottoms.
                foreach (RectTransform mover in movers) lowest = Mathf.Min(lowest, ToPageY(page, mover, mover.rect.yMin));
            }
            float pageBottom = page.rect.yMin;

            GuideLayoutPlan plan = ChemistryGuideLayoutRules.Plan(textBottom, coverTop, lowest, pageBottom);
            if (plan.Shift > 0f)
            {
                foreach (RectTransform mover in movers)
                {
                    MoveDown(mover, page, plan.Shift);
                }
            }

            string message = "Chemistry guide layout " + spec.Label +
                ": textBottom=" + textBottom.ToString("0.0") +
                " coverTop=" + coverTop.ToString("0.0") +
                " lowestMoved=" + lowest.ToString("0.0") +
                " pageBottom=" + pageBottom.ToString("0.0") +
                " needed=" + plan.Needed.ToString("0.0") +
                " available=" + plan.Available.ToString("0.0") +
                " shift=" + plan.Shift.ToString("0.0") +
                (plan.Limited ? " (limited by page bottom)" : "") +
                " fontSize=" + source.fontSize.ToString("0.0") +
                " reason=" + reason;
            LogChange(spec.Label, message);
        }

        private static float ToPageY(RectTransform page, RectTransform rect, float localY)
        {
            Vector3 world = rect.TransformPoint(new Vector3(0f, localY, 0f));
            return page.InverseTransformPoint(world).y;
        }

        private static float LowestVisibleBottom(RectTransform page, RectTransform root)
        {
            float lowest = float.PositiveInfinity;
            CollectLowest(page, root, ref lowest);
            return lowest;
        }

        private static void CollectLowest(RectTransform page, Transform node, ref float lowest)
        {
            if (!node.gameObject.activeSelf) return;
            if (node is RectTransform rt && node.GetComponent<UnityEngine.UI.Graphic>() != null)
            {
                float bottom = ToPageY(page, rt, rt.rect.yMin);
                TMP_Text? tmp = node.GetComponent<TMP_Text>();
                if (tmp != null)
                {
                    tmp.ForceMeshUpdate();
                    Bounds b = tmp.textBounds;
                    // Rendered glyphs (which may overflow the box) decide the painted bottom.
                    if (b.size.y > 0f) bottom = ToPageY(page, rt, b.min.y);
                }
                if (bottom < lowest) lowest = bottom;
            }
            for (int i = 0; i < node.childCount; i++)
            {
                CollectLowest(page, node.GetChild(i), ref lowest);
            }
        }

        private static void MoveDown(RectTransform rect, RectTransform page, float shift)
        {
            // The moved elements are direct children of the page (anchors/pivot centered, scale 1),
            // so a page-space downward shift maps directly to anchoredPosition.y.
            Transform? parent = rect.parent;
            float localShift = shift;
            if (parent != null && parent != page)
            {
                Vector3 downParent = parent.InverseTransformVector(page.TransformVector(new Vector3(0f, -shift, 0f)));
                rect.anchoredPosition += new Vector2(0f, downParent.y);
                return;
            }
            Vector2 pos = rect.anchoredPosition;
            pos.y -= localShift;
            rect.anchoredPosition = pos;
        }

        private static void LogChange(string id, string message)
        {
            if (LastLog.TryGetValue(id, out string? previous) && previous == message) return;
            LastLog[id] = message;
            DebugLog.Log(message);
        }
    }

    internal sealed class ChemistryGuideLayoutHost : MonoBehaviour
    {
        internal static ChemistryGuideLayoutHost? Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private void LateUpdate()
        {
            ChemistryGuideLayoutAdapter.Tick();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
