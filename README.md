# Beasts Combat

Beasts Combat is a junior educational project for becoming familiar with programming fundamentals and object-oriented programming (OOP), built as a Unity prototype for turn-based battles between teams of beasts. Battles are presented in a 3D scene, with actions selected through the on-screen UI.

## Requirements

- Unity 6.1.10f1

## Run the project

1. Open this repository as a Unity project.
2. Open `Assets/Scenes/BattleScene.unity`.
3. Enter Play mode.

The scene starts a battle between generated teams. Select a move using the battle UI; the opposing beast chooses its move automatically.

## Project structure

- `Assets/_Scripts/Battle/` — battle flow, combatants, enemy behavior, and battle UI.
- `Assets/_Scripts/Beasts/` — beast data and runtime stats.
- `Assets/_Scripts/Moves/` — move data, databases, and move effects.
- `Assets/Prefabs/Databases/` — ScriptableObject databases and sample beast/move assets.
- `Assets/Scenes/BattleScene.unity` — playable battle scene.

Beast and move definitions are data-driven with Unity ScriptableObjects. The current sample content includes physical and magical attacks, status effects, and stat-changing effects.

## Prototype status

This is an early prototype rather than a complete game. Player beast selection when a beast faints is not implemented yet, and kingdom effectiveness/resistance checks are placeholders, so the battle currently has no type-matchup bonuses.
