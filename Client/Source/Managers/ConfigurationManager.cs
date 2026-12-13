using Barotrauma;
using Barotrauma.LuaCs;
using Barotrauma.LuaCs.Data;

namespace BarotraumabHaptics.Source.Managers
{
    public static class ConfigurationManager
    {
        // General
        public static ISettingBase<bool> Enabled { get; private set; } = null!;
        public static ISettingRangeBase<float> GlobalIntensity { get; private set; } = null!;
        public static ISettingBase<bool> StartupEnabled { get; private set; } = null!;

        // Damage
        public static ISettingBase<bool> DamageEnabled { get; private set; } = null!;
        public static ISettingRangeBase<float> DamageIntensity { get; private set; } = null!;
        public static ISettingRangeBase<float> MinimumDamage { get; private set; } = null!;
        public static ISettingRangeBase<float> MaximumIntensityDamage { get; private set; } = null!;

        // Combat
        public static ISettingBase<bool> RangedRecoilEnabled { get; private set; } = null!;
        public static ISettingRangeBase<float> RangedRecoilIntensity { get; private set; } = null!;

        public static ISettingBase<bool> MeleeRecoilEnabled { get; private set; } = null!;
        public static ISettingRangeBase<float> MeleeRecoilIntensity { get; private set; } = null!;

        public static ISettingBase<bool> ExplosionEnabled { get; private set; } = null!;
        public static ISettingRangeBase<float> ExplosionIntensity { get; private set; } = null!;

        // Health
        public static ISettingBase<bool> HeartbeatEnabled { get; private set; } = null!;
        public static ISettingRangeBase<float> HeartbeatIntensity { get; private set; } = null!;

        public static ISettingRangeBase<float> HealthThreshold { get; private set; } = null!;
        public static ISettingRangeBase<float> OxygenThreshold { get; private set; } = null!;

        public static ISettingRangeBase<int> MinimumBPM { get; private set; } = null!;
        public static ISettingRangeBase<int> MaximumBPM { get; private set; } = null!;

        public static ISettingBase<bool> DeathHeartbeatEnabled { get; private set; } = null!;
        public static ISettingRangeBase<float> DeathHeartbeatIntensity { get; private set; } = null!;

        public static ISettingBase<bool> ElectricShockEnabled { get; private set; } = null!;
        public static ISettingRangeBase<float> ElectricShockIntensity { get; private set; } = null!;

        public static ISettingBase<bool> FireEnabled { get; private set; } = null!;
        public static ISettingRangeBase<float> FireIntensity { get; private set; } = null!;

        public static ISettingBase<bool> CPREnabled { get; private set; } = null!;
        public static ISettingRangeBase<float> CPRIntensity { get; private set; } = null!;

        public static ISettingBase<bool> ToolFeedbackEnabled { get; private set; } = null!;
        public static ISettingRangeBase<float> ToolFeedbackIntensity { get; private set; } = null!;

        public static bool IsInitialized { get; private set; }

        public static bool Initialize(IConfigService service, ContentPackage package)
        {
            IsInitialized = false;

            try 
            {
                // General
                Enabled = GetSetting<ISettingBase<bool>>(service, package, nameof(Enabled));
                GlobalIntensity = GetSetting<ISettingRangeBase<float>>(service, package, nameof(GlobalIntensity));
                StartupEnabled = GetSetting<ISettingBase<bool>>(service, package, nameof(StartupEnabled));

                // Damage
                DamageEnabled = GetSetting<ISettingBase<bool>>(service, package, nameof(DamageEnabled));
                DamageIntensity = GetSetting<ISettingRangeBase<float>>(service, package, nameof(DamageIntensity));
                MinimumDamage = GetSetting<ISettingRangeBase<float>>(service, package, nameof(MinimumDamage));
                MaximumIntensityDamage = GetSetting<ISettingRangeBase<float>>(service, package, nameof(MaximumIntensityDamage));

                // Combat
                RangedRecoilEnabled = GetSetting<ISettingBase<bool>>(service, package, nameof(RangedRecoilEnabled));
                RangedRecoilIntensity = GetSetting<ISettingRangeBase<float>>(service, package, nameof(RangedRecoilIntensity));

                MeleeRecoilEnabled = GetSetting<ISettingBase<bool>>(service, package, nameof(MeleeRecoilEnabled));
                MeleeRecoilIntensity = GetSetting<ISettingRangeBase<float>>(service, package, nameof(MeleeRecoilIntensity));

                ExplosionEnabled = GetSetting<ISettingBase<bool>>(service, package, nameof(ExplosionEnabled));
                ExplosionIntensity = GetSetting<ISettingRangeBase<float>>(service, package, nameof(ExplosionIntensity));

                // Health
                HeartbeatEnabled = GetSetting<ISettingBase<bool>>(service, package, nameof(HeartbeatEnabled));
                HeartbeatIntensity = GetSetting<ISettingRangeBase<float>>(service, package, nameof(HeartbeatIntensity));

                HealthThreshold = GetSetting<ISettingRangeBase<float>>(service, package, nameof(HealthThreshold));
                OxygenThreshold = GetSetting<ISettingRangeBase<float>>(service, package, nameof(OxygenThreshold));

                MinimumBPM = GetSetting<ISettingRangeBase<int>>(service, package, nameof(MinimumBPM));
                MaximumBPM = GetSetting<ISettingRangeBase<int>>(service, package, nameof(MaximumBPM));

                DeathHeartbeatEnabled = GetSetting<ISettingBase<bool>>(service, package, nameof(DeathHeartbeatEnabled));
                DeathHeartbeatIntensity = GetSetting<ISettingRangeBase<float>>(service, package, nameof(DeathHeartbeatIntensity));

                ElectricShockEnabled = GetSetting<ISettingBase<bool>>(service, package, nameof(ElectricShockEnabled));
                ElectricShockIntensity = GetSetting<ISettingRangeBase<float>>(service, package, nameof(ElectricShockIntensity));

                FireEnabled = GetSetting<ISettingBase<bool>>(service, package, nameof(FireEnabled));
                FireIntensity = GetSetting<ISettingRangeBase<float>>(service, package, nameof(FireIntensity));

                CPREnabled = GetSetting<ISettingBase<bool>>(service, package, nameof(CPREnabled));
                CPRIntensity = GetSetting<ISettingRangeBase<float>>(service, package, nameof(CPRIntensity));

                ToolFeedbackEnabled = GetSetting<ISettingBase<bool>>(service, package, nameof(ToolFeedbackEnabled));
                ToolFeedbackIntensity = GetSetting<ISettingRangeBase<float>>(service, package, nameof(ToolFeedbackIntensity));

                

                IsInitialized = true;

                LuaCsLogger.LogMessage("[bHaptics] Configuration initialized.");

                return true;
            }
            catch (Exception ex)
            {
                LuaCsLogger.LogError($"[bHaptics] Configuration error: {ex.Message}");

                return false;
            }
        }

        private static T GetSetting<T>(IConfigService service, ContentPackage package, string name) where T : ISettingBase
        {
            if (service.TryGetConfig<T>(package, name, out var setting))
                return setting;

            throw new InvalidOperationException($"Configuration setting '{name}' not found.");
        }

        public static void Reset()
        {
            IsInitialized = false;
        }
    }
}
