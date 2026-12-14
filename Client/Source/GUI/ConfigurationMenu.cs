using Barotrauma;
using BarotraumabHaptics.Source.Managers;
using Microsoft.Xna.Framework;

namespace BarotraumabHaptics.Source.GUI
{
    public static class ConfigurationMenu
    {
        public enum ConfigurationCategory
        {
            General,
            Damage,
            Combat,
            Health
        }

        private static bool IsOpened = false;

        public static bool HasOpen() => IsOpened;

        public static GUIFrame? frame { get; private set; }

        public static Dictionary<ConfigurationCategory, GUIButton> CategoryButtons { get; private set; } = new Dictionary<ConfigurationCategory, GUIButton>();
        public static Dictionary<ConfigurationCategory, GUIFrame> CategoryFrames { get; private set; } = new Dictionary<ConfigurationCategory, GUIFrame>();

        public static bool Open()
        {
            if (frame == null)
                return false;

            IsOpened = true;

            return true;
        }

        public static bool Close()
        {
            if (frame == null)
                return false;

            IsOpened = false;
            return true;
        }

        public static bool Toggle()
        {
            if (frame == null)
                return false;
            IsOpened = !IsOpened;
            return true;
        }

        public static bool Create()
        {
            frame = GUIManager.CreateFrame(new Vector2(0.45f, 0.6f), Barotrauma.GUI.Canvas, Anchor.Center, "GUIFrameLarge", Color.White);

            // HEADER
            GUIFrame header = GUIManager.CreateFrame(new Vector2(1f, 0.1f), frame.RectTransform, Anchor.TopCenter, null, Color.Transparent);
            GUITextBlock headerTitle = GUIManager.CreateTextBlock(new Vector2(0.95f, 1f), header.RectTransform, Anchor.Center, "BAROTRAUMA BHAPTICS", new Color(220, 230, 224, 255), GUIStyle.LargeFont, Alignment.CenterLeft);

            // NAVIGATION
            GUIFrame navigation = GUIManager.CreateFrame(new Vector2(0.25f, 0.8f), frame.RectTransform, Anchor.CenterLeft, null, new Color(26, 35, 38, 255));

            GUILayoutGroup navigationGroup = GUIManager.CreateLayoutGroup(new Vector2(0.9f, 0.95f), navigation.RectTransform, Anchor.Center, false, Anchor.TopCenter, 0.015f);

            CategoryButtons.Add(ConfigurationCategory.General, GUIManager.CreateButton(new Vector2(1f, 0.08f), navigationGroup.RectTransform, "General", Alignment.Center, "GUIButtonRound"));
            CategoryButtons.Add(ConfigurationCategory.Damage, GUIManager.CreateButton(new Vector2(1f, 0.08f), navigationGroup.RectTransform, "Damage", Alignment.Center, "GUIButtonRound"));
            CategoryButtons.Add(ConfigurationCategory.Combat, GUIManager.CreateButton(new Vector2(1f, 0.08f), navigationGroup.RectTransform, "Combat", Alignment.Center, "GUIButtonRound"));
            CategoryButtons.Add(ConfigurationCategory.Health, GUIManager.CreateButton(new Vector2(1f, 0.08f), navigationGroup.RectTransform, "Health", Alignment.Center, "GUIButtonRound"));

            foreach (var button in CategoryButtons)
                button.Value.OnClicked = (_, _) => SelectCategory(button.Key);

            GUIFrame content = GUIManager.CreateFrame(new Vector2(0.75f, 0.8f), frame.RectTransform, Anchor.CenterRight, "InnerFrameDark", Color.White);
            
            GUIFrame generalContentFrame = GUIManager.CreateFrame(new Vector2(0.95f, 0.95f), content.RectTransform, Anchor.Center, null, Color.Transparent);
            GUIFrame damageContentFrame = GUIManager.CreateFrame(new Vector2(0.95f, 0.95f), content.RectTransform, Anchor.Center, null, Color.Transparent);
            GUIFrame combatContentFrame = GUIManager.CreateFrame(new Vector2(0.95f, 0.95f), content.RectTransform, Anchor.Center, null, Color.Transparent);
            GUIFrame healthContentFrame = GUIManager.CreateFrame(new Vector2(0.95f, 0.95f), content.RectTransform, Anchor.Center, null, Color.Transparent);

            GUILayoutGroup generalLayoutGroup = GUIManager.CreateLayoutGroup(new Vector2(0.95f, 0.95f), generalContentFrame.RectTransform, Anchor.Center, false, Anchor.TopCenter, 0.015f);
            ConfigurationMenuGenerator.GenerateSettings(generalLayoutGroup.RectTransform, ConfigurationManager.Configuration.General);

            GUILayoutGroup damageLayoutGroup = GUIManager.CreateLayoutGroup(new Vector2(0.95f, 0.95f), damageContentFrame.RectTransform, Anchor.Center, false, Anchor.TopCenter, 0.015f);
            ConfigurationMenuGenerator.GenerateSettings(damageLayoutGroup.RectTransform, ConfigurationManager.Configuration.Damage);

            GUILayoutGroup combatLayoutGroup = GUIManager.CreateLayoutGroup(new Vector2(0.95f, 0.95f), combatContentFrame.RectTransform, Anchor.Center, false, Anchor.TopCenter, 0.015f);
            ConfigurationMenuGenerator.GenerateSettings(combatLayoutGroup.RectTransform, ConfigurationManager.Configuration.Combat);

            GUILayoutGroup healthLayoutGroup = GUIManager.CreateLayoutGroup(new Vector2(0.95f, 0.95f), healthContentFrame.RectTransform, Anchor.Center, false, Anchor.TopCenter, 0.015f);
            ConfigurationMenuGenerator.GenerateSettings(healthLayoutGroup.RectTransform, ConfigurationManager.Configuration.Health);

            CategoryFrames.Add(ConfigurationCategory.General, generalContentFrame);
            CategoryFrames.Add(ConfigurationCategory.Damage, damageContentFrame);
            CategoryFrames.Add(ConfigurationCategory.Combat, combatContentFrame);
            CategoryFrames.Add(ConfigurationCategory.Health, healthContentFrame);

            GUIFrame footer = GUIManager.CreateFrame(new Vector2(1f, 0.1f), frame.RectTransform, Anchor.BottomCenter, null, new Color(26, 35, 38, 255));

            SelectCategory(ConfigurationCategory.General);
            return true;
        }

        public static bool SelectCategory(ConfigurationCategory category)
        {
            if (CategoryButtons == null || CategoryFrames == null)
                return false;

            foreach (var button in CategoryButtons)
                button.Value.Selected = false;
            foreach (var frame in CategoryFrames)
                frame.Value.Visible = false;
            CategoryButtons[category].Selected = true;
            CategoryFrames[category].Visible = true;
            return true;
        }
    }
}
