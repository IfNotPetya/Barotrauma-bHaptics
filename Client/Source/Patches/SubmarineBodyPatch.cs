using Barotrauma;
using BarotraumabHaptics.Source.Managers;
using HarmonyLib;
using Microsoft.Xna.Framework;
using tact_csharp2;

namespace BarotraumabHaptics.Source.Patches
{
    [HarmonyPatch(typeof(SubmarineBody), nameof(SubmarineBody.ApplyImpact))]
    internal static class SubmarineBodyApplyImpactPatch
    {
        [HarmonyPostfix]
        private static void Postfix(SubmarineBody __instance, float impact)
        {
            if (!ConfigurationManager.IsInitialized || !ConfigurationManager.Configuration.Environment.SubmarineCollision.Enabled)
                return;
            
            if (impact < ConfigurationManager.Configuration.Environment.MinimumImpactForce)
                return;

            Submarine submarine = __instance.Submarine;
            Character character = Character.Controlled;
            if(submarine == null || character == null) 
                return;

            if (character.Submarine != submarine || character.IsDead)
                return;

            long currentTick = Environment.TickCount64;
            if (currentTick < HapticManager.NextSubmarineCollision)
                return;
            HapticManager.NextSubmarineCollision = currentTick + 250;

            float normalized = Math.Clamp(impact / ConfigurationManager.Configuration.Environment.MaximumIntensityForce, 0f, 1f);
            float intensity = Math.Clamp(MathF.Sqrt(normalized), 0.1f, 1f);
            intensity *= ConfigurationManager.Configuration.Environment.SubmarineCollision.Intensity;

            HapticManager.PlayEffect("submarine_collision", intensity);

#if DEBUG
            BarotraumabHaptics.DebugConsole.NewMessage($"Submarine Collision | Character {character.Name} | Impact: {impact} | Submarine: {submarine.ToString()}", Color.Purple);
#endif
        }
    }

    [HarmonyPatch(typeof(SubmarineBody), nameof(SubmarineBody.UpdateDepthDamage))]
    internal static class SubmarineBodyUpdateDepthDamagePatch
    {
        private struct PreviousData
        {
            internal float Timer { get; set; }
            internal float Damage { get; set; }

            internal bool IsValid { get; set; }
        }

        private static float GetTotalDamage(Submarine submarine)
        {
            float total = 0f;

            List<Structure> walls = Structure.WallList;

            foreach(Structure wall in walls)
            {
                if (wall.Submarine != submarine)
                    continue;

                for (int i = 0; i < wall.SectionCount; i++)
                    total += wall.GetSection(i).damage;
            }

            return total;
        }

        [HarmonyPrefix]
        private static void Prefix(SubmarineBody __instance, float deltaTime, float ___depthDamageTimer, out PreviousData __state)
        {
            __state = new() { IsValid = false };

            if (!ConfigurationManager.IsInitialized || !ConfigurationManager.Configuration.Environment.SubmarineCrush.Enabled)
                return;

            Submarine submarine = __instance.Submarine;
            Character character = Character.Controlled;
            if (submarine == null || character == null)
                return;

            if (___depthDamageTimer > deltaTime || !submarine.AtDamageDepth || submarine != character.Submarine)
                return;

            HapticManager.ActiveSubmarineCrushCount++;

            __state = new()
            {
                Damage = GetTotalDamage(__instance.Submarine),
                Timer = ___depthDamageTimer,
                IsValid = true
            };
        }

        [HarmonyPostfix]
        private static void Postfix(SubmarineBody __instance, float ___depthDamageTimer, PreviousData __state)
        {
            if (!__state.IsValid)
                return;

            if (___depthDamageTimer <= __state.Timer)
                return;

            Submarine submarine = __instance.Submarine;
            Character character = Character.Controlled;
            if (character == null || character.IsDead || submarine != character.Submarine)
                return;

            float totalDamage = GetTotalDamage(submarine);

            if (totalDamage <= __state.Damage)
                return;

            float diff = totalDamage - __state.Damage;
            if (diff < ConfigurationManager.Configuration.Environment.MinimumCrushDamage)
                return;

            float normalized = Math.Clamp(diff / ConfigurationManager.Configuration.Environment.MaximumIntensityCrushDamage, 0f, 1f);
            float intensity = Math.Clamp(MathF.Sqrt(normalized), 0.1f, 1f);
            intensity *= ConfigurationManager.Configuration.Environment.SubmarineCrush.Intensity;

            HapticManager.PlayEffect("submarine_crush", intensity);
#if DEBUG
            BarotraumabHaptics.DebugConsole.NewMessage($"Submarine Crush Damage | Sub: {submarine.ToString()} | Diff: {diff} | Intensity: {intensity}", Color.Purple);
#endif
        }

        [HarmonyFinalizer]
        private static void Finalizer(PreviousData __state)
        {
            if (__state.IsValid)
                HapticManager.ActiveSubmarineCrushCount--;
        }
    }
}
