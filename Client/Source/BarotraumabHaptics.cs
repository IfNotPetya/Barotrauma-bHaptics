using Barotrauma;
using Barotrauma.Plugins;
using BarotraumabHaptics.Source.GUI;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using tact_csharp2;

namespace BarotraumabHaptics
{
    public partial class BarotraumabHaptics : IBarotraumaPlugin
    {
        public static readonly IDebugConsole DebugConsole = PluginServiceProvider.GetService<IDebugConsole>();
        public static readonly ISimpleHookService hookService = PluginServiceProvider.GetService<ISimpleHookService>();

        private Harmony? harmony;
        private Stopwatch? _connectionTimer;

        private bool _sdkInitialized = false;

        private readonly string bHaptics_applicationKey = "6b17d09064e0f1a748ba1484";

        public static GUIButton? CapturingKeyButton;
        public static bool IsCapturingKey => CapturingKeyButton != null;

        public void Init()
        {
            if (!ConfigurationManager.Initialize())
            {
                DebugConsole.NewMessage($"Failed to initialize configuration.", Color.Red);
                return;
            }

            var key = Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(a => a.Key == "BhapticsApiKey")?.Value;
            if (string.IsNullOrEmpty(key))
            {
                DebugConsole.NewMessage("Unable to load apiKey!", Color.Red);
                return;   
            }

            NativeLibrary.SetDllImportResolver(typeof(BhapticsSDK2Wrapper).Assembly, ResolveNativeLibrary);

            if(!BhapticsSDK2Wrapper.registryAndInit(key, bHaptics_applicationKey, "Barotrauma"))
            {
                DebugConsole.NewMessage("Failed to initialize bHaptics SDK2!", Color.Red);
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
                DebugConsole.NewMessage($"Failed to apply Harmony patches! Error: {ex.ToString()}", Color.Red);
                Dispose();
                return;
            }

            ConnectionManager.StateChanged += OnConnectionStateChanged;

            _connectionTimer = Stopwatch.StartNew();
            ConnectionManager.SetState(ConnectionManager.ConnectionState.Uninitialized);

            hookService.RegisterHook<PluginOnPostUpdateDelegate>(OnUpdate);

            ConfigurationMenu.Create();

            DebugConsole.NewMessage("Barotrauma bHaptics Integration loaded successfully", Color.Green);
        }

        public IntPtr ResolveNativeLibrary(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
        {
            if (libraryName != "bhaptics_library")
                return IntPtr.Zero;

            return NativeLibrary.Load(Path.Combine(Path.GetDirectoryName(assembly.Location)!, "bhaptics_library.dll"));
        }

        public void OnContentLoaded()
        {
            // Currently not required
        }

        public void OnUpdate(float deltaTime)
        {
            if (ConfigurationManager.IsInitialized && !IsCapturingKey && PlayerInput.KeyHit(ConfigurationManager.Configuration.General.MenuKey))
                ConfigurationMenu.Toggle();

            if(IsCapturingKey)
            {
                foreach (Keys key in PlayerInput.GetKeyboardState.GetPressedKeys())
                {
                    if (PlayerInput.KeyHit(key))
                    {
                        if (ConfigurationMenu.configuration == null || CapturingKeyButton == null)
                        {
                            CapturingKeyButton = null;
                            break;
                        }
                        ConfigurationMenu.configuration.General.MenuKey = key;
                        CapturingKeyButton.Text = key.ToString();
                        CapturingKeyButton = null;
                    }
                }
            }

            if (ConfigurationMenu.frame != null && ConfigurationMenu.HasOpen())
                ConfigurationMenu.frame.AddToGUIUpdateList(order: 1);

            if (!_sdkInitialized || !ConfigurationManager.IsInitialized || !ConfigurationManager.Configuration.General.Enabled)
                return;

            HealthManager.Update(deltaTime);
            HealthManager.UpdateWaterPressure();

            if (_connectionTimer == null || _connectionTimer.ElapsedMilliseconds < 1000)
                return;

            _connectionTimer.Restart();

            ConnectionManager.Refresh();
            DeviceManager.Refresh();
            HapticManager.Refresh();
        }

        public void Dispose()
        {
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
                DebugConsole.NewMessage($"Failed to remove Harmony patches! Error: {ex.ToString()}", Color.Red);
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
            CapturingKeyButton = null;
        }

        private void OnConnectionStateChanged(ConnectionManager.ConnectionState prevState, ConnectionManager.ConnectionState newState)
        {
            if (newState == ConnectionManager.ConnectionState.Connected && ConfigurationManager.Configuration.General.StartupEnabled)
                HapticManager.PlayEffect("game_start");
        }
    }
}
