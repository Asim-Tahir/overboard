<p align="center">
  <img width="384" height="128" alt="Overboard Logo" src="https://github.com/user-attachments/assets/7efb8637-e350-4ecb-9227-e87f86e9fa8d" />
</p>

Overboard is a simple 3D skateboarding game where you pick a skateboard, ride around, and explore skate parks.

## Features

- Skateboard selection scene with a rotating 3D preview, name, and speed/handling stats
- Physics-based skateboarding: push, brake, lean with truck steering, ollie, and respawn
- Third-person skater driven by Animator (idle, push, jump) and attached to the deck
- Cinemachine orbital follow camera with mouse look
- ScriptableObject-based skateboard definitions with per-skateboard material customization
- Keyboard and mouse input via the Unity Input System
- URP 3D rendering (PC and Mobile pipeline assets)

## Requirements

- Unity **6000.6.12f1** (Unity 6)
- A desktop build target supported by Unity

The Unity project is configured for 3D URP and uses the Unity Input System, Cinemachine, and URP packages.

## Getting Started

1. Clone the repository:

   ```bash
   git clone https://github.com/Asim-Tahir/overboard.git
   cd overboard
   ```

2. Open the repository folder in Unity Hub.
3. Select **Unity 6000.6.12f1**.
4. Open `Assets/Scenes/SelectionScene.unity` (the starting scene), or `Assets/Scenes/GameScene.unity` to play directly — the game scene falls back to a default skateboard when none was selected.
5. Press **Play** in the Unity Editor.

## Controls

### Skating

| Action            | Control                |
| ----------------- | ---------------------- |
| Push / accelerate | `W` or `↑`             |
| Brake             | `S` or `↓`             |
| Lean / steer      | `A` / `D` or `←` / `→` |
| Jump / Ollie      | `Space`                |
| Respawn           | `R`                    |
| Look around       | Mouse                  |

### Menus

| Action   | Control                      |
| -------- | ---------------------------- |
| Navigate | `W`, `A`, `S`, `D` or arrows |
| Confirm  | `Enter`                      |
| Cancel   | `Escape`                     |

## Project Structure

```text
Assets/
├── Animations/            Player and skateboard animation clips and controllers
├── Fonts/                 Custom fonts
├── GameData/              Scriptable object definitions (skateboard items, stats, materials)
├── InputSystem_Actions.*  Project-wide input actions
├── Materials/             Material assets
├── Meshes/                Player, skateboard, and realistic skateboard meshes
├── Prefabs/               Player and skateboard (preview and playable) prefabs
├── Scenes/                Selection and game scenes
├── Scripts/               C# gameplay scripts (player, skateboard selection and control)
├── Settings/              URP assets, renderers, and volume profiles
├── TextMesh Pro/          TextMesh Pro resources
└── Textures/              Texture images
```

## Scenes

The build scenes are configured in `ProjectSettings/EditorBuildSettings.asset`:

1. `Assets/Scenes/SelectionScene.unity` — choose a skateboard, then start the game
2. `Assets/Scenes/GameScene.unity` — gameplay

## Credit

- [Skateboard Animated (Cartoonic)](https://assetstore.unity.com/packages/3d/vehicles/skateboard-animated-cartoonic-225277) by [SR Studios Kerala](https://assetstore.unity.com/publishers/43141)
- [Lostar](https://www.dafont.com/lostar.font) by [Riyadh Rahman](https://www.dafont.com/riyadh-rahman.d7688)
- [Realistic Skateboard](https://www.cgtrader.com/free-3d-models/sports/equipment/realistic-skateboard-high-poly-3d-model-with-4k-textures?utm_source=credit_item_page) by [MatiDe](https://www.cgtrader.com/designers/matide?utm_source=credit&utm_source=credit_item_page)
- [Bryce Character Mesh](https://www.mixamo.com/#/?page=1&query=Bryce&type=Character) by [Mixamo](https://www.mixamo.com)
- [Skateboarding Kick Push Animation](https://www.mixamo.com/#/?page=1&query=Skateboard+Kick+Push&type=Motion%2CMotionPack) by [Mixamo](https://www.mixamo.com)
- [Skateboarding Idle Animation](https://www.mixamo.com/#/?page=1&query=Skateboarding+Idle&type=Motion%2CMotionPack) by [Mixamo](https://www.mixamo.com)
- [Jumping Animation](https://www.mixamo.com/#/?page=1&query=%22Jumping+from+Action+Idle%22&type=Motion%2CMotionPack) by [Mixamo](https://www.mixamo.com)
- [Spotlight and structure](https://assetstore.unity.com/packages/3d/props/interior/spotlight-and-structure-141453) by [SpaceZeta](https://assetstore.unity.com/publishers/41600)
- [Aston martin car in a show room](https://www.cgtrader.com/free-3d-models/car/luxury-car/aston-martin-car-in-a-show-room?utm_source=credit_item_page) by [tasnimfth72](https://www.cgtrader.com/designers/tasnimfth72?utm_source=credit&utm_source=credit_item_page)
- [Naughty Attributes](https://github.com/dbrizov/NaughtyAttributes) by [dbrizov](https://github.com/dbrizov)
- [Remy Character Mesh](https://www.mixamo.com/#/?page=1&query=Remy&type=Character) by [Mixamo](https://www.mixamo.com)
- [Megan Character Mesh](https://www.mixamo.com/#/?page=1&query=Megan&type=Character) by [Mixamo](https://www.mixamo.com)
- [James Character Mesh](https://www.mixamo.com/#/?page=1&query=James&type=Character) by [Mixamo](https://www.mixamo.com)
- [Adam Character Mesh](https://www.mixamo.com/#/?page=1&query=Adam&type=Character) by [Mixamo](https://www.mixamo.com)
- [Sophie Character Mesh](https://www.mixamo.com/#/?page=1&query=Sophie&type=Character) by [Mixamo](https://www.mixamo.com)
- [LT Glockenspiel Font](https://www.dafont.com/lt-glockenspiel.font) by [Daniel Lyons](https://www.dafont.com/profile.php?user=785516)
- [Jody Character Mesh](https://www.mixamo.com/#/?page=1&query=Jody&type=Character) by [Mixamo](https://www.mixamo.com)
- [Cartoon Race Track - Oval](https://assetstore.unity.com/packages/3d/environments/roadways/cartoon-race-track-oval-175061) by [RCC Design](https://assetstore.unity.com/publishers/22495)
