using Barotrauma;
using Barotrauma.Items.Components;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
using Microsoft.Xna.Framework;
using static BarotraumabHaptics.Source.Managers.ToolsManager;

namespace BarotraumabHaptics.Source.Patches
{
    [HarmonyPatch(typeof(RepairTool), nameof(RepairTool.Use))]
    internal static class RepairToolPatchUse
    {

        [HarmonyPrefix]
        private static void Prefix(bool ___isFiring, out bool __state)
        {
            __state = ___isFiring;
        }

        [HarmonyPostfix]
        private static void Postfix(RepairTool __instance, Character character, bool ___isFiring, bool __state)
        {
            if (!ConfigurationManager.IsInitialized || !ConfigurationManager.Configuration.General.Enabled)
                return;

            Character controlled = Character.Controlled;
            if (__instance == null || character == null || controlled == null)
                return;
            if (controlled != character)
                return;
            if (__state || !___isFiring)
                return;
            if (HapticManager.CurrentRepairTool != null)
                return;

            HapticManager.CurrentRepairTool = __instance;

            ToolsType toolType = GetToolType(__instance.Item);
            if (GetToolEnabled(toolType))
                HapticManager.PlayLoopEffect(GetToolEventId(toolType), GetToolIntensity(toolType), interval: -50);

#if DEBUG
            BarotraumabHaptics.DebugConsole.NewMessage($"Tool Use Started | Character: {character.Name} | New: {___isFiring} | Old: {__state}", Color.Purple);
#endif
        }
    }

    [HarmonyPatch(typeof(RepairTool), nameof(RepairTool.Update))]
    internal static class RepairToolUpdate
    {
        [HarmonyPrefix]
        private static void Prefix(bool ___isFiring, out bool __state)
        {
            __state = ___isFiring;
        }

        [HarmonyPostfix]
        private static void Postfix(RepairTool __instance, bool ___isFiring, bool __state)
        {
            if (!ConfigurationManager.IsInitialized)
                return;

            if (HapticManager.CurrentRepairTool == null || HapticManager.CurrentRepairTool != __instance)
                return;

            if (!__state || ___isFiring)
                return;

            ToolsType toolType = GetToolType(__instance.Item);
            HapticManager.StopEffect(GetToolEventId(toolType));
            HapticManager.CurrentRepairTool = null;

#if DEBUG
            BarotraumabHaptics.DebugConsole.NewMessage($"Tool Use Ended | New: {___isFiring} | Old: {__state}", Color.Purple);
#endif
        }
    }
}
