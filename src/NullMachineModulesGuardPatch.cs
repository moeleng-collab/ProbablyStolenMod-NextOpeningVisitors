using System;
using System.Collections.Generic;
using HarmonyLib;

namespace NextOpeningVisitors
{
    // t313u/t314u: pouring nudka into a loose water container calls WaterHelper.AddLiquid.
    // Module Crafter's solvent-recovery prefix then calls MachineHelper.GetModules on the
    // container's parent item. A container sitting in the player inventory has no parent
    // machine, so GetModules(null) throws and the pour is aborted before the liquid is added.
    //
    // t323u: skipping the original method is not enough. Harmony still runs other postfixes.
    // Chip Slot Expansion's ListSpecialistModules.Postfix calls ConditionalWeakTable.TryGetValue
    // with that null machine and throws ArgumentNullException "Null key".
    [HarmonyPatch(typeof(MachineHelper), nameof(MachineHelper.GetModules))]
    internal static class NullMachineModulesGuardPatch
    {
        private static bool Prefix(GameItem machine, ref List<GameItem> __result)
        {
            if (machine != null) return true;
            __result = new List<GameItem>();
            DebugLog.Log("GetModules called with no machine; returned an empty module list so liquid pour can continue.");
            return false;
        }

        private static Exception? Finalizer(GameItem machine, Exception? __exception, ref List<GameItem> __result)
        {
            if (__exception == null) return null;
            if (machine != null) return __exception;
            if (!IsNullKey(__exception)) return __exception;
            if (__result == null) __result = new List<GameItem>();
            DebugLog.Log("GetModules postfix threw Null key for a missing machine; ignored so liquid pour can continue.");
            return null;
        }

        private static bool IsNullKey(Exception exception)
        {
            Exception? current = exception;
            while (current != null)
            {
                if (current is ArgumentNullException arg && (arg.ParamName == "key" || (arg.Message != null && arg.Message.IndexOf("Null key", StringComparison.Ordinal) >= 0)))
                    return true;
                current = current.InnerException;
            }
            return false;
        }
    }
}
