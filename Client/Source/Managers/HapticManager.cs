using Barotrauma;
using Barotrauma.Items.Components;
using tact_csharp2;

namespace BarotraumabHaptics.Source.Managers
{
    public static class HapticManager
    {
        public static bool CanPlayEffect => ConnectionManager.IsConnected;

        public static int ActiveExplosionCount { get; set; }
        public static int ActiveTurretLaunchCount { get; set; }

        public static RepairTool? CurrentRepairTool { get; set; }

        public static int PlayEffect(string eventId, float intensity = 1f, float duration = 1f, float angleX = 0f, float offsetY = 0f)
        {
            if (!CanPlayEffect)
                return -1;

            if (!ConfigurationManager.IsInitialized || !ConfigurationManager.Enabled.Value)
                return -1;

            intensity = Math.Clamp(intensity * ConfigurationManager.GlobalIntensity.Value, 0f, 1f);
             
            try
            {
                return BhapticsSDK2Wrapper.playParam(eventId, -1, intensity, duration, angleX, offsetY);
            }
            catch(Exception e)
            {
                LuaCsLogger.LogError($"[bHaptics] Playback failed: {e.Message}");
                return -1;
            }
        }

        public static int PlayEffectLoop(string eventId, float intensity = 1f, float duration = 1f, float angleX = 0f, float offsetY = 0f, int interval = 200, int maxCount = 999999)
        {
            if (!CanPlayEffect)
                return -1;

            if (!ConfigurationManager.IsInitialized || !ConfigurationManager.Enabled.Value)
                return -1;

            intensity = Math.Clamp(intensity * ConfigurationManager.GlobalIntensity.Value, 0f, 1f);

            try
            {
                return BhapticsSDK2Wrapper.playLoop(eventId, -1, intensity, duration, angleX, offsetY, interval, maxCount);
            }
            catch (Exception e)
            {
                LuaCsLogger.LogError($"[bHaptics] Playback Loop failed: {e.Message}");
                return -1;
            }
        }

        public static bool StopEffect(string eventId)
        {
            if (!CanPlayEffect)
                return false;

            return BhapticsSDK2Wrapper.stopByEventId(eventId);
        }

        public static void Refresh()
        {
            if (CurrentRepairTool != null && CurrentRepairTool.Item.Removed)
                CurrentRepairTool = null;
        }

        public static void Reset()
        {
            ActiveExplosionCount = 0;
            ActiveTurretLaunchCount = 0;
            CurrentRepairTool = null;
        }
    }
}
