using System;

namespace NextOpeningVisitors
{
    internal static class LargeChemJarLocalization
    {
        internal static string CurrentLocale()
        {
            try { return LocHelper.GetCurrentLocaleCode(); }
            catch { return LocHelper.ResolveStartupLocale(); }
        }

        internal static string ItemName(string id, string? localeCode = null)
        {
            bool zh = IsChinese(localeCode ?? CurrentLocale());
            if (id == LargeChemJarRules.DreamDustJarId)
                return zh ? "大罐梦尘" : "Large Jar of Dream Dust";
            if (id == LargeChemJarRules.CaffeinePillJarId)
                return zh ? "大罐咖啡因含片" : "Large Jar of Caffeine Tablets";
            return id;
        }

        internal static string ItemDescription(string id, string? localeCode = null)
        {
            bool zh = IsChinese(localeCode ?? CurrentLocale());
            if (id == LargeChemJarRules.DreamDustJarId)
                return zh ? "相当于 20 份梦尘。双击拆成散片，不能再合成。" : "Equal to 20 units of Dream Dust. Double-click to split; cannot be recombined.";
            if (id == LargeChemJarRules.CaffeinePillJarId)
                return zh ? "相当于 20 片咖啡因含片。双击拆成散片，不能再合成。" : "Equal to 20 Caffeine Tablets. Double-click to split; cannot be recombined.";
            return "";
        }

        internal static string BatchButton(string? localeCode = null)
        {
            return IsChinese(localeCode ?? CurrentLocale()) ? "批量产出" : "Batch Produce";
        }

        private static bool IsChinese(string? localeCode)
        {
            string locale = ModLocalization.NormalizeLocale(localeCode);
            return locale == "zh";
        }
    }
}
