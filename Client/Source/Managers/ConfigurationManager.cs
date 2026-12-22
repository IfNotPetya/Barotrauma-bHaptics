using Barotrauma;
using BarotraumabHaptics.Source.Configuration;
using BarotraumabHaptics.Source.GUI;
using Microsoft.Xna.Framework;
using System.Reflection;
using System.Text.Json;

namespace BarotraumabHaptics.Source.Managers
{
    public static class ConfigurationManager
    {

        private static readonly string configPath = Path.Combine("Data", "Mods", "Barotrauma bHaptics");
        private static readonly string configFile = Path.Combine(configPath, "config.json");
        private static readonly string configFileTmp = Path.Combine(configPath, "config.json.tmp");
        private static readonly string configFileBackup = Path.Combine(configPath, "config.json.backup");

        public static ModConfiguration Configuration { get; private set; } = null!;

        public static bool IsInitialized { get; private set; }

        public static bool Initialize()
        {
            IsInitialized = false;

            try 
            {
                if (!Directory.Exists(configPath))
                    Directory.CreateDirectory(configPath);

                if (!File.Exists(configFile))
                {
                    Configuration = new ModConfiguration();
                    if (!Save())
                        return false;
                }
                else
                    if (!Load())
                        return false;

                IsInitialized = true;

                BarotraumabHaptics.DebugConsole.NewMessage("Configuration initialized.", Color.Green);

                return true;
            }
            catch (Exception ex)
            {
                BarotraumabHaptics.DebugConsole.NewMessage($"Configuration error: {ex.Message}", Color.Red);

                return false;
            }
        }

        public static bool Save(ModConfiguration? configuration = null)
        {
            configuration ??= Configuration;

            if (configuration == null)
                return false;

            if (!Validate(configuration))
            {
                ConfigurationMenu.SetStatus(TextManager.Get("bhaptics.validation.failed"), Color.Red);
                return false;
            }

            try
            {
                File.WriteAllText(configFileTmp, JsonSerializer.Serialize(configuration));
            }
            catch (Exception ex)
            {
                BarotraumabHaptics.DebugConsole.NewMessage($"Failed to save configurations. Error: {ex.ToString()}", Color.Red);
                return false;
            }

            try
            {
                if (File.Exists(configFile))
                    File.Replace(configFileTmp, configFile, configFileBackup);
                else
                    File.Move(configFileTmp, configFile);
                Configuration = configuration;
                return true;
            }
            catch(Exception ex)
            {
                BarotraumabHaptics.DebugConsole.NewMessage($"Failed to replace configuration files! Error: {ex.ToString()}", Color.Red);
                return false;
            }
        }

        public static bool Load()
        {
            try
            {
                string fileContents = File.ReadAllText(configFile);
                ModConfiguration? loadedConfiguration = JsonSerializer.Deserialize<ModConfiguration>(fileContents);
                if (loadedConfiguration == null)
                {
                    BarotraumabHaptics.DebugConsole.NewMessage("Failed to load configuration file! configuration content was null!", Color.Red);
                    return false;
                }

                if(!Migrate(loadedConfiguration))
                {
                    BarotraumabHaptics.DebugConsole.NewMessage("Failed to migrate configuration to newest version!", Color.Red);
                    return false;
                }

                if (!Validate(loadedConfiguration))
                {
                    BarotraumabHaptics.DebugConsole.NewMessage("Failed to validate configuration!", Color.Red);
                    return false;
                }

                Configuration = loadedConfiguration;
                return true;
            }
            catch (Exception ex)
            {
                BarotraumabHaptics.DebugConsole.NewMessage($"Failed to load configurations. Error: {ex.ToString()}", Color.Red);
                return false;
            }
        }

        public static ModConfiguration? CreateCopy()
        {
            try
            {
                string currentConfiguration = JsonSerializer.Serialize(Configuration);
                return JsonSerializer.Deserialize<ModConfiguration>(currentConfiguration);
            }
            catch (Exception ex)
            {
                BarotraumabHaptics.DebugConsole.NewMessage($"Failed to create a copy of configuration values. Error {ex.ToString()}", Color.Red);
                return null;
            }
        }

        public static bool Validate(ModConfiguration configuration)
        {
            if (configuration == null)
                return false;

            if (configuration.General == null || !ValidateSetting(configuration.General))
                return false;
            if (configuration.Damage == null || !ValidateSetting(configuration.Damage))
                return false;
            if (configuration.Combat == null || !ValidateSetting(configuration.Combat))
                return false;
            if (configuration.Health == null || !ValidateSetting(configuration.Health))
                return false;
            if (configuration.Tools == null || !ValidateSetting(configuration.Tools))
                return false;
            if (configuration.Environment == null || !ValidateSetting(configuration.Environment))
                return false;

            if (configuration.Damage.MinimumDamage >= configuration.Damage.MaximumIntensityDamage)
                return false;
            if (configuration.Health.MinimumBPM > configuration.Health.MaximumBPM)
                return false;
            if (configuration.Environment.MinimumImpactForce > configuration.Environment.MaximumIntensityForce)
                return false;
            if (configuration.Environment.MinimumCrushDamage > configuration.Environment.MaximumIntensityCrushDamage)
                return false;

            return true;
        }

        public static bool Migrate(ModConfiguration configuration)
        {
            if (configuration == null)
                return false;

            if (configuration.ConfigVersion == 1)
            {
                configuration.Tools ??= new ToolsSettings();
                configuration.Environment ??= new EnvironmentSettings();
                configuration.ConfigVersion = 2;
                if(!Save(configuration))
                {
                    BarotraumabHaptics.DebugConsole.NewMessage("Failed to save migration configuration file.", Color.Red);
                    return false;
                }
                BarotraumabHaptics.DebugConsole.NewMessage($"Configuration was migrated successfuly.", Color.Green);
                Barotrauma.GUI.NotifyPrompt(TextManager.Get("bhaptics.configuration.migrate.success.title"), TextManager.Get("bhaptics.configuration.migrate.success.desc"));
            }

            return (configuration.ConfigVersion == 2);
        }

        public static bool ResetToDefaults()
        {
            ModConfiguration oldConfiguration = Configuration;
            Configuration = new ModConfiguration();
            if (!Save())
            {
                BarotraumabHaptics.DebugConsole.NewMessage("Failed to reset configuration to its default values. Loading prevoius configuration values.", Color.Red);
                Configuration = oldConfiguration;
                return false;
            }
            return true;
        }

        public static void Dispose()
        {
            if (!IsInitialized)
                return;

            if (!Save())
                BarotraumabHaptics.DebugConsole.NewMessage("Failed to save configuration file!", Color.Red);
            IsInitialized = false;
        }

        private static bool ValidateSetting(object configuration)
        {
            Type type = configuration.GetType();
            foreach (var property in type.GetProperties())
            {
                ConfigurationOptionAttribute? attribute = property.GetCustomAttribute<ConfigurationOptionAttribute>();
                if (attribute == null || !attribute.Validate)
                    continue;

                if (property.PropertyType == typeof(float))
                {
                    if (!ValidateFloat((float)property.GetValue(configuration)!, attribute.MinValue, attribute.MaxValue))
                        return false;
                }
                else if (property.PropertyType == typeof(FeedbackSettings))
                {
                    FeedbackSettings setting = (FeedbackSettings)property.GetValue(configuration)!;
                    if (setting == null)
                        return false;
                    if (!ValidateFloat(setting.Intensity, attribute.MinValue, attribute.MaxValue))
                        return false;
                }
            }
            return true;
        }

        private static bool ValidateFloat(float value, float min, float max)
        {
            if (!float.IsFinite(value))
                return false;
            if (value > max)
                return false;
            if (value < min)
                return false;
            return true;
        }
    }
}
