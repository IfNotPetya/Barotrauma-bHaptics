using Barotrauma;
using Microsoft.Xna.Framework;

namespace BarotraumabHaptics.Source.Managers
{
    internal static class HealthManager
    {
        private static double _heartbeatTimer;

        public static double CPRCountdown = 0.0d;

        public static void Update(double deltaTime)
        {
            Character character = Character.Controlled;

            if(!ConfigurationManager.Configuration.Health.Heartbeat.Enabled)
            {
                Reset();
                return;
            }

            if(character == null || character.IsDead || !ConnectionManager.IsConnected)
            {
                Reset();
                return;
            }

            if (CPRCountdown > 0d)
                CPRCountdown = Math.Max(CPRCountdown - deltaTime, 0d);

            if (CPRCountdown > 0d)
                return;

            float health = Math.Clamp(character.Vitality / character.MaxVitality, 0f, 1f);
            float oxygen = Math.Clamp(character.Oxygen, 0f, 100f);


            float healthStress = Math.Clamp(1f - health / ConfigurationManager.Configuration.Health.HealthThreshold, 0f, 1f);
            float oxygenStress = Math.Clamp(1f - oxygen / ConfigurationManager.Configuration.Health.OxygenThreshold, 0f, 1f);

            float stress = MathF.Max(healthStress, oxygenStress);
            
            if(stress <= 0f)
            {
                Reset();
                return;
            }

            float bpm = ConfigurationManager.Configuration.Health.MinimumBPM + (ConfigurationManager.Configuration.Health.MaximumBPM - ConfigurationManager.Configuration.Health.MinimumBPM) * stress;
            float intensity = (0.6f + 0.4f * stress) * ConfigurationManager.Configuration.Health.Heartbeat.Intensity;
            double interval = 60 / bpm;
            _heartbeatTimer -= deltaTime;

            if (_heartbeatTimer > 0)
                return;

            _heartbeatTimer = interval;

#if DEBUG
            BarotraumabHaptics.DebugConsole.NewMessage(
                $"Heartbeat | " +
                $"Health: {health:P0} | " +
                $"Oxygen: {oxygen:F1}% | " +
                $"Stress: {stress:F2} | " +
                $"BPM: {bpm:F0} | " +
                $"Intensity: {intensity:P0} | " +
                $"Interval: {interval:F3}s", Color.Purple
            );
#endif

            HapticManager.PlayEffect("heartbeat", intensity);

        }

        public static void UpdateWaterPressure()
        {
            Character character = Character.Controlled;

            if (!ConfigurationManager.Configuration.Environment.WaterPressure.Enabled)
                return;

            if (character == null || character.IsDead || !ConnectionManager.IsConnected)
                return;

            if (HapticManager.IsEffectPlaying("water_pressure"))
                return;

            if (!character.NeedsAir || character.IsProtectedFromPressure || character.PressureTimer <= 0f)
                return;

            float intensity = Math.Clamp((character.PressureTimer / 100f), 0f, 1f);
            intensity *= ConfigurationManager.Configuration.Environment.WaterPressure.Intensity;
            HapticManager.PlayEffect("water_pressure", intensity);
        }

        public static void Reset()
        {
            _heartbeatTimer = 0;
            CPRCountdown = 0;
        }
    }
}
