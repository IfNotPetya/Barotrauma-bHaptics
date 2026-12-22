# Troubleshooting

This guide helps resolve common issues with Barotrauma bHaptics.

## Requirements

Before troubleshooting, make sure you have:

- Windows (64-bit)
- A compatible version of Barotrauma with native plugin support
- bHaptics Player
- Compatible bHaptics devices

Starting with v0.2.0, Barotrauma bHaptics uses the native Barotrauma Plugin API. LuaCs is no longer required.

## 1. The plugin does not load

- Verify that Barotrauma bHaptics is enabled in the mod menu.
- Make sure native plugin execution has been permitted if prompted.
- Check whether you are using a compatible version of Barotrauma.
- Make sure all plugin files and dependencies are present.
- Restart the game.
- Check the in-game debug console for errors.

The plugin initializes directly from the main menu. Joining a game session is not required for initialization.

Do not enable both a local and a Steam Workshop installation of Barotrauma bHaptics at the same time.

### Common plugin loading errors

| Error | Possible cause |
|---|---|
| `MissingMetadata` | Missing or invalid plugin assembly metadata. |
| `AssemblyFailedToLoad` | Missing, incompatible or invalid plugin assemblies or dependencies. |
| `PluginThrewException` | An unexpected error occurred during plugin execution. |
| `Unable to load DLL 'bhaptics_library'` | The native bHaptics library or one of its dependencies could not be loaded. |
| `Dependency resolution failed` | Missing plugin files or an incorrect installation structure. |
| `Failed to validate configuration!` | Invalid configuration values or missing configuration settings. |
| `Failed to migrate configuration to newest version!` | An unsupported configuration version or unsuccessful configuration migration. |

If you encounter any of these errors while using an official release, try reinstalling the plugin before reporting the issue.

For configuration-related errors, refer to [Configuration issues](#5-configuration-issues).

Do not manually copy SDK libraries into the Barotrauma installation directory. All required plugin dependencies should be included in the release.

### Useful links

- [Barotrauma bHaptics Releases](https://github.com/IfNotPetya/Barotrauma-bHaptics/releases)
- [Barotrauma bHaptics Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3854764596)

## 2. bHaptics Player is not detected

- Make sure bHaptics Player is installed.
- Make sure bHaptics Player is running.
- Restart bHaptics Player if necessary.
- Allow the plugin to establish a connection.
- Open the configuration menu (F9 by default) and make sure Barotrauma bHaptics is enabled under General.

Barotrauma bHaptics automatically checks the connection approximately once per second while its connection update logic is active.

A game restart should normally not be necessary when reconnecting.

The connection can also be established directly from the main menu.

Download: [bHaptics Player](https://www.bhaptics.com/support/downloads/)

## 3. Devices are not detected

- Make sure your devices are powered on and sufficiently charged.
- Check your Bluetooth connection.
- Make sure your devices are connected in bHaptics Player.
- Test your devices directly through bHaptics Player.
- Disconnect and reconnect the affected devices if necessary.

If your devices do not work in bHaptics Player itself, the issue is most likely unrelated to this plugin.

## 4. No haptic feedback

If your devices are connected but you do not receive feedback, open the configuration menu using F9 (default) and check the following:

- Make sure the plugin is enabled in its configuration.
- Make sure the global intensity is greater than zero.
- Make sure the corresponding haptic effect is enabled.
- Check the individual effect intensity.
- Check any applicable minimum intensity thresholds.
- Make sure you are controlling a character in an active game session when testing gameplay-related effects.
- Check the in-game console for playback errors.

Click Save after changing settings. Unsaved changes are not applied.

Startup feedback can also be disabled individually in the configuration.

Unlike gameplay-related effects, startup feedback can be triggered directly from the main menu.

### Damage feedback is missing

- Make sure Damage Feedback is enabled under Damage.
- Check the configured minimum damage threshold.
- Check the configured damage intensity.
- Make sure the affected body part has a supported haptic pattern.

Damage below the configured minimum damage threshold may not trigger feedback.

Starting with v0.3.0, damage events affecting unsupported body parts are intentionally ignored. These events previously attempted to trigger an `unknown` haptic event.

Missing feedback for unsupported body parts, such as feet, is expected behavior.

### Upper arm and forearm feedback feel different

Starting with v0.3.0, upper arm damage feedback includes additional TactSuit feedback to make upper arm injuries easier to distinguish from forearm injuries.

This behavior is intentional.

### Weapon recoil feels different after updating

Version 0.3.0 introduces adjustments to selected weapon recoil patterns.

Rifle recoil has been adjusted to use a smaller coverage area and lower intensity to better distinguish it from shotgun and heavy weapon recoil.

If the feedback feels too weak or too strong, adjust the corresponding intensity setting under Combat.

### Heartbeat feedback is missing

- Make sure dynamic heartbeat feedback is enabled under Health.
- Check the configured health and oxygen thresholds.
- Check the minimum and maximum heart rate settings.
- Check the configured heartbeat intensity.

Dynamic heartbeat feedback depends on the character's current health and oxygen levels.

Heartbeat feedback is automatically suppressed while the character is receiving CPR.

### CPR feedback is missing

- Make sure CPR feedback is enabled under Health.
- Check the corresponding feedback intensity.
- Make sure CPR is actively being performed or received.
- Verify that your supported devices are connected.

Performing CPR and receiving CPR use different haptic patterns.

Starting with v0.3.0, performing CPR also includes additional TactSuit feedback to simulate upper-body muscle activity during chest compressions.

### Fire feedback is missing

- Make sure fire feedback is enabled under Health.
- Check the configured fire feedback intensity.
- Verify that your supported devices are connected.

Starting with v0.3.0, fire feedback includes haptic patterns for the TactSuit and TactSleeves.

### Tool feedback is missing

Starting with v0.3.0, tool feedback can be configured individually under Tools.

The following tools are supported:

- Welding tools
- Plasma cutters
- Fire extinguishers
- Watering cans

If tool feedback is missing:

- Make sure the corresponding tool feedback is enabled.
- Check the individual tool intensity.
- Make sure the tool is actively being used.
- Make sure the tool is functional and has the required resources, if applicable.
- Check whether the issue also occurs with an unmodified vanilla tool.

Simply equipping or holding a tool does not necessarily trigger feedback.

Custom tools introduced by other mods may behave differently or may not be supported.

### Submarine collision feedback is missing

- Make sure submarine collision feedback is enabled under Environment.
- Check the configured collision feedback intensity.
- Check the minimum and full intensity collision thresholds.
- Verify that the collision is strong enough to exceed the configured minimum threshold.

Submarine collision feedback dynamically scales with collision impact.

Minor collisions may produce weak feedback or no feedback at all, depending on your configuration.

If collision feedback feels too sensitive, increase the configured thresholds.

### Water pressure feedback is missing

- Make sure water pressure feedback is enabled under Environment.
- Check the configured water pressure intensity.
- Make sure your character is actually exposed to water pressure.
- Check whether your current equipment protects your character from pressure exposure.

Water pressure feedback is based on the character's pressure exposure.

Being underwater or reaching a certain submarine depth alone does not necessarily trigger water pressure feedback.

### Submarine crush feedback is missing

- Make sure submarine crush feedback is enabled under Environment.
- Check the configured crush feedback intensity.
- Check the minimum and full intensity crush damage thresholds.
- Make sure the submarine is actually taking structural damage caused by excessive water pressure.

Submarine crush feedback is based on actual structural damage caused by excessive water pressure.

Reaching the submarine's crush depth alone does not necessarily trigger feedback.

Small amounts of structural damage may produce weak feedback or no feedback at all, depending on your configuration.

### Explosion feedback no longer triggers during submarine crush events

This behavior is intentional.

Starting with v0.3.0, submarine crush events use their own dedicated haptic feedback instead of unintentionally triggering explosion feedback.

Submarine crush feedback can be configured separately under Environment.

### Feedback feels too strong or distracting

- Reduce the global intensity under General.
- Reduce the intensity of individual effects.
- Adjust the minimum and full intensity thresholds where available.
- Disable individual effects that you do not want to receive.

Multiple haptic effects may occur simultaneously during gameplay, which can increase the perceived intensity.

## 5. Configuration issues

Starting with v0.2.0, Barotrauma bHaptics uses a custom JSON-based configuration system with a native configuration menu.

Press F9 (default) to open the menu from the main menu or during gameplay.

Configuration files are stored in the following directory, relative to the Barotrauma installation:

`Data/Mods/Barotrauma bHaptics/`

| File | Description |
|---|---|
| `config.json` | Current configuration. |
| `config.json.backup` | Backup of the previous configuration, created when replacing an existing configuration file. |
| `config.json.tmp` | Temporary file used during configuration saving. |

### The configuration menu does not open

- Make sure the plugin is enabled and has initialized successfully.
- Press F9, or the custom menu keybind if you have changed it.
- Check the debug console (F3) for initialization or configuration errors.
- If you cannot remember your custom keybind, close the game and restore a previous configuration or reset the configuration manually as described below.

### Configuration cannot be saved

If the menu displays `Configuration invalid!`, check the configured values before trying to save again.

In particular:

- Minimum Damage must be lower than Full Intensity Damage.
- Minimum Heart Rate must not be higher than Maximum Heart Rate.
- Minimum collision thresholds should be lower than their corresponding full intensity thresholds.
- Minimum crush damage thresholds should be lower than their corresponding full intensity thresholds.
- Intensity and threshold values must remain within their supported ranges.

If saving fails even with valid values, check the debug console for validation or file-writing errors and make sure the configuration directory is writable.

The menu remains open after a failed save, and the active configuration is not replaced. Correct the settings and click Save again.

### Changes are not applied or do not persist

- Click Save to apply and store your changes.
- Cancel and closing the menu using its keybind discard unsaved changes.
- Reset restores default values in the menu only. Click Save to apply the reset permanently.
- A successful save closes the menu and displays a confirmation dialog.

### An intensity slider is disabled

Enable the corresponding feedback option using its checkbox.

Disabling an effect also disables its intensity slider, but preserves the configured intensity.

### Resetting through the configuration menu

1. Open the configuration menu using F9 or your custom keybind.
2. Click Reset to restore all default settings.
3. Click Save to apply the defaults permanently, or Cancel to keep your previous settings.

If the plugin cannot initialize or the menu cannot be opened, use the manual recovery instructions below.

### Configuration fails to load

- Check the in-game console for configuration errors.
- Make sure the configuration file contains valid JSON.
- Make sure the configuration version is supported.
- Make sure configuration categories and feedback settings are not null.
- Make sure numeric values satisfy their supported ranges and relationships.
- Make sure Barotrauma has permission to read and write the configuration directory.

If the configuration cannot be initialized, the plugin will not start.

### Automatic configuration migration

Starting with v0.3.0, Barotrauma bHaptics supports automatic configuration migration.

The configuration version is stored separately from the plugin version.

| Plugin version | Configuration version |
|---|---|
| v0.1.0 | Legacy LuaCs configuration |
| v0.2.0 | 1 |
| v0.3.0 | 2 |

When upgrading from configuration version 1 to version 2, the plugin automatically:

- Preserves existing configuration values.
- Initializes missing Tools settings.
- Initializes missing Environment settings.
- Assigns default values to newly introduced settings.
- Updates the configuration version.
- Saves the migrated configuration.
- Displays a localized confirmation message.

No manual configuration changes are required during a successful migration.

### A configuration update message appears after updating

If you receive the following message after updating the plugin:

> Configuration successfully updated. All existing settings have been preserved.
>
> New options use default values.

The configuration has been migrated successfully.

This is expected behavior and does not indicate an error.

You can review the newly introduced settings under Tools and Environment.

### Configuration migration fails

If the debug console displays any of the following messages:

- `Failed to migrate configuration to newest version!`
- `Failed to save migration configuration file.`
- `Failed to validate configuration!`

Check the following:

- Make sure the configuration file contains valid JSON.
- Make sure the configuration directory is writable.
- Make sure the configuration file is not read-only.
- Make sure another application is not preventing the configuration file from being written.
- Make sure you are using a supported configuration version.
- Check whether you are attempting to use a configuration created by a newer plugin version.

Do not manually change `ConfigVersion` to bypass configuration migration.

Changing the version number alone does not create missing settings or guarantee compatibility.

If the issue persists, restore a previous configuration or reset the configuration manually.

### Restoring a previous configuration

1. Close Barotrauma.
2. Open the configuration directory.
3. Create a separate copy of your current configuration files.
4. If available, copy `config.json.backup` and rename the copy to `config.json`, replacing the current configuration file.
5. Start Barotrauma.

Configuration backups are not restored automatically.

If the restored configuration uses an older supported configuration version, the plugin will attempt to migrate it again.

### Resetting the configuration manually

1. Close Barotrauma.
2. Open the configuration directory.
3. Back up or rename `config.json`.
4. Start Barotrauma.

A new configuration file containing the default settings will be created automatically.

### Upgrading from v0.2.0

Existing configuration files are automatically migrated from configuration version 1 to version 2.

Existing settings are preserved, and the new Tools and Environment settings are initialized with their default values.

Deleting your existing configuration file is normally unnecessary.

### Upgrading from v0.1.0

Previous LuaCs configuration values are not automatically migrated to the new JSON-based configuration system.

When upgrading from v0.1.0, a new configuration file will be created using the default settings.

### Downgrading to an older version

Older plugin versions may not support configuration files created by newer versions.

Before downgrading, create a separate backup of your configuration files.

If the older plugin version fails to initialize, restore a compatible configuration backup or allow the plugin to generate a new configuration using its default settings.

## 6. Supported devices

| Device | Support status |
|---|---|
| TactSuit Air | Supported and tested |
| TactSuit Pro | Intended support, not personally tested |
| TactSuit X16 | Intended support, not personally tested |
| TactSuit X40 | Intended support, not personally tested |
| TactSleeves | Supported and tested |
| TactVisor | Not currently supported |
| Tactosy | Not currently supported |
| TactGloves | Not currently supported |

Development and hardware testing are primarily performed using a TactSuit Air and TactSleeves.

Not every haptic effect uses every supported device.

Feedback from users with other devices is appreciated.

## 7. Multiplayer

Barotrauma bHaptics is a client-side plugin.

The server and other players do not need to install Barotrauma bHaptics.

If feedback behaves differently in multiplayer:

- Check whether the issue also occurs in singleplayer.
- Check for potential conflicts with other installed mods or plugins.
- Check whether the affected gameplay event is correctly reproduced on your client.
- Include your multiplayer environment when reporting the issue.

Some gameplay events may behave differently depending on multiplayer synchronization and server-side modifications.

## 8. Issues after a game update

Barotrauma updates may introduce changes that affect the native Plugin API, assembly compatibility or Harmony patches.

If the plugin stops working after an update:

- Check for updates to Barotrauma bHaptics.
- Check whether the installed plugin version is compatible with your current Barotrauma version.
- Check the GitHub issue tracker for known compatibility issues.
- Report the issue if it has not already been reported.

## 9. Collecting logs

Open the in-game debug console by pressing F3.

Look for messages containing `[BarotraumabHaptics]` or `[Barotrauma bHaptics]`. Older versions may also use `[bHaptics]`.

A successful initialization should include messages similar to:

- `Configuration initialized.`
- `Barotrauma bHaptics Integration loaded successfully`
- `Connection: Uninitialized -> Connected`

A successful configuration migration may also include:

- `Configuration was migrated successfully.`

The exact log prefix may vary.

### Common configuration messages

| Message | Description |
|---|---|
| `Configuration initialized.` | Configuration initialized successfully. |
| `Configuration was migrated successfully.` | An older configuration was successfully migrated. |
| `Failed to validate configuration!` | One or more configuration values failed validation. |
| `Failed to migrate configuration to newest version!` | The configuration could not be migrated to the supported version. |
| `Failed to save migration configuration file.` | The migrated configuration could not be saved. |

### Common connection states

| State | Description |
|---|---|
| Uninitialized | The connection state has not been evaluated yet. |
| PlayerNotInstalled | bHaptics Player could not be detected as installed. |
| PlayerNotRunning | bHaptics Player is not running. |
| Disconnected | The SDK is not connected to bHaptics Player. |
| Connected | The SDK is connected to bHaptics Player. |
| Disposed | The connection manager has been shut down. |

Copy the relevant messages and any associated error details, including stack traces if available.

Remove sensitive or personal information before sharing logs publicly.

## 10. Reporting an issue

If none of the steps above resolve your issue, please open a bug report on GitHub.

Include:

- Barotrauma version
- Barotrauma bHaptics version
- bHaptics Player version
- bHaptics devices
- Installation method (Steam Workshop or manual installation)
- Singleplayer or multiplayer
- Other installed mods and plugins
- A description of the issue
- Steps to reproduce the issue
- Affected haptic effects or devices
- Relevant configuration settings
- Relevant logs

For configuration migration issues, please also include the previous plugin version and configuration version, if known.

[Report an issue on GitHub](https://github.com/IfNotPetya/Barotrauma-bHaptics/issues/new/choose)

Please check existing issues before submitting a new report.

Thank you for helping improve Barotrauma bHaptics!