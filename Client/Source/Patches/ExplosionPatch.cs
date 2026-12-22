using Barotrauma;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
using Microsoft.Xna.Framework;

namespace BarotraumabHaptics.Source.Patches
{
    [HarmonyPatch(typeof(Explosion), nameof(Explosion.Explode))]
    internal static class ExplosionPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Explosion __instance, Vector2 worldPosition, out bool __state)
        {
            __state = false;
            if (!ConfigurationManager.Configuration.Combat.Explosion.Enabled)
                return;

            if (!__instance.Attack.Afflictions.Any())
                return;

            Character character = Character.Controlled;

            if (character == null || character.IsDead)
                return;

            if (__instance.CameraShake <= 0f || __instance.CameraShakeRange <= 0f)
                return;

            float radius = __instance.CameraShakeRange;
            float distance = Vector2.Distance(character.WorldPosition, worldPosition);

            if (HapticManager.ActiveSubmarineCrushCount > 0)
                return;

            if (distance >= radius)
                return;

            float normalized = Math.Clamp(distance / radius, 0f, 1f);
            float shakeFactor = Math.Clamp(__instance.CameraShake / 50, 0f, 1f);
            float intensity = MathF.Pow(1f - normalized, 2f) * shakeFactor;
            Vector2 relativePosition = worldPosition - character.WorldPosition;
            float facingX = relativePosition.X * character.AnimController.Dir;
            float angleX = facingX < 0f ? 180f : 0f;

            intensity *= ConfigurationManager.Configuration.Combat.Explosion.Intensity;

            HapticManager.PlayEffect("explosion", intensity, 1f, angleX);
            HapticManager.ActiveExplosionCount++;
            __state = true;

#if DEBUG
            BarotraumabHaptics.DebugConsole.NewMessage(
                $"Explosion | " +
                $"Attack Force: {__instance.Attack.Force} | " +
                $"Attack Range: {__instance.Attack.Range} | " +
                $"Distance: {distance:F2} | " +
                $"Radius: {radius:F2} | " +
                $"Intensity: {intensity:P0} | " +
                $"CameraShake: {__instance.CameraShake} | " +
                $"Direction: {(angleX == 0f ? "Front" : "Back")}", Color.Purple
            );
#endif
        }

        [HarmonyFinalizer]
        private static void Finalizer(bool __state)
        {
            if(__state)
                HapticManager.ActiveExplosionCount--;
        }
    }
}
