using Barotrauma;
using Barotrauma.LuaCs;
using Barotrauma.LuaCs.Data;
using BarotraumabHaptics.Source.Configuration;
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

                LuaCsLogger.LogMessage("[bHaptics] Configuration initialized.");

                return true;
            }
            catch (Exception ex)
            {
                LuaCsLogger.LogError($"[bHaptics] Configuration error: {ex.Message}");

                return false;
            }
        }

        public static bool Save()
        {
            if (Configuration == null)
                return false;

            try
            {
                File.WriteAllText(configFileTmp, JsonSerializer.Serialize(Configuration));
            }
            catch (Exception ex)
            {
                LuaCsLogger.LogError($"[bHaptics] Failed to save configurations. Error: {ex.ToString()}");
                return false;
            }

            try
            {
                if (File.Exists(configFile))
                    File.Replace(configFileTmp, configFile, configFileBackup);
                else
                    File.Move(configFileTmp, configFile);
                return true;
            }
            catch(Exception ex)
            {
                LuaCsLogger.LogError($"[bHaptics] Failed to replace configuration files! Error: {ex.ToString()}");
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
                    LuaCsLogger.LogError("[bHaptics] Failed to load configuration file! configuration content was null!");
                    return false;
                }
                Configuration = loadedConfiguration;
                return true;
            }
            catch (Exception ex)
            {
                LuaCsLogger.LogError($"[bHaptics] Failed to load configurations. Error: {ex.ToString()}");
                return false;
            }
        }

        public static bool ResetToDefaults()
        {
            ModConfiguration oldConfiguration = Configuration;
            Configuration = new ModConfiguration();
            if (!Save())
            {
                LuaCsLogger.LogError("[bHaptics] Failed to reset configuration to its default values. Loading prevoius configuration values.");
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
                LuaCsLogger.LogError("[bHaptics] Failed to save configuration file!");
            IsInitialized = false;
        }
    }
}
