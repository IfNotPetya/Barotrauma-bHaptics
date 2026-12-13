namespace BarotraumabHaptics.Source.Configuration
{
    public class DamageSettings
    {
        public FeedbackSettings Damage { get; set; } = new FeedbackSettings();
        public float MinimumDamage { get; set; } = 1f;
        public float MaximumIntensityDamage { get; set; } = 50f;
    }
}
