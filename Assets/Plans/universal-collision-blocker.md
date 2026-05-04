# Project Overview
- Game Title: Viltrum Experiment (and general project usage)
- High-Level Concept: Generic collision safety for locomotion systems.
- Players: Single player.
- Target Platform: Multi-platform.
- Render Pipeline: Pipeline independent.

# Game Mechanics
## Collision Safety
A universal movement constraint system that prevents a player's head/camera from entering terrain, regardless of the locomotion method being used. It allows movement only when the destination is valid (not colliding).

# Key Asset & Context
- `TerrainCollisionBlocker.cs`: **(New Script)** A highly portable, generic component.
- **Dependencies**: None. It does not reference any specific locomotion scripts or scene-specific objects.

# Implementation Steps
## 1. Create Universal Terrain Collision Blocker
Implement a script that uses a "revert-on-collision" pattern. This is compatible with any locomotion method (Viltrumite, Pinch-to-Move, Teleport, etc.) because it validates the final result of the movement transform.
- **File**: `Assets/Scripts/Navigation/TerrainCollisionBlocker.cs`
- **Design**:
    - Uses `Camera.main` and the attached `Transform` by default for zero-config setup.
    - `LateUpdate()` logic:
        - Check if the camera's current position is colliding with the terrain layer.
        - If colliding: Reset the parent's position to the last known safe position.
        - If safe: Store the current position as the new "last known safe position".
- **Portability**: The script will be placed in a general `Navigation` or `Safety` folder to be easily used across different scenes and locomotion setups.

## 2. Scene Setup
- **GameObject**: `XR Origin (VR)` (or any locomotion root).
- **Action**: 
    - Attach `TerrainCollisionBlocker`.
    - Configure the `terrainLayer` (e.g., `Default`).
    - Adjust `collisionRadius` to fit the desired "head" size.

# Verification & Testing
(Verification will be handled by the user)
