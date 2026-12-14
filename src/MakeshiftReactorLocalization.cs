using System;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Tooltip copy for makeshift reactor enhancements (uncapped upgrades + store-wide charge).
    /// </summary>
    internal static class MakeshiftReactorLocalization
    {
        internal static string UpgradesLine(int upgrades, string? localeCode)
        {
            switch (ModLocalization.NormalizeLocale(localeCode))
            {
                case "zh": return "升级次数：" + upgrades + "（可无限升级）";
                case "ja": return "アップグレード回数：" + upgrades + "（上限なし）";
                case "de": return "Upgrades: " + upgrades + " (kein Limit)";
                case "ru": return "Улучшения: " + upgrades + " (без лимита)";
                case "fr": return "Améliorations : " + upgrades + " (illimité)";
                case "es": return "Mejoras: " + upgrades + " (sin límite)";
                case "pl": return "Ulepszenia: " + upgrades + " (bez limitu)";
                case "ptBR": return "Melhorias: " + upgrades + " (sem limite)";
                case "ko": return "업그레이드 횟수: " + upgrades + " (무제한)";
                case "it": return "Upgrade: " + upgrades + " (illimitati)";
                default: return "Upgrades: " + upgrades + " (uncapped)";
            }
        }

        internal static string ChargeLine(int charge, string? localeCode)
        {
            switch (ModLocalization.NormalizeLocale(localeCode))
            {
                case "zh": return "每晚为店内所有电池和可充电机器补充" + charge + "能量（不要求相邻）";
                case "ja": return "毎晩、店舗内のすべての電池と充電可能マシンに" + charge + "エネルギーを補給（隣接不要）";
                case "de": return "Lädt jede Nacht alle Batterien und aufladbaren Maschinen im Laden um " + charge + " (keine Nachbarschaft nötig)";
                case "ru": return "Каждую ночь заряжает все батареи и перезаряжаемые машины в магазине на " + charge + " (смежность не нужна)";
                case "fr": return "Recharge chaque nuit toutes les batteries et machines rechargeables du magasin de " + charge + " (adjacence non requise)";
                case "es": return "Cada noche recarga todas las baterías y máquinas recargables de la tienda con " + charge + " (sin adyacencia)";
                case "pl": return "Co noc ładuje wszystkie baterie i maszyny ładowalne w sklepie o " + charge + " (bez sąsiedztwa)";
                case "ptBR": return "Toda noite recarrega todas as baterias e máquinas recarregáveis da loja em " + charge + " (sem adjacência)";
                case "ko": return "매일 밤 가게 안의 모든 배터리와 충전 가능 기계에 " + charge + " 에너지를 보충합니다(인접 불필요)";
                case "it": return "Ogni notte ricarica di " + charge + " tutte le batterie e le macchine ricaricabili del negozio (senza adiacenza)";
                default: return "Each night charges all batteries and rechargeable machines in the store by " + charge + " (no adjacency required)";
            }
        }
    }
}
