using System;

namespace NextOpeningVisitors
{
    internal static class SelectiveAdsorbentLocalization
    {
        internal static string CurrentLocale()
        {
            try { return LocHelper.GetCurrentLocaleCode(); }
            catch { return LocHelper.ResolveStartupLocale(); }
        }

        internal static string ItemName(string id, string? localeCode = null)
        {
            bool zh = IsChinese(localeCode ?? CurrentLocale());
            if (id == SelectiveAdsorbentRules.HeavyMetalAdsorbentId)
                return zh ? "重金属吸附剂" : "Heavy-Metal Adsorbent";
            if (id == SelectiveAdsorbentRules.ChemicalContaminantAdsorbentId)
                return zh ? "化学污染物吸附剂" : "Chemical Contaminant Adsorbent";
            return id;
        }

        internal static string ItemDescription(string id, string? localeCode = null)
        {
            bool zh = IsChinese(localeCode ?? CurrentLocale());
            if (id == SelectiveAdsorbentRules.HeavyMetalAdsorbentId)
                return zh ? "对液体容器使用，只清除其中的重金属。" : "Use on a liquid container to remove only heavy metal.";
            if (id == SelectiveAdsorbentRules.ChemicalContaminantAdsorbentId)
                return zh ? "对液体容器使用，只清除其中的化学污染物。" : "Use on a liquid container to remove only chemical contaminant.";
            return "";
        }

        internal static string Prompt(SelectiveAdsorbentResultKind kind, string? localeCode = null)
        {
            bool zh = IsChinese(localeCode ?? CurrentLocale());
            switch (kind)
            {
                case SelectiveAdsorbentResultKind.NoTarget:
                    return zh ? "容器中没有可清除的目标杂质。" : "This container has no target contaminant to remove.";
                case SelectiveAdsorbentResultKind.NoDurability:
                    return zh ? "吸附剂已耗尽，无法清除杂质。" : "This adsorbent is spent and cannot remove contaminants.";
                case SelectiveAdsorbentResultKind.Complete:
                    return zh ? "已完全清除目标杂质。" : "The target contaminant was fully removed.";
                case SelectiveAdsorbentResultKind.Partial:
                    return zh ? "耐久不足，仅清除了部分目标杂质。" : "Not enough durability; only some of the target contaminant was removed.";
                default:
                    return "";
            }
        }

        private static bool IsChinese(string? localeCode)
        {
            string locale = ModLocalization.NormalizeLocale(localeCode);
            return locale == "zh";
        }
    }
}
