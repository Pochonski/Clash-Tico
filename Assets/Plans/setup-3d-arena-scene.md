# Project Overview
- Game Title: Clash Tico
- High-Level Concept: A Clash Royale style lane battler game using 3D models on a 2D grid logic.
- Players: Single player vs AI.
- Inspiration / Reference Games: Clash Royale.
- Tone / Art Direction: Cartoonish / Stylized 3D.
- Target Platform: PC (StandaloneWindows64).
- Screen Orientation / Resolution: Landscape/Portrait.
- Render Pipeline: Built-in Render Pipeline.

# Game Mechanics
## Core Gameplay Loop
Players deploy mythological/legendary units onto a grid-based arena using Elixir. Units pathfind toward enemy towers and attack them. Enemy units spawn from the opponent's side. The match ends when a King's tower (Volcano) is destroyed.
## Controls and Input Methods
Event-driven card deployment using the New Input System, clicking or dragging cards and clicking on valid arena tiles.

# UI
HUD displaying the player's cards, Elixir bar, health bars over towers and units.

# Key Asset & Context
- **Scene File:** `Assets/Arena.unity`
- **Editor Tool:** `Assets/Scripts/Editor/MeshToPrefabBuilder.cs`
- **Presentation Component:** `Assets/Scripts/Presentation/Arena/ArenaController.cs`

# Implementation Steps

## Step 1: Clean Up Temporary Test Objects in Scene
- **Description**: Locate and destroy any temporary/debug objects left over in the hierarchy from spawning tests (e.g., `TEST_Arena_3D`, `TEST_PrincessTower_Green`, or standalone manually placed objects) to avoid duplication.
- **Assigned role**: developer
- **Dependencies**: None
- **Parallelizable**: No

## Step 2: Assign 3D Prefabs to ArenaController
- **Description**: Wire the reconstructed 3D prefabs (`Arena_3D.prefab`, `Volcano_Green.prefab`, `Volcano_Red.prefab`, `PrincessTower_Green.prefab`, `PrincessTower_Red.prefab`) into the serialized fields of the `ArenaController` component in the `Arena` scene. We will do this by calling the editor utility menu action programmatically: `ClashTico.Editor.MeshToPrefabBuilder.AssignToScene()`.
- **Assigned role**: developer
- **Dependencies**: Step 1
- **Parallelizable**: No

## Step 3: Save scene changes
- **Description**: Ensure the modified scene `Assets/Arena.unity` is saved to disk so that assignments persist.
- **Assigned role**: developer
- **Dependencies**: Step 2
- **Parallelizable**: No

# Verification & Testing
- **Read-Only Verification**: Execute a read-only C# script to verify that `ArenaController` serialized fields are properly set to the respective asset paths.
- **Play Mode Check**: Inform the user to enter **Play Mode** in Unity to observe the dynamic 3D spawning of the arena floor, volcanos, and princess towers, replacing any old 2D representations.
