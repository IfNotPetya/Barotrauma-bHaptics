using Barotrauma;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;

namespace BarotraumabHaptics.Source.Patches
{
    [HarmonyPatch(typeof(Character), nameof(Character.Kill))]
    internal static class CharacterKillPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Character __instance, out bool __state)
        {
            __state = __instance == Character.Controlled && !__instance.IsDead;
        }

        [HarmonyPostfix]
        private static void Postfix(Character __instance, bool __state)
        {
            if (!ConfigurationManager.IsInitialized || !ConfigurationManager.Configuration.Health.DeathHeartbeat.Enabled)
                return;

            if (!__state || !__instance.IsDead)
                return;
            HapticManager.PlayEffect("death_heartbeat", ConfigurationManager.Configuration.Health.DeathHeartbeat.Intensity);
            HealthManager.Reset();
        }
    }
}
