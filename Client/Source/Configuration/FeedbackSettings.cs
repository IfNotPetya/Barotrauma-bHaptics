namespace BarotraumabHaptics.Source.Configuration
{
    public class FeedbackSettings
    {
        public bool Enabled { get; set; }
        public float Intensity { get; set; }

        public FeedbackSettings(bool enabled = true, float intensity = 1f) 
        { 
            Intensity = intensity;
            Enabled = enabled;
        }
    }
}
