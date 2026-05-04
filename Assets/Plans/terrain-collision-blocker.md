# Project Overview
- Game Title: Viltrum Experiment
- High-Level Concept: VR Flight locomotion over photorealistic 3D tiles.
- Players: Single player (VR).
- Target Platform: Standalone Windows (VR).
- Render Pipeline: Built-in.

# Game Mechanics
## Core Gameplay Loop
The player explores a 3D environment using gesture-based flight.
Collision with the environment should be a "hard stop" to prevent clipping and maintain immersion.

## Controls and Input Methods
- **Locomotion**: Existing `ViltrumiteController` and `PinchToMoveController` scripts handle movement by directly updating the `XR Origin` position.
- **Collision Safety**: A new standalone system will prevent the player from entering terrain and only allow movement that leads away from it.

# Key Asset & Context
- `TerrainCollisionBlocker.cs`: **(New Script)** A standalone component that monitors the player's position and reverts movement if a collision with terrain is detected.
- `XR Origin (VR)`: The root object of the player rig.
- `Main Camera`: The head of the player, used for collision detection.
- `Google Photorealistic 3D Tiles`: The terrain objects (Cesium 3D Tileset).

# Implementation Steps
## 1. Create Terrain Collision Blocker
Implement a script that acts as a movement constraint. It will work by validating the player's position after locomotion scripts have run and reverting any movement that results in a collision.
- **File**: `Assets/Scripts/Navigation/TerrainCollisionBlocker.cs`
- **Logic**:
    - Serialized fields: `xrOrigin` (Transform), `mainCamera` (Transform), `collisionRadius` (float), `terrainLayer` (LayerMask).
    - `Update()`: Store the current `xrOrigin.position` as `_lastValidPosition` **before** locomotion scripts run.
    - `LateUpdate()`: 
        - Check if the `mainCamera` position overlaps with any collider on the `terrainLayer` using `Physics.CheckSphere`.
        - If a collision is detected: Revert `xrOrigin.position` to `_lastValidPosition`.
        - If no collision: Update `_lastValidPosition` for the next frame.
    - This approach requires **zero modifications** to existing locomotion scripts and automatically handles the "move away to resume" requirement, as the position will only be accepted once it is no longer colliding.

## 2. Scene Setup
- **GameObject**: `XR Origin (VR)`
- **Action**: 
    - Attach the `TerrainCollisionBlocker` script.
    - Assign the `XR Origin` and `Main Camera` references.
    - Set `collisionRadius` to `0.5` (matching the camera's current collider) or slightly smaller for better feel.
    - Set `terrainLayer` to `Default` (or the specific layer used by the tiles).
- **Physics**: Ensure the Cesium Tileset has "Create Physics Mesh" enabled (usually default for Cesium tiles in this project).

# Verification & Testing
1. **Wall Collision**: Fly directly into a vertical building.
2. **Success Criteria**:
    - The player stops at the surface and cannot penetrate the wall.
    - "Dragging" along the wall is prevented if the sphere still overlaps.
    - Movement is only possible when pointing the hands away from the wall.
3. **Ground Collision**: Fly into the ground.
4. **Success Criteria**:
    - The player stops at the surface.
    - Movement resumes once the player points their flight gesture upwards.
