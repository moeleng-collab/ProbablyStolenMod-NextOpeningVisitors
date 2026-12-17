using System;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Pure rules for moving full material-compactor packs out of the three
    /// vanilla packing tools after use. Full = compacted count reached 20.
    /// </summary>
    internal static class CompactorFullPackAutoMoveRules
    {
        internal const int FeatureId = 34;
        internal const int FullPackCount = 20;

        internal const string ScrapCompactorId = "scrap_compactor";
        internal const string PartsOrganizerId = "parts_organizer";
        internal const string WireSpoolerId = "wire_spooler";

        internal const string DestinationCounter = "counter";
        internal const string DestinationWarehouse = "warehouse";
        internal const string DestinationNone = "none";

        internal static readonly string[] ToolIds =
        {
            ScrapCompactorId,
            PartsOrganizerId,
            WireSpoolerId
        };

        internal static bool IsTargetTool(string? toolId)
        {
            if (string.IsNullOrEmpty(toolId)) return false;
            for (int i = 0; i < ToolIds.Length; i++)
            {
                if (ToolIds[i].Equals(toolId, StringComparison.Ordinal))
                    return true;
            }
            return false;
        }

        internal static bool ShouldHandleAfterUse(bool featureEnabled, string? toolId)
        {
            return featureEnabled && IsTargetTool(toolId);
        }

        /// <summary>
        /// Vanilla GetCount is clamped to 1..20; a pack is full at 20.
        /// </summary>
        internal static bool IsFullPackCount(int compactedCount)
        {
            return compactedCount >= FullPackCount;
        }

        /// <summary>
        /// Prefer counter; if it cannot take the pack, warehouse; else stay put.
        /// </summary>
        internal static string ChooseDestination(bool counterCanAccept, bool warehouseCanAccept)
        {
            if (counterCanAccept) return DestinationCounter;
            if (warehouseCanAccept) return DestinationWarehouse;
            return DestinationNone;
        }
    }
}
