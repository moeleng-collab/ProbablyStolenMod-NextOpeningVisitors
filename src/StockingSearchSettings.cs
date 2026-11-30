namespace NextOpeningVisitors
{
    internal static class StockingSearchSettings
    {
        internal const int DefaultCandidateLimit = 96;
        internal const int DefaultStateLimit = 5000;
        internal const int MaxCandidateLimit = 100000;
        internal const int MaxStateLimit = 10000000;

        private static int _candidateLimit = DefaultCandidateLimit;
        private static int _stateLimit = DefaultStateLimit;

        internal static int ClampCandidateLimit(int value)
        {
            if (value < 0) return 0;
            if (value > MaxCandidateLimit) return MaxCandidateLimit;
            return value;
        }

        internal static int ClampStateLimit(int value)
        {
            if (value < 0) return 0;
            if (value > MaxStateLimit) return MaxStateLimit;
            return value;
        }

        internal static int CandidateLimit
        {
            get => _candidateLimit;
            set => _candidateLimit = ClampCandidateLimit(value);
        }

        internal static int StateLimit
        {
            get => _stateLimit;
            set => _stateLimit = ClampStateLimit(value);
        }

        internal static void ResetToDefaults()
        {
            _candidateLimit = DefaultCandidateLimit;
            _stateLimit = DefaultStateLimit;
        }
    }
}
