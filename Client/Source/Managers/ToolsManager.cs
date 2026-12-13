using Barotrauma;

namespace BarotraumabHaptics.Source.Managers
{
    public static class ToolsManager
    {
        public enum ToolsType
        {
            None,
            Unknown,

            WeldingTool,
            PlasmaCutter,
            FireExtinguisher,
            WateringCan,
        }

        public static ToolsType GetToolType(Item weapon)
        {
            switch(weapon.Prefab.Identifier.Value)
            {
                case "weldingtool":
                case "utilityarm_weldingtool":
                    return ToolsType.WeldingTool;
                case "plasmacutter":
                    return ToolsType.PlasmaCutter;
                case "extinguisher":
                    return ToolsType.FireExtinguisher;
                case "wateringcan":
                    return ToolsType.WateringCan;

                default:
                    return ToolsType.Unknown;
            }
        }

        public static string GetToolEventId(ToolsType toolType)
        {
            switch(toolType)
            {
                case ToolsType.WeldingTool:
                    return "welding_tool";
                case ToolsType.PlasmaCutter:
                    return "plasma_cutter";
                case ToolsType.FireExtinguisher:
                    return "fire_extinguisher";
                case ToolsType.WateringCan:
                    return "watering_can";

                default:
                    return null!;
            }
        }

        public static float GetToolIntensity(ToolsType toolType)
        {
            switch (toolType)
            {
                case ToolsType.WeldingTool:
                    return ConfigurationManager.ToolFeedbackIntensity.Value;
                case ToolsType.PlasmaCutter:
                    return ConfigurationManager.ToolFeedbackIntensity.Value;
                case ToolsType.FireExtinguisher:
                    return ConfigurationManager.ToolFeedbackIntensity.Value;
                case ToolsType.WateringCan:
                    return ConfigurationManager.ToolFeedbackIntensity.Value;

                default:
                    return 0f;
            }
        }

        public static bool GetToolEnabled(ToolsType toolType)
        {
            switch (toolType)
            {
                case ToolsType.WeldingTool:
                    return ConfigurationManager.ToolFeedbackEnabled.Value;
                case ToolsType.PlasmaCutter:
                    return ConfigurationManager.ToolFeedbackEnabled.Value;
                case ToolsType.FireExtinguisher:
                    return ConfigurationManager.ToolFeedbackEnabled.Value;
                case ToolsType.WateringCan:
                    return ConfigurationManager.ToolFeedbackEnabled.Value;

                default:
                    return false;
            }
        }
    }
}