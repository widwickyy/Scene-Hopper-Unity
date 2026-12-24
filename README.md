# Scene Hopper for Unity

Switch scenes quickly in the Unity Editor with the Scene Switcher window, and load them from your game scripts with `SceneLoader`.

## Features
![demo](https://github.com/user-attachments/assets/7e761ccc-ff0b-4981-876a-0ffbd6d8a444)

- **Quick Scene Dropdown**: Access all scenes in your project from a searchable dropdown
- **Tabbed Interface**: View All Scenes, Build Scenes only, Favorites, or Recent scenes
- **Favorites System**: Star your frequently used scenes for quick access
- **Recent Scenes**: Automatically tracks your recently opened scenes
- **Keyboard Shortcuts**: 
  - `Ctrl+Shift+O` - Open Scene Switcher window
  - `Ctrl+1` through `Ctrl+9` - Quick load build scenes by index
  - `Ctrl+Alt+S` - Save all open scenes
  - `Ctrl+Alt+R` - Reload current scene
- **Scene View Overlay** (Unity 2021.2+): Dropdown directly in the Scene View toolbar
- **Context Menu**: Right-click for additional options like "Open Additive", "Add to Build Settings", "Ping in Project"
- **Safe Scene Switching**: Prompts to save unsaved changes before switching
- **Runtime Scene Loading**: Load scenes from game scripts with `SceneLoader` and generated `SceneNames` constants

## Installation

Via Unity Package Manager:
1. Open Package Manager (Window > Package Manager)
2. Click + → Add package from git URL...
3. Enter: https://github.com/widwickyy/Scene-Hopper-for-Unity.git

### Upgrading from 1.x

The package ID changed in 2.0.0, so the **Update** button cannot upgrade a 1.x install. Close Unity, open `Packages/manifest.json`, and replace the `com.widwickyy.sceneswitcher` line under `dependencies` with:

```json
"com.widwickyy.scenehopper": "https://github.com/widwickyy/Scene-Hopper-for-Unity.git",
```

Do not keep both lines: the two packages contain the same assemblies. Your scripts, `SceneNames.cs` and assembly definition references need no changes.

## Usage

### Opening the Scene Switcher Window

<img width="457" height="333" alt="Screenshot 2026-01-13 094223" src="https://github.com/user-attachments/assets/6cf442a8-17a2-49cd-a388-d78cf63b8033" />

- **Menu**: `Tools > Scene Switcher > Open Scene Switcher`
- **Shortcut**: `Ctrl+Shift+O` (Windows) / `Cmd+Shift+O` (Mac)

### Using the Window

1. **Tabs**:
   - **All Scenes**: Shows every `.unity` file in your project
   - **Build Scenes**: Shows only scenes added to Build Settings
   - **Favorites**: Your starred scenes
   - **Recent**: Recently opened scenes

2. **Search**: Type in the search field to filter scenes by name or path

3. **Scene Entry**:
   - Click the **star (☆/★)** to add/remove from favorites
   - Click the **scene name** to load it
   - Click the **menu (⋮)** for additional options

4. **Context Menu Options**:
   - Open Scene
   - Open Additive (load alongside current scene)
   - Add to/Remove from Favorites
   - Add to/Remove from Build Settings
   - Ping in Project (highlight in Project window)
   - Show in Explorer
   - Copy Path

### Quick Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `Ctrl+Shift+O` | Open Scene Switcher window |
| `Ctrl+1` to `Ctrl+9` | Load build scene by index |
| `Ctrl+Alt+S` | Save all open scenes |
| `Ctrl+Alt+R` | Reload current scene |

### Scene View Overlay (Unity 2021.2+)

In Unity 2021.2 and later, you'll see a "Scene Switcher" overlay in the Scene View:

1. If not visible, click the **Overlays** menu (hamburger icon) in Scene View
2. Enable "Scene Switcher"
3. Click the dropdown to switch scenes directly from Scene View

## Loading Scenes from Game Scripts

```csharp
using SceneSwitcher;

SceneLoader.Load(SceneNames.MainMenu);
SceneLoader.LoadAsync(SceneNames.Level_1, onProgress: p => bar.value = p, onComplete: () => Debug.Log("Ready"));
SceneLoader.LoadAdditive(SceneNames.HUD);
SceneLoader.Unload(SceneNames.HUD);
SceneLoader.Reload();
SceneLoader.LoadNext();      // Build Settings order
SceneLoader.LoadPrevious();
```

`onComplete` runs after the new scene activates. Objects from the old scene are destroyed by then, unless they use `DontDestroyOnLoad`.

### SceneNames

`Assets/SceneSwitcher/SceneNames.cs` is generated automatically from the enabled scenes in Build Settings, and updated when you add, remove, move or rename a scene. Commit it to version control: it also stores the old names of renamed scenes.

- **Names**: characters that C# does not allow become `_`, so `Level 1` is `SceneNames.Level_1`. Scenes with the same name get their folder as a prefix, such as `World1_Main` and `World2_Main`.
- **Renaming**: rename the scene inside Unity. The old constant stays as an `[Obsolete]` alias, so your code still works and the compiler shows a warning with the new name. Delete the alias line once nothing uses it.
- **Assembly definitions**: if your scripts use their own asmdef, add a reference to `com.widwickyy.sceneswitcher.runtime`, and move `SceneNames.cs` into that asmdef's folder. It keeps updating there.

## Editor API

You can also use the Scene Switcher from editor scripts:

```csharp
using SceneSwitcher.Editor;

// Load a scene by path
SceneSwitcherToolbar.LoadScene("Assets/Scenes/MainMenu.unity");

// Get all scene paths
string[] allScenes = SceneSwitcherToolbar.GetAllScenePaths();

// Get all scene display names
string[] sceneNames = SceneSwitcherToolbar.GetAllSceneNames();

// Draw the dropdown in your custom editor window
SceneSwitcherToolbar.DrawSceneDropdown(200f);

// Draw compact dropdown with refresh button
SceneSwitcherToolbar.DrawSceneDropdownCompact();
```

## Settings (Optional)

Create a settings asset for team-shared configuration:

1. Right-click in Project window
2. Select `Create > Scene Switcher > Settings`
3. Configure options like auto-save, max recent scenes, quick access scenes, etc.

## Compatibility

- **Unity Version**: 2022.3 LTS and later
- **Platforms**: All platforms. Only `SceneLoader` and `SceneNames` are included in builds
- **Render Pipelines**: Works with Built-in, URP, and HDRP

## Troubleshooting

### Scenes not appearing in the list
- Click the **Refresh** button in the toolbar
- Ensure your scenes have the `.unity` extension
- Check that scenes are inside the `Assets` folder

### Keyboard shortcuts not working
- Check for conflicts with other packages or tools
- Shortcuts may differ on Mac (use `Cmd` instead of `Ctrl`)

### Overlay not showing (Unity 2021.2+)
- Open Scene View
- Click the Overlays menu (hamburger icon in top-left)
- Enable "Scene Switcher"

## License

MIT License - Feel free to use in personal and commercial projects.

This package is not sponsored by or affiliated with Unity Technologies or its affiliates. Unity is a trademark or registered trademark of Unity Technologies or its affiliates in the U.S. and elsewhere.

## Contributing

Contributions welcome! Feel free to submit issues and pull requests.
