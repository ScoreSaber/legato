#nullable enable

#if BEAT_SABER_1_46_0
using Legato.XR.InputFocus;
using HarmonyLib;

namespace Legato {
    [HarmonyPatch(typeof(UnityXRSystemState), nameof(UnityXRSystemState.hasInputFocus), MethodType.Getter)]
    internal static class UnityXRSystemStateInputFocusPatch {
        private static void Postfix(ref bool __result) => __result = InputFocusEvents.RaiseInputFocusEvaluated(__result);
    }

    [HarmonyPatch(typeof(UnityXRSystemState), nameof(UnityXRSystemState.IsAppFocusCurrentlyLost))]
    internal static class UnityXRSystemStateAppFocusPatch {
        private static void Postfix(ref bool __result) => __result = !InputFocusEvents.RaiseInputFocusEvaluated(!__result);
    }
}
#endif
