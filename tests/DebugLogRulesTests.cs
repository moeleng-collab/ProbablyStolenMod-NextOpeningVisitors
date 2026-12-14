using System;
using System.Collections.Generic;

namespace NextOpeningVisitors.Tests
{
    internal static class DebugLogRulesTests
    {
        internal static void Run(Action<bool, string> assert)
        {
            var written = new List<string>();
            Action<string> sink = written.Add;

            bool wrote = DebugLogRules.TryWrite(true, "Trash exchange highlight cleared: test.", sink);
            assert(wrote && written.Count == 1, "Debug logging on writes one debug line");
            assert(written.Count == 1 && written[0] == "[debug] Trash exchange highlight cleared: test.",
                "Debug line carries the [debug] prefix");

            written.Clear();
            wrote = DebugLogRules.TryWrite(false, "Trash exchange highlight cleared: test.", sink);
            assert(!wrote && written.Count == 0, "Debug logging off writes nothing");

            written.Clear();
            DebugLogRules.TryWrite(false, "Exchange delivery recorded: 14 new/stacked item(s); 14 delivered item(s) tracked in trash.", sink);
            DebugLogRules.TryWrite(false, "Trash exchange highlight shown: silhouette glow.", sink);
            assert(written.Count == 0, "Debug logging off suppresses every debug line");

            written.Clear();
            DebugLogRules.TryWrite(true, "Exchange delivery recorded: 14.", sink);
            DebugLogRules.TryWrite(true, "Trash exchange highlight shown: silhouette glow.", sink);
            assert(written.Count == 2 && written[0].StartsWith("[debug] ", StringComparison.Ordinal) &&
                written[1].StartsWith("[debug] ", StringComparison.Ordinal),
                "Debug logging on writes every debug line with the prefix");

            assert(DebugLogRules.Format("[debug] already prefixed") == "[debug] already prefixed",
                "Prefix is not duplicated");
            assert(DebugLogRules.Prefix == "[debug] ", "Debug prefix is [debug] ");
            assert(!DebugLogRules.TryWrite(true, "no sink", null), "Missing sink writes nothing");

            assert((int)ModFeature.DebugLogging == 27 &&
                Array.IndexOf(FeatureCatalog.All, ModFeature.DebugLogging) >= 0,
                "Debug logging uses feature id 27 and has an independent toggle");
            var state = new FeatureSettingsState();
            assert(state.IsEnabled(ModFeature.DebugLogging), "Debug logging defaults to enabled");
            state.Set(ModFeature.DebugLogging, false);
            assert(!state.IsEnabled(ModFeature.DebugLogging) && !DebugLogRules.ShouldWrite(state.IsEnabled(ModFeature.DebugLogging)),
                "Turning the debug logging toggle off closes the debug gate");
            state.Set(ModFeature.DebugLogging, true);
            assert(DebugLogRules.ShouldWrite(state.IsEnabled(ModFeature.DebugLogging)),
                "Turning the debug logging toggle on opens the debug gate");

            assert(FeatureCatalog.Label(ModFeature.DebugLogging, "zh") == "调试日志",
                "Chinese debug logging label is 调试日志");
            assert(FeatureCatalog.Label(ModFeature.DebugLogging, "en") == "Debug Logging",
                "English debug logging label is Debug Logging");
            assert(FeatureSettingsLocalization.Get("ui.groupDebug", "zh") == "调试",
                "Chinese debug group label is 调试");
            assert(FeatureSettingsLocalization.Get("ui.groupDebug", "en") == "Debug",
                "English debug group label is Debug");
            foreach (string locale in new[] { "en", "zh", "ja", "de", "ru", "fr", "es", "pl", "ptBR", "ko", "it" })
            {
                assert(!string.IsNullOrWhiteSpace(FeatureCatalog.Label(ModFeature.DebugLogging, locale)) &&
                    FeatureCatalog.Label(ModFeature.DebugLogging, locale) != "feature.DebugLogging",
                    "Debug logging label localized for " + locale);
                assert(!string.IsNullOrWhiteSpace(FeatureSettingsLocalization.Get("ui.groupDebug", locale)) &&
                    FeatureSettingsLocalization.Get("ui.groupDebug", locale) != "ui.groupDebug",
                    "Debug group label localized for " + locale);
            }
        }
    }
}
