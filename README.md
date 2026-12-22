# Barotrauma bHaptics

[![Release](https://img.shields.io/github/v/release/IfNotPetya/Barotrauma-bHaptics?include_prereleases&sort=date)](https://github.com/IfNotPetya/Barotrauma-bHaptics/releases)
![Status](https://img.shields.io/badge/status-alpha-orange)
![Platform](https://img.shields.io/badge/platform-Windows-0078D4)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![Plugin](https://img.shields.io/badge/Barotrauma-Native%20Plugin-blue)
[![License](https://img.shields.io/badge/license-PolyForm%20Noncommercial-blue)](LICENSE.md)
[![Steam Workshop](https://img.shields.io/badge/Steam%20Workshop-Available-1b2838?logo=steam)](https://steamcommunity.com/sharedfiles/filedetails/?id=3854764596)
![bHaptics](https://img.shields.io/badge/bHaptics-Supported-orange)

A native client-side plugin that adds bHaptics support to Barotrauma.

I originally started this project because I wanted to use my own bHaptics devices while playing Barotrauma. Since there was no existing integration that I could find, I decided to make one myself.

The goal is to make the game feel a little more immersive through haptic feedback without changing the actual gameplay.

Starting with v0.2.0, the mod uses the official Barotrauma Plugin API instead of LuaCs, removing the need for an additional mod dependency.

## Features

### Damage and Combat

- Localized damage feedback based on the affected body part
- Distinct feedback for upper arm and forearm injuries
- Ranged weapon recoil
- Melee weapon feedback
- Directional explosion feedback
- Dynamic damage intensity scaling

### Health

- Dynamic heartbeat based on health and oxygen levels
- Death heartbeat
- Electric shock feedback
- Fire feedback
- CPR feedback for both the patient and the rescuer
- Automatic heartbeat suppression while receiving CPR

### Tools

- Welding tool feedback
- Plasma cutter feedback
- Fire extinguisher feedback
- Watering can feedback

### Environment

- Submarine collision feedback with dynamic intensity scaling based on collision impact
- Dynamic water pressure feedback based on the character's pressure exposure
- Submarine crush feedback based on actual structural damage caused by excessive water pressure

### General

- Startup feedback
- Automatic reconnection to the bHaptics Player
- Configurable effects and intensity
- Native Barotrauma Plugin API integration
- Automatic initialization directly from the main menu
- Custom JSON-based configuration system
- Automatic configuration backups
- Automatic configuration migration between supported configuration versions
- Native configuration menu with English and German localization
- Individual feedback toggles, intensity sliders and localized tooltips
- Customizable menu keybind
- Configuration validation and Save, Cancel and Reset actions

## Supported devices

The mod currently supports:

- bHaptics TactSuit
- bHaptics TactSleeves

Development and hardware testing are primarily done using my own TactSuit Air and TactSleeves.

Other bHaptics devices may be supported in the future.

## Requirements

- Barotrauma with native plugin support
- bHaptics Player
- Windows (64-bit)

LuaCs for Barotrauma is no longer required starting with v0.2.0.

## Installation

### Steam Workshop

1. Subscribe to [Barotrauma bHaptics](https://steamcommunity.com/sharedfiles/filedetails/?id=3854764596) on the Steam Workshop.
2. Enable the mod in Barotrauma's mod menu.
3. Allow native plugin execution if prompted.
4. Start the bHaptics Player and connect your devices.

### Manual installation

Download the latest version from the [Releases](../../releases) page.

1. Extract the downloaded ZIP archive into your Barotrauma `LocalMods` directory.
2. Start Barotrauma.
3. Enable Barotrauma bHaptics in the game's mod menu.
4. Allow native plugin execution if prompted.
5. Start the bHaptics Player and connect your devices.

If everything is working correctly, you should feel a short startup effect once the connection to the bHaptics Player has been established, provided that startup feedback is enabled.

The plugin initializes directly from the main menu. Joining a game or manually reloading LuaCs is no longer necessary.

## Configuration

Starting with v0.2.0, the mod includes a native configuration menu backed by its own JSON-based configuration system. No manual file editing is required for normal use.

### In-game configuration menu

Press **F9** (default) to open the configuration menu from the main menu or during gameplay. The menu keybind can be changed under General.

| Category | Available settings |
|---|---|
| General | Enable or disable bHaptics, startup feedback, global intensity and menu keybind. |
| Damage | Damage feedback, intensity, minimum damage and full intensity damage threshold. |
| Combat | Ranged weapon recoil, melee weapon feedback and explosions. |
| Health | Dynamic heartbeat, health and oxygen thresholds, minimum and maximum heart rate, CPR, death heartbeat, electric shock and fire feedback. |
| Tools | Individual feedback toggles and intensity settings for welding tools, plasma cutters, fire extinguishers and watering cans. |
| Environment | Submarine collisions, water pressure and submarine crush feedback, including configurable minimum and full intensity thresholds for collisions and crush damage. |

Individual effects can be enabled or disabled, and their intensity can be adjusted. Intensity sliders are disabled when their corresponding feedback is disabled, without losing the configured intensity.

If the feedback feels too strong or distracting, reduce the global intensity instead of adjusting every effect individually.

The menu supports English and German through Barotrauma's localization system. Hover over configuration options to view their tooltips.

### Saving and resetting settings

- **Save:** Validates the edited configuration, saves it and applies the changes. The menu closes and a confirmation dialog appears after a successful save.
- **Cancel:** Closes the menu and discards unsaved changes.
- **Reset:** Restores default values in the menu. Click Save to apply them permanently, or Cancel to discard the reset.

Closing the menu using its keybind also discards unsaved changes. Invalid configurations are rejected, and a status message appears in the footer so the settings can be corrected without closing the menu.

### Configuration files

The configuration is automatically created on the first launch and stored in:

`Data/Mods/Barotrauma bHaptics/config.json`

The configuration system validates values when loading and saving, uses temporary files when saving and automatically creates a backup of the previous configuration. Changes are applied only after a successful save.

For manual recovery or troubleshooting, see the [Troubleshooting Guide](TROUBLESHOOTING.md#5-configuration-issues).

### Automatic configuration migration

Starting with v0.3.0, the configuration system supports automatic migration between supported configuration versions.

When an older supported configuration is detected, the plugin automatically updates it to the latest configuration format while preserving existing user settings.

New configuration options are initialized with their default values. A localized confirmation message is displayed after a successful migration.

No manual configuration changes are required.

### Upgrading from v0.2.0

Version 0.3.0 introduces configuration version 2, which adds the new Tools and Environment configuration categories.

Existing configuration files using configuration version 1 are automatically migrated to version 2.

All existing settings are preserved, and newly introduced settings use their default values.

### Upgrading from v0.1.0

Version 0.2.0 introduced a completely new configuration system and replaced the previous LuaCs-based implementation.

Existing LuaCs configuration values are not automatically migrated. A new configuration file will be created using the default settings.

## Multiplayer

The mod is entirely client-side and does not require the server or other players to install it.

Basic multiplayer functionality has already been tested. However, since the mod is still in early development, some effects may behave differently in multiplayer.

## Troubleshooting

If you experience installation, connection or haptic feedback issues, please refer to the [Troubleshooting Guide](TROUBLESHOOTING.md).

If your issue persists, feel free to open a bug report on GitHub.

## Development status

This project is currently in alpha.

Most of the core features are implemented, but there is still work to be done when it comes to testing, balancing haptic effects and handling edge cases.

Features, configuration formats and internal implementation details may change between alpha releases.

If you encounter any issues, feel free to open an issue on GitHub. Please include as much information as possible about what happened, which devices you are using and whether you were playing in singleplayer or multiplayer.

Feedback from other bHaptics users is especially appreciated, as I can only test the mod with the hardware I own.

## Building from source

The project uses .NET 8, the official Barotrauma Plugin API and Visual Studio.

The project is divided into two main components:

- **Client** — Plugin implementation, haptic feedback, configuration and game integration.
- **Assets** — Content package definitions, localization files and SDK dependencies.

General build and deployment settings are managed through `Build.props`.

If you want to build and use your own version of the mod, you will need a valid bHaptics application API key.

The API key is provided through the `BHAPTICS_API_KEY` environment variable during compilation and is not stored directly in the source code.

Official release builds already include the required release key, so regular users do not need to configure anything themselves.

## Contributing

Contributions, suggestions and bug reports are welcome.

This is a project I work on in my free time, so updates may not always be regular. If you have an idea for a new haptic effect or notice something that could be improved, feel free to let me know.

## License

Barotrauma bHaptics is licensed under the [PolyForm Noncommercial License 1.0.0](LICENSE.md).

You are free to use, modify and redistribute this mod for non-commercial purposes under the terms of the license.

Commercial use requires prior permission from the copyright holder.

Third-party libraries, SDKs and assets remain subject to their respective licenses.

Copyright (c) 2026 IfNotPetya.

## Credits

Thanks to:

- FakeFish and Undertow Games for Barotrauma, making the game's source code publicly available and providing the official Plugin API.
- The LuaCs for Barotrauma developers for making C# modding possible and providing the foundation for the initial version of this project.
- The HarmonyX developers.
- The bHaptics team for providing the SDK, haptic effect library, development support, testing and valuable improvements to several haptic feedback patterns.

Special thanks to the bHaptics team for taking the time to test this project and directly contributing improvements to the haptic experience.

This is an independently developed community plugin and is not affiliated with the developers of Barotrauma.