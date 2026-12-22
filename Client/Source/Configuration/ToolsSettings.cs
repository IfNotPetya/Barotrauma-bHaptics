namespace BarotraumabHaptics.Source.Configuration
{
    public class ToolsSettings
    {
        [ConfigurationOption("bhaptics.tools.weldingtool", 0f, 1f, 0.05f, "P0", 1)]
        public FeedbackSettings WeldingTool { get; set; } = new FeedbackSettings();

        [ConfigurationOption("bhaptics.tools.plasmacutter", 0f, 1f, 0.05f, "P0", 2)]
        public FeedbackSettings PlasmaCutter { get; set; } = new FeedbackSettings();

        [ConfigurationOption("bhaptics.tools.fireextinguisher", 0f, 1f, 0.05f, "P0", 3)]
        public FeedbackSettings FireExtinguisher { get; set; } = new FeedbackSettings();

        [ConfigurationOption("bhaptics.tools.wateringcan", 0f, 1f, 0.05f, "P0", 4)]
        public FeedbackSettings WateringCan { get; set; } = new FeedbackSettings();
    }
}
