using Barotrauma;
using Barotrauma.LuaCs;
using Barotrauma.LuaCs.Events;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
using System.Diagnostics;
using System.Reflection;
using tact_csharp2;

namespace BarotraumabHaptics
{
    public partial class BarotraumabHaptics : IAssemblyPlugin, IEventUpdate
    {
        private Harmony? harmony;
        private Stopwatch? _connectionTimer;

        private bool _sdkInitialized = false;
        private bool _eventsSubscribed = false;

        private readonly string bHaptics_applicationKey = "6b17d09064e0f1a748ba1484";

        public void Initialize()
        {
            if (!ConfigurationManager.Initialize())
            {
                LuaCsLogger.LogError($"[bHaptics] Failed to initialize configuration.");
                return;
            }

            var key = Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(a => a.Key == "BhapticsApiKey")?.Value;
            if (string.IsNullOrEmpty(key))
            {
                LuaCsLogger.LogError("[bHaptics] Unable to load apiKey!");
                return;
            }

            if(!BhapticsSDK2Wrapper.registryAndInit(key, bHaptics_applicationKey, "Barotrauma"))
            {
                LuaCsLogger.LogError("[bHaptics] Failed to initialize bHaptics SDK2!");
                return;
            }
            _sdkInitialized = true;

            try
            {
                harmony = new Harmony("com.ifnotpetya.barotraumabhaptics");
                harmony.PatchAll();
            }
            catch (Exception ex)
            {
                LuaCsLogger.LogError($"[bHaptics] Failed to apply Harmony patches! Error: {ex.ToString()}");
                Dispose();
                return;
            }

            ConnectionManager.StateChanged += OnConnectionStateChanged;

            _connectionTimer = Stopwatch.StartNew();
            ConnectionManager.SetState(ConnectionManager.ConnectionState.Uninitialized);

            LuaCsSetup.Instance.EventService.Subscribe<IEventUpdate>(this);
            _eventsSubscribed = true;

            LuaCsLogger.LogMessage("[bHaptics] Barotrauma bHaptics Integration loaded successfully");
        }

        public void OnLoadCompleted()
        {
            // Currently not required
        }

        public void PreInitPatching()
        {
            // Currently not required
        }

        public void OnUpdate(double deltaTime)
        {
            if (!_sdkInitialized || !_eventsSubscribed || !ConfigurationManager.IsInitialized || !ConfigurationManager.Configuration.General.Enabled)
                return;

            HealthManager.Update(deltaTime);

            if (_connectionTimer == null || _connectionTimer.ElapsedMilliseconds < 1000)
                return;

            _connectionTimer.Restart();

            ConnectionManager.Refresh();
            DeviceManager.Refresh();
        }

        public void Dispose()
        {
            if(_eventsSubscribed)
            {
                try
                {
                    LuaCsSetup.Instance.EventService.Unsubscribe<IEventUpdate>(this);
                }
                catch (Exception ex)
                {
                    LuaCsLogger.LogError($"[bHaptics] Failed to unsubscribe to events! Error: {ex.ToString()}");
                }
                finally
                {
                    _eventsSubscribed = false;
                }
            }

            ConnectionManager.StateChanged -= OnConnectionStateChanged;

            if(_connectionTimer != null)
            {
                _connectionTimer.Stop();
                _connectionTimer = null;
            }

            try
            {
                harmony?.UnpatchSelf();
            }
            catch (Exception ex)
            {
                LuaCsLogger.LogError($"[bHaptics] Failed to remove Harmony patches! Error: {ex.ToString()}");
            } 
            finally
            {
                harmony = null;
            }


            if(_sdkInitialized)
            {
                ConnectionManager.Dispose();
                DeviceManager.Reset();
                _sdkInitialized = false;
            }

            ConfigurationManager.Dispose();
            HealthManager.Reset();
            HapticManager.Reset();
        }

        private void OnConnectionStateChanged(ConnectionManager.ConnectionState prevState, ConnectionManager.ConnectionState newState)
        {
            if (newState == ConnectionManager.ConnectionState.Connected && ConfigurationManager.Configuration.generalSettings.StartupEnabled)
                HapticManager.PlayEffect("game_start");
        }
    }
}
