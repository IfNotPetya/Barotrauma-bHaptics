namespace BarotraumabHaptics.Source.Configuration
{
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ConfigurationOptionAttribute : Attribute
    {
        public string TranslationKey { get; set; } = "none";

        public float MinValue { get; set; } = 0.0f;
        public float MaxValue { get; set; } = 1.0f;
        public float StepValue { get; set; } = 1.0f;
        public string ValueFormat { get; set; } = "F0";

        public int Order { get; set; } = 0;

        public bool Hidden { get; set; } = false;

        public bool Validate { get; set; } = true;

        public ConfigurationOptionAttribute(string translationKey, float minValue = 0.0f, float maxValue = 1.0f, float stepValue = 1.0f, string valueFormat = "F0", int order = 0, bool hidden = false, bool validate = true)
        {
            TranslationKey = translationKey;
            MinValue = minValue;
            MaxValue = maxValue;
            StepValue = stepValue;
            ValueFormat = valueFormat;
            Order = order;
            Hidden = hidden;
            Validate = validate;
        }
    }
}
