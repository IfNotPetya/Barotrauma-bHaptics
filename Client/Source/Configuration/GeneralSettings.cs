using Microsoft.Xna.Framework.Input;

namespace BarotraumabHaptics.Source.Configuration
{
    public class GeneralSettings
    {
        [ConfigurationOption("bhaptics.general.enabled", Order = 1)]
        public bool Enabled { get; set; } = true;

        [ConfigurationOption("bhaptics.general.globalintensity", 0.0f, 1.0f, 0.05f, "P0", 3)]
        public float GlobalIntensity { get; set; } = 1f;

        [ConfigurationOption("bhaptics.general.startup", Order = 2)]
        public bool StartupEnabled { get; set; } = true;

        [ConfigurationOption("bhaptics.general.menukey", Order = 4)]
        public Keys MenuKey { get; set; } = Keys.F9;

    }
}