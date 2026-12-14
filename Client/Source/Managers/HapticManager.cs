using Microsoft.Xna.Framework;
using tact_csharp2;

namespace BarotraumabHaptics.Source.Managers
{
    public static class HapticManager
    {
        public static bool CanPlayEffect => ConnectionManager.IsConnected;

        public static int ActiveExplosionCount { get; set; }
        public static int ActiveElectricShockCount { get; set; }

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

        public static bool IsEffectPlaying(string eventId) => BhapticsSDK2Wrapper.isPlayingByEventId(eventId);

        public static void Reset()
        {
            ActiveExplosionCount = 0;
            ActiveElectricShockCount = 0;
        }
    }
}
