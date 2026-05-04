# Project Overview
- Game Title: Viltrum Experiment
- High-Level Concept: VR Flight locomotion using hand gestures (fists/pinches) over photorealistic terrain.
- Players: Single player (VR).
- Inspiration / Reference Games: Invincible (Viltrumites), VR flight simulators.
- Tone / Art Direction: Realistic (using Google Photorealistic 3D Tiles).
- Target Platform: Standalone Windows (VR).
- Screen Orientation / Resolution: VR.
- Render Pipeline: Built-in.

# Game Mechanics
## Core Gameplay Loop
The player explores a 3D environment using specialized locomotion gestures:
- **Viltrumite Flight**: Fists for acceleration and direction.
- **Pinch-to-Move**: Pinching and "stroking" the air for movement.
The player must navigate safely around terrain.

## Controls and Input Methods
- **XR Hands**: Used for gesture detection (Fists and Pinches).
- **Collision Safety**: Locomotion should stop if the player's head (camera) hits the terrain to prevent motion sickness and simulate physical interaction.

# UI
- No new UI elements are requested. Debug logs will be used to signal collision events.

# Key Asset & Context
- `ViltrumiteController.cs`: Main flight script. Needs a `StopMovement` method.
- `PinchToMoveController.cs`: Alternative locomotion script. Needs a `StopMovement` method.
- `TerrainCollisionGuard.cs`: **(New Script)** Detects collision between the Main Camera and terrain tiles.
- `Main Camera`: Needs a `Rigidbody` (Kinematic) and `SphereCollider` (Trigger) to detect collisions with static terrain.

# Implementation Steps
## 1. Prepare Locomotion Controllers
Add a public method to reset velocity and implement a brief "stun" period to ensure the stop is felt.
- **Files**: `Assets/Scripts/Navigation/ViltrumiteController.cs`, `Assets/Scripts/Navigation/PinchToMoveLocomotion.cs`
- **Changes**: 
    - Add a private `_stopCooldown` timer.
    - Add a public `StopMovement(float duration)` method.
    - Update `Update()` to skip movement processing if `_stopCooldown > 0`.
    - Set `_currentVelocity = Vector3.zero` in `StopMovement`.

## 2. Implement Terrain Collision Guard
Create a new script to handle the detection logic.
- **Files**: `Assets/Scripts/Navigation/TerrainCollisionGuard.cs`
- **Logic**:
    - Serialized fields for `stopDuration` and `terrainLayer`.
    - `OnTriggerEnter(Collider other)`:
        - Check if `other` matches the `terrainLayer` or has a `Cesium3DTileset` in parent.
        - Find all `ViltrumiteController` and `PinchToMoveController` in the scene.
        - Call `StopMovement(stopDuration)` on each.
        - Log the collision for debugging.

## 3. Scene Setup
Configure the "Viltrum Experiment" scene components.
- **GameObject**: `Main Camera`
- **Changes**:
    - Add `Rigidbody`: `Is Kinematic = true`, `Use Gravity = false`.
    - Ensure `SphereCollider` has `Is Trigger = true`.
    - Attach `TerrainCollisionGuard` and configure the `Terrain Layer` (likely `Default`).

# Verification & Testing
1. **Manual Test**: Fly the player into a terrain building or mountain.
2. **Success Criteria**:
    - Movement ceases immediately upon contact.
    - The player cannot accelerate for the duration of the cooldown (e.g., 1.5s).
    - Velocity is reset (no "coasting" into the terrain).
3. **Edge Case**: Ensure the "Terrain Safety" (floor enforcement) still works alongside the collision stop.
