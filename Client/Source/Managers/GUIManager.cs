using Barotrauma;
using BarotraumabHaptics.Source.Configuration;
using Microsoft.Xna.Framework;
using System.Reflection;

namespace BarotraumabHaptics.Source.Managers
{
    public static class GUIManager
    {
        public static GUIFrame CreateFrame(Vector2 relativeSize, RectTransform parent, Anchor anchor, string? style = "", Color? color = null)
        {
            RectTransform transform = new(relativeSize, parent, anchor);
            GUIFrame frame = new(transform, style, color);
            return frame;
        }

        public static GUIButton CreateButton(Vector2 relativeSize, RectTransform parent, LocalizedString text, Alignment alignment = Alignment.Center, string style = "")
        {
            RectTransform transform = new(relativeSize, parent);

            GUIButton button = new(transform, text, alignment, style)
            {
                Selected = false, 
                Color = Color.White, SelectedColor = new Color(128, 149, 141, 255), HoverColor = new Color(220, 240, 230, 255), 
                TextColor = Color.White, HoverTextColor = Color.White, SelectedTextColor = Color.White
            };

            return button;
        }

        public static GUITickBox CreateTickBox(Vector2 relativeSize, RectTransform parent, Anchor anchor, LocalizedString text, GUIFont? font = null, string style = "", LocalizedString? tooltip = null)
        {
            RectTransform transform = new(relativeSize, parent, anchor);
            GUITickBox tickbox = new(transform, text, font, style);
            if(tooltip != null)
                tickbox.ToolTip = tooltip;
            return tickbox;
        }

        public static GUITextBlock CreateTextBlock(Vector2 relativeSize, RectTransform parent, Anchor anchor = Anchor.TopRight, string text = "", Color? textColor = null, GUIFont? font = null, Alignment align = Alignment.Left, LocalizedString? tooltip = null)
        {
            RectTransform transform = new(relativeSize, parent, anchor);
            GUITextBlock textblock = new(transform, text, textColor, font, align);
            if(tooltip != null)
                textblock.ToolTip = tooltip;
            return textblock;
        }

        public static GUILayoutGroup CreateLayoutGroup(Vector2 relativeSize, RectTransform parent, Anchor anchor = Anchor.TopRight, bool isHorizontal = false, Anchor childAnchor = Anchor.TopLeft, float relativeSpacing = 0f)
        {
            RectTransform transform = new(relativeSize, parent, anchor);
            GUILayoutGroup layoutGroup = new(transform, isHorizontal, childAnchor)
            {
                RelativeSpacing = relativeSpacing
            };
            return layoutGroup;
        }

        public static GUILayoutGroup CreateSettingRow(RectTransform parent)
        {
            RectTransform transform = new(new Vector2(1f, 0.07f), parent, Anchor.CenterLeft);
            GUILayoutGroup layoutGroup = new(transform, true, Anchor.CenterLeft)
            {
                RelativeSpacing = 0.02f
            };
            return layoutGroup;
        }

        public static GUIScrollBar CreateSlider(Vector2 relativeSize, RectTransform parent, Anchor anchor = Anchor.Center, float barSize = 0.1f, Color? color = null, string style = "GUISlider", bool isHorizontal = true, float min = 0.0f, float max = 1.0f, float steps = 1, LocalizedString? tooltip = null)
        {
            RectTransform transform = new(relativeSize, parent, anchor);
            GUIScrollBar scrollBar = new(transform, barSize, color, style, isHorizontal)
            {
                Range = new Vector2(min, max),
                StepValue = steps,
            };
            if(tooltip != null)
                scrollBar.ToolTip = tooltip;
            return scrollBar;
        }

        public static void CreateFeedbackSetting(RectTransform parent, string text, FeedbackSettings setting, LocalizedString tooltip, ConfigurationOptionAttribute attribute)
        {
            GUILayoutGroup settingRow = CreateSettingRow(parent);

            GUITextBlock desc = CreateTextBlock(new Vector2(0.38f, 1f), settingRow.RectTransform, text: text, tooltip: tooltip);
            GUITickBox box = CreateTickBox(new Vector2(0.10f, 1f), settingRow.RectTransform, Anchor.CenterLeft, "");
            GUITextBlock percent = CreateTextBlock(new Vector2(0.10f, 1f), settingRow.RectTransform, text: setting.Intensity.ToString(attribute.ValueFormat));
            GUIScrollBar intensity = CreateSlider(new Vector2(0.36f, 0.5f), settingRow.RectTransform, min: attribute.MinValue, max: attribute.MaxValue, steps: attribute.StepValue);

            box.Selected = setting.Enabled;
            intensity.Enabled = setting.Enabled;
            box.OnSelected = (GUITickBox obj) => {
                setting.Enabled = obj.Selected;
                intensity.Enabled = obj.Selected;
                return true;
            };

            intensity.BarScrollValue = setting.Intensity;
            intensity.OnMoved = (GUIScrollBar obj, float _) =>
            {
                setting.Intensity = obj.BarScrollValue;
                percent.Text = obj.BarScrollValue.ToString(attribute.ValueFormat);
                return true;
            };
        }

        public static void CreateFloatSetting(RectTransform parent, string text, LocalizedString tooltip, ConfigurationOptionAttribute attribute, PropertyInfo property, object configuration)
        {
            GUILayoutGroup settingRow = CreateSettingRow(parent);

            GUITextBlock textBlock = CreateTextBlock(new Vector2(0.38f, 1f), settingRow.RectTransform, text: text);
            GUIFrame placeholder = CreateFrame(new Vector2(0.10f, 1f), settingRow.RectTransform, Anchor.CenterLeft, "", Color.Transparent);
            GUITextBlock valueTextBlock = CreateTextBlock(new Vector2(0.10f, 1f), settingRow.RectTransform, text: ((float)property.GetValue(configuration)!).ToString(attribute.ValueFormat));
            GUIScrollBar scrollBar = CreateSlider(new Vector2(0.36f, 0.5f), settingRow.RectTransform, min: attribute.MinValue, max: attribute.MaxValue, steps: attribute.StepValue, tooltip: tooltip);
            
            scrollBar.BarScrollValue = (float)property.GetValue(configuration)!;
            scrollBar.OnMoved = (GUIScrollBar obj, float _) =>
            {
                property.SetValue(configuration, obj.BarScrollValue);
                valueTextBlock.Text = obj.BarScrollValue.ToString(attribute.ValueFormat);
                return true;
            };
        }

        public static void CreateBoolSetting(RectTransform parent, string text, LocalizedString tooltip, ConfigurationOptionAttribute attribute, PropertyInfo property, object configuration)
        {
            GUILayoutGroup settingRow = CreateSettingRow(parent);
            GUITextBlock textBlock = CreateTextBlock(new Vector2(0.78f, 1f), settingRow.RectTransform, Anchor.CenterLeft, text: text);
            GUITickBox tickBox = CreateTickBox(new Vector2(0.20f, 1f), settingRow.RectTransform, Anchor.Center, "", tooltip: tooltip);
            tickBox.Selected = (bool)property.GetValue(configuration)!;
            tickBox.OnSelected = (GUITickBox obj) => {
                property.SetValue(configuration, obj.Selected);
                return true;
            };
        }

        public static void CreateKeybindSetting(RectTransform parent, string text, LocalizedString tooltip, PropertyInfo property, object configuration)
        {
            GUILayoutGroup settingRow = CreateSettingRow(parent);
            GUITextBlock textBock = CreateTextBlock(new Vector2(0.58f, 1f), settingRow.RectTransform, Anchor.CenterLeft, text: text, tooltip: tooltip);
            GUIButton button = CreateButton(new Vector2(0.40f, 0.85f), settingRow.RectTransform, property.GetValue(configuration)!.ToString()!, style: "GUIButtonRound");
            button.OnClicked = (b, _) =>
            {
                button.Text = TextManager.Get("bhaptics.pressanybutton");
                BarotraumabHaptics.CapturingKeyButton = b;
                return true;
            };
        }
    }
}
