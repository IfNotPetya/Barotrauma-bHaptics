using Barotrauma;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
using Microsoft.Xna.Framework;
using System.Diagnostics;

namespace BarotraumabHaptics.Source.Patches
{
    [HarmonyPatch(typeof(CharacterHealth), nameof(CharacterHealth.ApplyAffliction))]
    internal static class CharacterAfflictionPatch
    {

        private static readonly Stopwatch _EletricShockCooldown = new();

        [HarmonyPostfix]
        private static void Postfix(CharacterHealth __instance, Affliction affliction)
        {
            Character character = Character.Controlled;

            if (character == null || character.IsDead)
                return;

            if (__instance != character.CharacterHealth)
                return;

            string affilicationType = affliction.Prefab.Identifier.Value;

            if(affilicationType == "electricshock")
            {
                if (!ConfigurationManager.Configuration.Health.ElectricShock.Enabled)
                    return;

                if (affliction.Strength <= 0f)
                    return;

                if (_EletricShockCooldown.IsRunning && _EletricShockCooldown.ElapsedMilliseconds < 1000)
                    return;

                _EletricShockCooldown.Restart();

                float intensity = Math.Clamp(affliction.Strength / 60f, 0.1f, 1f);
                intensity *= ConfigurationManager.Configuration.Health.ElectricShock.Intensity;

                HapticManager.PlayEffect("electric_shock", intensity);

#if DEBUG
                BarotraumabHaptics.DebugConsole.NewMessage(
                    $"[bHaptics] Electric Shock | " +
                    $"Strength: {affliction.Strength:F2} | " +
                    $"Intensity: {intensity:P0}", Color.Purple
                );
#endif
            }
        }
    }
}
