# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.0.0] - 2026-12-24

### Changed
- **Breaking:** the package ID is now `com.widwickyy.scenehopper`. Projects on 1.x must replace the old line in `Packages/manifest.json`. See "Upgrading from 1.x" in the README
- Renamed the package to Scene Hopper, and the repository to `Scene-Hopper-for-Unity`. The `SceneSwitcher` namespace, the assembly names and the `Tools > Scene Switcher` menu stay the same, so scripts need no changes

## [1.1.1] - 2026-12-24

### Changed
- Renamed the package to Scene Management, and the repository to `Scene-Management-for-Unity`. The package ID `com.widwickyy.sceneswitcher`, the `SceneSwitcher` namespace and the `Tools > Scene Switcher` menu stay the same, so existing projects need no changes

## [1.1.0] - 2026-12-23

### Added
- `SceneLoader` static class for loading scenes from game scripts: `Load`, `LoadAsync`, `LoadAdditive`, `Unload`, `Reload`, `LoadNext`, `LoadPrevious`
- `SceneNames` static class, generated automatically at `Assets/SceneSwitcher/SceneNames.cs` from the enabled scenes in Build Settings
- Renamed scenes keep their old constant as an `[Obsolete]` alias, so existing code still compiles

### Fixed
- README listed Unity 2020.3 as the minimum version. The package requires 2022.3

## [1.0.0] - 2025-01-12

### Added
- Initial release
- Scene Switcher EditorWindow with tabbed interface (All Scenes, Build Scenes, Favorites, Recent)
- Searchable scene list with real-time filtering
- Favorites system with star toggle
- Recent scenes tracking (last 10 scenes)
- Context menu with additional options:
  - Open Scene
  - Open Additive
  - Add to/Remove from Favorites
  - Add to/Remove from Build Settings
  - Ping in Project
  - Show in Explorer
  - Copy Path
- Keyboard shortcuts:
  - Ctrl+Shift+O to open Scene Switcher
  - Ctrl+1 through Ctrl+9 for quick build scene loading
  - Ctrl+Alt+S to save all scenes
  - Ctrl+Alt+R to reload current scene
- Scene View Overlay for Unity 2021.2+ with dropdown in toolbar
- SceneSwitcherToolbar API for custom editor integrations
- SceneSwitcherSettings ScriptableObject for team-shared configuration
- Safe scene switching with unsaved changes prompt
- Assembly definition for proper compilation isolation
- Full Unity Package Manager support
