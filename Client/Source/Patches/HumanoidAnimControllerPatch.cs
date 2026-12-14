using Barotrauma;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
using Microsoft.Xna.Framework;

namespace BarotraumabHaptics.Source.Patches
{
    [HarmonyPatch(typeof(HumanoidAnimController), nameof(HumanoidAnimController.UpdateCPR))]
    internal static class HumanoidAnimControllerPatch
    {
        [HarmonyPrefix]
        public static void Prefix(float ___cprPumpTimer, out float __state)
        {
            __state = ___cprPumpTimer;
        }

        [HarmonyPostfix]
        public static void Postfix(Character ___character, float ___cprPumpTimer, float __state)
        {
            if (!ConfigurationManager.Configuration.Health.CPR.Enabled)
                return;

            if (__state <= ___cprPumpTimer)
                return;

            if (___character == null || ___character.SelectedCharacter == null || Character.Controlled == null)
                return;

            Character rescuer = ___character;
            Character patient = ___character.SelectedCharacter;
            Character localPlayer = Character.Controlled;

            if (localPlayer.IsDead)
                return;

            if (rescuer != localPlayer && patient != localPlayer)
                return;

            // CPR on yourself!
            if (localPlayer == patient)
            {
                HealthManager.CPRCountdown = 1.2d;
                HapticManager.PlayEffect("receive_cpr", ConfigurationManager.Configuration.Health.CPR.Intensity);
            }

            // CPR on a other Person!
            if (localPlayer == rescuer)
                HapticManager.PlayEffect("perform_cpr", ConfigurationManager.Configuration.Health.CPR.Intensity);

#if DEBUG
            BarotraumabHaptics.DebugConsole.NewMessage(
                $"Rescuer: {rescuer.Name} | Patient: {patient.Name} | LocalPlayer: {localPlayer.Name} | Before: {__state} | After: {___cprPumpTimer}"    
            , Color.Purple);
#endif
        }
    }
}
