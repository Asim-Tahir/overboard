<p align="center">
  <img width="384" height="128" alt="Overboard Logo" src="https://github.com/user-attachments/assets/7efb8637-e350-4ecb-9227-e87f86e9fa8d" />
</p>

Overboard is a simple 3D skateboarding game where you pick a rider and skateboard and ride around.

## Screen Recording 

> [!TIP]
> For the best experience, turn on the audio.

https://github.com/user-attachments/assets/90184c8a-a7b8-4ef9-b61f-ea4edae59fbc

## Screenshots

<table>
  <tr>
    <td>
      <figure>
        <img width="1600" alt="Main menu" src="https://github.com/user-attachments/assets/33a1ad39-5d3b-46ed-9ae4-85f1afe7d0a1" />
        <figcaption align="center">Main menu</figcaption>
      </figure>
    </td>
    <td>
      <figure>
        <img width="1600" alt="How to play sub-menu" src="https://github.com/user-attachments/assets/7bfcf960-18f1-4243-ba01-20b9dd784033" />
        <figcaption align="center">How to play sub-menu</figcaption>
      </figure>
    </td>
  </tr>
  <tr>
    <td>
      <figure>
        <img width="1600" alt="Settings menu for music and SFX volume levels" src="https://github.com/user-attachments/assets/f1f991fb-e37e-4ac6-90cd-fbe35bf187ca" />
        <figcaption align="center">Settings menu for adjusting music and SFX volume levels</figcaption>
      </figure>
    </td>
    <td>
      <figure>
        <img width="1600" alt="Loading screen when transitioning between scenes" src="https://github.com/user-attachments/assets/a5b4d0fd-edab-429d-bd54-d7d7e96ac45e" />
        <figcaption align="center">Loading screen when transitioning between scenes</figcaption>
      </figure>
    </td>
  </tr>
  <tr>
    <td>
      <figure>
        <img width="1600" alt="Character selection" src="https://github.com/user-attachments/assets/f3dd9a15-7929-4152-a072-23c0570989da" />
        <figcaption align="center">Character selection</figcaption>
      </figure>
    </td>
    <td>
      <figure>
        <img width="1600" alt="Skateboard selection" src="https://github.com/user-attachments/assets/b96b079f-44d2-4594-929c-143278a7a136" />
        <figcaption align="center">Skateboard selection</figcaption>
      </figure>
    </td>
  </tr>
  <tr>
    <td>
      <figure>
        <img width="1600" alt="Race countdown" src="https://github.com/user-attachments/assets/e78c3bb6-f3c6-4130-a0b8-34330e91054d" />
        <figcaption align="center">Race countdown</figcaption>
      </figure>
    </td>
    <td>
      <figure>
        <img width="1600" alt="Start race when start light turn into green" src="https://github.com/user-attachments/assets/3e20951e-1482-43b3-84e9-a0a51d4295dd" />
        <figcaption align="center">Start race when start light turn into green</figcaption>
      </figure>
    </td>
  </tr>
</table>

## Features

- UI Toolkit interface for every screen: main menu, character/skateboard selection, and the race countdown HUD
- Character and skateboard selection with rotating 3D previews, names, and speed/handling stat bars
- Custom arrow and pointer cursors shared across all UI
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
4. Open `Assets/Scenes/MainMenuScene.unity` (the starting scene) and press **Play** — or `Assets/Scenes/SelectionScene.unity` to pick a rider and board first, or `Assets/Scenes/GameScene.unity` to play directly (the game scene falls back to a default skateboard when none was selected).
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
├── Scenes/                Main menu, selection and game scenes
├── Scripts/               C# gameplay scripts (player, skateboard selection and control)
├── UI/                    UI Toolkit controllers, UXML/USS, shared variables and cursors
├── Settings/              URP assets, renderers, and volume profiles
├── TextMesh Pro/          TextMesh Pro resources
└── Textures/              Texture images
```

## UI

All UI is UI Toolkit (UXML + USS) rendered through a `PanelRenderer`:

```text
Assets/UI/
├── Common/                Shared Variables.uss design tokens and cursor textures
├── MainMenu/              MainMenu.uxml/.uss, MainMenuUIController, PanelSettings
├── Selection/             Selection.uxml/.uss, SelectionUIController
└── Countdown/             Countdown.uxml/.uss, CountdownUIController
```

- Each screen's UI logic lives in its controller under `Assets/UI/`; gameplay scripts only handle state, input and previews.
- `Assets/UI/Common/Variables.uss` holds every color, spacing, font size and cursor used by the UI.
- `Assets/UI/MainMenu/MainMenuPanelSettings.asset` is the shared PanelSettings for all screens.

## Scenes

The build scenes are configured in `ProjectSettings/EditorBuildSettings.asset`:

1. `Assets/Scenes/MainMenuScene.unity` — main menu: Play to selection, How to Play, Quit
2. `Assets/Scenes/SelectionScene.unity` — choose a rider, then a skateboard, then start the game
3. `Assets/Scenes/GameScene.unity` — race gameplay with the countdown HUD

## Credit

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
- [Mouse cursor](https://commons.wikimedia.org/wiki/File:Mouse-cursor-hand-pointer.svg) by [Lordalpha1](https://commons.wikimedia.org/wiki/User:Lordalpha1)
- [Controller and keyboard prompts](https://thoseawesomeguys.com/prompts/) by Nicolae (XELU) Berbece and Updated by Paul Paun (2021)
- [Choosen One Music](https://pixabay.com/music/funk-chosen-one-178816/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=178816) by [OctoSound](https://pixabay.com/users/octosound-39205072/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=178816)
- [Extreme Racing Music](https://pixabay.com/music/rock-extreme-racing-636589/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=636589) by [StudioKolomna](https://pixabay.com/users/studiokolomna-2073170/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=636589)
- [Race Start Beeps Sound Effect](https://pixabay.com/sound-effects/film-special-effects-race-start-beeps-125125/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=125125) by [transcendedlifting](https://pixabay.com/users/transcendedlifting-30596364/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=125125)
- [321 GO Sound Effect](https://pixabay.com/sound-effects/people-321-go-sfx-mrstokes302-588516/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=588516) by [Neo Theone](https://pixabay.com/users/mrstokes302-48032194/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=588516)
- [biskit Settings Icon](https://github.com/alekseevnn/biskit-icons/blob/main/icons/settings.svg) by [Nikita Alekseiev](https://github.com/alekseevnn)
- [biskit Pause Icon](https://github.com/alekseevnn/biskit-icons/blob/main/icons/pause.svg) by [Nikita Alekseiev](https://github.com/alekseevnn)
- [biskit Volume High Icon](https://github.com/alekseevnn/biskit-icons/blob/main/icons/volume-high.svg) by [Nikita Alekseiev](https://github.com/alekseevnn)
- [biskit Volume Low Icon](https://github.com/alekseevnn/biskit-icons/blob/main/icons/volume-low.svg) by [Nikita Alekseiev](https://github.com/alekseevnn)
- [biskit Volume Mute Icon](https://github.com/alekseevnn/biskit-icons/blob/main/icons/volume-mute.svg) by [Nikita Alekseiev](https://github.com/alekseevnn)
- [biskit Volume Off Icon](https://github.com/alekseevnn/biskit-icons/blob/main/icons/volume-off.svg) by [Nikita Alekseiev](https://github.com/alekseevnn)
- [coolicons External Link Icon](https://github.com/krystonschwarze/coolicons/blob/main/icons/svg/fill/round/external-link.svg) by [Kryston Schwarze](https://github.com/krystonschwarze)
- [UI Close Sound Effect](https://pixabay.com/sound-effects/technology-ui-close-sfx-513359/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=513359) by [LitUpSubway](https://pixabay.com/users/litupsubway-55283183/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=513359)
- [UI Pop Sound Effect](https://pixabay.com/sound-effects/film-special-effects-ui-pop-sound-316482/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=316482) by Unknown
- [UI Error Sound Effect](https://pixabay.com/sound-effects/film-special-effects-ui-error-pop-515668/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=515668) by [SoundShelfStudio](https://pixabay.com/users/soundshelfstudio-46480698/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=515668)
- [UI Hover Sound Effect](https://pixabay.com/sound-effects/film-special-effects-ui-sounds-pack-5-19-359747/) by Unknown
- [UI Click Sound Effect](https://pixabay.com/sound-effects/film-special-effects-ui-sounds-pack-4-2-359741/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=359741) by Unknown
