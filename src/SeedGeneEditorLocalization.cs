using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class SeedGeneEditorLocalization
    {
        private const string WindowTitleKey = "gene.window.title";
        private const string HintKey = "gene.hint";
        private const string AddPlaceholderKey = "gene.add.placeholder";
        private const string AddButtonKey = "gene.add.button";
        private const string CloseKey = "gene.close";
        private const string EmptyKey = "gene.empty";
        private const string TooltipHintKey = "gene.tooltip.hint";

        private static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Seed Gene Editor",
            [HintKey] = "Balance-breaking. Double-click a seed (scanner on) to open. + raises one rank; − lowers (0 removes). Add Gene lists every gene.",
            [AddPlaceholderKey] = "Add gene…",
            [AddButtonKey] = "Add Gene",
            [CloseKey] = "Close",
            [EmptyKey] = "(no genes)",
            [TooltipHintKey] = "[Next Opening] Double-click a seed to edit genes (scanner on).",
        };

        private static readonly Dictionary<string, string> Chinese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "种子基因编辑",
            [HintKey] = "严重破坏平衡。双击种子（扫描仪开启）打开本窗。+ 提升一级；− 降低一级（到 0 移除）。「添加基因」列出全部基因。",
            [AddPlaceholderKey] = "添加基因…",
            [AddButtonKey] = "添加基因",
            [CloseKey] = "关闭",
            [EmptyKey] = "（无基因）",
            [TooltipHintKey] = "【经营有方】双击种子打开基因编辑（需扫描仪开启）。",
        };

        private static readonly Dictionary<string, string> Japanese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "種子遺伝子編集",
            [HintKey] = "バランス崩壊。種子をダブルクリック（スキャナーON）で開く。+で上昇、−で下降（0で削除）。追加ボタンで全遺伝子。",
            [AddPlaceholderKey] = "遺伝子を追加…",
            [AddButtonKey] = "遺伝子を追加",
            [CloseKey] = "閉じる",
            [EmptyKey] = "（遺伝子なし）",
            [TooltipHintKey] = "[Next Opening] 遺伝子編集を表示中（スキャナーON）。",
        };

        private static readonly Dictionary<string, string> German = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Samen-Gen-Editor",
            [HintKey] = "Balance-Brecher. + erhöht um 1; − senkt (0 entfernt). Unten Gen wählen zum Hinzufügen (sonst +1).",
            [AddPlaceholderKey] = "Gen hinzufügen…",
            [AddButtonKey] = "Gen hinzufügen",
            [CloseKey] = "Schließen",
            [EmptyKey] = "(keine Gene)",
            [TooltipHintKey] = "[Next Opening] Gen-Editor offen (Scanner an).",
        };

        private static readonly Dictionary<string, string> Russian = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Редактор генов семян",
            [HintKey] = "Ломает баланс. + повышает ранг; − понижает (0 удаляет). Выберите ген ниже для добавления (или +1).",
            [AddPlaceholderKey] = "Добавить ген…",
            [AddButtonKey] = "Добавить ген",
            [CloseKey] = "Закрыть",
            [EmptyKey] = "(нет генов)",
            [TooltipHintKey] = "[Next Opening] Редактор генов открыт (сканер вкл.).",
        };

        private static readonly Dictionary<string, string> French = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Éditeur de gènes de graines",
            [HintKey] = "Déséquilibre volontaire. + augmente d’un rang ; − diminue (0 retire). Choisissez un gène ci-dessous.",
            [AddPlaceholderKey] = "Ajouter un gène…",
            [AddButtonKey] = "Ajouter un gène",
            [CloseKey] = "Fermer",
            [EmptyKey] = "(aucun gène)",
            [TooltipHintKey] = "[Next Opening] Éditeur de gènes ouvert (scanner ON).",
        };

        private static readonly Dictionary<string, string> Spanish = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Editor de genes de semillas",
            [HintKey] = "Rompe el equilibrio. + sube un rango; − baja (0 elimina). Elige un gen abajo para añadir (o +1).",
            [AddPlaceholderKey] = "Añadir gen…",
            [AddButtonKey] = "Añadir gen",
            [CloseKey] = "Cerrar",
            [EmptyKey] = "(sin genes)",
            [TooltipHintKey] = "[Next Opening] Editor de genes abierto (escáner ON).",
        };

        private static readonly Dictionary<string, string> Polish = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Edytor genów nasion",
            [HintKey] = "Psuje balans. + podnosi rangę; − obniża (0 usuwa). Wybierz gen poniżej, by dodać (lub +1).",
            [AddPlaceholderKey] = "Dodaj gen…",
            [AddButtonKey] = "Dodaj gen",
            [CloseKey] = "Zamknij",
            [EmptyKey] = "(brak genów)",
            [TooltipHintKey] = "[Next Opening] Edytor genów otwarty (skaner ON).",
        };

        private static readonly Dictionary<string, string> BrazilianPortuguese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Editor de genes de sementes",
            [HintKey] = "Quebra o equilíbrio. + sobe um nível; − desce (0 remove). Escolha um gene abaixo para adicionar (ou +1).",
            [AddPlaceholderKey] = "Adicionar gene…",
            [AddButtonKey] = "Adicionar gene",
            [CloseKey] = "Fechar",
            [EmptyKey] = "(sem genes)",
            [TooltipHintKey] = "[Next Opening] Editor de genes aberto (scanner ON).",
        };

        private static readonly Dictionary<string, string> Korean = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "씨앗 유전자 편집",
            [HintKey] = "밸런스 파괴용. +는 1단계 상승, −는 하락(0이면 제거). 아래에서 유전자를 고르면 추가(이미 있으면 +1).",
            [AddPlaceholderKey] = "유전자 추가…",
            [AddButtonKey] = "유전자 추가",
            [CloseKey] = "닫기",
            [EmptyKey] = "(유전자 없음)",
            [TooltipHintKey] = "[Next Opening] 유전자 편집기 열림(스캐너 ON).",
        };

        private static readonly Dictionary<string, string> Italian = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Editor geni dei semi",
            [HintKey] = "Rompe il bilanciamento. + alza di 1; − abbassa (0 rimuove). Scegli un gene sotto per aggiungerlo (o +1).",
            [AddPlaceholderKey] = "Aggiungi gene…",
            [AddButtonKey] = "Aggiungi gene",
            [CloseKey] = "Chiudi",
            [EmptyKey] = "(nessun gene)",
            [TooltipHintKey] = "[Next Opening] Editor geni aperto (scanner ON).",
        };

        private static readonly Dictionary<string, Dictionary<string, string>> Tables =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["en"] = English,
                ["en-US"] = English,
                ["en-GB"] = English,
                ["zh"] = Chinese,
                ["zh-CN"] = Chinese,
                ["zh-Hans"] = Chinese,
                ["zh-TW"] = Chinese,
                ["zh-Hant"] = Chinese,
                ["ja"] = Japanese,
                ["ja-JP"] = Japanese,
                ["de"] = German,
                ["de-DE"] = German,
                ["ru"] = Russian,
                ["ru-RU"] = Russian,
                ["fr"] = French,
                ["fr-FR"] = French,
                ["es"] = Spanish,
                ["es-ES"] = Spanish,
                ["pl"] = Polish,
                ["pl-PL"] = Polish,
                ["pt"] = BrazilianPortuguese,
                ["pt-BR"] = BrazilianPortuguese,
                ["ko"] = Korean,
                ["ko-KR"] = Korean,
                ["it"] = Italian,
                ["it-IT"] = Italian,
            };

        internal static string CurrentLocale()
        {
            try
            {
                string code = LocHelper.GetCurrentLocaleCode();
                if (!string.IsNullOrEmpty(code)) return code;
            }
            catch
            {
            }
            return LocHelper.ResolveStartupLocale();
        }

        internal static string Get(string key, string localeCode)
        {
            if (Tables.TryGetValue(Normalize(localeCode), out Dictionary<string, string>? table) &&
                table != null && table.TryGetValue(key, out string? value) && !string.IsNullOrEmpty(value))
                return value;
            if (English.TryGetValue(key, out string? fallback)) return fallback;
            return key;
        }

        internal static string WindowTitle(string locale) => Get(WindowTitleKey, locale);
        internal static string Hint(string locale) => Get(HintKey, locale);
        internal static string AddPlaceholder(string locale) => Get(AddPlaceholderKey, locale);
        internal static string AddButton(string locale) => Get(AddButtonKey, locale);
        internal static string Close(string locale) => Get(CloseKey, locale);
        internal static string Empty(string locale) => Get(EmptyKey, locale);
        internal static string TooltipHint(string locale) => Get(TooltipHintKey, locale);
        internal static string FeatureLabel(string localeCode) =>
            FeatureSettingsLocalization.Get("feature.SeedGeneEditor", localeCode);

        private static string Normalize(string? localeCode)
        {
            if (localeCode == null || string.IsNullOrWhiteSpace(localeCode)) return "en";
            return localeCode.Trim();
        }
    }
}
