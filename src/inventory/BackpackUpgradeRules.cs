using System;

namespace NextOpeningVisitors
{
    internal readonly struct BackpackSize
    {
        internal BackpackSize(int width, int height)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));
            Width = width;
            Height = height;
        }

        internal int Width { get; }
        internal int Height { get; }
        internal int Area => checked(Width * Height);

        public override string ToString() => Width + "×" + Height;
    }

    internal sealed class BackpackUpgradePath
    {
        internal BackpackUpgradePath(string identifier, params BackpackSize[] sizes)
        {
            Identifier = identifier ?? throw new ArgumentNullException(nameof(identifier));
            if (sizes == null || sizes.Length != BackpackUpgradeRules.SizeLevelCount)
                throw new ArgumentException("Each backpack requires a base size and three upgrade sizes.", nameof(sizes));
            Sizes = sizes;
        }

        internal string Identifier { get; }
        internal BackpackSize[] Sizes { get; }
    }

    internal static class BackpackUpgradeRules
    {
        internal const string UpgradeLevelTag = "NOI_BACKPACK_UPGRADE_LEVEL_INT";
        internal const int MaxSizeLevel = 3;
        internal const int SizeLevelCount = MaxSizeLevel + 1;
        internal const int MaxPages = 5;
        internal const int MaxExtraTabs = MaxPages - 1;

        private static readonly BackpackUpgradePath[] Paths =
        {
            new BackpackUpgradePath("fanny_pack",
                new BackpackSize(3, 3), new BackpackSize(6, 6), new BackpackSize(8, 8), new BackpackSize(10, 10)),
            new BackpackUpgradePath("satchel",
                new BackpackSize(6, 3), new BackpackSize(8, 5), new BackpackSize(8, 8), new BackpackSize(12, 8)),
            new BackpackUpgradePath("kids_backpack",
                new BackpackSize(5, 5), new BackpackSize(7, 7), new BackpackSize(8, 8), new BackpackSize(11, 9)),
            new BackpackUpgradePath("kids_backpack_large",
                new BackpackSize(5, 6), new BackpackSize(7, 7), new BackpackSize(9, 8), new BackpackSize(11, 9)),
            new BackpackUpgradePath("backpack_small",
                new BackpackSize(6, 6), new BackpackSize(8, 7), new BackpackSize(9, 8), new BackpackSize(10, 10)),
            new BackpackUpgradePath("backpack_medium",
                new BackpackSize(6, 9), new BackpackSize(7, 9), new BackpackSize(9, 9), new BackpackSize(11, 10)),
            new BackpackUpgradePath("backpack_medium_military",
                new BackpackSize(6, 9), new BackpackSize(8, 9), new BackpackSize(8, 10), new BackpackSize(11, 10)),
            new BackpackUpgradePath("backpack_large",
                new BackpackSize(8, 9), new BackpackSize(9, 10), new BackpackSize(10, 11), new BackpackSize(11, 11)),
            new BackpackUpgradePath("backpack_large_military",
                new BackpackSize(7, 11), new BackpackSize(7, 12), new BackpackSize(8, 12), new BackpackSize(10, 12)),
        };

        internal static BackpackUpgradePath[] AllPaths() => (BackpackUpgradePath[])Paths.Clone();

        internal static bool IsSupported(string? identifier)
        {
            return FindPath(identifier) != null;
        }

        internal static int ClampLevel(int level)
        {
            return Math.Min(MaxSizeLevel, Math.Max(0, level));
        }

        internal static int ClampExtraTabs(int extraTabs)
        {
            return Math.Min(MaxExtraTabs, Math.Max(0, extraTabs));
        }

        internal static int ClampPages(int pages)
        {
            return Math.Min(MaxPages, Math.Max(1, pages));
        }

        internal static BackpackSize GetSize(string? identifier, int level)
        {
            BackpackUpgradePath? path = FindPath(identifier);
            if (path == null) throw new ArgumentException("Unsupported backpack: " + identifier, nameof(identifier));
            return path.Sizes[ClampLevel(level)];
        }

        internal static bool TryGetNextSize(
            string? identifier,
            int currentLevel,
            out int nextLevel,
            out BackpackSize nextSize,
            out int addedCellsPerPage)
        {
            nextLevel = ClampLevel(currentLevel) + 1;
            nextSize = default;
            addedCellsPerPage = 0;
            if (!IsSupported(identifier) || currentLevel < 0 || currentLevel >= MaxSizeLevel)
                return false;

            BackpackSize current = GetSize(identifier, currentLevel);
            nextSize = GetSize(identifier, nextLevel);
            addedCellsPerPage = checked(nextSize.Area - current.Area);
            return addedCellsPerPage > 0;
        }

        internal static int GetTotalCapacity(string? identifier, int level, int pages)
        {
            return checked(GetSize(identifier, level).Area * ClampPages(pages));
        }

        internal static bool CanUpgradeSize(
            bool featureEnabled,
            bool sourceAndTargetOwned,
            bool targetSupported,
            bool hasValidGrid,
            int currentLevel)
        {
            return featureEnabled && sourceAndTargetOwned && targetSupported && hasValidGrid &&
                currentLevel >= 0 && currentLevel < MaxSizeLevel;
        }

        internal static bool CanUpgradePages(
            bool featureEnabled,
            bool sourceAndTargetOwned,
            bool targetSupported,
            bool hasValidGrid,
            int currentPages)
        {
            return featureEnabled && sourceAndTargetOwned && targetSupported && hasValidGrid &&
                currentPages >= 1 && currentPages < MaxPages;
        }

        // Upgrade info text, upgrade controls, and upgrade interception
        // apply only when the feature is on and the item is supported.
        // Persistence and restore stay independent of this rule.
        internal static bool ShouldShowUpgradeInfo(bool featureEnabled, bool targetSupported)
        {
            return featureEnabled && targetSupported;
        }

        internal static int GetKitTabs(string? identifier)
        {
            return IsSupported(identifier) ? 1 : 0;
        }

        private static BackpackUpgradePath? FindPath(string? identifier)
        {
            if (string.IsNullOrEmpty(identifier)) return null;
            foreach (BackpackUpgradePath path in Paths)
            {
                if (string.Equals(path.Identifier, identifier, StringComparison.Ordinal))
                    return path;
            }
            return null;
        }
    }
}
