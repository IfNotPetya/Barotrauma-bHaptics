using Barotrauma;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
using Microsoft.Xna.Framework;
using static BarotraumabHaptics.Source.Effects.DamageEffect;
using static BarotraumabHaptics.Source.Utilities.Methods;

namespace BarotraumabHaptics.Source.Patches
{
    [HarmonyPatch(typeof(Character), nameof(Character.DamageLimb))]
    internal static class CharacterDamageLimbPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Character __instance, Vector2 worldPosition, Limb hitLimb, AttackResult __result)
        {
            if (!ConfigurationManager.Configuration.Damage.Damage.Enabled)
                return;

            if (Character.Controlled == null || __instance != Character.Controlled || hitLimb == null || __result.Damage <= 0)
                return;

            if (HapticManager.ActiveExplosionCount > 0 || HapticManager.ActiveElectricShockCount > 0)
                return;

            if (__result.Damage < ConfigurationManager.Configuration.Damage.MinimumDamage)
                return;

            float relativeX = worldPosition.X - hitLimb.WorldPosition.X;
            float relativeY = worldPosition.Y - hitLimb.WorldPosition.Y;
            float facingX = relativeX * __instance.AnimController.Dir;
            float angleX = facingX < 0f ? 180f : 0;

            bool angleAxis = false;

            DAMAGE_EVENT damageEvent = GetDamageEvent(hitLimb.type);
            if (damageEvent == DAMAGE_EVENT.TORSO || damageEvent == DAMAGE_EVENT.WAIST)
                angleAxis = true;

            float offsetY = damageEvent == DAMAGE_EVENT.TORSO ? GetTorsoOffset(hitLimb, worldPosition) : 0f;

            if(damageEvent != DAMAGE_EVENT.UNKNOWN)
                HapticManager.PlayEffect(GetEventId(damageEvent), GetEventIntensity(__result.Damage), 1f, angleAxis ? angleX : 0f, offsetY);

#if DEBUG
            BarotraumabHaptics.DebugConsole.NewMessage(
                $"Damage_Event: {damageEvent} | " +
                $"Limb: {hitLimb.type} | " +
                $"Damage: {__result.Damage:F2} | " +
                $"X: {relativeX:F2} | " +
                $"Y: {relativeY:F2} | " +
                $"Direction: {__instance.AnimController.Dir} | ", Color.Purple
            );
#endif
        }
    }
}
