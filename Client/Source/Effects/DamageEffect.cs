using Barotrauma;
using BarotraumabHaptics.Source.Managers;

namespace BarotraumabHaptics.Source.Effects
{
    public static class DamageEffect
    {
        public enum DAMAGE_EVENT
        {
            UNKNOWN = 0,

            TORSO,
            WAIST,

            RIGHT_HAND, RIGHT_FOREARM, RIGHT_ARM,
            LEFT_HAND, LEFT_FOREARM, LEFT_ARM,
        }

        public static string GetEventId(DAMAGE_EVENT damageEvent)
        {
            return damageEvent.ToString().ToLowerInvariant();
        }

        public static float GetEventIntensity(float damage)
        {
            if (damage <= 0f)
                return 0f;

            float normalized = Math.Clamp(damage / ConfigurationManager.Configuration.Damage.MaximumIntensityDamage, 0f, 1f);
            float intensity = Math.Clamp(MathF.Sqrt(normalized), 0.1f, 1f);
            intensity *= ConfigurationManager.Configuration.Damage.Damage.Intensity;
            return intensity;
        }

        public static DAMAGE_EVENT GetDamageEvent(LimbType limb)
        {
            switch(limb)
            {
                case LimbType.LeftHand:
                    return DAMAGE_EVENT.LEFT_HAND;
                case LimbType.LeftForearm:
                    return DAMAGE_EVENT.LEFT_FOREARM;
                case LimbType.LeftArm:
                    return DAMAGE_EVENT.LEFT_ARM;
                case LimbType.RightHand:
                    return DAMAGE_EVENT.RIGHT_HAND;
                case LimbType.RightForearm:
                    return DAMAGE_EVENT.RIGHT_FOREARM;
                case LimbType.RightArm:
                    return DAMAGE_EVENT.RIGHT_ARM;
                case LimbType.Waist:
                    return DAMAGE_EVENT.WAIST;
                case LimbType.Torso:
                    return DAMAGE_EVENT.TORSO;

                default:
                    return DAMAGE_EVENT.UNKNOWN;
            }
        }
    }
}
