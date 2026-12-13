namespace BarotraumabHaptics.Source.Configuration
{
    public class CombatSettings
    {
        public FeedbackSettings RangedRecoil { get; set; } = new FeedbackSettings();
        public FeedbackSettings MeleeRecoil { get; set; } = new FeedbackSettings();
        public FeedbackSettings Explosion { get; set; } = new FeedbackSettings();
    }
}
