# Changelog

All notable changes to Barotrauma bHaptics will be documented here.

## [Unreleased]

### Added
- Structured configuration classes for General, Damage, Combat, and Health settings.
- Reusable FeedbackSettings for individual haptic effects.
- Configuration loading, saving, and resetting.
- Atomic file writing with automatic configuration backups.

### Changed
- Replaced the LuaCs configuration system with a custom JSON-based implementation.
- Updated existing managers and Harmony patches to use the new configuration system.

### Fixed
- Incorrect damage intensity calculation caused by additive instead of multiplicative intensity scaling.
- Fixed an outdated configuration reference in the connection state change handler that caused a build failure.

### Removed
- Legacy XML configuration definitions.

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