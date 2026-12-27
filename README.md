# Space Shooter — Thunder Air Strike

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Space-Shooter/)**

A vertical-scrolling shoot-'em-up built in Unity. Pilot your fighter through waves of enemy aircraft, dodge bullet patterns, upgrade your guns and take down multi-stage bosses.

## Gameplay / Features

- Dozens of enemy types with distinct fly styles, bullet patterns and patrol paths
- Five boss encounters with dedicated boss guns and health systems
- Player weapons including bullets, laser beam and shield, with item upgrades and a buy-item shop
- Mission/level system with level select, level points and map controller
- Object pooling for bullets and enemies, camera shake and scrolling backgrounds
- High-score and save/load systems, weekly rewards and GDPR consent handling
- Sound controller with music and effects

## Tech Stack

- Unity 2021.3.12f1
- C#
- TextMesh Pro, Unity UI (uGUI), Timeline
- ProCamera2D, DOTween and Spine animation runtimes

## Project Structure

- `Assets/Scripts/` — enemies, bosses, bullets, player, missions, pooling and UI logic
- `Assets/ThunderAirStrike/Scenes/` — menu and GameScene scenes
- `Assets/Prefab/`, `Assets/Sprites/`, `Assets/Images/`, `Assets/Sounds/` — game content
- `Assets/Resources/` — runtime-loaded data, including ad settings
- `Packages/` and `ProjectSettings/` — Unity package and project configuration

## Getting Started

1. Open the project in Unity 2021.3.12f1 (or a compatible 2021.3 LTS version).
2. Open `Assets/ThunderAirStrike/Scenes/New Scene.unity`, the first scene in the build settings.
3. Press Play in the editor, or build for Android/iOS from Build Settings.

## Notes

- Ad unit IDs in this repository are placeholders — replace them with your own IDs before publishing.
