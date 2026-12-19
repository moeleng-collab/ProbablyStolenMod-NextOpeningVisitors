using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class PrinterChipConfigLocalization
    {
        private const string WindowTitleKey = "printer.config.window";
        private const string EmptyHintKey = "printer.config.empty";
        private const string ConfigureKey = "printer.config.configure";
        private const string SelectKey = "printer.config.select";
        private const string WithdrawKey = "printer.config.withdraw";
        private const string StatusNoneKey = "printer.config.status.none";
        private const string StatusSelectedKey = "printer.config.status.selected";
        private const string CountKey = "printer.config.count";
        private const string MaterialsKey = "printer.config.materials";
        private const string ModulesKey = "printer.config.modules";
        private const string PanelKey = "printer.config.panel";
        private const string TabAllKey = "printer.config.tab.all";
        private const string TabOtherKey = "printer.config.tab.other";

        private static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "3D Printer Chip Config",
            [EmptyHintKey] = "No chips registered yet. Drag a unique printer chip onto this 3D printer to add it.",
            [ConfigureKey] = "Configure",
            [SelectKey] = "Select",
            [WithdrawKey] = "Return",
            [StatusNoneKey] = "No chip selected",
            [StatusSelectedKey] = "{0}",
            [CountKey] = "Output: x{0}",
            [MaterialsKey] = "Required items: {0}",
            [ModulesKey] = "Required module: {0}",
            [PanelKey] = "Config",
            [TabAllKey] = "All",
            [TabOtherKey] = "Other",
        };

        private static readonly Dictionary<string, string> Chinese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "3D打印机芯片配置",
            [EmptyHintKey] = "尚未登记芯片。把一枚尚未登记的芯片拖到这台 3D 打印机即可加入列表。",
            [ConfigureKey] = "配置",
            [SelectKey] = "选择",
            [WithdrawKey] = "收回",
            [StatusNoneKey] = "尚未选择芯片",
            [StatusSelectedKey] = "{0}",
            [CountKey] = "每次产出：x{0}",
            [MaterialsKey] = "所需物品：{0}",
            [ModulesKey] = "需要模组：{0}",
            [PanelKey] = "配置",
            [TabAllKey] = "全部",
            [TabOtherKey] = "其他",
        };

        private static readonly Dictionary<string, string> Japanese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "3Dプリンターチップ設定",
            [EmptyHintKey] = "まだチップが登録されていません。未登録のプリンターチップをこの3Dプリンターにドラッグすると追加されます。",
            [ConfigureKey] = "設定",
            [SelectKey] = "選択",
            [WithdrawKey] = "返却",
            [StatusNoneKey] = "チップ未選択",
            [StatusSelectedKey] = "{0}",
            [CountKey] = "出力：x{0}",
            [MaterialsKey] = "必要アイテム：{0}",
            [ModulesKey] = "必要モジュール：{0}",
            [PanelKey] = "設定",
            [TabAllKey] = "すべて",
            [TabOtherKey] = "その他",
        };

        private static readonly Dictionary<string, string> German = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "3D-Drucker-Chip-Konfiguration",
            [EmptyHintKey] = "Noch keine Chips registriert. Ziehen Sie einen noch nicht registrierten Druckerchip auf diesen 3D-Drucker.",
            [ConfigureKey] = "Konfigurieren",
            [SelectKey] = "Auswählen",
            [WithdrawKey] = "Zurückgeben",
            [StatusNoneKey] = "Kein Chip gewählt",
            [StatusSelectedKey] = "{0}",
            [CountKey] = "Ausgabe: x{0}",
            [MaterialsKey] = "Benötigte Gegenstände: {0}",
            [ModulesKey] = "Benötigtes Modul: {0}",
            [PanelKey] = "Konfiguration",
            [TabAllKey] = "Alle",
            [TabOtherKey] = "Sonstige",
        };

        private static readonly Dictionary<string, string> Russian = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Настройка чипов 3D-принтера",
            [EmptyHintKey] = "Чипы ещё не зарегистрированы. Перетащите уникальный чип принтера на этот 3D-принтер.",
            [ConfigureKey] = "Настройка",
            [SelectKey] = "Выбрать",
            [WithdrawKey] = "Вернуть",
            [StatusNoneKey] = "Чип не выбран",
            [StatusSelectedKey] = "{0}",
            [CountKey] = "Выход: x{0}",
            [MaterialsKey] = "Нужные предметы: {0}",
            [ModulesKey] = "Нужный модуль: {0}",
            [PanelKey] = "Настройка",
            [TabAllKey] = "Все",
            [TabOtherKey] = "Прочее",
        };

        private static readonly Dictionary<string, string> French = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Configuration des puces d’imprimante 3D",
            [EmptyHintKey] = "Aucune puce enregistrée. Glissez une puce d’imprimante encore non enregistrée sur cette imprimante 3D.",
            [ConfigureKey] = "Configurer",
            [SelectKey] = "Choisir",
            [WithdrawKey] = "Rendre",
            [StatusNoneKey] = "Aucune puce sélectionnée",
            [StatusSelectedKey] = "{0}",
            [CountKey] = "Production : x{0}",
            [MaterialsKey] = "Objets requis : {0}",
            [ModulesKey] = "Module requis : {0}",
            [PanelKey] = "Config",
            [TabAllKey] = "Tout",
            [TabOtherKey] = "Autres",
        };

        private static readonly Dictionary<string, string> Spanish = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Configuración de chips de impresora 3D",
            [EmptyHintKey] = "Todavía no hay chips registrados. Arrastra un chip de impresora aún no registrado a esta impresora 3D.",
            [ConfigureKey] = "Configurar",
            [SelectKey] = "Seleccionar",
            [WithdrawKey] = "Devolver",
            [StatusNoneKey] = "Ningún chip seleccionado",
            [StatusSelectedKey] = "{0}",
            [CountKey] = "Producción: x{0}",
            [MaterialsKey] = "Objetos necesarios: {0}",
            [ModulesKey] = "Módulo necesario: {0}",
            [PanelKey] = "Config",
            [TabAllKey] = "Todo",
            [TabOtherKey] = "Otros",
        };

        private static readonly Dictionary<string, string> Polish = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Konfiguracja chipów drukarki 3D",
            [EmptyHintKey] = "Nie zarejestrowano jeszcze żadnego chipa. Przeciągnij unikalny chip drukarki na tę drukarkę 3D.",
            [ConfigureKey] = "Konfiguruj",
            [SelectKey] = "Wybierz",
            [WithdrawKey] = "Zwróć",
            [StatusNoneKey] = "Nie wybrano chipa",
            [StatusSelectedKey] = "{0}",
            [CountKey] = "Wynik: x{0}",
            [MaterialsKey] = "Wymagane przedmioty: {0}",
            [ModulesKey] = "Wymagany moduł: {0}",
            [PanelKey] = "Konfiguracja",
            [TabAllKey] = "Wszystkie",
            [TabOtherKey] = "Inne",
        };

        private static readonly Dictionary<string, string> BrazilianPortuguese = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Configuração de chips da impressora 3D",
            [EmptyHintKey] = "Nenhum chip registrado ainda. Arraste um chip de impressora ainda não registrado para esta impressora 3D.",
            [ConfigureKey] = "Configurar",
            [SelectKey] = "Selecionar",
            [WithdrawKey] = "Devolver",
            [StatusNoneKey] = "Nenhum chip selecionado",
            [StatusSelectedKey] = "{0}",
            [CountKey] = "Saída: x{0}",
            [MaterialsKey] = "Itens necessários: {0}",
            [ModulesKey] = "Módulo necessário: {0}",
            [PanelKey] = "Config",
            [TabAllKey] = "Tudo",
            [TabOtherKey] = "Outros",
        };

        private static readonly Dictionary<string, string> Korean = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "3D 프린터 칩 구성",
            [EmptyHintKey] = "등록된 칩이 없습니다. 아직 등록하지 않은 프린터 칩을 이 3D 프린터로 드래그하세요.",
            [ConfigureKey] = "구성",
            [SelectKey] = "선택",
            [WithdrawKey] = "반환",
            [StatusNoneKey] = "선택된 칩 없음",
            [StatusSelectedKey] = "{0}",
            [CountKey] = "생산: x{0}",
            [MaterialsKey] = "필요 아이템: {0}",
            [ModulesKey] = "필요 모듈: {0}",
            [PanelKey] = "구성",
            [TabAllKey] = "전체",
            [TabOtherKey] = "기타",
        };

        private static readonly Dictionary<string, string> Italian = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [WindowTitleKey] = "Configurazione chip stampante 3D",
            [EmptyHintKey] = "Nessun chip registrato. Trascina un chip della stampante non ancora registrato su questa stampante 3D.",
            [ConfigureKey] = "Configura",
            [SelectKey] = "Seleziona",
            [WithdrawKey] = "Restituisci",
            [StatusNoneKey] = "Nessun chip selezionato",
            [StatusSelectedKey] = "{0}",
            [CountKey] = "Produzione: x{0}",
            [MaterialsKey] = "Oggetti richiesti: {0}",
            [ModulesKey] = "Modulo richiesto: {0}",
            [PanelKey] = "Config",
            [TabAllKey] = "Tutto",
            [TabOtherKey] = "Altro",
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

        internal static IEnumerable<string> Locales => Tables.Keys;

        internal static IEnumerable<string> AllKeys => English.Keys;

        internal static int KeyCount => English.Count;

        internal static string CurrentLocale() => LocHelper.GetCurrentLocaleCode();

        internal static string Get(string key, string? localeCode, params object[] arguments)
        {
            string locale = ModLocalization.NormalizeLocale(localeCode);
            if (!Tables.TryGetValue(locale, out Dictionary<string, string>? table) || table == null)
                table = English;
            if (!table.TryGetValue(key, out string? text) || string.IsNullOrEmpty(text))
                text = English.TryGetValue(key, out string? fallback) ? fallback : key;
            if (arguments != null && arguments.Length > 0)
                return string.Format(text, arguments);
            return text;
        }

        internal static string WindowTitle(string? locale) => Get(WindowTitleKey, locale);
        internal static string EmptyHint(string? locale) => Get(EmptyHintKey, locale);
        internal static string ConfigureButton(string? locale) => Get(ConfigureKey, locale);
        internal static string SelectButton(string? locale) => Get(SelectKey, locale);
        internal static string WithdrawButton(string? locale) => Get(WithdrawKey, locale);
        internal static string StatusNone(string? locale) => Get(StatusNoneKey, locale);
        internal static string StatusSelected(string? locale, string name) => Get(StatusSelectedKey, locale, name);
        internal static string OutputCount(string? locale, int count) => Get(CountKey, locale, count);
        internal static string Materials(string? locale, string list) => Get(MaterialsKey, locale, list);
        internal static string Modules(string? locale, string list) => Get(ModulesKey, locale, list);
        internal static string PanelLabel(string? locale) => Get(PanelKey, locale);
        internal static string TabAll(string? locale) => Get(TabAllKey, locale);
        internal static string TabOther(string? locale) => Get(TabOtherKey, locale);
    }
}
