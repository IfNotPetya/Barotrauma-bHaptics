# Changelog

All notable changes to Barotrauma bHaptics will be documented here.

## [Unreleased]

### Added
- Native Barotrauma Plugin API support.
- Automatic plugin initialization on game startup, including the main menu.
- Custom native library resolver for the bHaptics SDK.
- Structured configuration classes for General, Damage, Combat, and Health settings.
- Reusable FeedbackSettings for individual haptic effects.
- JSON-based configuration loading, saving, and resetting.
- Atomic file writing with automatic configuration backups.
- Troubleshooting instructions for native plugin loading and configuration recovery.
- Added a native in-game configuration menu accessible via F9.
- Added dedicated configuration categories for General, Damage, Combat, and Health settings.
- Added dynamic configuration controls generated through reflection.
- Added individual feedback toggles and intensity sliders.
- Added English and German localization for configuration options.
- Added localized tooltips describing individual settings.
- Added configurable minimum and maximum heart rate values.
- Added automatic disabling of intensity sliders when their associated feedback is disabled.
- Added Save, Cancel and Reset functionality to the configuration menu.
- Added independent configuration editing through deep copies.
- Added configurable keybinding for opening the configuration menu.
- Added interactive keybinding assignment.
- Added configuration validation for individual values and dependent settings.
- Added localized status messages for invalid configurations and configuration resets.
- Added a confirmation dialog after successfully saving the configuration.

### Changed
- Migrated from LuaCs to the native Barotrauma Plugin API.
- Replaced the LuaCs configuration system with a custom JSON-based implementation.
- Replaced LuaCs events with native plugin hooks.
- Replaced LuaCs logging with the native Barotrauma debug console.
- Updated existing managers and Harmony patches to use the new configuration system.
- Simplified the project structure and build configuration.
- Reworked assembly references and dependency deployment.
- Improved plugin initialization and disposal handling.
- Updated README and troubleshooting documentation to reflect the new plugin architecture.
- Reworked explosion detection using affliction-based filtering.
- Updated bHaptics SDK dependency deployment to place required libraries alongside the main plugin assembly.
- Simplified debug console output by removing redundant logging prefixes.
- Improved configuration accessibility through a native graphical interface.
- Unified the layout of configuration controls for a consistent user experience.
- Updated the build and deployment process to include localization files.
- Configuration changes are now applied only after successfully saving.
- Improved configuration saving and loading through centralized validation.
- Unified configuration saving into a single reusable method.
- Improved the alignment and consistency of dynamically generated configuration controls.
- Refactored configuration menu generation and refresh logic.
- Separated configuration validation from GUI generation.
- Extended localization to include category names, action buttons and status messages.
- Updated README and troubleshooting documentation to reflect the completed configuration system.

### Fixed
- Incorrect damage intensity calculation caused by additive instead of multiplicative intensity scaling.
- Unintended explosion feedback when firing handheld weapons and submarine turrets.
- Repeated plugin approval prompts when launching Barotrauma.
- Fixed CI/CD build and artifact validation to support the new native plugin architecture and deployment structure.
- Fixed electric shock feedback not triggering after migration to the native plugin API.
- Fixed duplicate damage feedback caused by electrical repair and wiring failures.

### Removed
- LuaCs dependency.
- Legacy LuaCs plugin interfaces and event subscriptions.
- Legacy XML configuration definitions.
- Legacy ModConfig.xml and related build configuration.
- Obsolete TurretLaunchPatch and associated explosion suppression logic.

### Breaking Changes
- Existing LuaCs configuration values are no longer used and will not be automatically migrated.
- Barotrauma with native plugin support is now required.

## [v0.1.0] - 2026-12-13

### Added
- Troubleshooting documentation.
- GitHub issue templates.
- Public development roadmap.
- DeviceType enum.

### Changed
- Improved plugin lifecycle management.
- Improved SDK initialization and shutdown.
- Improved Harmony patch registration and cleanup.
- Improved nullable reference handling.

### Fixed
- Stale connection states during plugin reinitialization.
- Internal manager states not being reset during disposal.
- Update callbacks running after plugin disposal.