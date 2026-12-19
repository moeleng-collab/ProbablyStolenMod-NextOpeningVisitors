using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Title and description for the 「进阶化学家」 network slot, plus helpers
    /// that resolve the current locale the same way other feature labels do.
    /// </summary>
    internal static class AdvancedChemistLocalization
    {
        internal const string TitleKey = "title";
        internal const string DescriptionKey = "description";

        private static readonly Dictionary<string, Dictionary<string, string>> Tables =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["en"] = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    [TitleKey] = "Advanced Chemist",
                    [DescriptionKey] =
                        "After unlocking, items from chemical supplies unpack without impurities. Drug production and purification reactions finish instantly."
                },
                ["zh"] = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    [TitleKey] = "进阶化学家",
                    [DescriptionKey] =
                        "解锁后，拆开化学用品得到的物品不再含杂质。制药生产和提纯反应直接完成。"
                },
                ["ja"] = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    [TitleKey] = "上級化学者",
                    [DescriptionKey] =
                        "解除後、化学用品を開封しても不純物が付きません。製薬と精製反応は即座に完了します。"
                },
                ["de"] = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    [TitleKey] = "Fortgeschrittener Chemiker",
                    [DescriptionKey] =
                        "Nach dem Freischalten enthalten ausgepackte Chemikalien keine Verunreinigungen. Pharma- und Reinigungsreaktionen enden sofort."
                },
                ["ru"] = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    [TitleKey] = "Продвинутый химик",
                    [DescriptionKey] =
                        "После разблокировки предметы из химнаборов без примесей. Реакции производства и очистки лекарств завершаются сразу."
                },
                ["fr"] = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    [TitleKey] = "Chimiste avancé",
                    [DescriptionKey] =
                        "Une fois débloqué, les fournitures chimiques s’ouvrent sans impuretés. Les réactions de production et de purification se terminent aussitôt."
                },
                ["es"] = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    [TitleKey] = "Químico avanzado",
                    [DescriptionKey] =
                        "Al desbloquearlo, los suministros químicos se abren sin impurezas. Las reacciones de producción y purificación terminan al instante."
                },
                ["pl"] = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    [TitleKey] = "Zaawansowany chemik",
                    [DescriptionKey] =
                        "Po odblokowaniu chemikalia z zestawów nie mają zanieczyszczeń. Reakcje produkcji i oczyszczania kończą się natychmiast."
                },
                ["ptBR"] = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    [TitleKey] = "Químico avançado",
                    [DescriptionKey] =
                        "Após desbloquear, itens de suprimentos químicos saem sem impurezas. Reações de produção e purificação terminam na hora."
                },
                ["ko"] = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    [TitleKey] = "고급 화학자",
                    [DescriptionKey] =
                        "해금 후 화학용품을 개봉해도 불순물이 없습니다. 제약·정제 반응이 즉시 완료됩니다."
                },
                ["it"] = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    [TitleKey] = "Chimico avanzato",
                    [DescriptionKey] =
                        "Dopo lo sblocco, i kit chimici si aprono senza impurezze. Le reazioni di produzione e purificazione finiscono subito."
                }
            };

        internal static string Get(string key, string? localeCode)
        {
            string locale = ModLocalization.NormalizeLocale(localeCode);
            if (!Tables.TryGetValue(locale, out Dictionary<string, string>? table) || table == null)
                table = Tables["en"];
            if (table.TryGetValue(key, out string? text) && !string.IsNullOrEmpty(text))
                return text;
            return Tables["en"].TryGetValue(key, out string? fallback) ? fallback : key;
        }

        internal static string Title(string? localeCode) => Get(TitleKey, localeCode);

        internal static string Description(string? localeCode) => Get(DescriptionKey, localeCode);
    }
}
