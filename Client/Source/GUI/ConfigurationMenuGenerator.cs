using Barotrauma;
using BarotraumabHaptics.Source.Configuration;
using BarotraumabHaptics.Source.Managers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Reflection;

namespace BarotraumabHaptics.Source.GUI
{
    public static class ConfigurationMenuGenerator
    {
        public static void GenerateSettings(RectTransform parent, object configuration)
        {
#if DEBUG
            BarotraumabHaptics.DebugConsole.NewMessage($"Configuration: {configuration}", Color.Purple);
#endif
            Type type = configuration.GetType();

            foreach (var property in type.GetProperties().OrderBy(o => o.GetCustomAttribute<ConfigurationOptionAttribute>()?.Order ?? 0))
            {
                ConfigurationOptionAttribute? attribute = property.GetCustomAttribute<ConfigurationOptionAttribute>();
                if (attribute == null || attribute.Hidden)
                    continue;
                LocalizedString localizedString = TextManager.Get(attribute.TranslationKey);
                LocalizedString localizedStringTooltip = TextManager.Get(attribute.TranslationKey + ".tooltip");

                if (property.PropertyType == typeof(bool))
                    GUIManager.CreateBoolSetting(parent, localizedString.Value, localizedStringTooltip, attribute, property, configuration);
                else if (property.PropertyType == typeof(float))
                    GUIManager.CreateFloatSetting(parent, localizedString.Value, localizedStringTooltip, attribute, property, configuration);
                else if (property.PropertyType == typeof(FeedbackSettings))
                    GUIManager.CreateFeedbackSetting(parent, localizedString.Value, (FeedbackSettings)property.GetValue(configuration)!, localizedStringTooltip, attribute);
                else if(property.PropertyType == typeof(Keys))
                    GUIManager.CreateKeybindSetting(parent, localizedString.Value, localizedStringTooltip, property, configuration);

#if DEBUG
                BarotraumabHaptics.DebugConsole.NewMessage($"{property.Name} | {property.PropertyType} | {property.GetValue(configuration)}", Color.Purple);
#endif
            }
        }
    }
}
