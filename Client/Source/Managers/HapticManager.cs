using Barotrauma.Items.Components;
using Microsoft.Xna.Framework;
using tact_csharp2;

namespace BarotraumabHaptics.Source.Managers
{
    public static class HapticManager
    {
        public static bool CanPlayEffect => ConnectionManager.IsConnected;

        public static int ActiveExplosionCount { get; set; }
        public static int ActiveElectricShockCount { get; set; }
        public static int ActiveSubmarineCrushCount { get; set; }

        public static RepairTool? CurrentRepairTool { get; set; }
        public static long? NextSubmarineCollision {  get; set; }

        public static int PlayEffect(string eventId, float intensity = 1f, float duration = 1f, float angleX = 0f, float offsetY = 0f)
        {
            if (!CanPlayEffect)
                return -1;

            if (!ConfigurationManager.IsInitialized || !ConfigurationManager.Configuration.General.Enabled)
                return -1;

            intensity = Math.Clamp(intensity * ConfigurationManager.Configuration.General.GlobalIntensity, 0f, 1f);
             
            try
            {
                return BhapticsSDK2Wrapper.playParam(eventId, -1, intensity, duration, angleX, offsetY);
            }
            catch(Exception e)
            {
                BarotraumabHaptics.DebugConsole.NewMessage($"Playback failed: {e.Message}", Color.Red);
                return -1;
            }
        }

        public static int PlayLoopEffect(string eventId, float intensity = 1f, float duration = 1f, float angleX = 0f, float offsetY = 0f, int interval = 200, int maxCount = 999999)
        {
            if (!CanPlayEffect)
                return -1;

            if (!ConfigurationManager.IsInitialized || !ConfigurationManager.Configuration.General.Enabled)
                return -1;

            intensity = Math.Clamp(intensity * ConfigurationManager.Configuration.General.GlobalIntensity, 0f, 1f);

            try
            {
                return BhapticsSDK2Wrapper.playLoop(eventId, -1, intensity, duration, angleX, offsetY, interval, maxCount);
            }
            catch (Exception e)
            {
                BarotraumabHaptics.DebugConsole.NewMessage($"Playback loop failed: {e.Message}", Color.Red);
                return -1;
            }
        }

        public static bool StopEffect(string eventId)
        {
            if (!CanPlayEffect)
                return false;

            return BhapticsSDK2Wrapper.stopByEventId(eventId);
        }

        public static bool IsEffectPlaying(string eventId) => BhapticsSDK2Wrapper.isPlayingByEventId(eventId);

        public static void Refresh()
        {
            if (CurrentRepairTool != null && CurrentRepairTool.Item.Removed)
                CurrentRepairTool = null;
        }

        public static void Reset()
        {
            ActiveExplosionCount = 0;
            ActiveElectricShockCount = 0;
            ActiveSubmarineCrushCount = 0;
            CurrentRepairTool = null;
            NextSubmarineCollision = null;
        }
    }
}
