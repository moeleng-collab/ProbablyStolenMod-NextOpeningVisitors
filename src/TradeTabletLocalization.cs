using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class TradeTabletLocalization
    {
        internal const string StockButtonKey = "ui.stockOnce";
        internal const string ProfitRowKey = "ui.profit";
        internal const string LockStockingKey = "ui.lockStocking";
        internal const string UnlockStockingKey = "ui.unlockStocking";

        private static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [StockButtonKey] = "Stock",
            [ProfitRowKey] = "Profit",
            [LockStockingKey] = "Lock stocking",
            [UnlockStockingKey] = "Unlock stocking",
        };

        private static readonly Dictionary<string, string> Chinese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [StockButtonKey] = "一键上货",
            [ProfitRowKey] = "利润",
            [LockStockingKey] = "锁定出售",
            [UnlockStockingKey] = "解锁出售",
        };

        private static readonly Dictionary<string, string> Japanese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [StockButtonKey] = "一括陳列",
            [ProfitRowKey] = "利益",
            [LockStockingKey] = "陳列を除外",
            [UnlockStockingKey] = "陳列を許可",
        };

        private static readonly Dictionary<string, string> German = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [StockButtonKey] = "Auffüllen",
            [ProfitRowKey] = "Gewinn",
            [LockStockingKey] = "Auffüllen sperren",
            [UnlockStockingKey] = "Auffüllen zulassen",
        };

        private static readonly Dictionary<string, string> Russian = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [StockButtonKey] = "Выложить",
            [ProfitRowKey] = "Прибыль",
            [LockStockingKey] = "Не выкладывать",
            [UnlockStockingKey] = "Снова выкладывать",
        };

        private static readonly Dictionary<string, string> French = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [StockButtonKey] = "Réapprovisionner",
            [ProfitRowKey] = "Bénéfice",
            [LockStockingKey] = "Exclure du réassort",
            [UnlockStockingKey] = "Autoriser le réassort",
        };

        private static readonly Dictionary<string, string> Spanish = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [StockButtonKey] = "Reponer",
            [ProfitRowKey] = "Beneficio",
            [LockStockingKey] = "No reponer",
            [UnlockStockingKey] = "Sí reponer",
        };

        private static readonly Dictionary<string, string> Polish = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [StockButtonKey] = "Uzupełnij",
            [ProfitRowKey] = "Zysk",
            [LockStockingKey] = "Nie uzupełniaj",
            [UnlockStockingKey] = "Uzupełniaj",
        };

        private static readonly Dictionary<string, string> BrazilianPortuguese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [StockButtonKey] = "Reposição",
            [ProfitRowKey] = "Lucro",
            [LockStockingKey] = "Não repor",
            [UnlockStockingKey] = "Repor de novo",
        };

        private static readonly Dictionary<string, string> Korean = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [StockButtonKey] = "원클릭 진열",
            [ProfitRowKey] = "이익",
            [LockStockingKey] = "진열 잠금",
            [UnlockStockingKey] = "진열 해제",
        };

        private static readonly Dictionary<string, string> Italian = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [StockButtonKey] = "Rifornisci",
            [ProfitRowKey] = "Profitto",
            [LockStockingKey] = "Escludi rifornimento",
            [UnlockStockingKey] = "Includi rifornimento",
        };

        private static readonly Dictionary<string, Dictionary<string, string>> Tables =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase)
            {
                { "en", English },
                { "zh", Chinese },
                { "ja", Japanese },
                { "de", German },
                { "ru", Russian },
                { "fr", French },
                { "es", Spanish },
                { "pl", Polish },
                { "ptBR", BrazilianPortuguese },
                { "ko", Korean },
                { "it", Italian },
            };

        internal static readonly string[] Locales =
        {
            "en", "zh", "ja", "de", "ru", "fr", "es", "pl", "ptBR", "ko", "it"
        };

        internal static string Get(string key, string localeCode)
        {
            string locale = ModLocalization.NormalizeLocale(localeCode);
            if (!Tables.TryGetValue(locale, out Dictionary<string, string>? table) || table == null)
                table = English;
            if (!table.TryGetValue(key, out string? text) || string.IsNullOrEmpty(text))
                text = English.TryGetValue(key, out string? fallback) ? fallback : key;
            return text;
        }

        internal static string StockButton(string localeCode) => Get(StockButtonKey, localeCode);

        internal static string ProfitRow(string localeCode) => Get(ProfitRowKey, localeCode);

        internal static string LockStocking(string localeCode) => Get(LockStockingKey, localeCode);

        internal static string UnlockStocking(string localeCode) => Get(UnlockStockingKey, localeCode);
    }
}
