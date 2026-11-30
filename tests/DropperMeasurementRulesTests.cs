using System;
using NextOpeningVisitors;

internal static class DropperMeasurementRulesTests
{
    internal static void Run(Action<bool, string> assert)
    {
        assert(DropperMeasurementRules.SupportedIdentifier == "1ml_dropper" &&
            DropperMeasurementRules.AmountTag == "NEXTOPENING_DROPPER_AMOUNT_UL" &&
            DropperMeasurementRules.MinAmountUl == 1 &&
            DropperMeasurementRules.MaxAmountUl == 1000 &&
            DropperMeasurementRules.DefaultAmountUl == 1000,
            "Only the 1 ml dropper uses a persistent 1-1000 µl setting that defaults to vanilla");
        assert(DropperMeasurementRules.IsSupported("1ml_dropper") &&
            !DropperMeasurementRules.IsSupported("5ml_dropper") &&
            !DropperMeasurementRules.IsSupported("1ML_DROPPER") &&
            !DropperMeasurementRules.IsSupported(null),
            "Dropper matching is exact and excludes the 5 ml dropper and unknown items");
        assert(DropperMeasurementRules.ClampAmount(-1) == 1 &&
            DropperMeasurementRules.ClampAmount(0) == 1 &&
            DropperMeasurementRules.ClampAmount(1) == 1 &&
            DropperMeasurementRules.ClampAmount(999) == 999 &&
            DropperMeasurementRules.ClampAmount(1000) == 1000 &&
            DropperMeasurementRules.ClampAmount(1001) == 1000,
            "Measurement values clamp to the inclusive 1-1000 µl range");
        assert(DropperMeasurementRules.FormatCapacity(0, 1000) == " 0 µl / 1 ml" &&
            DropperMeasurementRules.FormatCapacity(1, 1000) == " 1 µl / 1 ml" &&
            DropperMeasurementRules.FormatCapacity(250, 1000) == " 250 µl / 1 ml" &&
            DropperMeasurementRules.FormatCapacity(999, 1000) == " 999 µl / 1 ml" &&
            DropperMeasurementRules.FormatCapacity(1000, 1000) == " 1 ml / 1 ml",
            "Sub-1 ml contents show exact µl instead of rounding the whole line to 0 ml");
        assert(DropperMeasurementRules.FormatVolume(-1) == "0 µl" &&
            DropperMeasurementRules.FormatVolume(1500) == "1.500 ml",
            "Volume formatting clamps negative input and keeps non-integral ml precise");

        assert(DropperMeasurementRules.TryParseAmount("1", out int parsed) && parsed == 1 &&
            DropperMeasurementRules.TryParseAmount(" 250 ", out parsed) && parsed == 250 &&
            DropperMeasurementRules.TryParseAmount("1000", out parsed) && parsed == 1000,
            "Integer dose input accepts the minimum, an interior value and the maximum");
        assert(DropperMeasurementRules.TryParseAmount("1001", out parsed) && parsed == 1000 &&
            DropperMeasurementRules.TryParseAmount("-5", out parsed) && parsed == 1,
            "Valid integer input is clamped before use");
        assert(!DropperMeasurementRules.TryParseAmount("1.5", out parsed) &&
            !DropperMeasurementRules.TryParseAmount("abc", out parsed) &&
            !DropperMeasurementRules.TryParseAmount("", out parsed) &&
            !DropperMeasurementRules.TryParseAmount(null, out parsed) &&
            parsed == DropperMeasurementRules.DefaultAmountUl,
            "Fractional, malformed, empty and missing input do not become a dose");

        assert(DropperMeasurementRules.MayActivate(true, "1ml_dropper") &&
            !DropperMeasurementRules.MayActivate(false, "1ml_dropper") &&
            !DropperMeasurementRules.MayActivate(true, "5ml_dropper"),
            "The native activation entry follows the independent feature switch");

        assert(Transfer(true, "1ml_dropper", "bottled_water", 1000, 1000, 1000, 1000) == 1000 &&
            Transfer(true, "bottled_water", "1ml_dropper", 1000, 1000, 1000, 5000) == 1000,
            "The default 1000 µl setting preserves vanilla filling and dispensing");
        assert(Transfer(true, "bottled_water", "1ml_dropper", 1000, 250, 1000, 5000) == 250,
            "An empty dropper draws exactly the selected amount when supplies allow");
        assert(Transfer(true, "1ml_dropper", "bottled_water", 1, 1000, 5000, 1000) == 1 &&
            Transfer(true, "1ml_dropper", "bottled_water", 999, 1000, 5000, 1000) == 999,
            "A non-empty dropper dispenses exact 1 µl and 999 µl boundaries");
        assert(Transfer(true, "bottled_water", "1ml_dropper", 1000, 600, 100, 5000) == 100 &&
            Transfer(true, "1ml_dropper", "bottled_water", 600, 1000, 5000, 250) == 250,
            "Target free space and source remaining volume still cap the selected dose");
        assert(Transfer(true, "1ml_dropper", "1ml_dropper", 100, 900, 1000, 1000) == 100,
            "Two supported droppers use the dragged source dropper setting");
        assert(Transfer(false, "1ml_dropper", "bottled_water", 1, 1, 1000, 1000) == 1000 &&
            Transfer(false, "bottled_water", "1ml_dropper", 1, 1, 1000, 5000) == 1000,
            "Disabling the feature restores vanilla all-or-capacity transfers");
        assert(Transfer(true, "5ml_dropper", "bottled_water", 1, 1, 5000, 5000) == 5000 &&
            Transfer(true, "bottled_water", "water_jug", 1, 1, 5000, 5000) == 5000,
            "Other liquid containers never use the 1 ml dropper dose");
        assert(Transfer(true, "1ml_dropper", "bottled_water", 500, 500, -1, 1000) == 0 &&
            Transfer(true, "1ml_dropper", "bottled_water", 500, 500, 1000, -1) == 0,
            "Invalid negative capacities cannot create liquid");

        int localeCount = 0;
        int keyCount = 0;
        foreach (string locale in DropperMeasurementLocalization.Locales)
        {
            localeCount++;
            keyCount = 0;
            foreach (string key in DropperMeasurementLocalization.AllKeys)
            {
                keyCount++;
                assert(!string.IsNullOrWhiteSpace(DropperMeasurementLocalization.Get(key, locale, 1, "0.001")),
                    $"Dropper text {key} is localized for {locale}");
                assert(DropperMeasurementLocalization.Get(key, "unknown-locale", 1, "0.001") ==
                    DropperMeasurementLocalization.Get(key, "en", 1, "0.001"),
                    $"Unknown dropper locale falls back to English for {key}");
            }
            assert(!string.IsNullOrWhiteSpace(DropperMeasurementLocalization.FeatureLabel(locale)),
                "Dropper feature label is localized for " + locale);
        }
        assert(localeCount == 11 && keyCount == 5,
            "Five dropper UI strings and the feature label cover all eleven locales");
        assert(DropperMeasurementLocalization.FeatureLabel("zh") == "1ml 滴管精准计量" &&
            DropperMeasurementLocalization.FeatureLabel("en") == "1 ml dropper precision measurement",
            "Chinese and English gear labels are exact");
        assert(DropperMeasurementLocalization.DoseValue("zh", 1) == "计量：1 µl（0.001 ml）" &&
            DropperMeasurementLocalization.DoseValue("en", 1000) == "Dose: 1000 µl (1.000 ml)",
            "The label keeps integer µl and three-decimal ml units unambiguous");
        assert(DropperMeasurementLocalization.Tooltip("zh", 200) == "计量设定：200 µl（双击调整）" &&
            DropperMeasurementLocalization.Tooltip("en", 200) == "Dose setting: 200 µl (double-click to adjust)",
            "Chinese and English tooltips tell the player to double-click to adjust");
    }

    private static int Transfer(
        bool enabled,
        string source,
        string target,
        int sourceSelected,
        int targetSelected,
        int free,
        int available)
    {
        return DropperMeasurementRules.ResolveTransferAmount(
            enabled, source, target, sourceSelected, targetSelected, free, available);
    }
}
