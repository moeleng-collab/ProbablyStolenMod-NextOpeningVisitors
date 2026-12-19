using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class FeatureSettings
    {
        internal const string ModId = "nextopeningvisitors";
        internal const string StockingBudgetAllowanceKey = "stockingBudgetAllowance";
        internal const string StockingExactCandidateLimitKey = "stockingExactCandidateLimit";
        internal const string StockingExactStateLimitKey = "stockingExactStateLimit";
        private const string LegacySaveKey = "nextopeningvisitors.feature_settings.v1";

        private static readonly (string SectionKey, ModFeature[] Features)[] Groups =
        {
            ("ui.groupVisitors", new[]
            {
                ModFeature.VisitorPriority,
                ModFeature.PhoneCooldownReset,
                ModFeature.AutomaticEvidenceCleanup,
                ModFeature.CommissaryNightAccess,
                ModFeature.JacksonWednesdayExpansion
            }),
            ("ui.groupForecasts", new[]
            {
                ModFeature.TradeForecast,
                ModFeature.NightForecast,
                ModFeature.CustomerDemandHighlight,
                ModFeature.SecurityInspectionHighlight,
                ModFeature.GunsmithHighlight
            }),
            ("ui.groupAppraisal", new[]
            {
                ModFeature.AutomaticAppraisalValue,
                ModFeature.AppraisalDetails,
                ModFeature.BerryQualityMarker,
                ModFeature.MagnifierAugDetection,
                ModFeature.ArrivalIdentityAlert
            }),
            ("ui.groupItems", new[]
            {
                ModFeature.AmmoManufacturing,
                ModFeature.BackpackUpgrade,
                ModFeature.DropperMeasurement,
                ModFeature.PrinterChipConfig,
                ModFeature.SelectiveContaminantAdsorbent,
                ModFeature.PitcherFilterSwap,
                ModFeature.LargeChemJars,
                ModFeature.LockedCrateAutoUnlock,
                ModFeature.MakeshiftReactorEnhancements,
                ModFeature.NutrifruitNudkaBrewing,
                ModFeature.ChemicalReactionSpeed,
                ModFeature.SeedGeneEditor,
                ModFeature.CompactorFullPackAutoMove,
                ModFeature.AdvancedChemist
            }),
            ("ui.groupTrade", new[]
            {
                ModFeature.OneClickStocking,
                ModFeature.TradeProfitRow,
                ModFeature.UndergroundExchangeEnhancements
            }),
            ("ui.groupDebug", new[]
            {
                ModFeature.DebugLogging
            })
        };

        private static FeatureSettingsState _state = new FeatureSettingsState();
        private static readonly Dictionary<ModFeature, ConfigEntry<bool>> _entries =
            new Dictionary<ModFeature, ConfigEntry<bool>>();
        private static ConfigEntry<string>? _stockingAllowanceEntry;
        private static ConfigEntry<int>? _stockingExactCandidateEntry;
        private static ConfigEntry<int>? _stockingExactStateEntry;
        private static bool _active;
        private static bool _configRegistered;
        private static bool _applying;

        internal static bool IsEnabled(ModFeature feature)
        {
            return _active && _state.IsEnabled(feature);
        }

        internal static void SetModActive(bool active)
        {
            _active = active;
        }

        // The debug-log toggle value itself, independent of whether the mod is active.
        internal static bool IsDebugLoggingSettingOn()
        {
            return _state.IsEnabled(ModFeature.DebugLogging);
        }


        // Official LocHelper.ResolveStartupLocale() reads the saved ES3 locale
        // only. Do not call GetCurrentLocaleCode() during mod init: that reads
        // LocalizationSettings.SelectedLocale before InitializationOperation
        // finishes and breaks official language loading.
        private static string SafeLocaleCode()
        {
            return LocHelper.ResolveStartupLocale();
        }

        internal static void RegisterConfig()
        {
            if (_configRegistered)
            {
                SyncStateFromConfig();
                return;
            }

            ModConfig config = ModHelper.GetConfig(ModId);
            // Do not call LocHelper.GetCurrentLocaleCode() here: it reads
            // LocalizationSettings.SelectedLocale before the official
            // InitializationOperation finishes and poisons language loading.
            string locale = LocHelper.ResolveStartupLocale();
            foreach ((string sectionKey, ModFeature[] features) in Groups)
            {
                string section = FeatureSettingsLocalization.Get(sectionKey, locale);
                foreach (ModFeature feature in features)
                {
                    ModFeature captured = feature;
                    ConfigEntry<bool> entry = config.Define(
                        GlobalFeatureSettings.Key(captured),
                        defaultValue: GlobalFeatureSettings.DefaultEnabled(captured),
                        section,
                        () => FeatureCatalog.Label(captured, SafeLocaleCode()));
                    _entries[captured] = entry;
                    _state.Set(captured, entry.Value);
                    entry.OnChanged += value => OnConfigEntryChanged(captured, value);
                }
            }

            RegisterStockingBudgetAllowance(config, locale);
            RegisterStockingSearchLimits(config, locale);
            _configRegistered = true;
            ModHook.OnModConfigApplied += HandleModConfigApplied;
        }

        internal static StockingBudgetAllowance GetStockingBudgetAllowance()
        {
            if (_stockingAllowanceEntry != null)
                return OneClickStockingRules.ParseAllowanceOrDefault(_stockingAllowanceEntry.Value);
            return StockingBudgetAllowance.AtOrBelowBudget;
        }

        internal static void SetEnabled(ModFeature feature, bool enabled)
        {
            if (!_active) return;
            _applying = true;
            try
            {
                _state.Set(feature, enabled);
                if (_entries.TryGetValue(feature, out ConfigEntry<bool>? entry) && entry != null)
                    entry.Set(enabled);
            }
            finally
            {
                _applying = false;
            }
            ApplyFeature(feature);
        }

        internal static void SetAll(bool enabled)
        {
            if (!_active) return;
            _applying = true;
            try
            {
                _state.SetAll(enabled);
                foreach (KeyValuePair<ModFeature, ConfigEntry<bool>> pair in _entries)
                    pair.Value.Set(enabled);
            }
            finally
            {
                _applying = false;
            }
            ApplyAll();
        }

        internal static void IgnoreLegacySaveData()
        {
            try
            {
                PlayerStore? store = PlayerStore.HasInstance ? PlayerStore.Instance : null;
                if (store == null) return;
                store.ModData().TryGetValue(LegacySaveKey, out _);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Ignored leftover per-save feature settings so they cannot affect the global Modding settings. " +
                    exception.Message);
            }
        }

        internal static void ApplyAll()
        {
            foreach (ModFeature feature in FeatureCatalog.All) ApplyFeature(feature);
        }

        private static void OnConfigEntryChanged(ModFeature feature, bool enabled)
        {
            _state.Set(feature, enabled);
            if (!_active || _applying) return;
            ApplyFeature(feature);
        }

        private static void HandleModConfigApplied(string modId)
        {
            if (modId != ModId) return;
            SyncStateFromConfig();
            if (_active) ApplyAll();
        }

        private static void SyncStateFromConfig()
        {
            foreach (KeyValuePair<ModFeature, ConfigEntry<bool>> pair in _entries)
                _state.Set(pair.Key, pair.Value.Value);
            if (_stockingExactCandidateEntry != null)
                ApplyStockingSearchLimit(_stockingExactCandidateEntry, _stockingExactCandidateEntry.Value,
                    StockingSearchSettings.ClampCandidateLimit, value => StockingSearchSettings.CandidateLimit = value);
            if (_stockingExactStateEntry != null)
                ApplyStockingSearchLimit(_stockingExactStateEntry, _stockingExactStateEntry.Value,
                    StockingSearchSettings.ClampStateLimit, value => StockingSearchSettings.StateLimit = value);
        }

        private static void ApplyFeature(ModFeature feature)
        {
            switch (feature)
            {
                case ModFeature.PhoneCooldownReset:
                    PhoneCooldownResetButton.SetEnabled(IsEnabled(feature));
                    break;
                case ModFeature.TradeForecast:
                    TradeForecastUI.SetEnabled(IsEnabled(feature));
                    break;
                case ModFeature.NightForecast:
                    NightForecastUI.SetEnabled(IsEnabled(feature));
                    break;
                case ModFeature.CustomerDemandHighlight:
                case ModFeature.SecurityInspectionHighlight:
                case ModFeature.GunsmithHighlight:
                    DemandHighlightUI.SetEnabled(
                        IsEnabled(ModFeature.CustomerDemandHighlight) ||
                        IsEnabled(ModFeature.SecurityInspectionHighlight) ||
                        IsEnabled(ModFeature.GunsmithHighlight));
                    break;
                case ModFeature.BerryQualityMarker:
                    BerryQualityUI.SetEnabled(IsEnabled(feature));
                    break;
                case ModFeature.AutomaticAppraisalValue:
                case ModFeature.AppraisalDetails:
                case ModFeature.MagnifierAugDetection:
                case ModFeature.ArrivalIdentityAlert:
                    AppraisalAssistantUI.SetEnabled(
                        IsEnabled(ModFeature.AutomaticAppraisalValue) ||
                        IsEnabled(ModFeature.AppraisalDetails) ||
                        IsEnabled(ModFeature.MagnifierAugDetection) ||
                        IsEnabled(ModFeature.ArrivalIdentityAlert));
                    break;
                case ModFeature.AutomaticEvidenceCleanup:
                    AutoEvidenceCallController.SetEnabled(IsEnabled(feature));
                    break;
                case ModFeature.AmmoManufacturing:
                    AmmoManufacturingRules.ApplyRegistration(
                        IsEnabled(feature),
                        AmmoItemRegistration.Register,
                        AmmoItemRegistration.Unregister);
                    break;
                case ModFeature.DropperMeasurement:
                    DropperMeasurementUI.SetEnabled(IsEnabled(feature));
                    break;
                case ModFeature.PrinterChipConfig:
                    PrinterChipConfigAdapter.SetEnabled(IsEnabled(feature));
                    break;
                case ModFeature.SelectiveContaminantAdsorbent:
                    if (IsEnabled(feature))
                        SelectiveAdsorbentRegistration.Register();
                    else
                        SelectiveAdsorbentRegistration.Unregister();
                    break;
                case ModFeature.LargeChemJars:
                    if (IsEnabled(feature))
                        LargeChemJarRegistration.Register();
                    else
                        LargeChemJarRegistration.Unregister();
                    LargeChemJarAdapter.SetEnabled(IsEnabled(feature));
                    break;
                case ModFeature.OneClickStocking:
                case ModFeature.TradeProfitRow:
                    TradeTabletUI.NotifySettingsChanged();
                    break;
                case ModFeature.UndergroundExchangeEnhancements:
                    UndergroundExchangeAdapter.SetEnabled(IsEnabled(feature));
                    break;
                case ModFeature.MakeshiftReactorEnhancements:
                    MakeshiftReactorAdapter.Apply(IsEnabled(feature));
                    break;
                case ModFeature.NutrifruitNudkaBrewing:
                    NutrifruitNudkaAdapter.Apply(IsEnabled(feature));
                    break;
                case ModFeature.ChemicalReactionSpeed:
                    ChemicalReactionSpeedAdapter.Apply(IsEnabled(feature));
                    break;
                case ModFeature.AdvancedChemist:
                    AdvancedChemistAdapter.Apply(IsEnabled(feature));
                    break;
                case ModFeature.JacksonWednesdayExpansion:
                    JacksonWednesdayExpansionAdapter.Apply(IsEnabled(feature));
                    break;
                case ModFeature.SeedGeneEditor:
                    SeedGeneEditorAdapter.Apply(IsEnabled(feature));
                    break;
            }
        }

        private static void RegisterStockingBudgetAllowance(ModConfig config, string locale)
        {
            string section = FeatureSettingsLocalization.Get("ui.groupTrade", locale);
            string[] choices = FeatureSettingsLocalization.StockingCapChoices(locale);
            string defaultChoice = FeatureSettingsLocalization.StockingCapChoice(
                StockingBudgetAllowance.AtOrBelowBudget, locale);
            ConfigEntry<string> entry = config.Define(
                StockingBudgetAllowanceKey,
                defaultChoice,
                section,
                () => FeatureSettingsLocalization.Get(
                    FeatureSettingsLocalization.StockingAllowanceLabelKey, SafeLocaleCode()),
                choices,
                () => FeatureSettingsLocalization.Get(
                    FeatureSettingsLocalization.StockingAllowanceTooltipKey, SafeLocaleCode()));
            _stockingAllowanceEntry = entry;

            StockingBudgetAllowance allowance = OneClickStockingRules.ParseAllowanceOrDefault(entry.Value);
            string normalized = FeatureSettingsLocalization.StockingCapChoice(allowance, locale);
            if (!string.Equals(entry.Value, normalized, StringComparison.Ordinal))
                entry.Set(normalized);

            entry.OnChanged += OnStockingAllowanceChanged;
        }

        private static void RegisterStockingSearchLimits(ModConfig config, string locale)
        {
            string section = FeatureSettingsLocalization.Get("ui.groupTrade", locale);
            // The official window renders ranged integers as sliders without a value label.
            // Leaving HasRange false selects its native text input; clamp in this mod instead.
            ConfigEntry<int> candidateEntry = config.Define(
                StockingExactCandidateLimitKey,
                StockingSearchSettings.DefaultCandidateLimit,
                section,
                () => StockingSearchLocalization.Get("ui.exactCandidateLimit", SafeLocaleCode()),
                tooltip: () => StockingSearchLocalization.Get("ui.exactCandidateLimit.tooltip", SafeLocaleCode()));
            _stockingExactCandidateEntry = candidateEntry;
            ApplyStockingSearchLimit(candidateEntry, candidateEntry.Value,
                StockingSearchSettings.ClampCandidateLimit, value => StockingSearchSettings.CandidateLimit = value);
            candidateEntry.OnChanged += value => ApplyStockingSearchLimit(candidateEntry, value,
                StockingSearchSettings.ClampCandidateLimit, normalized => StockingSearchSettings.CandidateLimit = normalized);

            ConfigEntry<int> stateEntry = config.Define(
                StockingExactStateLimitKey,
                StockingSearchSettings.DefaultStateLimit,
                section,
                () => StockingSearchLocalization.Get("ui.exactStateLimit", SafeLocaleCode()),
                tooltip: () => StockingSearchLocalization.Get("ui.exactStateLimit.tooltip", SafeLocaleCode()));
            _stockingExactStateEntry = stateEntry;
            ApplyStockingSearchLimit(stateEntry, stateEntry.Value,
                StockingSearchSettings.ClampStateLimit, value => StockingSearchSettings.StateLimit = value);
            stateEntry.OnChanged += value => ApplyStockingSearchLimit(stateEntry, value,
                StockingSearchSettings.ClampStateLimit, normalized => StockingSearchSettings.StateLimit = normalized);
        }

        private static void ApplyStockingSearchLimit(
            ConfigEntry<int> entry,
            int value,
            Func<int, int> clamp,
            Action<int> apply)
        {
            int normalized = clamp(value);
            if (normalized != entry.Value)
            {
                entry.Set(normalized);
                return;
            }
            apply(normalized);
        }

        private static void OnStockingAllowanceChanged(string value)
        {
            if (!_active || _applying) return;
            TradeTabletUI.NotifySettingsChanged();
        }
    }
}
