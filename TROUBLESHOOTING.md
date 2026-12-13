# Troubleshooting

This guide helps resolve common issues with Barotrauma bHaptics.

## Requirements

Before troubleshooting, make sure you have:

- Windows
- An up-to-date version of Barotrauma
- LuaCs for Barotrauma with client-side C# enabled
- bHaptics Player
- Compatible bHaptics devices

## 1. The mod does not load

- Make sure LuaCs for Barotrauma is installed and enabled.
- Make sure client-side C# is enabled.
- Verify that Barotrauma bHaptics is enabled in the mod menu.
- Check whether you are using a compatible version of Barotrauma.
- Restart the game.
- Check the in-game console for errors.

Do not enable both a local and a Steam Workshop installation of Barotrauma bHaptics at the same time.

### Useful links

- [LuaCs for Barotrauma](https://steamcommunity.com/sharedfiles/filedetails/?id=2559634234)
- [Barotrauma bHaptics Releases](https://github.com/IfNotPetya/Barotrauma-bHaptics/releases)

## 2. bHaptics Player is not detected

- Make sure bHaptics Player is installed.
- Make sure bHaptics Player is running.
- Restart bHaptics Player if necessary.
- Start a game session and allow the mod to establish a connection.

Barotrauma bHaptics automatically checks the connection approximately once per second while the plugin is active.

A game restart should normally not be necessary when reconnecting.

Download: [bHaptics Player](https://www.bhaptics.com/support/downloads/)

## 3. Devices are not detected

- Make sure your devices are powered on and sufficiently charged.
- Check your Bluetooth connection.
- Make sure your devices are connected in bHaptics Player.
- Test your devices directly through bHaptics Player.
- Disconnect and reconnect the affected devices if necessary.

If your devices do not work in bHaptics Player itself, the issue is most likely unrelated to this mod.

## 4. No haptic feedback

If your devices are connected but you do not receive feedback:

- Make sure the mod is enabled in its configuration.
- Make sure the global intensity is greater than zero.
- Make sure the corresponding haptic effect is enabled.
- Check the individual effect intensity.
- Make sure you are controlling a character in an active game session.
- Check the in-game console for playback errors.

Startup feedback can also be disabled individually in the configuration.

## 5. Supported devices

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

Feedback from users with other devices is appreciated.

## 6. Multiplayer

Barotrauma bHaptics is a client-side mod.

The server and other players do not need to install Barotrauma bHaptics.

If feedback behaves differently in multiplayer:

- Check whether the issue also occurs in singleplayer.
- Check for potential conflicts with other installed mods.
- Include your multiplayer environment when reporting the issue.

## 7. Issues after a game update

Barotrauma updates may introduce changes that affect LuaCs or Harmony patches.

If the mod stops working after an update:

- Check for updates to LuaCs.
- Check for updates to Barotrauma bHaptics.
- Check the GitHub issue tracker for known compatibility issues.
- Report the issue if it has not already been reported.

## 8. Collecting logs

Open the in-game debug console by pressing F3.

Look for messages starting with `[bHaptics]`.

Common connection states:

| State | Description |
|---|---|
| Uninitialized | The connection state has not been evaluated yet. |
| PlayerNotInstalled | bHaptics Player could not be detected as installed. |
| PlayerNotRunning | bHaptics Player is not running. |
| Disconnected | The SDK is not connected to bHaptics Player. |
| Connected | The SDK is connected to bHaptics Player. |
| Disposed | The connection manager has been shut down. |

Copy the relevant messages and any associated error details.

Remove sensitive or personal information before sharing logs publicly.

## 9. Reporting an issue

If none of the steps above resolve your issue, please open a bug report on GitHub.

Include:

- Barotrauma version
- Barotrauma bHaptics version
- LuaCs version
- bHaptics devices
- Singleplayer or multiplayer
- Other installed mods
- A description of the issue
- Steps to reproduce the issue
- Relevant logs

[Report an issue on GitHub](https://github.com/IfNotPetya/Barotrauma-bHaptics/issues/new/choose)

Please check existing issues before submitting a new report.

Thank you for helping improve Barotrauma bHaptics!