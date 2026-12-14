using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Runtime-only supplement for the 《化学入门指南》/ "Chemistry 101 Guide" book pages.
    /// Writes the confirmed extra lines directly onto the four BookChemistry TMP texts after the
    /// page is shown. Game files are not modified. Always on while the mod is enabled
    /// (user decision t268u: no gear toggle).
    ///
    /// Called from <see cref="ChemistryGuideLayoutAdapter"/> before layout measurement, on the
    /// same <c>MultiPageUIManager.ShowPage</c> / locale-tick path. Does not patch
    /// Unity.Localization: hanging a Harmony target on LocalizedStringDatabase was reported as
    /// Pending reflection-external and triggered the workshop enable permission prompt (t288u).
    /// Scene child indices match the layout adapter (level1 BookChemistry).
    /// </summary>
    internal static class ChemistryGuideTextAdapter
    {
        private static readonly HashSet<string> LoggedOnce = new HashSet<string>(StringComparer.Ordinal);

        private sealed class Target
        {
            internal string Key = string.Empty;
            internal int PageIndex;
            internal int SectionIndex;
            internal int TextIndex;
        }

        // Sibling order verified from level1 BookChemistry (same indices as ChemistryGuideLayoutAdapter):
        // Page2: section 3 / text 1 = dream dust step 2 body
        // Page3: section 5 / text 1 = caffeine step 3 body
        // Page4: section 4 / text 1 = Fanta preparation; section 5 / text 1 = Fanta reaction (child 0 = divider)
        private static readonly Target[] Targets =
        {
            new Target
            {
                Key = ChemistryGuideTextRules.DreamDustExtractionKey,
                PageIndex = 1,
                SectionIndex = 3,
                TextIndex = 1
            },
            new Target
            {
                Key = ChemistryGuideTextRules.CaffeineEvaporationKey,
                PageIndex = 2,
                SectionIndex = 5,
                TextIndex = 1
            },
            new Target
            {
                Key = ChemistryGuideTextRules.PhantaPreparationKey,
                PageIndex = 3,
                SectionIndex = 4,
                TextIndex = 1
            },
            new Target
            {
                Key = ChemistryGuideTextRules.PhantaReactionKey,
                PageIndex = 3,
                SectionIndex = 5,
                TextIndex = 1
            },
        };

        /// <summary>
        /// Supplements the four guide paragraphs on <paramref name="book"/> when present.
        /// Safe to call repeatedly; already-supplemented text is left unchanged.
        /// </summary>
        internal static void ApplyToBook(Transform? book)
        {
            if (book == null) return;

            string? locale = null;
            try { locale = LocHelper.GetCurrentLocaleCode(); }
            catch (Exception) { locale = null; }

            foreach (Target target in Targets)
            {
                try
                {
                    ApplyOne(book, target, locale);
                }
                catch (Exception exception)
                {
                    // Never break the book UI; vanilla text is shown.
                    LogOnce(
                        "error|" + target.Key,
                        "Chemistry guide text supplement failed; vanilla text kept. key=" +
                        target.Key + " " + exception.Message);
                }
            }
        }

        private static void ApplyOne(Transform book, Target target, string? locale)
        {
            if (target.PageIndex >= book.childCount) return;
            Transform page = book.GetChild(target.PageIndex);
            if (target.SectionIndex >= page.childCount) return;
            Transform section = page.GetChild(target.SectionIndex);
            if (target.TextIndex >= section.childCount) return;

            TMP_Text? tmp = section.GetChild(target.TextIndex).GetComponent<TMP_Text>();
            if (tmp == null) return;

            GuideTextStatus status = ChemistryGuideTextRules.TryApply(
                target.Key, locale, tmp.text, out string updated, out string usedLocale);

            switch (status)
            {
                case GuideTextStatus.Applied:
                    tmp.text = updated;
                    tmp.ForceMeshUpdate();
                    LogOnce(
                        "applied|" + target.Key + "|" + locale,
                        "Chemistry guide text supplemented: key=" + target.Key +
                        " locale=" + (locale ?? "") +
                        " additionsLanguage=" + usedLocale +
                        " (TMP write after ShowPage, always on, no toggle)");
                    break;
                case GuideTextStatus.AlreadyPresent:
                    LogOnce(
                        "present|" + target.Key + "|" + locale,
                        "Chemistry guide text already supplemented: key=" + target.Key +
                        " locale=" + (locale ?? ""));
                    break;
                case GuideTextStatus.LayoutMismatch:
                    LogOnce(
                        "mismatch|" + target.Key + "|" + locale,
                        "Chemistry guide text NOT changed, unexpected vanilla layout: key=" +
                        target.Key + " locale=" + (locale ?? "") + " text=" + Escape(tmp.text));
                    break;
            }
        }

        private static void LogOnce(string id, string message)
        {
            if (!LoggedOnce.Add(id)) return;
            DebugLog.Log(message);
        }

        private static string Escape(string? text)
        {
            if (text == null) return "<null>";
            return text.Replace("\r", "\\r").Replace("\n", "\\n");
        }
    }
}
