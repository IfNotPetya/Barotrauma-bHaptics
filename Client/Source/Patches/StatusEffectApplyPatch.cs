using Barotrauma;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
using Microsoft.Xna.Framework;

namespace BarotraumabHaptics.Source.Patches
{
    [HarmonyPatch(typeof(StatusEffect), nameof(StatusEffect.Apply), [typeof(float), typeof(Entity), typeof(IReadOnlyList<ISerializableEntity>), typeof(Vector2?)])]
    internal static class StatusEffectApplyPatch
    {
        [HarmonyPrefix]
        private static void Prefix(StatusEffect __instance, IReadOnlyList<ISerializableEntity> targets, out bool __state)
        {
            __state = false;
            foreach (var target in targets)
            {
                if (target is not Character character)
                    continue;
                if (target != Character.Controlled)
                    continue;
                if (!__instance.Afflictions.Any(r => r.Prefab.Identifier.Value == "electricshock") || !ConfigurationManager.Configuration.Health.ElectricShock.Enabled)
                    continue;
                HapticManager.ActiveElectricShockCount++;
                __state = true;
                break;
            }
        }

        [HarmonyFinalizer]
        private static void Finalizer(bool __state)
        {
            if (__state)
                HapticManager.ActiveElectricShockCount--;
        }
    }
}
