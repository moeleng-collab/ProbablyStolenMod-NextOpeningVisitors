using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal enum TradeContrabandKind
    {
        None,
        Substance,
        Weapon,
        AccessCard,
        Other
    }

    internal struct TradeItemForecastInput
    {
        internal int NegotiatedValue;
        internal bool IsStolen;
        internal int StolenHeat;
        internal TradeContrabandKind ContrabandKind;
        /// <summary>True when the item matches Proficiency weapon category (for 威慑).</summary>
        internal bool MatchesWeaponCategory;
    }

    internal sealed class TradeForecastInput
    {
        internal int EvidenceLevel;
        internal IList<int> CurrentCrimeAmounts = new List<int>();
        internal IList<TradeItemForecastInput> Items = new List<TradeItemForecastInput>();
        internal string ClientFaction = "";
        internal bool ClientDoesNotContributeToEvidence;
        internal bool LowerLevelTightLips;
        internal bool Intimidating;
        internal bool Blabbermouth;
        /// <summary>Proficiency 洗白 percent (0 = inactive). Already clamped by adapter optional.</summary>
        internal int ProficiencyWhitewashPercent;
        /// <summary>Proficiency 打点 percent = rank*4 (0 = inactive).</summary>
        internal int ProficiencySmuggleLinePercent;
        /// <summary>Proficiency 威慑 percent = rank*4 (0 = inactive).</summary>
        internal int ProficiencyWeaponLinePercent;
    }

    internal sealed class TradeForecastResult
    {
        internal int EvidenceLevel;
        internal int CurrentCrimeTotal;
        internal int AddedCrimeTotal;
        internal int ResultingCrimeTotal;
        internal Dictionary<string, int> CrimeIncreases = new Dictionary<string, int>();
    }

    internal sealed class NightForecastInput
    {
        internal int EvidenceLevel;
        internal IList<int> CurrentCrimeAmounts = new List<int>();
        internal bool UseFixer;
        internal int FixerTier = 1;
        /// <summary>When true with UseFixer, apply Wilde Network fixer IV (35% then -1000) instead of tiers 1–3.</summary>
        internal bool UseWildFixer4;
        internal bool SecTrusted;
        internal bool SecPriority;
        internal bool SecWatchlist;
        internal bool UlPetition;
    }

    internal sealed class NightForecastResult
    {
        internal int CurrentEvidenceLevel;
        internal int CurrentCrimeTotal;
        internal int AfterFixerCrimeTotal;
        internal int AfterDecayCrimeTotal;
        internal int BaseEvidenceDelta;
        internal int EvidenceDelta;
        internal int NextEvidenceLevel;
        internal bool ReachesInvestigationCap;
        internal List<int> AfterFixerAmounts = new List<int>();
        internal List<int> AfterDecayAmounts = new List<int>();
    }
}

