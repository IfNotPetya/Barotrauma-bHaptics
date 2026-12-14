namespace BarotraumabHaptics.Source.Configuration
{
    public class DamageSettings
    {
        [ConfigurationOption("bhaptics.damage.damage", 0f, 1f, 0.05f, "P0", 1)]
        public FeedbackSettings Damage { get; set; } = new FeedbackSettings();

        [ConfigurationOption("bhaptics.damage.minimumdamage", 1f, 100f, 1f, "F0", 2)]
        public float MinimumDamage { get; set; } = 1f;

        [ConfigurationOption("bhaptics.damage.maximumintensitydamage", 1f, 100f, 1f, "F0", 3)]
        public float MaximumIntensityDamage { get; set; } = 50f;
    }
}
