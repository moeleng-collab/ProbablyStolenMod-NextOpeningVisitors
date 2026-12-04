using System;
using System.Collections.Generic;
using System.Globalization;

namespace NextOpeningVisitors
{
    internal static class BackpackUpgradeLocalization
    {
        private const string SizeCurrentKey = "size.current";
        private const string SizeNextKey = "size.next";
        private const string SizeMaxKey = "size.max";
        private const string SizeIngotKey = "size.ingot";
        private const string PagesCurrentKey = "pages.current";
        private const string PagesNextKey = "pages.next";
        private const string PagesMaxKey = "pages.max";

        private static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [SizeCurrentKey] = "Size: {1} (level {0}/3)",
            [SizeNextKey] = "Next: {0} (+{1} cells per page)",
            [SizeMaxKey] = "Size upgrades complete",
            [SizeIngotKey] = "Use Metal Ingots to expand backpack size",
            [PagesCurrentKey] = "Pages: {0}/5",
            [PagesNextKey] = "Storage Bay Expansion Kit: add 1 page",
            [PagesMaxKey] = "Page upgrades complete",
        };

        private static readonly Dictionary<string, string> Chinese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [SizeCurrentKey] = "尺寸：{1}（等级 {0}/3）",
            [SizeNextKey] = "下一档：{0}（每页 +{1} 格）",
            [SizeMaxKey] = "尺寸升级已完成",
            [SizeIngotKey] = "使用金属锭进行背包扩容",
            [PagesCurrentKey] = "页数：{0}/5",
            [PagesNextKey] = "储藏区扩建套件：再增加 1 页",
            [PagesMaxKey] = "页数升级已完成",
        };

        private static readonly Dictionary<string, string> Japanese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [SizeCurrentKey] = "サイズ：{1}（レベル {0}/3）",
            [SizeNextKey] = "次段階：{0}（ページごとに +{1} マス）",
            [SizeMaxKey] = "サイズ強化完了",
            [SizeIngotKey] = "金属インゴットでバックパックを拡張",
            [PagesCurrentKey] = "ページ：{0}/5",
            [PagesNextKey] = "保管区画拡張キット：ページを 1 追加",
            [PagesMaxKey] = "ページ拡張完了",
        };

        private static readonly Dictionary<string, string> German = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [SizeCurrentKey] = "Größe: {1} (Stufe {0}/3)",
            [SizeNextKey] = "Nächste Stufe: {0} (+{1} Felder pro Seite)",
            [SizeMaxKey] = "Größenverbesserungen abgeschlossen",
            [SizeIngotKey] = "Verwende Metallbarren, um den Rucksack zu erweitern",
            [PagesCurrentKey] = "Seiten: {0}/5",
            [PagesNextKey] = "Lagerraum-Erweiterungssatz: 1 Seite hinzufügen",
            [PagesMaxKey] = "Seitenerweiterungen abgeschlossen",
        };

        private static readonly Dictionary<string, string> Russian = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [SizeCurrentKey] = "Размер: {1} (уровень {0}/3)",
            [SizeNextKey] = "Следующий: {0} (+{1} ячеек на страницу)",
            [SizeMaxKey] = "Улучшение размера завершено",
            [SizeIngotKey] = "Используйте металлические слитки для расширения рюкзака",
            [PagesCurrentKey] = "Страницы: {0}/5",
            [PagesNextKey] = "Комплект расширения хранилища: добавить 1 страницу",
            [PagesMaxKey] = "Расширение страниц завершено",
        };

        private static readonly Dictionary<string, string> French = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [SizeCurrentKey] = "Taille : {1} (niveau {0}/3)",
            [SizeNextKey] = "Suivant : {0} (+{1} cases par page)",
            [SizeMaxKey] = "Améliorations de taille terminées",
            [SizeIngotKey] = "Utilisez des lingots de métal pour agrandir le sac à dos",
            [PagesCurrentKey] = "Pages : {0}/5",
            [PagesNextKey] = "Kit d’extension de stockage : ajouter 1 page",
            [PagesMaxKey] = "Améliorations de pages terminées",
        };

        private static readonly Dictionary<string, string> Spanish = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [SizeCurrentKey] = "Tamaño: {1} (nivel {0}/3)",
            [SizeNextKey] = "Siguiente: {0} (+{1} casillas por página)",
            [SizeMaxKey] = "Mejoras de tamaño completadas",
            [SizeIngotKey] = "Usa lingotes de metal para ampliar la mochila",
            [PagesCurrentKey] = "Páginas: {0}/5",
            [PagesNextKey] = "Kit de ampliación de almacenamiento: añadir 1 página",
            [PagesMaxKey] = "Ampliaciones de páginas completadas",
        };

        private static readonly Dictionary<string, string> Polish = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [SizeCurrentKey] = "Rozmiar: {1} (poziom {0}/3)",
            [SizeNextKey] = "Następny: {0} (+{1} pól na stronę)",
            [SizeMaxKey] = "Ulepszenia rozmiaru zakończone",
            [SizeIngotKey] = "Użyj sztabek metalu, aby powiększyć plecak",
            [PagesCurrentKey] = "Strony: {0}/5",
            [PagesNextKey] = "Zestaw rozbudowy magazynu: dodaj 1 stronę",
            [PagesMaxKey] = "Rozbudowa stron zakończona",
        };

        private static readonly Dictionary<string, string> BrazilianPortuguese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [SizeCurrentKey] = "Tamanho: {1} (nível {0}/3)",
            [SizeNextKey] = "Próximo: {0} (+{1} células por página)",
            [SizeMaxKey] = "Melhorias de tamanho concluídas",
            [SizeIngotKey] = "Use lingotes de metal para expandir a mochila",
            [PagesCurrentKey] = "Páginas: {0}/5",
            [PagesNextKey] = "Kit de expansão de armazenamento: adicionar 1 página",
            [PagesMaxKey] = "Expansões de páginas concluídas",
        };

        private static readonly Dictionary<string, string> Korean = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [SizeCurrentKey] = "크기: {1} (레벨 {0}/3)",
            [SizeNextKey] = "다음: {0} (페이지당 +{1}칸)",
            [SizeMaxKey] = "크기 업그레이드 완료",
            [SizeIngotKey] = "금속 주괴로 배낭을 확장하세요",
            [PagesCurrentKey] = "페이지: {0}/5",
            [PagesNextKey] = "저장 구역 확장 키트: 페이지 1개 추가",
            [PagesMaxKey] = "페이지 확장 완료",
        };

        private static readonly Dictionary<string, string> Italian = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [SizeCurrentKey] = "Dimensione: {1} (livello {0}/3)",
            [SizeNextKey] = "Successiva: {0} (+{1} celle per pagina)",
            [SizeMaxKey] = "Miglioramenti della dimensione completati",
            [SizeIngotKey] = "Usa lingotti di metallo per espandere lo zaino",
            [PagesCurrentKey] = "Pagine: {0}/5",
            [PagesNextKey] = "Kit di espansione del deposito: aggiungi 1 pagina",
            [PagesMaxKey] = "Espansioni delle pagine completate",
        };

        private static readonly Dictionary<string, Dictionary<string, string>> Tables =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase)
            {
                { "en", English }, { "zh", Chinese }, { "ja", Japanese }, { "de", German },
                { "ru", Russian }, { "fr", French }, { "es", Spanish }, { "pl", Polish },
                { "ptBR", BrazilianPortuguese }, { "ko", Korean }, { "it", Italian },
            };

        internal static IEnumerable<string> AllKeys => English.Keys;
        internal static IEnumerable<string> Locales => Tables.Keys;

        internal static string Get(string key, string? localeCode, params object[] arguments)
        {
            string locale = ModLocalization.NormalizeLocale(localeCode);
            if (!Tables.TryGetValue(locale, out Dictionary<string, string>? table) || table == null)
                table = English;
            if (!table.TryGetValue(key, out string? format) || string.IsNullOrEmpty(format))
                format = English.TryGetValue(key, out string? fallback) ? fallback : key;
            return string.Format(CultureInfo.InvariantCulture, format, arguments);
        }

        internal static string SizeCurrent(string? locale, int level, BackpackSize size)
        {
            return Get(SizeCurrentKey, locale, BackpackUpgradeRules.ClampLevel(level), size.ToString());
        }

        internal static string SizeNext(string? locale, BackpackSize next, int addedCells)
        {
            return Get(SizeNextKey, locale, next.ToString(), addedCells);
        }

        internal static string SizeMax(string? locale) => Get(SizeMaxKey, locale);
        internal static string SizeIngotHint(string? locale) => Get(SizeIngotKey, locale);
        internal static string PagesCurrent(string? locale, int pages) => Get(PagesCurrentKey, locale, BackpackUpgradeRules.ClampPages(pages));
        internal static string PagesNext(string? locale) => Get(PagesNextKey, locale);
        internal static string PagesMax(string? locale) => Get(PagesMaxKey, locale);

        internal static string FeatureLabel(string? localeCode)
        {
            switch (ModLocalization.NormalizeLocale(localeCode))
            {
                case "zh": return "普通背包尺寸与页数升级";
                case "ja": return "通常バックパックのサイズとページ拡張";
                case "de": return "Größen- und Seitenverbesserungen für normale Rucksäcke";
                case "ru": return "Улучшение размера и страниц обычных рюкзаков";
                case "fr": return "Amélioration de taille et de pages des sacs à dos ordinaires";
                case "es": return "Mejoras de tamaño y páginas de mochilas normales";
                case "pl": return "Ulepszenia rozmiaru i stron zwykłych plecaków";
                case "ptBR": return "Melhorias de tamanho e páginas de mochilas comuns";
                case "ko": return "일반 배낭 크기 및 페이지 확장";
                case "it": return "Miglioramenti di dimensione e pagine degli zaini normali";
                default: return "Ordinary backpack size and page upgrades";
            }
        }

        internal static string CurrentLocale()
        {
            try { return LocHelper.GetCurrentLocaleCode(); }
            catch { return "en"; }
        }
    }
}
