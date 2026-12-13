using Barotrauma;
using Barotrauma.Items.Components;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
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
            if (!ConfigurationManager.IsInitialized || !ConfigurationManager.ToolFeedbackEnabled.Value)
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
            if(!GetToolEnabled(toolType))
                HapticManager.PlayEffectLoop(GetToolEventId(toolType), GetToolIntensity(toolType), interval: 0);
            /*
            if (toolType == ToolsType.WeldingTool)
                HapticManager.PlayEffectLoop("welding_tool", ConfigurationManager.ToolFeedbackIntensity.Value, interval: 0);
            else if (toolType == ToolsType.PlasmaCutter)
                HapticManager.PlayEffectLoop("plasma_cutter", ConfigurationManager.ToolFeedbackIntensity.Value, interval: 0);
            else if (toolType == ToolsType.FireExtinguisher)
                HapticManager.PlayEffectLoop("fire_extinguisher", ConfigurationManager.ToolFeedbackIntensity.Value, interval: 0);
            else if (toolType == ToolsType.WateringCan)
                HapticManager.PlayEffectLoop("watering_can", ConfigurationManager.ToolFeedbackIntensity.Value, interval: 0);
            */

#if DEBUG
            LuaCsLogger.Log($"Tool Use Started | Character: {character.Name} | New: {___isFiring} | Old: {__state}");
#endif
        }
    }

    [HarmonyPatch(typeof(RepairTool), nameof(RepairTool.Update))]
    internal static class RepairToolPatchUpdate
    {
        [HarmonyPrefix]
        private static void Prefix(bool ___isFiring, out bool __state)
        {
            __state = ___isFiring;
        }

        [HarmonyPostfix]
        private static void Postfix(RepairTool __instance, bool ___isFiring, bool __state)
        {
            if (HapticManager.CurrentRepairTool == null || HapticManager.CurrentRepairTool != __instance)
                return;

            if (!__state || ___isFiring)
                return;

            ToolsType toolType = GetToolType(__instance.Item);
            HapticManager.StopEffect(GetToolEventId(toolType));

            HapticManager.CurrentRepairTool = null;
#if DEBUG
            LuaCsLogger.Log($"Tool Use Ended | New: {___isFiring} | Old: {__state}");
#endif
        }
    }
}
