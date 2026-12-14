namespace BarotraumabHaptics.Source.Configuration
{
    public class CombatSettings
    {
        [ConfigurationOption("bhaptics.combat.rangedrecoil", 0f, 1f, 0.05f, "P0", 1)]
        public FeedbackSettings RangedRecoil { get; set; } = new FeedbackSettings();

        [ConfigurationOption("bhaptics.combat.meleerecoil", 0f, 1f, 0.05f, "P0", 2)]
        public FeedbackSettings MeleeRecoil { get; set; } = new FeedbackSettings();

        [ConfigurationOption("bhaptics.combat.explosion", 0f, 1f, 0.05f, "P0", 3)]
        public FeedbackSettings Explosion { get; set; } = new FeedbackSettings();
    }
}
