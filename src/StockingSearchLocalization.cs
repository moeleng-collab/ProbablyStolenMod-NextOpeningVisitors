using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class StockingSearchLocalization
    {
        private const string CandidateLabelKey = "ui.exactCandidateLimit";
        private const string CandidateTooltipKey = "ui.exactCandidateLimit.tooltip";
        private const string StateLabelKey = "ui.exactStateLimit";
        private const string StateTooltipKey = "ui.exactStateLimit.tooltip";

        private static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [CandidateLabelKey] = "Exact-search candidate limit",
            [CandidateTooltipKey] = "Maximum candidates considered by exact-budget search. 0 disables exact search and uses large-first only.",
            [StateLabelKey] = "Exact-search state limit",
            [StateTooltipKey] = "Maximum subset states considered by exact-budget search. 0 disables exact search and uses large-first only.",
        };

        private static readonly Dictionary<string, string> Chinese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [CandidateLabelKey] = "精确搜索候选上限",
            [CandidateTooltipKey] = "精确凑预算时最多考虑的候选物品数。设为 0 时关闭精确搜索，只按占格从大到小。",
            [StateLabelKey] = "精确搜索状态上限",
            [StateTooltipKey] = "精确凑预算时最多保留的组合状态数。设为 0 时关闭精确搜索，只按占格从大到小。",
        };

        private static readonly Dictionary<string, string> Japanese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [CandidateLabelKey] = "完全一致検索の候補上限",
            [CandidateTooltipKey] = "完全一致検索で考慮する候補の最大数。0 の場合は大きい格子優先のみ使用します。",
            [StateLabelKey] = "完全一致検索の状態上限",
            [StateTooltipKey] = "完全一致検索で保持する組み合わせ状態の最大数。0 の場合は大きい格子優先のみ使用します。",
        };

        private static readonly Dictionary<string, string> German = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [CandidateLabelKey] = "Kandidatenlimit der exakten Suche",
            [CandidateTooltipKey] = "Maximale Kandidaten für die exakte Budgetsuche. 0 deaktiviert sie; nur große Felder zuerst.",
            [StateLabelKey] = "Statuslimit der exakten Suche",
            [StateTooltipKey] = "Maximale Kombinationszustände für die exakte Budgetsuche. 0 deaktiviert sie; nur große Felder zuerst.",
        };

        private static readonly Dictionary<string, string> Russian = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [CandidateLabelKey] = "Лимит кандидатов точного поиска",
            [CandidateTooltipKey] = "Максимум кандидатов для точного подбора бюджета. 0 отключает его; только крупные ячейки сначала.",
            [StateLabelKey] = "Лимит состояний точного поиска",
            [StateTooltipKey] = "Максимум состояний комбинаций для точного подбора бюджета. 0 отключает его; только крупные ячейки сначала.",
        };

        private static readonly Dictionary<string, string> French = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [CandidateLabelKey] = "Limite de candidats de recherche exacte",
            [CandidateTooltipKey] = "Nombre maximal de candidats pour la recherche du budget exact. 0 la désactive ; grandes cases d’abord uniquement.",
            [StateLabelKey] = "Limite d’états de recherche exacte",
            [StateTooltipKey] = "Nombre maximal d’états de combinaison pour la recherche exacte. 0 la désactive ; grandes cases d’abord uniquement.",
        };

        private static readonly Dictionary<string, string> Spanish = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [CandidateLabelKey] = "Límite de candidatos de búsqueda exacta",
            [CandidateTooltipKey] = "Máximo de candidatos para la búsqueda de presupuesto exacto. 0 la desactiva; solo casillas grandes primero.",
            [StateLabelKey] = "Límite de estados de búsqueda exacta",
            [StateTooltipKey] = "Máximo de estados de combinación para la búsqueda exacta. 0 la desactiva; solo casillas grandes primero.",
        };

        private static readonly Dictionary<string, string> Polish = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [CandidateLabelKey] = "Limit kandydatów wyszukiwania dokładnego",
            [CandidateTooltipKey] = "Maksymalna liczba kandydatów dla dokładnego budżetu. 0 wyłącza go; tylko duże pola najpierw.",
            [StateLabelKey] = "Limit stanów wyszukiwania dokładnego",
            [StateTooltipKey] = "Maksymalna liczba stanów kombinacji dla dokładnego budżetu. 0 wyłącza go; tylko duże pola najpierw.",
        };

        private static readonly Dictionary<string, string> BrazilianPortuguese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [CandidateLabelKey] = "Limite de candidatos da busca exata",
            [CandidateTooltipKey] = "Máximo de candidatos para a busca de orçamento exato. 0 a desativa; somente células grandes primeiro.",
            [StateLabelKey] = "Limite de estados da busca exata",
            [StateTooltipKey] = "Máximo de estados de combinação para a busca exata. 0 a desativa; somente células grandes primeiro.",
        };

        private static readonly Dictionary<string, string> Korean = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [CandidateLabelKey] = "정확한 검색 후보 제한",
            [CandidateTooltipKey] = "정확한 예산 검색에 사용할 최대 후보 수입니다. 0이면 정확한 검색을 끄고 큰 칸 우선만 사용합니다.",
            [StateLabelKey] = "정확한 검색 상태 제한",
            [StateTooltipKey] = "정확한 예산 검색에 유지할 최대 조합 상태 수입니다. 0이면 정확한 검색을 끄고 큰 칸 우선만 사용합니다.",
        };

        private static readonly Dictionary<string, string> Italian = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [CandidateLabelKey] = "Limite candidati ricerca esatta",
            [CandidateTooltipKey] = "Numero massimo di candidati per la ricerca del budget esatto. 0 la disattiva; solo celle grandi prima.",
            [StateLabelKey] = "Limite stati ricerca esatta",
            [StateTooltipKey] = "Numero massimo di stati di combinazione per la ricerca esatta. 0 la disattiva; solo celle grandi prima.",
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

        internal static string Get(string key, string localeCode)
        {
            string locale = ModLocalization.NormalizeLocale(localeCode);
            if (!Tables.TryGetValue(locale, out Dictionary<string, string>? table) || table == null)
                table = English;
            if (!table.TryGetValue(key, out string? text) || string.IsNullOrEmpty(text))
                text = English.TryGetValue(key, out string? fallback) ? fallback : key;
            return text;
        }
    }
}
