using HarmonyLib;

namespace DropSilkSoar.HarmonyPatches
{
    [HarmonyPatch(typeof(HeroController), "CanHarpoonDash")]
    public static class HeroController_CanHarpoonDash
    {
        [HarmonyPrefix]
        public static bool Prefix(HeroController __instance, ref bool __result)
        {
            // If we MIGHT clawline, but we're pressing down, that means we're
            // trying to superjump, so we shouldn't
            if (__instance.IsPressingOnlyDown())
            {
                __result = false;
                return false;
            }

            return true;
        }
    }
}