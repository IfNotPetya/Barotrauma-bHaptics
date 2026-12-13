using Barotrauma;
using Barotrauma.Items.Components;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
using Microsoft.Xna.Framework;

namespace BarotraumabHaptics.Source.Patches
{
    [HarmonyPatch(typeof(RangedWeapon), nameof(RangedWeapon.Use))]
    internal static class WeaponRecoilPatch
    {
        [HarmonyPostfix]
        private static void Postfix(RangedWeapon __instance, Character character, bool __result)
        {
            if (!ConfigurationManager.Configuration.Combat.RangedRecoil.Enabled)
                return;

            if (!__result)
                return;

            if (character == null || character != Character.Controlled)
                return;

            Item weapon = __instance.Item;
            bool isLeftHand = character.Inventory.IsInLimbSlot(weapon, InvSlotType.LeftHand);
            bool isRightHand = character.Inventory.IsInLimbSlot(weapon, InvSlotType.RightHand);

            string? hand = WeaponsManager.GetWeaponHand(isLeftHand, isRightHand);
            WeaponsManager.RangedWeaponType weaponType = WeaponsManager.GetRangedWeaponType(weapon);
            if (hand == null || weaponType == WeaponsManager.RangedWeaponType.None)
                return;

            string eventId = $"recoil_{weaponType.ToString().ToLowerInvariant()}_{hand}";
            if(weaponType != WeaponsManager.RangedWeaponType.Unknown)
                HapticManager.PlayEffect(eventId, ConfigurationManager.Configuration.Combat.RangedRecoil.Intensity);

#if DEBUG
            BarotraumabHaptics.DebugConsole.NewMessage($"[bHaptics] Weapon: {weapon.Prefab.Identifier} | Left: {isLeftHand} | Right: {isRightHand}", Color.Purple);
#endif
        }
    }
}
