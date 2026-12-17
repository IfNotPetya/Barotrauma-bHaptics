using Barotrauma;
using BarotraumabHaptics.Source.Configuration;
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
            Health,
            Tools,
            Environment
        }

        private static bool IsOpened = false;

        public static bool HasOpen() => IsOpened;

        public static GUIFrame? frame { get; private set; }

        public static ModConfiguration? configuration;

        public static Dictionary<ConfigurationCategory, GUIButton> CategoryButtons { get; private set; } = new Dictionary<ConfigurationCategory, GUIButton>();
        public static Dictionary<ConfigurationCategory, GUIFrame> CategoryFrames { get; private set; } = new Dictionary<ConfigurationCategory, GUIFrame>();

        public static Dictionary<ConfigurationCategory, GUILayoutGroup> CategoryContents { get; private set; } = new Dictionary<ConfigurationCategory, GUILayoutGroup>();

        public static GUITextBlock? StatusTextBox { get; private set; } = null;
        public static bool SetStatus(LocalizedString text, Color color)
        {
            if (StatusTextBox == null)
                return false;
            StatusTextBox.Text = text;
            StatusTextBox.TextColor = color;
            return true;
        }

        public static bool Open()
        {
            if (frame == null)
                return false;

            configuration = ConfigurationManager.CreateCopy();
            if(configuration == null)
                return false;

            RefreshSettings();

            SetStatus("", Color.Transparent);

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
            if (IsOpened)
                return Close();
            return Open();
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

            CategoryButtons.Add(ConfigurationCategory.General, GUIManager.CreateButton(new Vector2(1f, 0.08f), navigationGroup.RectTransform, TextManager.Get("bhaptics.categories.general"), Alignment.Center, "GUIButtonRound"));
            CategoryButtons.Add(ConfigurationCategory.Damage, GUIManager.CreateButton(new Vector2(1f, 0.08f), navigationGroup.RectTransform, TextManager.Get("bhaptics.categories.damage"), Alignment.Center, "GUIButtonRound"));
            CategoryButtons.Add(ConfigurationCategory.Combat, GUIManager.CreateButton(new Vector2(1f, 0.08f), navigationGroup.RectTransform, TextManager.Get("bhaptics.categories.combat"), Alignment.Center, "GUIButtonRound"));
            CategoryButtons.Add(ConfigurationCategory.Health, GUIManager.CreateButton(new Vector2(1f, 0.08f), navigationGroup.RectTransform, TextManager.Get("bhaptics.categories.health"), Alignment.Center, "GUIButtonRound"));
            CategoryButtons.Add(ConfigurationCategory.Tools, GUIManager.CreateButton(new Vector2(1f, 0.08f), navigationGroup.RectTransform, TextManager.Get("bhaptics.categories.tools"), Alignment.Center, "GUIBUttonRound"));
            CategoryButtons.Add(ConfigurationCategory.Environment, GUIManager.CreateButton(new Vector2(1f, 0.08f), navigationGroup.RectTransform, TextManager.Get("bhaptics.categories.environment"), Alignment.Center, "GUIBUttonRound"));

            foreach (var button in CategoryButtons)
                button.Value.OnClicked = (_, _) => SelectCategory(button.Key);

            GUIFrame content = GUIManager.CreateFrame(new Vector2(0.75f, 0.8f), frame.RectTransform, Anchor.CenterRight, "InnerFrameDark", Color.White);
            
            GUIFrame generalContentFrame = GUIManager.CreateFrame(new Vector2(0.95f, 0.95f), content.RectTransform, Anchor.Center, null, Color.Transparent);
            GUIFrame damageContentFrame = GUIManager.CreateFrame(new Vector2(0.95f, 0.95f), content.RectTransform, Anchor.Center, null, Color.Transparent);
            GUIFrame combatContentFrame = GUIManager.CreateFrame(new Vector2(0.95f, 0.95f), content.RectTransform, Anchor.Center, null, Color.Transparent);
            GUIFrame healthContentFrame = GUIManager.CreateFrame(new Vector2(0.95f, 0.95f), content.RectTransform, Anchor.Center, null, Color.Transparent);
            GUIFrame toolsContentFrame = GUIManager.CreateFrame(new Vector2(0.95f, 0.95f), content.RectTransform, Anchor.Center, null, Color.Transparent);
            GUIFrame environmentContentFrame = GUIManager.CreateFrame(new Vector2(0.95f, 0.95f), content.RectTransform, Anchor.Center, null, Color.Transparent);

            CategoryContents.Add(ConfigurationCategory.General, GUIManager.CreateLayoutGroup(new Vector2(0.95f, 0.95f), generalContentFrame.RectTransform, Anchor.Center, false, Anchor.TopCenter, 0.015f));
            CategoryContents.Add(ConfigurationCategory.Damage, GUIManager.CreateLayoutGroup(new Vector2(0.95f, 0.95f), damageContentFrame.RectTransform, Anchor.Center, false, Anchor.TopCenter, 0.015f));
            CategoryContents.Add(ConfigurationCategory.Combat, GUIManager.CreateLayoutGroup(new Vector2(0.95f, 0.95f), combatContentFrame.RectTransform, Anchor.Center, false, Anchor.TopCenter, 0.015f));
            CategoryContents.Add(ConfigurationCategory.Health, GUIManager.CreateLayoutGroup(new Vector2(0.95f, 0.95f), healthContentFrame.RectTransform, Anchor.Center, false, Anchor.TopCenter, 0.015f));
            CategoryContents.Add(ConfigurationCategory.Tools, GUIManager.CreateLayoutGroup(new Vector2(0.95f, 0.95f), toolsContentFrame.RectTransform, Anchor.Center, false, Anchor.TopCenter, 0.015f));
            CategoryContents.Add(ConfigurationCategory.Environment, GUIManager.CreateLayoutGroup(new Vector2(0.95f, 0.95f), environmentContentFrame.RectTransform, Anchor.Center, false, Anchor.TopCenter, 0.015f));

            CategoryFrames.Add(ConfigurationCategory.General, generalContentFrame);
            CategoryFrames.Add(ConfigurationCategory.Damage, damageContentFrame);
            CategoryFrames.Add(ConfigurationCategory.Combat, combatContentFrame);
            CategoryFrames.Add(ConfigurationCategory.Health, healthContentFrame);
            CategoryFrames.Add(ConfigurationCategory.Tools, toolsContentFrame);
            CategoryFrames.Add(ConfigurationCategory.Environment, environmentContentFrame);

            GUIFrame footer = GUIManager.CreateFrame(new Vector2(1f, 0.1f), frame.RectTransform, Anchor.BottomCenter, null, new Color(26, 35, 38, 255));
            GUILayoutGroup footerLeftLayoutGroup = GUIManager.CreateLayoutGroup(new Vector2(0.20f, 0.8f), footer.RectTransform, Anchor.CenterLeft, true, Anchor.CenterRight, 0.025f);
            GUILayoutGroup footerMiddleLayoutGroup = GUIManager.CreateLayoutGroup(new Vector2(0.40f, 0.8f), footer.RectTransform, Anchor.Center);
            GUILayoutGroup footerRightLayoutGroup = GUIManager.CreateLayoutGroup(new Vector2(0.40f, 0.8f), footer.RectTransform, Anchor.CenterRight, true, Anchor.CenterLeft, 0.025f);

            GUIButton resetButton = GUIManager.CreateButton(new Vector2(0.90f, 0.75f), footerLeftLayoutGroup.RectTransform, TextManager.Get("bhaptics.buttons.reset"), style: "GUIButtonRound");
            resetButton.OnClicked = (_, _) =>
            {
                configuration = new ModConfiguration();
                RefreshSettings();
                SetStatus(TextManager.Get("bhaptics.validation.reset"), Color.Gold);
                return true;
            };

            StatusTextBox = GUIManager.CreateTextBlock(new Vector2(1f, 1f), footerMiddleLayoutGroup.RectTransform, Anchor.CenterLeft, "");

            GUIButton cancelButton = GUIManager.CreateButton(new Vector2(0.45f, 0.75f), footerRightLayoutGroup.RectTransform, TextManager.Get("bhaptics.buttons.cancel"), style: "GUIButtonRound");
            cancelButton.OnClicked = (_, _) => Close();

            GUIButton saveButton = GUIManager.CreateButton(new Vector2(0.45f, 0.75f), footerRightLayoutGroup.RectTransform, TextManager.Get("bhaptics.buttons.save"), style: "GUIButtonRound");
            saveButton.OnClicked = (_, _) =>
            {
                if(configuration == null)
                {
                    Close();
                    return false;
                }
                if(!ConfigurationManager.Save(configuration))
                    return false;
                Barotrauma.GUI.NotifyPrompt(TextManager.Get("bhaptics.validation.saved.title"), TextManager.Get("bhaptics.validation.saved.desc"));
                Close();
                return true;
            };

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

        private static void RefreshSettings()
        {
            if (configuration == null)
                return;

            foreach (var content in CategoryContents)
                content.Value.ClearChildren();

            ConfigurationMenuGenerator.GenerateSettings(CategoryContents[ConfigurationCategory.General].RectTransform, configuration.General);
            ConfigurationMenuGenerator.GenerateSettings(CategoryContents[ConfigurationCategory.Damage].RectTransform, configuration.Damage);
            ConfigurationMenuGenerator.GenerateSettings(CategoryContents[ConfigurationCategory.Combat].RectTransform, configuration.Combat);
            ConfigurationMenuGenerator.GenerateSettings(CategoryContents[ConfigurationCategory.Health].RectTransform, configuration.Health);
            ConfigurationMenuGenerator.GenerateSettings(CategoryContents[ConfigurationCategory.Tools].RectTransform, configuration.Tools);
            ConfigurationMenuGenerator.GenerateSettings(CategoryContents[ConfigurationCategory.Environment].RectTransform, configuration.Environment);
        }
    }
}
