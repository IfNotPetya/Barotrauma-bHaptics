using Barotrauma;
using Barotrauma.Items.Components;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;

namespace BarotraumabHaptics.Source.Patches
{
    [HarmonyPatch(typeof(Turret), nameof(Turret.Launch))]
    internal static class TurrentLaunchPatch
    {

        [HarmonyPrefix]
        private static void Prefix(Character user, Item projectile, out bool __state)
        {
            __state = false;
            if (user == null || projectile == null)
                return;
            HapticManager.ActiveTurretLaunchCount++;
            __state = true;
        }

        [HarmonyFinalizer]
        private static void Finalizer(bool __state)
        {
            if(__state)
                HapticManager.ActiveTurretLaunchCount--;
        }
    }
}
