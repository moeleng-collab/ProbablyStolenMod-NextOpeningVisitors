using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    /// <summary>Outcome of trying to add the confirmed guide lines to one localized string.</summary>
    internal enum GuideTextStatus
    {
        /// <summary>The key is not one of the four guide paragraphs.</summary>
        NotTarget,
        /// <summary>The lines were inserted.</summary>
        Applied,
        /// <summary>The lines were already present (no change).</summary>
        AlreadyPresent,
        /// <summary>The paragraph does not have the expected vanilla layout; left unchanged.</summary>
        LayoutMismatch
    }

    /// <summary>
    /// Pure text rules for the 《化学入门指南》/ "Chemistry 101 Guide" supplement.
    /// Only inserts the user-confirmed lines (t266u/t267u); every original character is kept as-is.
    /// The feature has no gear toggle (user decision t268u): it is always on while the mod is enabled.
    /// </summary>
    internal static class ChemistryGuideTextRules
    {
        internal const string DreamDustExtractionKey = "book_chem_p2_s2_body";
        internal const string CaffeineEvaporationKey = "book_chem_p3_s3_body";
        internal const string PhantaPreparationKey = "book_chem_p4_s2_body";
        internal const string PhantaReactionKey = "book_chem_p4_s3_body";

        private enum Placement
        {
            AfterLine,
            AppendEnd
        }

        private sealed class Spec
        {
            internal Placement Placement;
            internal int AfterLineIndex;
            internal int ExpectedLineCount;
            internal Dictionary<string, string[]> Additions = new Dictionary<string, string[]>(StringComparer.Ordinal);
        }

        private static readonly Dictionary<string, Spec> Specs = BuildSpecs();

        internal static bool IsTargetKey(string? key)
        {
            return key != null && Specs.ContainsKey(key);
        }

        internal static IEnumerable<string> TargetKeys => Specs.Keys;

        /// <summary>
        /// Returns the supplemented text for <paramref name="key"/> in the language of the table that
        /// supplied <paramref name="original"/>. Unknown languages fall back to the English additions.
        /// </summary>
        internal static GuideTextStatus TryApply(string? key, string? localeCode, string? original, out string result, out string usedLocale)
        {
            result = original ?? string.Empty;
            usedLocale = string.Empty;
            if (key == null || !Specs.TryGetValue(key, out Spec? spec) || spec == null) return GuideTextStatus.NotTarget;
            if (string.IsNullOrEmpty(original)) return GuideTextStatus.LayoutMismatch;

            usedLocale = NormalizeLocale(localeCode);
            if (!spec.Additions.TryGetValue(usedLocale, out string[]? additions) || additions == null)
            {
                usedLocale = "en";
                additions = spec.Additions["en"];
            }

            string text = original!;
            if (ContainsAll(text, additions)) return GuideTextStatus.AlreadyPresent;

            string newline = text.Contains("\r\n") ? "\r\n" : "\n";
            string[] lines = text.Split(new[] { newline }, StringSplitOptions.None);
            if (lines.Length != spec.ExpectedLineCount) return GuideTextStatus.LayoutMismatch;

            var output = new List<string>(lines.Length + additions.Length);
            if (spec.Placement == Placement.AfterLine)
            {
                for (int i = 0; i < lines.Length; i++)
                {
                    output.Add(lines[i]);
                    if (i == spec.AfterLineIndex) output.AddRange(additions);
                }
            }
            else
            {
                output.AddRange(lines);
                output.AddRange(additions);
            }
            result = string.Join(newline, output);
            return GuideTextStatus.Applied;
        }

        /// <summary>Maps a Unity locale code (zh, zh-Hans, pt-BR ...) to one of the supported addition sets.</summary>
        internal static string NormalizeLocale(string? localeCode)
        {
            return ModLocalization.NormalizeLocale(localeCode);
        }

        private static bool ContainsAll(string text, string[] additions)
        {
            foreach (string line in additions)
            {
                if (text.IndexOf(line, StringComparison.Ordinal) < 0) return false;
            }
            return additions.Length > 0;
        }

        private static Dictionary<string, Spec> BuildSpecs()
        {
            var specs = new Dictionary<string, Spec>(StringComparer.Ordinal);

            // 梦尘 第2步：萃取 — insert after the solvent line (index 2), before the heating line.
            // The confirmed Chinese line has no leading "- "; other languages follow that.
            var dream = new Spec { Placement = Placement.AfterLine, AfterLineIndex = 2, ExpectedLineCount = 4 };
            dream.Additions["zh"] = new[] { "酒精量至少是梦帽菇糊的5倍时，萃取产率最高。" };
            dream.Additions["en"] = new[] { "When the amount of Alcohol is at least 5 times the Dream Cap Mush, the extraction yield is highest." };
            dream.Additions["fr"] = new[] { "Lorsque la quantité d'alcool est au moins 5 fois celle de la bouillie onirique, le rendement d'extraction est maximal." };
            dream.Additions["de"] = new[] { "Beträgt die Alkoholmenge mindestens das 5-Fache des Traumkappenbreis, ist die Extraktionsausbeute am höchsten." };
            dream.Additions["ja"] = new[] { "アルコールの量がつぶしたドリームキノコの5倍以上のとき、抽出効率が最も高くなります。" };
            dream.Additions["pl"] = new[] { "Gdy ilość alkoholu wynosi co najmniej 5-krotność papki ze snówki, wydajność ekstrakcji jest najwyższa." };
            dream.Additions["ru"] = new[] { "Если объём алкоголя не меньше пятикратного объёма пасты из сонников, выход экстракции максимален." };
            dream.Additions["es"] = new[] { "Cuando la cantidad de alcohol es al menos 5 veces la de la pasta de amanita onírica, el rendimiento de extracción es máximo." };
            specs[DreamDustExtractionKey] = dream;

            // 咖啡因片 第3步：蒸发 — insert after the Kotton filter line (index 0). Step 2 stays vanilla.
            var caffeine = new Spec { Placement = Placement.AfterLine, AfterLineIndex = 0, ExpectedLineCount = 4 };
            caffeine.Additions["zh"] = new[] { "- （可选）加入脂合剂，使咖啡豆带入的油脂沉淀成不溶性碎屑，再用韧棉织物过滤去除。每1份脂合剂可沉淀8份油脂。" };
            caffeine.Additions["en"] = new[] { "- (Optional) Add Lipobond Agent to precipitate the Fat/Oil brought in by the Coffee Beans into Insoluble Debris, then remove it by filtering with Kotton Fabric. 1 part Lipobond Agent can precipitate 8 parts Fat/Oil." };
            caffeine.Additions["fr"] = new[] { "- (Facultatif) Ajoutez de l'agent lipo-agglomérant pour faire précipiter en débris insolubles la graisse/huile apportée par les grains de café, puis retirez-les en filtrant avec du koton tissé. 1 part d'agent lipo-agglomérant peut faire précipiter 8 parts de graisse/huile." };
            caffeine.Additions["de"] = new[] { "– (Optional) Fettbinder hinzugeben, damit das von den Kaffeebohnen eingebrachte Fett/Öl als unlösliche Abfälle ausfällt, und diese dann durch Kaumwollstoff herausfiltern. 1 Teil Fettbinder kann 8 Teile Fett/Öl ausfällen." };
            caffeine.Additions["ja"] = new[] { "・（任意）リポボンド剤を加え、コーヒー豆由来の脂肪分/油分を不溶性残渣として沈殿させ、コットン生地でろ過して取り除く。リポボンド剤1に対して脂肪分/油分8を沈殿させることができる。" };
            caffeine.Additions["pl"] = new[] { "– (Opcjonalne) Dodaj czynnik wiążący lipidy, aby wytrącić tłuszcz/olej wniesiony przez ziarna kawy w postaci ciał nierozpuszczalnych, a następnie odfiltruj go tkaniną z baxełny. 1 część czynnika wiążącego lipidy może wytrącić 8 części tłuszczu/oleju." };
            caffeine.Additions["ru"] = new[] { "- (необязательно) Добавьте жиросвязывающий агент, чтобы жир или масло из кофейных зёрен выпали в виде нерастворимого осадка, затем удалите его, профильтровав через коттоновую ткань. 1 часть жиросвязывающего агента может осадить 8 частей жира или масла." };
            caffeine.Additions["es"] = new[] { "— (Opcional) Añadir coagulante de grasas para que la grasa/aceite aportada por los granos de café precipite en forma de partículas insolubles y retirarla después filtrando con tela de alkotón. 1 parte de coagulante de grasas puede precipitar 8 partes de grasa/aceite." };
            specs[CaffeineEvaporationKey] = caffeine;

            // 芬太片 准备 — append at the end of the paragraph.
            var prep = new Spec { Placement = Placement.AppendEnd, AfterLineIndex = -1, ExpectedLineCount = 1 };
            prep.Additions["zh"] = new[]
            {
                "- 加入酸或碱，使稳定剂沉淀成不溶性碎屑",
                "- 用韧棉织物过滤，去除碎屑"
            };
            prep.Additions["en"] = new[]
            {
                "- Add Acid or Base to precipitate the Stabilizing Agent into Insoluble Debris",
                "- Filter with Kotton Fabric to remove the debris"
            };
            prep.Additions["fr"] = new[]
            {
                "- Ajoutez de l'acide ou de la base pour faire précipiter l'agent stabilisant en débris insolubles",
                "- Filtrez avec du koton tissé pour retirer les débris"
            };
            prep.Additions["de"] = new[]
            {
                "– Säure oder Base hinzugeben, damit der Stabilisator als unlösliche Abfälle ausfällt",
                "– Durch Kaumwollstoff filtern, um die Abfälle zu entfernen"
            };
            prep.Additions["ja"] = new[]
            {
                "・酸または塩基を加え、安定剤を不溶性残渣として沈殿させる",
                "・コットン生地でろ過し、残渣を取り除く"
            };
            prep.Additions["pl"] = new[]
            {
                "– Dodaj kwas lub zasadę, aby wytrącić stabilizator w postaci ciał nierozpuszczalnych",
                "– Odfiltruj tkaniną z baxełny, aby usunąć osad"
            };
            prep.Additions["ru"] = new[]
            {
                "- Добавьте кислоту или щёлочь, чтобы стабилизатор выпал в виде нерастворимого осадка",
                "- Профильтруйте через коттоновую ткань, чтобы удалить осадок"
            };
            prep.Additions["es"] = new[]
            {
                "— Añadir ácido o base para que el agente estabilizante precipite en forma de partículas insolubles",
                "— Filtrar con tela de alkotón para retirar las partículas"
            };
            specs[PhantaPreparationKey] = prep;

            // 芬太片 反应 — append at the end (the warning book_chem_p4_s3_note is a separate element).
            var reaction = new Spec { Placement = Placement.AppendEnd, AfterLineIndex = -1, ExpectedLineCount = 3 };
            reaction.Additions["zh"] = new[]
            {
                "- 加入还原剂，还原剂至少为能反应的N-羟甲基碱的0.75倍",
                "- 将混合物加热至110-130°C，使N-羟甲基碱转化为芬太",
                "- 120-130°C时反应较快，110-120°C时较慢"
            };
            reaction.Additions["en"] = new[]
            {
                "- Add Reducing Agent, at least 0.75 times the amount of N-Methylol Base that can react",
                "- Heat the mixture to 110-130°C to turn the N-Methylol Base into Phanta",
                "- The reaction is faster at 120-130°C and slower at 110-120°C"
            };
            reaction.Additions["fr"] = new[]
            {
                "- Ajoutez de l'agent réducteur, au moins 0,75 fois la quantité de N-Methylol basique pouvant réagir",
                "- Faites chauffer le mélange entre 110 et 130 °C pour transformer le N-Methylol basique en Fantyl",
                "- La réaction est plus rapide entre 120 et 130 °C, et plus lente entre 110 et 120 °C"
            };
            reaction.Additions["de"] = new[]
            {
                "– Reduktionsmittel hinzugeben, mindestens das 0,75-Fache der reagierbaren N-Methylol-Base",
                "– Die Mixtur auf 110–130 Grad Celsius erhitzen, um die N-Methylol-Base in Phanta umzuwandeln",
                "– Bei 120–130 Grad Celsius läuft die Reaktion schneller ab, bei 110–120 Grad Celsius langsamer"
            };
            reaction.Additions["ja"] = new[]
            {
                "・還元剤を加える。還元剤は反応できるN-メチロール塩基の0.75倍以上にする",
                "・混合物を110～130°Cに加熱し、N-メチロール塩基をファンタに変える",
                "・120～130°Cでは反応が速く、110～120°Cでは遅い"
            };
            reaction.Additions["pl"] = new[]
            {
                "– Dodaj reduktor w ilości co najmniej 0,75 ilości bazy N-metylolowej, która może przereagować",
                "– Podgrzej miksturę do 110–130°C, aby zmienić bazę N-metylolową w Fentę",
                "– W temperaturze 120–130°C reakcja przebiega szybciej, a w 110–120°C wolniej"
            };
            reaction.Additions["ru"] = new[]
            {
                "- Добавьте восстановитель в объёме не меньше 0,75 объёма N-метилолового основания, способного вступить в реакцию",
                "- Нагрейте смесь до 110–130 °C, чтобы превратить N-метилоловое основание в Фенту",
                "- При 120–130 °C реакция идёт быстрее, при 110–120 °C — медленнее"
            };
            reaction.Additions["es"] = new[]
            {
                "— Añadir agente reductor, al menos 0,75 veces la cantidad de base de n-metilol que puede reaccionar",
                "— Calentar la mezcla entre 110 y 130 °C para transformar la base de n-metilol en Phanta",
                "— Entre 120 y 130 °C la reacción es más rápida; entre 110 y 120 °C es más lenta"
            };
            specs[PhantaReactionKey] = reaction;

            return specs;
        }
    }
}
