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
            switch (weapon.Prefab.Identifier.Value)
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
            switch (toolType)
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
                    return ConfigurationManager.Configuration.Tools.WeldingTool.Intensity;
                case ToolsType.PlasmaCutter:
                    return ConfigurationManager.Configuration.Tools.PlasmaCutter.Intensity;
                case ToolsType.FireExtinguisher:
                    return ConfigurationManager.Configuration.Tools.FireExtinguisher.Intensity;
                case ToolsType.WateringCan:
                    return ConfigurationManager.Configuration.Tools.WateringCan.Intensity;

                default:
                    return 0f;
            }
        }

        public static bool GetToolEnabled(ToolsType toolType)
        {
            switch (toolType)
            {
                case ToolsType.WeldingTool:
                    return ConfigurationManager.Configuration.Tools.WeldingTool.Enabled;
                case ToolsType.PlasmaCutter:
                    return ConfigurationManager.Configuration.Tools.PlasmaCutter.Enabled;
                case ToolsType.FireExtinguisher:
                    return ConfigurationManager.Configuration.Tools.FireExtinguisher.Enabled;
                case ToolsType.WateringCan:
                    return ConfigurationManager.Configuration.Tools.WateringCan.Enabled;

                default:
                    return false;
            }
        }
    }
}