using Barotrauma;
using FarseerPhysics;
using Microsoft.Xna.Framework;

namespace BarotraumabHaptics.Source.Utilities
{
    public static class Methods
    {
        public static float GetTorsoOffset(Limb hitLimb, Vector2 worldPosition)
        {
            if (hitLimb.body == null)
                return 0f;

            float relativeX = worldPosition.X - hitLimb.WorldPosition.X;
            float relativeY = worldPosition.Y - hitLimb.WorldPosition.Y;
            float rotation = hitLimb.body.Rotation;
            float localY = -relativeX * MathF.Sin(rotation) + relativeY * MathF.Cos(rotation);
            float height = ConvertUnits.ToDisplayUnits(hitLimb.body.GetSize().Y);

            if (height <= 0f)
                return 0f;

            float offsetY = Math.Clamp(localY / height, -0.5f, 0.5f);

#if DEBUG
            BarotraumabHaptics.DebugConsole.NewMessage(
                $"Torso Height: {height:F2} | " +
                $"Rotation: {rotation:F2} | " +
                $"Local Y: {localY:F2} | " +
                $"Offset Y: {offsetY:F3}", Color.Purple
            );
#endif
            return offsetY;
        }
    }
}
