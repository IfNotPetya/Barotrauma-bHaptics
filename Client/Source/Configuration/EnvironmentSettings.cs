namespace BarotraumabHaptics.Source.Configuration
{
    public class EnvironmentSettings
    {
        [ConfigurationOption("bhaptics.environment.submarinecollision", 0f, 1f, 0.05f, "P0", 1)]
        public FeedbackSettings SubmarineCollision { get; set; } = new FeedbackSettings();

        [ConfigurationOption("bhaptics.environment.minimumimpactforce", 3f, 50f, 1f, "F1", 2)]
        public float MinimumImpactForce { get; set; } = 5f;

        [ConfigurationOption("bhaptics.environment.maximumintensityforce", 1f, 50f, 1f, "F1", 3)]
        public float MaximumIntensityForce { get; set; } = 30f;

        [ConfigurationOption("bhaptics.environment.waterpressure", 0f, 1f, 0.05f, "P0", 4)]
        public FeedbackSettings WaterPressure { get; set; } = new FeedbackSettings();

        [ConfigurationOption("bhaptics.environment.submarinecrush", 0f, 1f, 0.05f, "P0", 5)]
        public FeedbackSettings SubmarineCrush { get; set; } = new FeedbackSettings();

        [ConfigurationOption("bhaptics.environment.minimumcrushdamage", 0f, 100f, 5f, "F0", 6)]
        public float MinimumCrushDamage { get; set; } = 10f;

        [ConfigurationOption("bhaptics.environment.maximumintensitycrushdamage", 10f, 500f, 10f, "F0", 7)]
        public float MaximumIntensityCrushDamage { get; set; } = 200f;
    }
}
