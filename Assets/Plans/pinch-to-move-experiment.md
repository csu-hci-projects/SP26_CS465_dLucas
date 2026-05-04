# Project Overview
- Game Title: Viltrum Experiment / Aerial Navigation
- High-Level Concept: High-speed VR flight racing in real-world geospatial environments.
- Players: Single player VR.
- Target Platform: Standalone VR (PC/Quest).
- Screen Orientation: VR.
- Render Pipeline: Built-in.

# Game Mechanics
## Core Gameplay Loop
- Players fly through a series of rings (checkpoints) in a geospatial environment (Google 3D Tiles).
- Speed is controlled via gestures.
- Progress is tracked by the Gauntlet system.

## Controls and Input Methods
- **New Control Scheme**: Pinch-to-move.
- Players initiate flight by pinching their fingers (hand tracking).
- Successive pinches (strokes) build momentum (chain multiplier).
- Deceleration occurs naturally when not pinching.

# UI
- **GauntletHUD**: Displays current race time, path name, and progress (rings cleared).

# Key Asset & Context
- **Assets/Scenes/Viltrum Experiment.unity**: Source scene with the environment and racing logic.
- **Assets/Scenes/PinchToMove.unity**: Reference scene for the pinch locomotion.
- **PinchToMoveController.cs**: The script that handles pinch-based locomotion.
- **PinchDetector.cs**: Detects the pinch gesture.

# Implementation Steps
1. **Duplicate Scene**: 
   - Create a copy of `Assets/Scenes/Viltrum Experiment.unity` and name it `Assets/Scenes/PinchToMove Experiment.unity`.
2. **Remove Old Locomotion**:
   - Open `PinchToMove Experiment.unity`.
   - Locate the `Locomotion` GameObject (under `CesiumGeoreference/XR Origin (VR)`).
   - Remove the `ViltrumiteController` and `FistDetector` components.
3. **Setup Pinch Locomotion**:
   - Add the `PinchDetector` component to the `Locomotion` GameObject.
   - Add the `PinchToMoveController` component to the `Locomotion` GameObject.
4. **Configure Components**:
   - In `PinchToMoveController`:
     - Assign `PinchDetector` (self).
     - Assign `XR Origin` (parent `XR Origin (VR)` object).
     - Assign `Head Transform` (child `Main Camera` object).
     - Set `Terrain Layer` to `Everything` (-1).
     - Set `Terrain Floor Offset` to `2`.
5. **Final Scene Polish**:
   - Save the scene and ensure no broken references in `GauntletManager`.

# Verification & Testing
1. **Locomotion Check**: Start the scene and perform pinch gestures to ensure the player moves and builds momentum.
2. **Racing Check**: Fly through the first ring and verify the `GauntletHUD` updates correctly.
3. **Safety Check**: Ensure the player does not clip through the terrain (enforced by `terrainFloorOffset`).
