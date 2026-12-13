namespace BarotraumabHaptics.Source.Configuration
{
    public class HealthSettings
    {
        public FeedbackSettings Heartbeat { get; set; } = new FeedbackSettings();

        public float HealthThreshold { get; set; } = 0.5f;
        public float OxygenThreshold { get; set; } = 50f;

        public int MinimumBPM { get; set; } = 70;
        public int MaximumBPM { get; set; } = 150;

        public FeedbackSettings CPR { get; set; } = new FeedbackSettings();
        public FeedbackSettings DeathHeartbeat { get; set; } = new FeedbackSettings();
        public FeedbackSettings ElectricShock { get; set; } = new FeedbackSettings();
        public FeedbackSettings Fire { get; set; } = new FeedbackSettings();

    }
}
