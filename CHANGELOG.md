# Changelog

All notable changes to Barotrauma bHaptics will be documented here.

## [Unreleased]

## [v0.3.0] - 2026-12-22

### Added
- Added haptic feedback for welding tools.
- Added haptic feedback for plasma cutters.
- Added haptic feedback for fire extinguishers.
- Added haptic feedback for watering cans.
- Added submarine collision feedback with dynamic intensity scaling based on collision impact.
- Added dynamic water pressure feedback based on the character's pressure exposure.
- Added submarine crush feedback based on actual structural damage caused by excessive water pressure.
- Added dedicated Tools and Environment configuration categories.
- Added individual feedback toggles and intensity sliders for all new haptic effects.
- Added configurable minimum and full intensity thresholds for submarine collisions and crush damage.
- Added automatic configuration migration from configuration version 1 to version 2.
- Added preservation of existing user settings during configuration migration.
- Added automatic initialization of newly introduced configuration options with default values.
- Added localized confirmation messages after successful configuration migration.
- Added English and German localization for new configuration categories, settings and tooltips.

### Changed
- Extended the configuration system to support tool and environmental feedback.
- Extended configuration validation to include new settings and their dependencies.
- Extended the health manager to handle dynamic water pressure feedback.
- Improved haptic feedback handling during submarine depth damage events.
- Optimized structural damage detection to avoid unnecessary wall section calculations.
- Improved several existing haptic feedback patterns with contributions from the bHaptics team.
- Improved CPR feedback by adding TactSuit actuators to simulate upper-body muscle activity while performing chest compressions.
- Extended fire feedback to include TactSleeves and TactVisor haptic patterns.
- Improved upper arm damage feedback by adding additional TactSuit feedback to better distinguish upper arm injuries from forearm injuries.
- Rebalanced right-handed rifle recoil by reducing intensity and coverage to better differentiate it from shotgun and heavy weapon recoil.

### Fixed
- Fixed unintended explosion feedback during submarine crush events.
- Fixed unsupported limb damage events triggering an `unknown` haptic event.
- Prevented unsupported body parts from triggering unintended haptic playback.

## [v0.2.0] - 2026-12-15

### Added
- Native Barotrauma Plugin API support.
- Automatic plugin initialization on game startup, including the main menu.
- Custom native library resolver for the bHaptics SDK.
- Structured configuration classes for General, Damage, Combat, and Health settings.
- Reusable `FeedbackSettings` for individual haptic effects.
- JSON-based configuration loading, saving, and resetting.
- Atomic configuration file writing with automatic backups.
- Native in-game configuration menu accessible via F9 by default.
- Dynamic configuration controls generated through reflection.
- Individual feedback toggles and intensity sliders.
- Complete English and German localization for configuration options, categories, buttons, tooltips, and status messages.
- Configurable minimum and maximum heart rate values.
- Automatic disabling of intensity sliders when their associated feedback is disabled.
- Save, Cancel, and Reset functionality for the configuration menu.
- Independent configuration editing through deep copies.
- Configurable menu keybinding with interactive key assignment.
- Configuration validation for individual values and dependent settings.
- Confirmation dialog after successfully saving the configuration.
- Troubleshooting instructions for native plugin loading and configuration recovery.

### Changed
- Migrated from LuaCs to the native Barotrauma Plugin API.
- Replaced the LuaCs configuration system with a custom JSON-based implementation.
- Replaced LuaCs events with native plugin hooks.
- Replaced LuaCs logging with the native Barotrauma debug console.
- Updated existing managers and Harmony patches to use the new configuration system.
- Simplified the project structure and build configuration.
- Reworked assembly references and dependency deployment.
- Improved plugin initialization and disposal handling.
- Reworked explosion detection using affliction-based filtering.
- Updated bHaptics SDK dependency deployment to place required libraries alongside the main plugin assembly.
- Simplified debug console output by removing redundant logging prefixes.
- Improved configuration accessibility through a native graphical interface.
- Unified the layout and alignment of dynamically generated configuration controls.
- Updated the build and deployment process to include localization files.
- Configuration changes are now applied only after successfully saving.
- Improved configuration saving and loading through centralized validation.
- Unified configuration saving into a single reusable method.
- Refactored configuration menu generation and refresh logic.
- Separated configuration validation from GUI generation.
- Updated README and troubleshooting documentation to reflect the new plugin architecture and configuration system.

### Fixed
- Incorrect damage intensity calculation caused by additive instead of multiplicative intensity scaling.
- Unintended explosion feedback when firing handheld weapons and submarine turrets.
- Repeated plugin approval prompts when launching Barotrauma.
- CI/CD build and artifact validation for the new native plugin architecture and deployment structure.
- Electric shock feedback not triggering after migration to the native plugin API.
- Duplicate damage feedback caused by electrical repair and wiring failures.

### Removed
- LuaCs dependency.
- Legacy LuaCs plugin interfaces and event subscriptions.
- Legacy XML configuration definitions.
- Legacy `ModConfig.xml` and related build configuration.
- Obsolete `TurretLaunchPatch` and associated explosion suppression logic.
- Unnecessary electric shock cooldown.

### Breaking Changes
- LuaCs is no longer required.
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