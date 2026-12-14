using System;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Shared entry point for diagnostic log lines added during feature development.
    /// Writes only when the 「调试日志」/ "Debug Logging" toggle is on. Use
    /// <c>NextOpeningVisitorsMod.Log?.Warning</c> for real failures so they stay visible when debug is off.
    /// </summary>
    internal static class DebugLog
    {
        internal static void Log(string message)
        {
            try
            {
                DebugLogRules.TryWrite(
                    FeatureSettings.IsDebugLoggingSettingOn(),
                    message,
                    text => NextOpeningVisitorsMod.Log?.Log(text));
            }
            catch (Exception)
            {
                // Diagnostics must never break gameplay.
            }
        }

        /// <summary>Lazy overload: the message is built only when debug logging is on.</summary>
        internal static void Log(Func<string> messageFactory)
        {
            if (messageFactory == null) return;
            try
            {
                if (!FeatureSettings.IsDebugLoggingSettingOn()) return;
                Log(messageFactory());
            }
            catch (Exception)
            {
            }
        }
    }
}
