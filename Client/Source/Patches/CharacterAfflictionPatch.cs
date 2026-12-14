using Barotrauma;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
using Microsoft.Xna.Framework;

namespace BarotraumabHaptics.Source.Patches
{
    [HarmonyPatch(typeof(CharacterHealth), nameof(CharacterHealth.AddAffliction))]
    internal static class CharacterAfflictionPatch
    {

        [HarmonyPostfix]
        private static void Postfix(CharacterHealth __instance, Affliction newAffliction)
        {
            Character character = Character.Controlled;

            if (character == null || character.IsDead)
                return;

            if (__instance != character.CharacterHealth)
                return;

            string affilicationType = newAffliction.Prefab.Identifier.Value;

            if(affilicationType == "electricshock")
            {
                if (!ConfigurationManager.Configuration.Health.ElectricShock.Enabled)
                    return;

                if (newAffliction.Strength <= 0f)
                    return;

                float intensity = Math.Clamp(newAffliction.Strength / 60f, 0.1f, 1f);
                intensity *= ConfigurationManager.Configuration.Health.ElectricShock.Intensity;

                HapticManager.PlayEffect("electric_shock", intensity);

#if DEBUG
                BarotraumabHaptics.DebugConsole.NewMessage(
                    $"Electric Shock | " +
                    $"Strength: {newAffliction.Strength:F2} | " +
                    $"Intensity: {intensity:P0}", Color.Purple
                );
#endif
            }
        }
    }
}
