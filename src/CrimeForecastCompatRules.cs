using System;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Pure formulas for crime-forecast compatibility with Proficiency and Wilde Network.
    /// No game calls; safe for unit tests.
    /// </summary>
    internal static class CrimeForecastCompatRules
    {
        internal const int DefaultWhitewashPercent = 30;
        internal const int WhitewashPercentCap = 90;
        internal const int LinePercentCap = 95;
        internal const float WildFixer4Percent = 0.35f;
        internal const int WildFixer4Flat = 1000;

        internal static bool IsProficiencyContrabandCrime(string? crimeId)
        {
            if (string.IsNullOrEmpty(crimeId)) return false;
            switch (crimeId)
            {
                case "CONTRABAND_TRAFFICKING":
                case "DRUG_TRAFFICKING":
                case "FENCING":
                case "CARD_TRAFFICKING":
                    return true;
                default:
                    return false;
            }
        }

        internal static bool IsWeaponLineCrimeId(string? crimeId)
        {
            if (string.IsNullOrEmpty(crimeId)) return false;
            string id = crimeId!;
            return id.IndexOf("CONTRABAND", StringComparison.OrdinalIgnoreCase) >= 0
                || id.IndexOf("WEAPON", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        internal static int LinePercentFromRank(int rank)
        {
            if (rank <= 0) return 0;
            int pct = rank * 4;
            return pct > LinePercentCap ? LinePercentCap : pct;
        }

        internal static int ClampWhitewashPercent(int percent)
        {
            if (percent <= 0) return 0;
            return percent > WhitewashPercentCap ? WhitewashPercentCap : percent;
        }

        /// <summary>
        /// Same rounding as Proficiency prefixes: MidpointRounding.AwayFromZero.
        /// </summary>
        internal static int ApplyPercentReduction(int amount, int percent)
        {
            if (amount <= 0 || percent <= 0) return amount < 0 ? 0 : amount;
            int reduced = (int)Math.Round(amount * (1.0 - percent / 100.0), MidpointRounding.AwayFromZero);
            return reduced < 0 ? 0 : reduced;
        }

        /// <summary>
        /// Order matches the documented Proficiency prefix assumption:
        /// whitewash → smuggle line → weapon line (daily-limit specs skipped).
        /// </summary>
        internal static int ApplyProficiencyTradeReductions(
            int amount,
            string crimeId,
            int whitewashPercent,
            int smuggleLinePercent,
            int weaponLinePercent,
            bool matchesWeaponCategory)
        {
            int value = amount;
            int wash = ClampWhitewashPercent(whitewashPercent);
            if (wash > 0 && IsProficiencyContrabandCrime(crimeId))
                value = ApplyPercentReduction(value, wash);

            if (smuggleLinePercent > 0)
            {
                int smuggle = smuggleLinePercent > LinePercentCap ? LinePercentCap : smuggleLinePercent;
                value = ApplyPercentReduction(value, smuggle);
            }

            if (weaponLinePercent > 0 && matchesWeaponCategory && IsWeaponLineCrimeId(crimeId))
            {
                int weapon = weaponLinePercent > LinePercentCap ? LinePercentCap : weaponLinePercent;
                value = ApplyPercentReduction(value, weapon);
            }

            return value;
        }

        internal static int ApplyWildFixer4(int amount)
        {
            int value = amount;
            if (value > 0) value -= (int)(value * WildFixer4Percent);
            else value = 0;
            value -= WildFixer4Flat;
            return value < 0 ? 0 : value;
        }

        internal static int ParsePercentConfig(string? raw, int fallback)
        {
            if (string.IsNullOrEmpty(raw)) return fallback;
            string text = raw!;
            int n = 0;
            bool any = false;
            foreach (char c in text)
            {
                if (c >= '0' && c <= '9')
                {
                    any = true;
                    n = n * 10 + (c - '0');
                    if (n > 1000) break;
                }
                else if (any)
                {
                    break;
                }
            }
            return any ? n : fallback;
        }

        internal static int WildeAlcoholTobaccoBonusPercent(bool unlocked) => unlocked ? 25 : 0;
        internal static int WildeWaterBonusPercent(bool unlocked) => unlocked ? 10 : 0;
        internal static int WildeHandmadeWineBonusPercent(bool unlocked) => unlocked ? 15 : 0;

        internal static long ApplySalePriceBonus(long negotiatedValue, int bonusPercent)
        {
            if (negotiatedValue <= 0 || bonusPercent == 0) return negotiatedValue;
            return negotiatedValue * (100L + bonusPercent) / 100L;
        }

        internal static bool IsAlcoholOrTobacco(bool isAlcoholType, bool hasCigaretteTag, string? identifier)
        {
            if (isAlcoholType || hasCigaretteTag) return true;
            if (string.IsNullOrEmpty(identifier)) return false;
            string name = identifier!;
            return name.Contains("cigarette") || name.Contains("cigar") || name.Contains("tobacco");
        }

        internal static bool IsWaterItem(bool isWaterRationType, bool isWaterType, string? identifier)
        {
            if (isWaterRationType || isWaterType) return true;
            if (string.IsNullOrEmpty(identifier)) return false;
            string name = identifier!;
            return name.Contains("water") || name.Contains("faucet_water");
        }

        internal static bool IsHandmadeWine(bool hasWineContainerState, bool isCounterfeit, int wineState)
        {
            if (!hasWineContainerState || isCounterfeit) return false;
            return wineState == 1 || wineState == 2;
        }

        internal static bool MatchesWeaponCategory(
            bool isWeaponType,
            bool isFirearmType,
            bool isGunModType,
            bool hasMeleeWeaponTag,
            bool hasMeleeSharpTag,
            bool hasMeleeBluntTag,
            bool hasAntiqueFirearmTag,
            bool hasAdvGunTag,
            bool hasWeaponModTag,
            bool hasGunFrameTag)
        {
            if (isWeaponType || isFirearmType || isGunModType) return true;
            return hasMeleeWeaponTag || hasMeleeSharpTag || hasMeleeBluntTag
                || hasAntiqueFirearmTag || hasAdvGunTag || hasWeaponModTag || hasGunFrameTag;
        }
    }
}

