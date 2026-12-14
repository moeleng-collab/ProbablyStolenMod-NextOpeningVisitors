using System;
using HarmonyLib;

namespace NextOpeningVisitors
{
    // t315u: latest pour reached AddLiquid (null-machine guard logged) and then threw
    // ArgumentNullException "Null key". A null tag name makes TagSystem dictionary access throw that.
    // Treat a null tag as absent so a liquid part with no name cannot abort the pour.
    [HarmonyPatch(typeof(GameItem), nameof(GameItem.ReadTagInt), new Type[] { typeof(string) })]
    internal static class NullTagReadIntGuardPatch
    {
        private static bool Prefix(string tagName, ref int __result)
        {
            if (tagName != null) return true;
            __result = 0;
            DebugLog.Log("ReadTagInt called with a null tag; treated as 0 so liquid pour can continue.");
            return false;
        }
    }

    [HarmonyPatch(typeof(GameItem), nameof(GameItem.ModifyTag), new Type[] { typeof(string), typeof(Action<TagState>), typeof(bool) })]
    internal static class NullTagModifyGuardPatch
    {
        private static bool Prefix(GameItem __instance, string tagName, ref GameItem __result)
        {
            if (tagName != null) return true;
            __result = __instance;
            DebugLog.Log("ModifyTag called with a null tag; skipped so liquid pour can continue.");
            return false;
        }
    }

    [HarmonyPatch(typeof(WaterHelper), nameof(WaterHelper.PourNudka))]
    internal static class NudkaPourTracePatch
    {
        private static void Prefix(GameItem container)
        {
            DebugLog.Log("PourNudka start: container=" + Label(container));
        }

        private static void Postfix(GameItem container)
        {
            DebugLog.Log("PourNudka finished: container=" + Label(container));
        }

        private static Exception? Finalizer(GameItem container, Exception? __exception)
        {
            if (__exception != null)
                DebugLog.Log("PourNudka failed: container=" + Label(container) + " error=" + __exception);
            return __exception;
        }

        private static string Label(GameItem? item)
        {
            if (item == null) return "null";
            return (item.name ?? item.identifier ?? "?") + "#" + item.uniqueId + "(" + (item.identifier ?? "?") + ")";
        }
    }

    [HarmonyPatch(typeof(WaterHelper), nameof(WaterHelper.AddLiquid))]
    internal static class NudkaAddLiquidTracePatch
    {
        private static Exception? Finalizer(GameItem waterContainer, string liquidId, Exception? __exception)
        {
            if (__exception != null)
                DebugLog.Log("AddLiquid failed: liquid=" + (liquidId ?? "null") + " container=" + Label(waterContainer) + " error=" + __exception);
            return __exception;
        }

        private static string Label(GameItem? item)
        {
            if (item == null) return "null";
            return (item.name ?? item.identifier ?? "?") + "#" + item.uniqueId + "(" + (item.identifier ?? "?") + ")";
        }
    }

    [HarmonyPatch(typeof(WaterHelper), nameof(WaterHelper.AddWater))]
    internal static class NudkaAddWaterTracePatch
    {
        private static Exception? Finalizer(GameItem waterContainer, Exception? __exception)
        {
            if (__exception != null)
                DebugLog.Log("AddWater failed: container=" + Label(waterContainer) + " error=" + __exception);
            return __exception;
        }

        private static string Label(GameItem? item)
        {
            if (item == null) return "null";
            return (item.name ?? item.identifier ?? "?") + "#" + item.uniqueId + "(" + (item.identifier ?? "?") + ")";
        }
    }

    [HarmonyPatch(typeof(ItemMouseDragHandler), "EndDrag", new Type[] { typeof(bool) })]
    internal static class NudkaEndDragTracePatch
    {
        private static Exception? Finalizer(Exception? __exception)
        {
            if (__exception != null)
                DebugLog.Log("EndDrag failed: " + __exception);
            return __exception;
        }
    }
}
