using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class FeatureSettingsLocalization
    {
        private static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.title"] = "Next Opening: Features",
            ["ui.intro"] = "Each toggle is saved globally for all saves. Open this mod's Modding gear panel to change settings, restore defaults, or apply.",
            ["ui.enableAll"] = "Enable all",
            ["ui.disableAll"] = "Disable all",
            ["ui.groupVisitors"] = "Visitors and phone",
            ["ui.groupForecasts"] = "Forecasts and item highlights",
            ["ui.groupAppraisal"] = "Appraisal and identity",
            ["ui.groupItems"] = "Items and manufacturing",
            ["ui.groupTrade"] = "Trade and counter",
            ["ui.groupDebug"] = "Debug",
            ["feature.VisitorPriority"] = "Prioritize suppliers and Odin next opening",
            ["feature.AppointmentDeduplication"] = "Merge duplicate appointments, keeping the earliest",
            ["feature.PhoneCooldownReset"] = "One-click phone cooldown reset",
            ["feature.PhoneDialogueText"] = "Next-opening phone dialogue text",
            ["feature.TradeForecast"] = "Trade crime and investigation forecast",
            ["feature.NightForecast"] = "Nightly crime and investigation forecast",
            ["feature.AutomaticEvidenceCleanup"] = "Automatic evidence-cleanup calls",
            ["feature.CustomerDemandHighlight"] = "Customer-demand item highlights",
            ["feature.SecurityInspectionHighlight"] = "Security-inspection item highlights",
            ["feature.GunsmithHighlight"] = "Gunsmith-order item highlights",
            ["feature.AutomaticAppraisalValue"] = "Automatic accurate appraisal values",
            ["feature.AppraisalDetails"] = "Magnifier authenticity, value and quality details",
            ["feature.BerryQualityMarker"] = "Appraised glowberry quality markers",
            ["feature.MagnifierAugDetection"] = "Magnifier augmented-human detection and reasons",
            ["feature.ArrivalIdentityAlert"] = "Augmented and wanted customer arrival alerts",
            ["feature.AmmoManufacturing"] = "Ammo manufacturing (retired)",
            ["feature.OneClickStocking"] = "One-click stocking",
            ["feature.TradeProfitRow"] = "Trade profit row",
            ["feature.PrinterChipConfig"] = "3D Printer Chip Config",
            ["feature.SelectiveContaminantAdsorbent"] = "Selective Contaminant Adsorbent",
            ["feature.PitcherFilterSwap"] = "Pitcher Filter Swap",
            ["feature.LargeChemJars"] = "Large Jars of Dream Dust and Caffeine Tablets",
            ["feature.LockedCrateAutoUnlock"] = "Double-Click Unlock Locked Supply Crates",
            ["feature.CommissaryNightAccess"] = "Restore Commissary Night Destination",
            ["feature.UndergroundExchangeEnhancements"] = "Underground Exchange Enhancements",
            ["feature.DebugLogging"] = "Debug Logging",
            ["feature.MakeshiftReactorEnhancements"] = "Makeshift Reactor Enhancements",
            ["feature.NutrifruitNudkaBrewing"] = "Nutrifruit Nudka Brewing",
            ["feature.ChemicalReactionSpeed"] = "Faster Chemical Reactions (10x)",
            ["feature.JacksonWednesdayExpansion"] = "Jackson Wednesday Expansion Visits",
            ["feature.SeedGeneEditor"] = "Seed Gene Editor (cheat, default off)",
            ["feature.CompactorFullPackAutoMove"] = "Auto-Move Full Compactor Packs",
            ["ui.lockedCrate.commandConfirm"] = "No matching keycard found. A command keycard will be consumed (highest stolen-goods heat first) to open this crate. Continue?",
            ["ui.stockingBudgetAllowance"] = "One-click stocking value limit",
            ["ui.stockingBudgetAllowance.tooltip"] = "Used only when one-click stocking is on. The official sale total after placement may reach the chosen cap, rounded down.",
            ["ui.stockingCap.atOrBelowBudget"] = "At or below customer budget",
            ["ui.stockingCap.above1Percent"] = "Up to 1% above",
            ["ui.stockingCap.above5Percent"] = "Up to 5% above",
            ["ui.stockingCap.above10Percent"] = "Up to 10% above",
        };
        private static readonly Dictionary<string, string> Chinese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.title"] = "Next Opening：功能开关",
            ["ui.intro"] = "每项设置全局保存、对所有存档生效。请在模组管理界面点齿轮打开设置，可恢复默认设置或应用。",
            ["ui.enableAll"] = "全部开启",
            ["ui.disableAll"] = "全部关闭",
            ["ui.groupVisitors"] = "访客与电话",
            ["ui.groupForecasts"] = "预测与物品高亮",
            ["ui.groupAppraisal"] = "鉴定与身份提醒",
            ["ui.groupItems"] = "物品与制造",
            ["ui.groupTrade"] = "交易与柜台",
            ["ui.groupDebug"] = "调试",
            ["feature.VisitorPriority"] = "供货商与奥丁下一次开店优先到访",
            ["feature.AppointmentDeduplication"] = "合并重复预约并保留最早时间",
            ["feature.PhoneCooldownReset"] = "电话联系人冷却一键清除",
            ["feature.PhoneDialogueText"] = "电话文案改为下一次开店",
            ["feature.TradeForecast"] = "交易案值与调查进度预测",
            ["feature.NightForecast"] = "夜间案值与调查进度预测",
            ["feature.AutomaticEvidenceCleanup"] = "调查满值自动清除来电",
            ["feature.CustomerDemandHighlight"] = "顾客需求物品高亮",
            ["feature.SecurityInspectionHighlight"] = "治安盘查物品高亮",
            ["feature.GunsmithHighlight"] = "武器定制与改造物品高亮",
            ["feature.AutomaticAppraisalValue"] = "放大镜自动填入真实估值",
            ["feature.AppraisalDetails"] = "放大镜真伪、价值与品质详情",
            ["feature.BerryQualityMarker"] = "荧光莓鉴定后品质标志",
            ["feature.MagnifierAugDetection"] = "放大镜改造人检测与理由",
            ["feature.ArrivalIdentityAlert"] = "改造体与通缉犯到店提醒",
            ["feature.AmmoManufacturing"] = "弹药制造（已下线）",
            ["feature.OneClickStocking"] = "一键上货",
            ["feature.TradeProfitRow"] = "交易利润栏",
            ["feature.PrinterChipConfig"] = "3D打印机芯片配置",
            ["feature.SelectiveContaminantAdsorbent"] = "污染物精准吸附",
            ["feature.PitcherFilterSwap"] = "水壶滤芯直接替换",
            ["feature.LargeChemJars"] = "大罐梦尘与咖啡因含片",
            ["feature.LockedCrateAutoUnlock"] = "双击上锁物资箱自动开锁",
            ["feature.CommissaryNightAccess"] = "恢复配给站夜间前往",
            ["feature.UndergroundExchangeEnhancements"] = "地下交易所增强",
            ["feature.DebugLogging"] = "调试日志",
            ["feature.MakeshiftReactorEnhancements"] = "简易反应堆增强",
            ["feature.NutrifruitNudkaBrewing"] = "营养果酿造努特加",
            ["feature.ChemicalReactionSpeed"] = "化学反应加速（10倍）",
            ["feature.JacksonWednesdayExpansion"] = "杰克逊周三扩容上门",
            ["feature.SeedGeneEditor"] = "种子基因编辑（作弊，默认关）",
            ["feature.CompactorFullPackAutoMove"] = "打包工具满包自动上柜",
            ["ui.lockedCrate.commandConfirm"] = "没有对应钥匙卡，将消耗一张指挥卡打开此箱（优先使用赃物热度更高的）。是否继续？",
            ["ui.stockingBudgetAllowance"] = "一键上货总价值上限",
            ["ui.stockingBudgetAllowance.tooltip"] = "仅在「一键上货」开启时生效。上柜后的官方总计可达到所选上限（向下取整）。",
            ["ui.stockingCap.atOrBelowBudget"] = "不高于顾客预算",
            ["ui.stockingCap.above1Percent"] = "高于 1%",
            ["ui.stockingCap.above5Percent"] = "高于 5%",
            ["ui.stockingCap.above10Percent"] = "高于 10%",
        };
        private static readonly Dictionary<string, string> Japanese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.title"] = "Next Opening：機能スイッチ",
            ["ui.intro"] = "各項目はすべてのセーブデータに共通して保存されます。設定の変更、初期化、適用はModdingの歯車から行います。",
            ["ui.enableAll"] = "すべて有効",
            ["ui.disableAll"] = "すべて無効",
            ["ui.groupVisitors"] = "来客と電話",
            ["ui.groupForecasts"] = "予測とアイテム強調",
            ["ui.groupAppraisal"] = "鑑定と身元警告",
            ["ui.groupItems"] = "アイテムと製造",
            ["ui.groupTrade"] = "取引とカウンター",
            ["ui.groupDebug"] = "デバッグ",
            ["feature.VisitorPriority"] = "次回開店時に仕入先とオーディンを優先",
            ["feature.AppointmentDeduplication"] = "重複予約をまとめ、最も早い時間を残す",
            ["feature.PhoneCooldownReset"] = "電話のクールダウンをワンクリック解除",
            ["feature.PhoneDialogueText"] = "電話文面を次回開店に変更",
            ["feature.TradeForecast"] = "取引の事件値と調査進度の予測",
            ["feature.NightForecast"] = "夜間の事件値と調査進度の予測",
            ["feature.AutomaticEvidenceCleanup"] = "調査上限時の自動証拠消去電話",
            ["feature.CustomerDemandHighlight"] = "客の需要アイテムを強調",
            ["feature.SecurityInspectionHighlight"] = "治安検査アイテムを強調",
            ["feature.GunsmithHighlight"] = "武器のカスタムと改造アイテムを強調",
            ["feature.AutomaticAppraisalValue"] = "拡大鏡で正確な鑑定値を自動入力",
            ["feature.AppraisalDetails"] = "拡大鏡の真贋・価値・品質の詳細",
            ["feature.BerryQualityMarker"] = "鑑定済みグロウベリーの品質マーク",
            ["feature.MagnifierAugDetection"] = "拡大鏡による強化人間の検出と理由",
            ["feature.ArrivalIdentityAlert"] = "強化人間・指名手配客の来店警告",
            ["feature.AmmoManufacturing"] = "弾薬の製造（終了）",
            ["feature.OneClickStocking"] = "ワンクリック陳列",
            ["feature.TradeProfitRow"] = "取引利益表示",
            ["feature.PrinterChipConfig"] = "3Dプリンターチップ設定",
            ["feature.SelectiveContaminantAdsorbent"] = "汚染物質の精密吸着",
            ["feature.PitcherFilterSwap"] = "ピッチャーフィルターの直接交換",
            ["feature.LargeChemJars"] = "大瓶の夢塵とカフェイン錠",
            ["feature.LockedCrateAutoUnlock"] = "ダブルクリックで施錠物資箱を解錠",
            ["feature.CommissaryNightAccess"] = "配給所への夜間アクセスを復元",
            ["feature.UndergroundExchangeEnhancements"] = "地下取引所の強化",
            ["feature.DebugLogging"] = "デバッグログ",
            ["feature.MakeshiftReactorEnhancements"] = "簡易原子炉の強化",
            ["feature.NutrifruitNudkaBrewing"] = "栄養果でヌドカ醸造",
            ["feature.ChemicalReactionSpeed"] = "化学反応の加速（10倍）",
            ["feature.JacksonWednesdayExpansion"] = "ジャクソン水曜拡張訪問",
            ["feature.SeedGeneEditor"] = "種子遺伝子編集（チート・既定オフ）",
            ["feature.CompactorFullPackAutoMove"] = "圧縮ツール満杯パック自動搬出",
            ["ui.lockedCrate.commandConfirm"] = "対応するキーカードがありません。コマンドカードを消費してこの箱を開けます（盗品熱が高いもの優先）。続行しますか？",
            ["ui.stockingBudgetAllowance"] = "ワンクリック陳列の合計金額上限",
            ["ui.stockingBudgetAllowance.tooltip"] = "「ワンクリック陳列」がオンのときだけ使います。陳列後の公式合計は、切り下げた選択上限まで達することがあります。",
            ["ui.stockingCap.atOrBelowBudget"] = "顧客予算以下",
            ["ui.stockingCap.above1Percent"] = "1%超過まで",
            ["ui.stockingCap.above5Percent"] = "5%超過まで",
            ["ui.stockingCap.above10Percent"] = "10%超過まで",
        };
        private static readonly Dictionary<string, string> German = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.title"] = "Next Opening: Funktionen",
            ["ui.intro"] = "Jede Option wird global für alle Spielstände gespeichert. Änderungen, Standardwerte und Übernehmen finden Sie über das Zahnrad in der Modding-Verwaltung.",
            ["ui.enableAll"] = "Alle aktivieren",
            ["ui.disableAll"] = "Alle deaktivieren",
            ["ui.groupVisitors"] = "Besucher und Telefon",
            ["ui.groupForecasts"] = "Prognosen und Gegenstandsmarkierung",
            ["ui.groupAppraisal"] = "Prüfung und Identität",
            ["ui.groupItems"] = "Gegenstände und Herstellung",
            ["ui.groupTrade"] = "Handel und Theke",
            ["ui.groupDebug"] = "Debug",
            ["feature.VisitorPriority"] = "Lieferanten und Odin bei der nächsten Öffnung bevorzugen",
            ["feature.AppointmentDeduplication"] = "Doppelte Termine zusammenführen und den frühesten behalten",
            ["feature.PhoneCooldownReset"] = "Telefon-Abklingzeiten mit einem Klick löschen",
            ["feature.PhoneDialogueText"] = "Telefondialog auf nächste Öffnung umstellen",
            ["feature.TradeForecast"] = "Prognose zu Handelsstraftaten und Ermittlungen",
            ["feature.NightForecast"] = "Nächtliche Prognose zu Straftaten und Ermittlungen",
            ["feature.AutomaticEvidenceCleanup"] = "Automatische Anrufe zur Beweismittelbeseitigung",
            ["feature.CustomerDemandHighlight"] = "Markierung der von Kunden nachgefragten Gegenstände",
            ["feature.SecurityInspectionHighlight"] = "Markierung der Gegenstände für Sicherheitskontrollen",
            ["feature.GunsmithHighlight"] = "Markierung der Gegenstände für Waffenschmiedaufträge",
            ["feature.AutomaticAppraisalValue"] = "Automatische genaue Prüfungswerte",
            ["feature.AppraisalDetails"] = "Echtheit, Wert und Qualität unter der Lupe",
            ["feature.BerryQualityMarker"] = "Qualitätsmarkierungen geprüfter Glow Berries",
            ["feature.MagnifierAugDetection"] = "Erkennung Augmentierter unter der Lupe samt Begründung",
            ["feature.ArrivalIdentityAlert"] = "Ankunftshinweise für augmentierte und gesuchte Kunden",
            ["feature.AmmoManufacturing"] = "Munitionsherstellung (eingestellt)",
            ["feature.OneClickStocking"] = "Ein-Klick-Auffüllen",
            ["feature.TradeProfitRow"] = "Handelsgewinnzeile",
            ["feature.PrinterChipConfig"] = "3D-Drucker-Chip-Konfiguration",
            ["feature.SelectiveContaminantAdsorbent"] = "Selektive Schadstoffadsorption",
            ["feature.PitcherFilterSwap"] = "Direkter Kannenfilter-Tausch",
            ["feature.LargeChemJars"] = "Große Gläser mit Traumstaub und Koffeintabletten",
            ["feature.LockedCrateAutoUnlock"] = "Doppelklick: Verschlossene Vorratskisten öffnen",
            ["feature.CommissaryNightAccess"] = "Kommissariat nachts wieder freischalten",
            ["feature.UndergroundExchangeEnhancements"] = "Erweiterungen der Untergrundbörse",
            ["feature.DebugLogging"] = "Debug-Protokollierung",
            ["feature.MakeshiftReactorEnhancements"] = "Behelfskernreaktor-Verbesserungen",
            ["feature.NutrifruitNudkaBrewing"] = "Nutrifruit-Nudka-Brauen",
            ["feature.ChemicalReactionSpeed"] = "Schnellere chemische Reaktionen (10×)",
            ["feature.JacksonWednesdayExpansion"] = "Jackson Mittwochs-Erweiterungsbesuche",
            ["feature.SeedGeneEditor"] = "Samen-Gen-Editor (Cheat, standard aus)",
            ["feature.CompactorFullPackAutoMove"] = "Volle Verdichter-Pakete automatisch auslagern",
            ["ui.lockedCrate.commandConfirm"] = "Keine passende Keycard gefunden. Eine Befehlskarte wird verbraucht (höchste Diebesgut-Hitze zuerst), um diese Kiste zu öffnen. Fortfahren?",
            ["ui.stockingBudgetAllowance"] = "Wertobergrenze für Ein-Klick-Auffüllen",
            ["ui.stockingBudgetAllowance.tooltip"] = "Gilt nur, wenn Ein-Klick-Auffüllen eingeschaltet ist. Die offizielle Verkaufssumme nach dem Platzieren darf die abgerundete Obergrenze erreichen.",
            ["ui.stockingCap.atOrBelowBudget"] = "Nicht über dem Kundenbudget",
            ["ui.stockingCap.above1Percent"] = "Bis 1 % darüber",
            ["ui.stockingCap.above5Percent"] = "Bis 5 % darüber",
            ["ui.stockingCap.above10Percent"] = "Bis 10 % darüber",
        };
        private static readonly Dictionary<string, string> Russian = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.title"] = "Next Opening: функции",
            ["ui.intro"] = "Каждый переключатель сохраняется глобально для всех записей. Откройте шестерёнку в меню модов, чтобы изменить настройки, сбросить их или применить.",
            ["ui.enableAll"] = "Включить все",
            ["ui.disableAll"] = "Отключить все",
            ["ui.groupVisitors"] = "Посетители и телефон",
            ["ui.groupForecasts"] = "Прогнозы и подсветка предметов",
            ["ui.groupAppraisal"] = "Оценка и личность",
            ["ui.groupItems"] = "Предметы и производство",
            ["ui.groupTrade"] = "Торговля и прилавок",
            ["ui.groupDebug"] = "Отладка",
            ["feature.VisitorPriority"] = "Приоритет поставщикам и Одину при следующем открытии",
            ["feature.AppointmentDeduplication"] = "Объединять повторяющиеся записи, оставляя самое раннее время",
            ["feature.PhoneCooldownReset"] = "Сброс телефонной перезарядки одним нажатием",
            ["feature.PhoneDialogueText"] = "Тексты звонков про следующее открытие",
            ["feature.TradeForecast"] = "Прогноз торговых преступлений и расследования",
            ["feature.NightForecast"] = "Ночной прогноз преступлений и расследования",
            ["feature.AutomaticEvidenceCleanup"] = "Автоматические звонки для очистки улик",
            ["feature.CustomerDemandHighlight"] = "Подсветка предметов по спросу клиентов",
            ["feature.SecurityInspectionHighlight"] = "Подсветка предметов для проверок безопасности",
            ["feature.GunsmithHighlight"] = "Подсветка предметов заказов оружейника",
            ["feature.AutomaticAppraisalValue"] = "Автоматическая подстановка точной оценки",
            ["feature.AppraisalDetails"] = "Сведения о подлинности, стоимости и качестве под лупой",
            ["feature.BerryQualityMarker"] = "Метки качества оценённых светящихся ягод",
            ["feature.MagnifierAugDetection"] = "Обнаружение аугментированных под лупой и причины",
            ["feature.ArrivalIdentityAlert"] = "Оповещения о приходе аугментированных и разыскиваемых клиентов",
            ["feature.AmmoManufacturing"] = "Производство боеприпасов (снято)",
            ["feature.OneClickStocking"] = "Выкладка в один клик",
            ["feature.TradeProfitRow"] = "Строка прибыли",
            ["feature.PrinterChipConfig"] = "Настройка чипов 3D-принтера",
            ["feature.SelectiveContaminantAdsorbent"] = "Точная адсорбция загрязнителей",
            ["feature.PitcherFilterSwap"] = "Прямая замена фильтра кувшина",
            ["feature.LargeChemJars"] = "Большие банки с пылью снов и кофеиновыми таблетками",
            ["feature.LockedCrateAutoUnlock"] = "Открытие запертых ящиков двойным щелчком",
            ["feature.CommissaryNightAccess"] = "Вернуть ночной доступ к комиссариату",
            ["feature.UndergroundExchangeEnhancements"] = "Улучшения подпольной биржи",
            ["feature.DebugLogging"] = "Отладочный журнал",
            ["feature.MakeshiftReactorEnhancements"] = "Улучшения импровизированного реактора",
            ["feature.NutrifruitNudkaBrewing"] = "Варка нудки из нутрифрукта",
            ["feature.ChemicalReactionSpeed"] = "Ускорение химических реакций (×10)",
            ["feature.JacksonWednesdayExpansion"] = "Средовые визиты Джексона с расширениями",
            ["feature.SeedGeneEditor"] = "Редактор генов семян (чит, по умолчанию выкл.)",
            ["feature.CompactorFullPackAutoMove"] = "Автовынос полных пакетов прессовщика",
            ["ui.lockedCrate.commandConfirm"] = "Нет подходящей карты-ключа. Будет использована командная карта (сначала с большей теплотой краденого). Продолжить?",
            ["ui.stockingBudgetAllowance"] = "Предел суммы выкладки в один клик",
            ["ui.stockingBudgetAllowance.tooltip"] = "Действует только при включённой выкладке в один клик. Официальная сумма после размещения может достичь выбранного предела с округлением вниз.",
            ["ui.stockingCap.atOrBelowBudget"] = "Не выше бюджета покупателя",
            ["ui.stockingCap.above1Percent"] = "Выше на 1%",
            ["ui.stockingCap.above5Percent"] = "Выше на 5%",
            ["ui.stockingCap.above10Percent"] = "Выше на 10%",
        };
        private static readonly Dictionary<string, string> French = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.title"] = "Next Opening : fonctionnalités",
            ["ui.intro"] = "Chaque option est enregistrée globalement pour toutes les parties. Ouvrez l’icône d’engrenage de l’écran Mods pour modifier, restaurer ou appliquer les réglages.",
            ["ui.enableAll"] = "Tout activer",
            ["ui.disableAll"] = "Tout désactiver",
            ["ui.groupVisitors"] = "Visiteurs et téléphone",
            ["ui.groupForecasts"] = "Prévisions et surbrillance des objets",
            ["ui.groupAppraisal"] = "Expertise et identité",
            ["ui.groupItems"] = "Objets et fabrication",
            ["ui.groupTrade"] = "Commerce et comptoir",
            ["ui.groupDebug"] = "Débogage",
            ["feature.VisitorPriority"] = "Prioriser les fournisseurs et Odin à la prochaine ouverture",
            ["feature.AppointmentDeduplication"] = "Fusionner les rendez-vous en double en conservant le plus tôt",
            ["feature.PhoneCooldownReset"] = "Effacement des délais téléphoniques en un clic",
            ["feature.PhoneDialogueText"] = "Dialogues téléphoniques à la prochaine ouverture",
            ["feature.TradeForecast"] = "Prévision des délits commerciaux et de l’enquête",
            ["feature.NightForecast"] = "Prévision nocturne des délits et de l’enquête",
            ["feature.AutomaticEvidenceCleanup"] = "Appels automatiques d’effacement des preuves",
            ["feature.CustomerDemandHighlight"] = "Surbrillance des objets demandés par les clients",
            ["feature.SecurityInspectionHighlight"] = "Surbrillance des objets de contrôle de sécurité",
            ["feature.GunsmithHighlight"] = "Surbrillance des objets de commande d’armurier",
            ["feature.AutomaticAppraisalValue"] = "Valeurs d’expertise exactes remplies automatiquement",
            ["feature.AppraisalDetails"] = "Détails d’authenticité, de valeur et de qualité à la loupe",
            ["feature.BerryQualityMarker"] = "Marqueurs de qualité des baies lumineuses expertisées",
            ["feature.MagnifierAugDetection"] = "Détection des humains augmentés à la loupe et motifs",
            ["feature.ArrivalIdentityAlert"] = "Alertes d’arrivée des clients augmentés et recherchés",
            ["feature.AmmoManufacturing"] = "Fabrication de munitions (retirée)",
            ["feature.OneClickStocking"] = "Réapprovisionnement en un clic",
            ["feature.TradeProfitRow"] = "Ligne de bénéfice",
            ["feature.PrinterChipConfig"] = "Configuration des puces d’imprimante 3D",
            ["feature.SelectiveContaminantAdsorbent"] = "Adsorption sélective des contaminants",
            ["feature.PitcherFilterSwap"] = "Remplacement direct du filtre du pichet",
            ["feature.LargeChemJars"] = "Grands pots de poussière de rêve et de comprimés de caféine",
            ["feature.LockedCrateAutoUnlock"] = "Déverrouiller les caisses verrouillées par double-clic",
            ["feature.CommissaryNightAccess"] = "Rétablir l’accès nocturne au commissariat",
            ["feature.UndergroundExchangeEnhancements"] = "Améliorations de la bourse clandestine",
            ["feature.DebugLogging"] = "Journal de débogage",
            ["feature.MakeshiftReactorEnhancements"] = "Améliorations du réacteur de fortune",
            ["feature.NutrifruitNudkaBrewing"] = "Brassage de nudka au nutrifruit",
            ["feature.ChemicalReactionSpeed"] = "Réactions chimiques accélérées (×10)",
            ["feature.JacksonWednesdayExpansion"] = "Visites d’extension du mercredi (Jackson)",
            ["feature.SeedGeneEditor"] = "Éditeur de gènes de graines (cheat, désactivé par défaut)",
            ["feature.CompactorFullPackAutoMove"] = "Sortie auto des paquets pleins du compacteur",
            ["ui.lockedCrate.commandConfirm"] = "Aucune carte-clé correspondante. Une carte de commandement sera consommée (chaleur de butin la plus élevée d'abord) pour ouvrir cette caisse. Continuer ?",
            ["ui.stockingBudgetAllowance"] = "Plafond de valeur du réapprovisionnement en un clic",
            ["ui.stockingBudgetAllowance.tooltip"] = "Utilisé uniquement lorsque le réapprovisionnement en un clic est activé. Le total officiel après placement peut atteindre le plafond choisi, arrondi à l’inférieur.",
            ["ui.stockingCap.atOrBelowBudget"] = "Pas au-dessus du budget du client",
            ["ui.stockingCap.above1Percent"] = "Jusqu’à 1 % au-dessus",
            ["ui.stockingCap.above5Percent"] = "Jusqu’à 5 % au-dessus",
            ["ui.stockingCap.above10Percent"] = "Jusqu’à 10 % au-dessus",
        };
        private static readonly Dictionary<string, string> Spanish = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.title"] = "Next Opening: funciones",
            ["ui.intro"] = "Cada opción se guarda de forma global para todas las partidas. Abre el engranaje de la gestión de mods para cambiar, restaurar o aplicar los ajustes.",
            ["ui.enableAll"] = "Activar todo",
            ["ui.disableAll"] = "Desactivar todo",
            ["ui.groupVisitors"] = "Visitantes y teléfono",
            ["ui.groupForecasts"] = "Pronósticos y resaltado de objetos",
            ["ui.groupAppraisal"] = "Tasación e identidad",
            ["ui.groupItems"] = "Objetos y fabricación",
            ["ui.groupTrade"] = "Comercio y mostrador",
            ["ui.groupDebug"] = "Depuración",
            ["feature.VisitorPriority"] = "Priorizar a proveedores y a Odín en la próxima apertura",
            ["feature.AppointmentDeduplication"] = "Fusionar citas duplicadas y conservar la más temprana",
            ["feature.PhoneCooldownReset"] = "Restablecer de un clic los tiempos de espera del teléfono",
            ["feature.PhoneDialogueText"] = "Textos telefónicos de la próxima apertura",
            ["feature.TradeForecast"] = "Pronóstico de delitos comerciales y de la investigación",
            ["feature.NightForecast"] = "Pronóstico nocturno de delitos y de la investigación",
            ["feature.AutomaticEvidenceCleanup"] = "Llamadas automáticas de limpieza de pruebas",
            ["feature.CustomerDemandHighlight"] = "Resaltado de objetos pedidos por clientes",
            ["feature.SecurityInspectionHighlight"] = "Resaltado de objetos de inspección de seguridad",
            ["feature.GunsmithHighlight"] = "Resaltado de objetos de encargos del armero",
            ["feature.AutomaticAppraisalValue"] = "Valores de tasación exactos rellenados automáticamente",
            ["feature.AppraisalDetails"] = "Detalles de autenticidad, valor y calidad con la lupa",
            ["feature.BerryQualityMarker"] = "Marcadores de calidad de bayas luminosas tasadas",
            ["feature.MagnifierAugDetection"] = "Detección de humanos aumentados con la lupa y motivos",
            ["feature.ArrivalIdentityAlert"] = "Alertas de llegada de clientes aumentados y buscados",
            ["feature.AmmoManufacturing"] = "Fabricación de munición (retirada)",
            ["feature.OneClickStocking"] = "Reposición en un clic",
            ["feature.TradeProfitRow"] = "Fila de beneficio",
            ["feature.PrinterChipConfig"] = "Configuración de chips de impresora 3D",
            ["feature.SelectiveContaminantAdsorbent"] = "Adsorción selectiva de contaminantes",
            ["feature.PitcherFilterSwap"] = "Sustitución directa del filtro de la jarra",
            ["feature.LargeChemJars"] = "Tarros grandes de polvo de ensueño y pastillas de cafeína",
            ["feature.LockedCrateAutoUnlock"] = "Abrir cajas de suministro cerradas con doble clic",
            ["feature.CommissaryNightAccess"] = "Restaurar el acceso nocturno al comisariato",
            ["feature.UndergroundExchangeEnhancements"] = "Mejoras del intercambio clandestino",
            ["feature.DebugLogging"] = "Registro de depuración",
            ["feature.MakeshiftReactorEnhancements"] = "Mejoras del reactor improvisado",
            ["feature.NutrifruitNudkaBrewing"] = "Elaboración de nudka con nutrifruit",
            ["feature.ChemicalReactionSpeed"] = "Reacciones químicas aceleradas (×10)",
            ["feature.JacksonWednesdayExpansion"] = "Visitas de ampliación de Jackson los miércoles",
            ["feature.SeedGeneEditor"] = "Editor de genes de semillas (truco, desactivado por defecto)",
            ["feature.CompactorFullPackAutoMove"] = "Sacar automáticamente paquetes llenos del compactador",
            ["ui.lockedCrate.commandConfirm"] = "No hay tarjeta llave coincidente. Se consumirá una tarjeta de mando (mayor calor de botín primero) para abrir esta caja. ¿Continuar?",
            ["ui.stockingBudgetAllowance"] = "Límite de valor de la reposición en un clic",
            ["ui.stockingBudgetAllowance.tooltip"] = "Solo se usa cuando la reposición en un clic está activada. El total oficial tras colocar puede alcanzar el límite elegido, redondeado hacia abajo.",
            ["ui.stockingCap.atOrBelowBudget"] = "No superior al presupuesto del cliente",
            ["ui.stockingCap.above1Percent"] = "Hasta un 1 % por encima",
            ["ui.stockingCap.above5Percent"] = "Hasta un 5 % por encima",
            ["ui.stockingCap.above10Percent"] = "Hasta un 10 % por encima",
        };
        private static readonly Dictionary<string, string> Polish = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.title"] = "Next Opening: funkcje",
            ["ui.intro"] = "Każda opcja jest zapisywana globalnie dla wszystkich zapisów. Otwórz ikonę koła zębatego w menedżerze modów, aby zmienić, przywrócić lub zastosować ustawienia.",
            ["ui.enableAll"] = "Włącz wszystko",
            ["ui.disableAll"] = "Wyłącz wszystko",
            ["ui.groupVisitors"] = "Goście i telefon",
            ["ui.groupForecasts"] = "Prognozy i podświetlenie przedmiotów",
            ["ui.groupAppraisal"] = "Wycena i tożsamość",
            ["ui.groupItems"] = "Przedmioty i produkcja",
            ["ui.groupTrade"] = "Handel i lada",
            ["ui.groupDebug"] = "Debugowanie",
            ["feature.VisitorPriority"] = "Priorytet dla dostawców i Odina przy następnym otwarciu",
            ["feature.AppointmentDeduplication"] = "Scalaj zdublowane wizyty, zachowując najwcześniejszy termin",
            ["feature.PhoneCooldownReset"] = "Jednym kliknięciem usuń czas odnowienia telefonu",
            ["feature.PhoneDialogueText"] = "Teksty telefoniczne o następnym otwarciu",
            ["feature.TradeForecast"] = "Prognoza przestępstw handlowych i śledztwa",
            ["feature.NightForecast"] = "Nocna prognoza przestępstw i śledztwa",
            ["feature.AutomaticEvidenceCleanup"] = "Automatyczne połączenia czyszczenia dowodów",
            ["feature.CustomerDemandHighlight"] = "Podświetlenie przedmiotów żądanych przez klientów",
            ["feature.SecurityInspectionHighlight"] = "Podświetlenie przedmiotów kontroli bezpieczeństwa",
            ["feature.GunsmithHighlight"] = "Podświetlenie przedmiotów zleceń rusznikarza",
            ["feature.AutomaticAppraisalValue"] = "Automatyczne wpisywanie dokładnej wyceny",
            ["feature.AppraisalDetails"] = "Szczegóły autentyczności, wartości i jakości pod lupą",
            ["feature.BerryQualityMarker"] = "Znaczniki jakości wycenionych świetlistych jagód",
            ["feature.MagnifierAugDetection"] = "Wykrywanie augmentowanych pod lupą i powody",
            ["feature.ArrivalIdentityAlert"] = "Alerty przybycia klientów augmentowanych i poszukiwanych",
            ["feature.AmmoManufacturing"] = "Produkcja amunicji (wycofana)",
            ["feature.OneClickStocking"] = "Uzupełnianie jednym kliknięciem",
            ["feature.TradeProfitRow"] = "Wiersz zysku",
            ["feature.PrinterChipConfig"] = "Konfiguracja chipów drukarki 3D",
            ["feature.SelectiveContaminantAdsorbent"] = "Selektywna adsorpcja zanieczyszczeń",
            ["feature.PitcherFilterSwap"] = "Bezpośrednia wymiana filtra dzbanka",
            ["feature.LargeChemJars"] = "Duże słoje pyłu snów i tabletek kofeinowych",
            ["feature.LockedCrateAutoUnlock"] = "Odblokuj zasoby dwukrotnym kliknięciem",
            ["feature.CommissaryNightAccess"] = "Przywróć nocny dostęp do komisariatu",
            ["feature.UndergroundExchangeEnhancements"] = "Ulepszenia podziemnej giełdy",
            ["feature.DebugLogging"] = "Dziennik debugowania",
            ["feature.MakeshiftReactorEnhancements"] = "Ulepszenia prowizorycznego reaktora",
            ["feature.NutrifruitNudkaBrewing"] = "Warzenie nudki z nutrifruit",
            ["feature.ChemicalReactionSpeed"] = "Przyspieszone reakcje chemiczne (×10)",
            ["feature.JacksonWednesdayExpansion"] = "Środowe wizyty Jacksona z rozbudową",
            ["feature.SeedGeneEditor"] = "Edytor genów nasion (cheat, domyślnie wyłączony)",
            ["feature.CompactorFullPackAutoMove"] = "Auto-wynos pełnych paczek kompaktora",
            ["ui.lockedCrate.commandConfirm"] = "Brak pasującej karty dostępu. Zostanie zużyta karta dowodzenia (najpierw wyższe ciepło kradzieży), by otworzyć tę skrzynię. Kontynuować?",
            ["ui.stockingBudgetAllowance"] = "Limit wartości uzupełniania jednym kliknięciem",
            ["ui.stockingBudgetAllowance.tooltip"] = "Działa tylko przy włączonym uzupełnianiu jednym kliknięciem. Oficjalna suma po wystawieniu może osiągnąć wybrany limit zaokrąglony w dół.",
            ["ui.stockingCap.atOrBelowBudget"] = "Nie wyżej niż budżet klienta",
            ["ui.stockingCap.above1Percent"] = "Do 1% powyżej",
            ["ui.stockingCap.above5Percent"] = "Do 5% powyżej",
            ["ui.stockingCap.above10Percent"] = "Do 10% powyżej",
        };
        private static readonly Dictionary<string, string> BrazilianPortuguese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.title"] = "Next Opening: recursos",
            ["ui.intro"] = "Cada opção é salva de forma global para todos os saves. Abra o ícone de engrenagem da gestão de mods para alterar, restaurar ou aplicar as configurações.",
            ["ui.enableAll"] = "Ativar tudo",
            ["ui.disableAll"] = "Desativar tudo",
            ["ui.groupVisitors"] = "Visitantes e telefone",
            ["ui.groupForecasts"] = "Previsões e destaque de itens",
            ["ui.groupAppraisal"] = "Avaliação e identidade",
            ["ui.groupItems"] = "Itens e fabricação",
            ["ui.groupTrade"] = "Comércio e balcão",
            ["ui.groupDebug"] = "Depuração",
            ["feature.VisitorPriority"] = "Priorizar fornecedores e Odin na próxima abertura",
            ["feature.AppointmentDeduplication"] = "Unir compromissos duplicados, mantendo o mais cedo",
            ["feature.PhoneCooldownReset"] = "Limpar recargas do telefone com um clique",
            ["feature.PhoneDialogueText"] = "Textos de telefone da próxima abertura",
            ["feature.TradeForecast"] = "Previsão de crimes comerciais e da investigação",
            ["feature.NightForecast"] = "Previsão noturna de crimes e da investigação",
            ["feature.AutomaticEvidenceCleanup"] = "Chamadas automáticas de limpeza de provas",
            ["feature.CustomerDemandHighlight"] = "Destaque de itens pedidos pelos clientes",
            ["feature.SecurityInspectionHighlight"] = "Destaque de itens de inspeção de segurança",
            ["feature.GunsmithHighlight"] = "Destaque de itens de encomenda do armeiro",
            ["feature.AutomaticAppraisalValue"] = "Valores exatos de avaliação preenchidos automaticamente",
            ["feature.AppraisalDetails"] = "Detalhes de autenticidade, valor e qualidade na lupa",
            ["feature.BerryQualityMarker"] = "Marcadores de qualidade das bagas brilhantes avaliadas",
            ["feature.MagnifierAugDetection"] = "Detecção de humanos aprimorados na lupa e motivos",
            ["feature.ArrivalIdentityAlert"] = "Alertas de chegada de clientes aprimorados e procurados",
            ["feature.AmmoManufacturing"] = "Fabricação de munição (descontinuada)",
            ["feature.OneClickStocking"] = "Reposição em um clique",
            ["feature.TradeProfitRow"] = "Linha de lucro",
            ["feature.PrinterChipConfig"] = "Configuração de chips da impressora 3D",
            ["feature.SelectiveContaminantAdsorbent"] = "Adsorção seletiva de contaminantes",
            ["feature.PitcherFilterSwap"] = "Troca direta do filtro da jarra",
            ["feature.LargeChemJars"] = "Grandes potes de poeira dos sonhos e comprimidos de cafeína",
            ["feature.LockedCrateAutoUnlock"] = "Destrancar caixas de suprimentos com clique duplo",
            ["feature.CommissaryNightAccess"] = "Restaurar acesso noturno ao commissary",
            ["feature.UndergroundExchangeEnhancements"] = "Melhorias da bolsa subterrânea",
            ["feature.DebugLogging"] = "Registro de depuração",
            ["feature.MakeshiftReactorEnhancements"] = "Melhorias do reator improvisado",
            ["feature.NutrifruitNudkaBrewing"] = "Fermentação de nudka com nutrifruit",
            ["feature.ChemicalReactionSpeed"] = "Reações químicas aceleradas (10×)",
            ["feature.JacksonWednesdayExpansion"] = "Visitas de expansão de Jackson às quartas",
            ["feature.SeedGeneEditor"] = "Editor de genes de sementes (cheat, desligado por padrão)",
            ["feature.CompactorFullPackAutoMove"] = "Remover automaticamente pacotes cheios do compactador",
            ["ui.lockedCrate.commandConfirm"] = "Nenhum cartão-chave correspondente. Um cartão de comando será consumido (maior calor de bens roubados primeiro) para abrir esta caixa. Continuar?",
            ["ui.stockingBudgetAllowance"] = "Limite de valor da reposição em um clique",
            ["ui.stockingBudgetAllowance.tooltip"] = "Usado apenas quando a reposição em um clique está ligada. O total oficial após a colocação pode chegar ao limite escolhido, arredondado para baixo.",
            ["ui.stockingCap.atOrBelowBudget"] = "Não acima do orçamento do cliente",
            ["ui.stockingCap.above1Percent"] = "Até 1% acima",
            ["ui.stockingCap.above5Percent"] = "Até 5% acima",
            ["ui.stockingCap.above10Percent"] = "Até 10% acima",
        };
        private static readonly Dictionary<string, string> Korean = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.title"] = "Next Opening: 기능 설정",
            ["ui.intro"] = "각 항목은 모든 저장 파일에 공통으로 저장됩니다. 모드 관리의 톱니바퀴에서 설정을 변경하거나 기본값으로 되돌리거나 적용할 수 있습니다.",
            ["ui.enableAll"] = "모두 켜기",
            ["ui.disableAll"] = "모두 끄기",
            ["ui.groupVisitors"] = "방문객과 전화",
            ["ui.groupForecasts"] = "예측과 아이템 강조",
            ["ui.groupAppraisal"] = "감정과 신원 알림",
            ["ui.groupItems"] = "아이템과 제조",
            ["ui.groupTrade"] = "거래와 카운터",
            ["ui.groupDebug"] = "디버그",
            ["feature.VisitorPriority"] = "다음 개점 시 공급업체와 오딘 우선",
            ["feature.AppointmentDeduplication"] = "중복 예약을 합치고 가장 이른 시간을 유지",
            ["feature.PhoneCooldownReset"] = "전화 재사용 시간 원클릭 초기화",
            ["feature.PhoneDialogueText"] = "전화 문구를 다음 개점으로 변경",
            ["feature.TradeForecast"] = "거래 사건값과 조사 진행 예측",
            ["feature.NightForecast"] = "야간 사건값과 조사 진행 예측",
            ["feature.AutomaticEvidenceCleanup"] = "조사 한도 도달 시 자동 증거 제거 전화",
            ["feature.CustomerDemandHighlight"] = "고객 수요 아이템 강조",
            ["feature.SecurityInspectionHighlight"] = "치안 검색 아이템 강조",
            ["feature.GunsmithHighlight"] = "무기 제작·개조 아이템 강조",
            ["feature.AutomaticAppraisalValue"] = "확대경에서 정확한 감정값을 자동 입력",
            ["feature.AppraisalDetails"] = "확대경 진위·가치·품질 상세",
            ["feature.BerryQualityMarker"] = "감정한 형광베리 품질 표시",
            ["feature.MagnifierAugDetection"] = "확대경 개조 인간 감지와 이유",
            ["feature.ArrivalIdentityAlert"] = "개조·수배 고객 방문 알림",
            ["feature.AmmoManufacturing"] = "탄약 제조(중단)",
            ["feature.OneClickStocking"] = "원클릭 진열",
            ["feature.TradeProfitRow"] = "거래 이익란",
            ["feature.PrinterChipConfig"] = "3D 프린터 칩 구성",
            ["feature.SelectiveContaminantAdsorbent"] = "오염물질 정밀 흡착",
            ["feature.PitcherFilterSwap"] = "피처 필터 직접 교체",
            ["feature.LargeChemJars"] = "대용량 꿈의 가루와 카페인 정제",
            ["feature.LockedCrateAutoUnlock"] = "더블클릭으로 잠긴 보급 상자 열기",
            ["feature.CommissaryNightAccess"] = "배급소 야간 목적지 복원",
            ["feature.UndergroundExchangeEnhancements"] = "지하 거래소 강화",
            ["feature.DebugLogging"] = "디버그 로그",
            ["feature.MakeshiftReactorEnhancements"] = "간이 원자로 강화",
            ["feature.NutrifruitNudkaBrewing"] = "영양과로 누드카 양조",
            ["feature.ChemicalReactionSpeed"] = "화학 반응 가속 (10배)",
            ["feature.JacksonWednesdayExpansion"] = "잭슨 수요일 확장 방문",
            ["feature.SeedGeneEditor"] = "씨앗 유전자 편집 (치트, 기본 꺼짐)",
            ["feature.CompactorFullPackAutoMove"] = "압축 도구 가득 찬 묶음 자동 반출",
            ["ui.lockedCrate.commandConfirm"] = "맞는 키카드가 없습니다. 지휘 카드를 소모해 이 상자를 엽니다(장물 열도가 높은 것 우선). 계속할까요?",
            ["ui.stockingBudgetAllowance"] = "원클릭 진열 총액 한도",
            ["ui.stockingBudgetAllowance.tooltip"] = "원클릭 진열이 켜져 있을 때만 적용됩니다. 진열 후 공식 합계는 내린 선택한 한도까지 도달할 수 있습니다.",
            ["ui.stockingCap.atOrBelowBudget"] = "고객 예산 이하",
            ["ui.stockingCap.above1Percent"] = "1% 초과까지",
            ["ui.stockingCap.above5Percent"] = "5% 초과까지",
            ["ui.stockingCap.above10Percent"] = "10% 초과까지",
        };
        private static readonly Dictionary<string, string> Italian = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.title"] = "Next Opening: funzioni",
            ["ui.intro"] = "Ogni opzione viene salvata in modo globale per tutti i salvataggi. Apri l’ingranaggio nella gestione delle mod per modificare, ripristinare o applicare le impostazioni.",
            ["ui.enableAll"] = "Attiva tutto",
            ["ui.disableAll"] = "Disattiva tutto",
            ["ui.groupVisitors"] = "Visitatori e telefono",
            ["ui.groupForecasts"] = "Previsioni ed evidenziazione oggetti",
            ["ui.groupAppraisal"] = "Perizia e identità",
            ["ui.groupItems"] = "Oggetti e produzione",
            ["ui.groupTrade"] = "Commercio e bancone",
            ["ui.groupDebug"] = "Debug",
            ["feature.VisitorPriority"] = "Dai priorità a fornitori e Odin alla prossima apertura",
            ["feature.AppointmentDeduplication"] = "Unisci gli appuntamenti duplicati, tenendo il più precoce",
            ["feature.PhoneCooldownReset"] = "Azzera i tempi di attesa del telefono con un clic",
            ["feature.PhoneDialogueText"] = "Testi telefonici della prossima apertura",
            ["feature.TradeForecast"] = "Previsione di reati commerciali e indagine",
            ["feature.NightForecast"] = "Previsione notturna di reati e indagine",
            ["feature.AutomaticEvidenceCleanup"] = "Chiamate automatiche di rimozione delle prove",
            ["feature.CustomerDemandHighlight"] = "Evidenziazione degli oggetti richiesti dai clienti",
            ["feature.SecurityInspectionHighlight"] = "Evidenziazione degli oggetti per le ispezioni di sicurezza",
            ["feature.GunsmithHighlight"] = "Evidenziazione degli oggetti degli ordini dell’armaiolo",
            ["feature.AutomaticAppraisalValue"] = "Valori di perizia esatti compilati automaticamente",
            ["feature.AppraisalDetails"] = "Dettagli di autenticità, valore e qualità con la lente",
            ["feature.BerryQualityMarker"] = "Contrassegni di qualità delle bacche luminose periziate",
            ["feature.MagnifierAugDetection"] = "Rilevamento di umani potenziati con la lente e motivi",
            ["feature.ArrivalIdentityAlert"] = "Avvisi di arrivo di clienti potenziati e ricercati",
            ["feature.AmmoManufacturing"] = "Produzione di munizioni (ritirata)",
            ["feature.OneClickStocking"] = "Rifornimento con un clic",
            ["feature.TradeProfitRow"] = "Riga del profitto",
            ["feature.PrinterChipConfig"] = "Configurazione chip stampante 3D",
            ["feature.SelectiveContaminantAdsorbent"] = "Adsorbimento selettivo dei contaminanti",
            ["feature.PitcherFilterSwap"] = "Sostituzione diretta del filtro della brocca",
            ["feature.LargeChemJars"] = "Grandi barattoli di polvere dei sogni e compresse di caffeina",
            ["feature.LockedCrateAutoUnlock"] = "Sblocca casse di rifornimento con doppio clic",
            ["feature.CommissaryNightAccess"] = "Ripristina l’accesso notturno al commissariato",
            ["feature.UndergroundExchangeEnhancements"] = "Migliorie della borsa sotterranea",
            ["feature.DebugLogging"] = "Registro di debug",
            ["feature.MakeshiftReactorEnhancements"] = "Migliorie del reattore di fortuna",
            ["feature.NutrifruitNudkaBrewing"] = "Produzione di nudka da nutrifruit",
            ["feature.ChemicalReactionSpeed"] = "Reazioni chimiche accelerate (×10)",
            ["feature.JacksonWednesdayExpansion"] = "Visite di espansione di Jackson il mercoledì",
            ["feature.SeedGeneEditor"] = "Editor geni dei semi (cheat, disattivo di default)",
            ["feature.CompactorFullPackAutoMove"] = "Sposta automaticamente i pacchi pieni del compattatore",
            ["ui.lockedCrate.commandConfirm"] = "Nessuna keycard corrispondente. Verrà consumata una carta comando (prima il calore merce rubata più alto) per aprire questa cassa. Continuare?",
            ["ui.stockingBudgetAllowance"] = "Limite di valore del rifornimento con un clic",
            ["ui.stockingBudgetAllowance.tooltip"] = "Si usa solo quando il rifornimento con un clic è attivo. Il totale ufficiale dopo il piazzamento può raggiungere il tetto scelto, arrotondato per difetto.",
            ["ui.stockingCap.atOrBelowBudget"] = "Non superiore al budget del cliente",
            ["ui.stockingCap.above1Percent"] = "Fino all’1% in più",
            ["ui.stockingCap.above5Percent"] = "Fino al 5% in più",
            ["ui.stockingCap.above10Percent"] = "Fino al 10% in più",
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

        internal static IEnumerable<string> AllKeys => English.Keys;

        internal static string Get(string key, string localeCode)
        {
            string locale = ModLocalization.NormalizeLocale(localeCode);
            if (!Tables.TryGetValue(locale, out Dictionary<string, string>? table) || table == null)
                table = English;
            if (!table.TryGetValue(key, out string? text) || string.IsNullOrEmpty(text))
                text = English.TryGetValue(key, out string? fallback) ? fallback : key;
            return text;
        }


        internal static string CurrentLocaleCode()
        {
            try
            {
                string? code = LocHelper.GetCurrentLocaleCode();
                if (!string.IsNullOrEmpty(code))
                    return code;
            }
            catch (System.Exception)
            {
            }
            try
            {
                string? startup = LocHelper.ResolveStartupLocale();
                if (!string.IsNullOrEmpty(startup))
                    return startup;
            }
            catch (System.Exception)
            {
            }
            return "en";
        }

        internal static string Label(ModFeature feature, string localeCode)
        {
            return Get("feature." + feature, localeCode);
        }

        internal const string StockingAllowanceLabelKey = "ui.stockingBudgetAllowance";
        internal const string StockingAllowanceTooltipKey = "ui.stockingBudgetAllowance.tooltip";

        internal static readonly string[] StockingCapChoiceKeys =
        {
            "ui.stockingCap.atOrBelowBudget",
            "ui.stockingCap.above1Percent",
            "ui.stockingCap.above5Percent",
            "ui.stockingCap.above10Percent"
        };

        internal static readonly StockingBudgetAllowance[] StockingCapChoiceOrder =
        {
            StockingBudgetAllowance.AtOrBelowBudget,
            StockingBudgetAllowance.Above1Percent,
            StockingBudgetAllowance.Above5Percent,
            StockingBudgetAllowance.Above10Percent
        };

        internal static string[] StockingCapChoices(string localeCode)
        {
            var choices = new string[StockingCapChoiceKeys.Length];
            for (int i = 0; i < StockingCapChoiceKeys.Length; i++)
                choices[i] = Get(StockingCapChoiceKeys[i], localeCode);
            return choices;
        }

        internal static string StockingCapChoice(StockingBudgetAllowance allowance, string localeCode)
        {
            for (int i = 0; i < StockingCapChoiceOrder.Length; i++)
            {
                if (StockingCapChoiceOrder[i] == allowance)
                    return Get(StockingCapChoiceKeys[i], localeCode);
            }
            return Get(StockingCapChoiceKeys[0], localeCode);
        }

        internal static bool TryMatchStockingCapLabel(string text, out StockingBudgetAllowance allowance)
        {
            allowance = StockingBudgetAllowance.AtOrBelowBudget;
            if (string.IsNullOrWhiteSpace(text)) return false;
            string trimmed = text.Trim();
            foreach (Dictionary<string, string> table in Tables.Values)
            {
                for (int i = 0; i < StockingCapChoiceKeys.Length; i++)
                {
                    if (table.TryGetValue(StockingCapChoiceKeys[i], out string? label) &&
                        string.Equals(label, trimmed, StringComparison.Ordinal))
                    {
                        allowance = StockingCapChoiceOrder[i];
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
