using Barotrauma;
using Barotrauma.Items.Components;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
using Microsoft.Xna.Framework;

namespace BarotraumabHaptics.Source.Patches
{
    [HarmonyPatch(typeof(MeleeWeapon), nameof(MeleeWeapon.Use))]
    internal static class WeaponMeleePatch
    {
        [HarmonyPrefix]
        private static void Prefix(bool ___hitting, out bool __state)
        {
            __state = ___hitting;
        }

        [HarmonyPostfix]
        private static void Postfix(MeleeWeapon __instance, Character character, bool ___hitting, bool __state)
        {
            if (!ConfigurationManager.Configuration.Combat.MeleeRecoil.Enabled)
                return;

            if (__state || !___hitting)
                return;

            if (character == null || character != Character.Controlled)
                return;

            Item weapon = __instance.Item;
            bool isLeftHand = character.Inventory.IsInLimbSlot(weapon, InvSlotType.LeftHand);
            bool isRightHand = character.Inventory.IsInLimbSlot(weapon, InvSlotType.RightHand);

            string? hand = WeaponsManager.GetWeaponHand(isLeftHand, isRightHand);
            WeaponsManager.MeleeWeaponType weaponType = WeaponsManager.GetMeleeWeaponType(weapon);
            if (hand == null)
                return;

            if (weaponType == WeaponsManager.MeleeWeaponType.None || weaponType == WeaponsManager.MeleeWeaponType.Unknown || weaponType == WeaponsManager.MeleeWeaponType.Medical)
                return;

            string eventId = $"recoil_melee_{weaponType.ToString().ToLowerInvariant()}_{hand}";
            HapticManager.PlayEffect(eventId, ConfigurationManager.Configuration.Combat.MeleeRecoil.Intensity);

#if DEBUG
            BarotraumabHaptics.DebugConsole.NewMessage($"[bHaptics] Melee Swing: {weapon.Prefab.Identifier} | Left: {isLeftHand} | Right: {isRightHand}", Color.Purple);
#endif
        }
    }
}
