using System;
using System.Collections.Generic;
using System.Globalization;

namespace NextOpeningVisitors
{
    internal static class DropperMeasurementLocalization
    {
        private const string WindowTitleKey = "dropper.window.title";
        private const string DoseValueKey = "dropper.dose.value";
        private const string InputPlaceholderKey = "dropper.input.placeholder";
        private const string HintKey = "dropper.hint";
        private const string TooltipKey = "dropper.tooltip.setting";

        private static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "1 ml Dropper — Precision Measurement",
            [DoseValueKey] = "Dose: {0} µl ({1} ml)",
            [InputPlaceholderKey] = "Enter 1–1000 µl",
            [HintKey] = "Close this window, then drag the dropper onto a container as usual. Empty draws; non-empty dispenses.",
            [TooltipKey] = "Dose setting: {0} µl (double-click to adjust)",
        };

        private static readonly Dictionary<string, string> Chinese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "1ml 滴管精准计量",
            [DoseValueKey] = "计量：{0} µl（{1} ml）",
            [InputPlaceholderKey] = "输入 1–1000 µl",
            [HintKey] = "关闭窗口后按原版方式拖放滴管：空滴管吸取，非空滴管挤出。",
            [TooltipKey] = "计量设定：{0} µl（双击调整）",
        };

        private static readonly Dictionary<string, string> Japanese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "1 ml スポイト精密計量",
            [DoseValueKey] = "計量：{0} µl（{1} ml）",
            [InputPlaceholderKey] = "1～1000 µl を入力",
            [HintKey] = "閉じた後は通常どおりドラッグします。空なら吸引、液体入りなら吐出します。",
            [TooltipKey] = "計量設定：{0} µl（右クリックの使用で調整）",
        };

        private static readonly Dictionary<string, string> German = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "1-ml-Pipette — Präzise Dosierung",
            [DoseValueKey] = "Dosis: {0} µl ({1} ml)",
            [InputPlaceholderKey] = "1–1000 µl eingeben",
            [HintKey] = "Fenster schließen und die Pipette wie gewohnt ziehen. Leer zieht auf, gefüllt gibt ab.",
            [TooltipKey] = "Dosiseinstellung: {0} µl (Rechtsklick auf Verwenden)",
        };

        private static readonly Dictionary<string, string> Russian = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Пипетка 1 мл — точная дозировка",
            [DoseValueKey] = "Доза: {0} мкл ({1} мл)",
            [InputPlaceholderKey] = "Введите 1–1000 мкл",
            [HintKey] = "Закройте окно и перетащите пипетку как обычно. Пустая набирает, наполненная выдаёт.",
            [TooltipKey] = "Доза: {0} мкл (ПКМ «Использовать»)",
        };

        private static readonly Dictionary<string, string> French = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Pipette 1 ml — dosage précis",
            [DoseValueKey] = "Dose : {0} µl ({1} ml)",
            [InputPlaceholderKey] = "Saisir 1–1000 µl",
            [HintKey] = "Fermez puis faites glisser la pipette normalement. Vide, elle aspire ; remplie, elle distribue.",
            [TooltipKey] = "Dosage : {0} µl (clic droit Utiliser)",
        };

        private static readonly Dictionary<string, string> Spanish = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Pipeta de 1 ml — medición precisa",
            [DoseValueKey] = "Dosis: {0} µl ({1} ml)",
            [InputPlaceholderKey] = "Introduce 1–1000 µl",
            [HintKey] = "Cierra y arrastra la pipeta como siempre. Vacía aspira; llena dispensa.",
            [TooltipKey] = "Dosis: {0} µl (clic derecho en Usar)",
        };

        private static readonly Dictionary<string, string> Polish = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Pipeta 1 ml — precyzyjna miara",
            [DoseValueKey] = "Dawka: {0} µl ({1} ml)",
            [InputPlaceholderKey] = "Wpisz 1–1000 µl",
            [HintKey] = "Zamknij i przeciągnij pipetę jak zwykle. Pusta pobiera, pełna dozuje.",
            [TooltipKey] = "Dawka: {0} µl (PPM Użyj)",
        };

        private static readonly Dictionary<string, string> BrazilianPortuguese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Pipeta de 1 ml — medição precisa",
            [DoseValueKey] = "Dose: {0} µl ({1} ml)",
            [InputPlaceholderKey] = "Digite 1–1000 µl",
            [HintKey] = "Feche e arraste a pipeta normalmente. Vazia aspira; cheia dispensa.",
            [TooltipKey] = "Dose: {0} µl (botão direito em Usar)",
        };

        private static readonly Dictionary<string, string> Korean = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "1ml 스포이트 정밀 계량",
            [DoseValueKey] = "계량: {0} µl ({1} ml)",
            [InputPlaceholderKey] = "1–1000 µl 입력",
            [HintKey] = "창을 닫고 평소처럼 드래그하세요. 비어 있으면 흡입하고, 액체가 있으면 배출합니다.",
            [TooltipKey] = "계량 설정: {0} µl(우클릭 사용으로 조정)",
        };

        private static readonly Dictionary<string, string> Italian = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Pipetta da 1 ml — misurazione precisa",
            [DoseValueKey] = "Dose: {0} µl ({1} ml)",
            [InputPlaceholderKey] = "Inserisci 1–1000 µl",
            [HintKey] = "Chiudi e trascina la pipetta come al solito. Vuota aspira, piena eroga.",
            [TooltipKey] = "Dose: {0} µl (tasto destro Usa)",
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

        internal static string CurrentLocale() => LocHelper.GetCurrentLocaleCode();

        internal static string Get(string key, string? localeCode, params object[] arguments)
        {
            string locale = ModLocalization.NormalizeLocale(localeCode);
            if (!Tables.TryGetValue(locale, out Dictionary<string, string>? table) || table == null)
                table = English;
            if (!table.TryGetValue(key, out string? format) || string.IsNullOrEmpty(format))
                format = English.TryGetValue(key, out string? fallback) ? fallback : key;
            return string.Format(CultureInfo.InvariantCulture, format, arguments);
        }

        internal static string WindowTitle(string? locale) => Get(WindowTitleKey, locale);
        internal static string InputPlaceholder(string? locale) => Get(InputPlaceholderKey, locale);
        internal static string Hint(string? locale) => Get(HintKey, locale);

        internal static string DoseValue(string? locale, int amountUl)
        {
            int value = DropperMeasurementRules.ClampAmount(amountUl);
            return Get(DoseValueKey, locale, value, (value / 1000.0).ToString("F3", CultureInfo.InvariantCulture));
        }

        internal static string Tooltip(string? locale, int amountUl)
        {
            return Get(TooltipKey, locale, DropperMeasurementRules.ClampAmount(amountUl));
        }

        internal static string FeatureLabel(string? localeCode)
        {
            switch (ModLocalization.NormalizeLocale(localeCode))
            {
                case "zh": return "1ml 滴管精准计量";
                case "ja": return "1 ml スポイト精密計量";
                case "de": return "Präzise Dosierung mit der 1-ml-Pipette";
                case "ru": return "Точная дозировка пипеткой 1 мл";
                case "fr": return "Dosage précis de la pipette 1 ml";
                case "es": return "Medición precisa de la pipeta de 1 ml";
                case "pl": return "Precyzyjna miara pipety 1 ml";
                case "ptBR": return "Medição precisa da pipeta de 1 ml";
                case "ko": return "1ml 스포이트 정밀 계량";
                case "it": return "Misurazione precisa della pipetta da 1 ml";
                default: return "1 ml dropper precision measurement";
            }
        }
    }
}
