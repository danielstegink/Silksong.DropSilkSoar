using GlobalEnums;
using HarmonyLib;

namespace DropSilkSoar.HarmonyPatches
{
    [HarmonyPatch(typeof(HeroController), "Update")]
    public static class HeroController_Update
    {
        [HarmonyPostfix]
        public static void Postfix(HeroController __instance)
        {
            // If we try to Silk Soar in mid-air, but don't harpoon, we land and nothing happens
            // So, after we land, we need to tell the game to double-check if we're trying to Silk Soar
            if (!__instance.IsPressingOnlyDown())
            {
                return;
            }

            if (!__instance.inputHandler.inputActions.SuperDash.WasPressed &&
                !__instance.inputHandler.inputActions.SuperDash.IsPressed)
            {
                return;
            }

            if (!__instance.CanSuperJump())
            {
                return;
            }
            //DropSilkSoar.instance.Log("Can superjump");

            if (__instance.controlReqlinquished)
            {
                DropSilkSoar.instance.Log("Control relinquished");
                EventRegister.SendEvent(EventRegisterEvents.FsmCancel);
                __instance.RegainControl();
                __instance.StartAnimationControlToIdle();
            }

            __instance.superJumpFSM.SendEventSafe("DO MOVE");
        }
    }
}