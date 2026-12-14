namespace BarotraumabHaptics.Source.Configuration
{
    public class ModConfiguration
    {
        public GeneralSettings General { get; set; } = new GeneralSettings();
        public DamageSettings Damage { get; set; } = new DamageSettings();
        public CombatSettings Combat { get; set; } = new CombatSettings();
        public HealthSettings Health { get; set; } = new HealthSettings();

        public int ConfigVersion { get; set; } = 1;
    }
}
