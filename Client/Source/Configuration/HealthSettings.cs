namespace BarotraumabHaptics.Source.Configuration
{
    public class HealthSettings
    {
        [ConfigurationOption("bhaptics.health.heartbeat", 0f, 1f, 0.05f, "P0", 1)]
        public FeedbackSettings Heartbeat { get; set; } = new FeedbackSettings();

        [ConfigurationOption("bhaptics.health.healththreshold", 0f, 1f, 0.05f, "P0", 2)]
        public float HealthThreshold { get; set; } = 0.5f;
        
        [ConfigurationOption("bhaptics.health.oxygenthreshold", 1f, 100f, 1f, "0'%'", 3)]
        public float OxygenThreshold { get; set; } = 50f;

        [ConfigurationOption("bhaptics.health.minimumbpm", 1f, 150f, 1f, "0' BPM'", 4)]
        public float MinimumBPM { get; set; } = 70f;

        [ConfigurationOption("bhaptics.health.maximumbpm", 1f, 150f, 1f, "0' BPM'", 5)]
        public float MaximumBPM { get; set; } = 150f;

        [ConfigurationOption("bhaptics.health.cpr", 0f, 1f, 0.05f, "P0", 6)]
        public FeedbackSettings CPR { get; set; } = new FeedbackSettings();

        [ConfigurationOption("bhaptics.health.deathheartbeat", 0f, 1f, 0.05f, "P0", 7)]
        public FeedbackSettings DeathHeartbeat { get; set; } = new FeedbackSettings();

        [ConfigurationOption("bhaptics.health.electricshock", 0f, 1f, 0.05f, "P0", 8)]
        public FeedbackSettings ElectricShock { get; set; } = new FeedbackSettings();

        [ConfigurationOption("bhaptics.health.fire", 0f, 1f, 0.05f, "P0", 9)]
        public FeedbackSettings Fire { get; set; } = new FeedbackSettings();

    }
}
