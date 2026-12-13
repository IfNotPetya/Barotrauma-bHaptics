# Barotrauma bHaptics

[![Release](https://img.shields.io/github/v/release/IfNotPetya/Barotrauma-bHaptics?include_prereleases&sort=date)](https://github.com/IfNotPetya/Barotrauma-bHaptics/releases)
![Status](https://img.shields.io/badge/status-stable-brightgreen)
![Platform](https://img.shields.io/badge/platform-Windows-0078D4)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
[![License](https://img.shields.io/badge/license-PolyForm%20Noncommercial-blue)](LICENSE.md)
[![Steam Workshop](https://img.shields.io/badge/Steam%20Workshop-Available-1b2838?logo=steam)](https://steamcommunity.com/sharedfiles/filedetails/?id=3854764596)
![bHaptics](https://img.shields.io/badge/bHaptics-Supported-orange)

A client-side mod that adds bHaptics support to Barotrauma.

I originally started this project because I wanted to use my own bHaptics devices while playing Barotrauma. Since there was no existing integration that I could find, I decided to make one myself.

The goal is to make the game feel a little more immersive through haptic feedback without changing the actual gameplay.

## Features

- Localized damage feedback
- Ranged weapon recoil
- Melee weapon feedback
- Directional explosion feedback
- Dynamic heartbeat based on health and oxygen levels
- Death heartbeat
- Electric shock feedback
- Fire feedback
- CPR feedback for both the patient and the rescuer
- Automatic heartbeat suppression while receiving CPR
- Startup feedback
- Automatic reconnection to the bHaptics Player
- Configurable effects and intensity

## Supported devices

The mod currently supports:

- bHaptics TactSuit
- bHaptics TactSleeves

Development and hardware testing are primarily done using my own TactSuit Air and TactSleeves.

Other bHaptics devices may be supported in the future.

## Requirements

- Barotrauma
- LuaCs for Barotrauma with client-side C# enabled
- bHaptics Player
- Windows

## Installation

Download the latest version from the [Releases](../../releases) page.

1. Extract the downloaded ZIP archive into your Barotrauma `LocalMods` directory.
2. Make sure LuaCs for Barotrauma is installed and client-side C# is enabled.
3. Enable Barotrauma bHaptics in the game's mod menu.
4. Start the bHaptics Player and connect your devices.
5. Start the game.

If everything is working correctly, you should feel a short startup effect once the connection to the bHaptics Player has been established, provided that startup feedback is enabled.

## Configuration

The mod uses the configuration system provided by LuaCs.

You can enable or disable individual effects, adjust their intensity and configure certain gameplay-related thresholds directly in the game.

If the feedback feels too strong or distracting, you can also reduce the global intensity instead of adjusting every effect individually.

## Multiplayer

The mod is entirely client-side and does not require the server or other players to install it.

Basic multiplayer functionality has already been tested. However, since the mod is still in early development, some effects may behave differently in multiplayer.

## Troubleshooting

If you experience installation, connection or haptic feedback issues, please refer to the [Troubleshooting Guide](TROUBLESHOOTING.md).

If your issue persists, feel free to open a bug report on GitHub.

## Development status

This project is currently in alpha.

Most of the core features are implemented, but there is still work to be done when it comes to testing, balancing haptic effects and handling edge cases.

If you encounter any issues, feel free to open an issue on GitHub. Please include as much information as possible about what happened, which devices you are using and whether you were playing in singleplayer or multiplayer.

Feedback from other bHaptics users is especially appreciated, as I can only test the mod with the hardware I own.

## Building from source

The project uses .NET 8 and can be opened in Visual Studio.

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

- FakeFish and Undertow Games for Barotrauma and making the game's source code publicly available.
- The LuaCs for Barotrauma developers for making C# modding possible.
- The HarmonyX developers.
- bHaptics for providing the SDK, haptic effect library and development support.

This is an independently developed community mod and is not affiliated with the developers of Barotrauma.