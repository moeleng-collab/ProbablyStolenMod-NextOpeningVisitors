using System;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Pure gate for diagnostic ("debug") log lines. Debug lines are written only while the
    /// 「调试日志」/ "Debug Logging" gear toggle is on, and carry the <see cref="Prefix"/> so they are
    /// recognizable in the F8 log. Warnings, errors and lifecycle lines do not go through this gate.
    /// </summary>
    internal static class DebugLogRules
    {
        internal const string Prefix = "[debug] ";

        internal static bool ShouldWrite(bool debugLoggingOn)
        {
            return debugLoggingOn;
        }

        internal static string Format(string? message)
        {
            if (string.IsNullOrEmpty(message)) return Prefix.TrimEnd();
            if (message!.StartsWith(Prefix, StringComparison.Ordinal)) return message;
            return Prefix + message;
        }

        /// <summary>Returns true when the line was handed to <paramref name="sink"/>.</summary>
        internal static bool TryWrite(bool debugLoggingOn, string? message, Action<string>? sink)
        {
            if (!ShouldWrite(debugLoggingOn) || sink == null) return false;
            sink(Format(message));
            return true;
        }
    }
}
