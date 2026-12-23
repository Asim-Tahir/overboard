# Changelog

## [Unreleased]

## [0.1.0] - 2026-12-23

### Porthole Release

This release establishes the first playable version of Overboard, a 3D skateboarding race game built with Unity 6.

#### Highlights

- Added a complete main menu with Play, How to Play, Credits, Settings, and Quit actions.
- Added character and skateboard selection with rotating 3D previews, names, and stat bars.
- Added physics-based skateboarding with push, brake, leaning, ollie, and respawn.
- Added rival skaters that race the oval track using NavMesh pathfinding.
- Added a three-lap race with start lights, a 3-2-1-GO countdown, checkpoints, and realtime rankings.
- Added a UI Toolkit interface with reusable screens, shared design tokens, and custom cursors.
- Added music and SFX audio management through Unity Audio Mixer.
- Added saved audio settings, player name, and selections using `PlayerPrefs`.

#### Gameplay

- Implemented 3D skateboarding with WASD and arrow-key controls for pushing, braking, and leaning.
- Added truck-based steering with steering assist for smoother turns.
- Added animation-driven push and jump for the skater.
- Added an ollie on Space and a respawn on R.
- Added three-lap races on the oval track with multiple infield routes and checkpoints.
- Added rival skaters with NavMesh pathfinding, unique names, and a starting grid.
- Added 105 rival character and skateboard pairs.
- Added speed and handling stats that drive board physics and rival pace.
- Disabled player input until the start light turns green.

#### Menus and UI

- Added character selection followed by skateboard selection in a single selection scene.
- Added a player name input with validation and localized error messages.
- Added a settings panel with music and SFX volume sliders, mute buttons, and a language dropdown.
- Added English and Turkish localization with Smart String formatting.
- Added a HUD with realtime race stats and a ranking panel for the player and rivals.
- Added a loading screen between scene transitions.
- Added keyboard and gamepad UI navigation with custom arrow and pointer cursors.
- Added a credits panel with external link icons.

#### Audio

- Added background music and SFX audio files.
- Added separate, persistent music and SFX volume controls with mute.
- Added UI hover, click, pop, close, and error sound effects.
- Added race start beeps and the 321-GO sound effect.
- Added scene-based music playback with crossfades.

#### Persistence

- Added persistent audio volume and mute settings.
- Added persistent player display name.
- Added persistent character and skateboard selections.

#### Performance

- Added LODs and distance, camera/layer, and small-object culling.
- Replaced baked occlusion culling with GPU occlusion culling.
- Profiled the game and removed the detected bottlenecks.

**Full Changelog**: https://github.com/Asim-Tahir/overboard/commits/v0.1.0
