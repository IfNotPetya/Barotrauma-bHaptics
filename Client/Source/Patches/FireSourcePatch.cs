using Barotrauma;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
using System.Diagnostics;

namespace BarotraumabHaptics.Source.Patches
{
    [HarmonyPatch(nameof(FireSource), nameof(FireSource.DamageCharacters))]
    internal static class FireSourcePatch
    {
        private static readonly Stopwatch _fireCooldown = new();

        [HarmonyPrefix]
        public static void Prefix(FireSource __instance)
        {
            if (!ConfigurationManager.IsInitialized || !ConfigurationManager.FireEnabled.Value)
                return;

            Character character = Character.Controlled;

            if (character == null || character.IsDead || character.CurrentHull == null)
                return;

            if (__instance.Removed || !__instance.DamagesCharacters || __instance.Size.X <= 0f)
                return;

            if (__instance.Hull != character.CurrentHull)
                return;

            if (!__instance.IsInDamageRange(character, __instance.DamageRange))
                return;

            if (_fireCooldown.IsRunning && _fireCooldown.ElapsedMilliseconds < 2500)
                return;

            _fireCooldown.Restart();

            float intensity = Math.Clamp(MathF.Sqrt(__instance.Size.X / 500f), 0.2f, 1f);
            intensity *= ConfigurationManager.FireIntensity.Value;
            HapticManager.PlayEffect("fire", intensity);

#if DEBUG
            LuaCsLogger.LogMessage(
                $"[bHaptics] Fire | " +
                $"Size: {__instance.Size.X:F2} | " +
                $"Intensity: {intensity:P0}"
            );
#endif
        }
    }
}
