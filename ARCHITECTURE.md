# Architecture Documentation
**v1.2.0**

## Overview

This document delineates the architectural composition of the CS 465 Capstone project, encompassing the directory structure, data flow paradigm, technology stack, and scene hierarchies. The architecture prioritizes modularity: each locomotion method occupies an isolated development scene, and the two Experiment scenes layer the Gauntlet race system on top of those implementations without modifying the underlying locomotion scripts.

## Directory Structure

```
SP26_CS465_dLucas/
├── .gitignore
├── .vscode/
│   ├── extensions.json
│   ├── launch.json
│   └── settings.json
├── Assets/
│   ├── CesiumSettings/
│   │   └── Resources/
│   │       ├── CesiumIonServers/       # Cesium Ion server configuration assets
│   │       └── CesiumRuntimeSettings.asset  # Cesium runtime token/config
│   ├── InputSystem_Actions.inputactions  # Default Unity Input System action map
│   ├── RingMaterial.mat                  # Torus ring surface material (Gauntlet)
│   ├── Samples/
│   │   └── XR Hands/
│   │       └── 1.7.3/                  # XR Hands package sample assets (v1.7.3)
│   ├── Scenes/
│   │   ├── Viltrum.unity               # Viltrumite flight locomotion — development scene
│   │   ├── Viltrum Demo.unity          # Viltrumite flight locomotion — demo variant
│   │   ├── Viltrum Experiment.unity    # Viltrumite flight + Gauntlet race system
│   │   ├── PinchToMove.unity           # Stroke-based pinch locomotion — development scene
│   │   └── PinchToMove Experiment.unity  # Stroke-based pinch locomotion + Gauntlet race system
│   ├── Scripts/
│   │   ├── Comfort/
│   │   │   └── LocomotionComfortFilter.cs  # Speed-driven comfort vignette
│   │   ├── Gauntlet/
│   │   │   ├── Editor/
│   │   │   │   └── GauntletRingDistributor.cs  # Editor tool: distributes rings along CSU→CU path
│   │   │   ├── GauntletHUD.cs          # Camera-parented race HUD (timer, progress, results)
│   │   │   ├── GauntletManager.cs      # Wires GauntletPath events to GauntletHUD
│   │   │   ├── GauntletPath.cs         # Sequential ring-passing state machine and timing
│   │   │   ├── GauntletRing.cs         # Individual gate ring: passage detection and state machine
│   │   │   └── RingMeshBuilder.cs      # Procedural torus mesh utility
│   │   ├── Gesture/
│   │   │   ├── FistDetector.cs         # Hand tracking fist gesture recognition (Viltrum)
│   │   │   └── PinchDetector.cs        # Hand tracking pinch gesture recognition (PinchToMove)
│   │   └── Navigation/
│   │       ├── PinchToMoveLocomotion.cs  # Stroke-based pinch locomotion logic
│   │       ├── TileQualityController.cs  # Runtime Cesium tileset LOD management
│   │       └── ViltrumiteController.cs   # Viltrumite flight locomotion logic
│   ├── Shaders/
│   │   ├── ComfortVignette.shader      # Stereo-aware fullscreen vignette effect
│   │   └── ComfortVignetteMat.mat      # Material applied by LocomotionComfortFilter
│   ├── TextMesh Pro/                   # TextMeshPro package assets (Unity-managed)
│   ├── XR/
│   │   ├── Loaders/
│   │   │   └── OpenXRLoader.asset      # OpenXR loader configuration
│   │   ├── Settings/
│   │   │   ├── OpenXR Editor Settings.asset   # OpenXR editor-time settings
│   │   │   └── OpenXR Package Settings.asset  # OpenXR feature/extension settings
│   │   └── XRGeneralSettingsPerBuildTarget.asset  # XR build target config
│   └── XRI/
│       └── Settings/
│           ├── Resources/              # XRI runtime resources
│           └── XRInteractionEditorSettings.asset  # XR Interaction Toolkit editor config
├── Packages/
│   ├── manifest.json                   # Unity package dependencies
│   └── packages-lock.json              # Resolved package versions lockfile
├── ProjectSettings/
│   ├── EditorBuildSettings.asset       # Scene build list (all scenes registered)
│   ├── ProjectSettings.asset           # Core Unity project settings
│   ├── ProjectVersion.txt              # Unity version pin (6000.0.31f1)
│   └── [additional Unity config assets]
├── SP26_CS465_dLucas.slnx              # Visual Studio solution file (Unity-generated)
├── README.md
├── ARCHITECTURE.md
├── EVOLUTION.md
└── VISION.md
```

*Note: This manifest represents the principal files relevant to the capstone. The repository contains additional Unity-generated directories (Library, Logs, Temp) which are excluded from version control.*

## Technology Stack

| Layer | Technology | Purpose |
|-------|------------|---------|
| Game Engine | Unity 6 (v6000.0.31f1) | Core development platform and scene management |
| XR Framework | Unity XR Interaction Toolkit | Cross-platform XR input handling and interaction abstractions |
| Hand Tracking | XR Hands Subsystem (v1.7.3) | Skeletal hand tracking and gesture recognition |
| Geospatial Streaming | Cesium for Unity | 3D Tiles streaming, georeference management, and globe anchoring |
| Tile Source | Google Photorealistic 3D Tiles | Photogrammetric reconstruction of real-world environments |
| Rendering Platform | PC via Meta Horizon Link | PC-rendered VR with Quest 3 I/O; see README for setup |

## Data Flow Architecture

```
+-------------------------------------------------------------------------+
|                            Cesium Ion Cloud                             |
|                                                                         |
|    +---------------------------------------------------------------+    |
|    |       Google Photorealistic 3D Tiles (Asset 2275207)          |    |
|    +---------------------------------------------------------------+    |
|                                    |                                    |
+-------------------------------------------------------------------------+
                                     |
                                     |  HTTPS Tile Requests
                                     v
+-------------------------------------------------------------------------+
|                    PC (Unity Editor via Meta Horizon Link)              |
|                                                                         |
|    +---------------------------------------------------------------+    |
|    |                   Cesium3DTileset Components                  |    |
|    |                                                               |    |
|    |    * Tile selection based on screen-space error              |    |
|    |    * LOD management and frustum culling                      |    |
|    |    * Physics mesh generation for terrain collision           |    |
|    +---------------------------------------------------------------+    |
|                                    |                                    |
|                                    v                                    |
|    +---------------------------------------------------------------+    |
|    |                     CesiumGeoreference                        |    |
|    |                                                               |    |
|    |    * WGS84 coordinate system management                      |    |
|    |    * Origin placement (Fort Collins: 40.5764°N, 105.0841°W)  |    |
|    |    * ECEF to Unity coordinate transformations                |    |
|    +---------------------------------------------------------------+    |
|                                    |                                    |
|                                    v                                    |
|    +---------------------------------------------------------------+    |
|    |                       XR Origin (VR)                          |    |
|    |                                                               |    |
|    |    * CesiumGlobeAnchor for world-space positioning           |    |
|    |    * CesiumOriginShift for floating-origin precision         |    |
|    |    * Hand tracking prefabs (Left/Right)                      |    |
|    |    * Main Camera with TrackedPoseDriver                      |    |
|    +---------------------------------------------------------------+    |
|                                                                         |
+-------------------------------------------------------------------------+
                                     |
                                     |  Meta Horizon Link (USB-C)
                                     v
+-------------------------------------------------------------------------+
|                            Meta Quest 3                                 |
|                                                                         |
|    +---------------------------------------------------------------+    |
|    |                    I/O (Display + Hand Tracking)              |    |
|    |                                                               |    |
|    |    * Stereoscopic display of PC-rendered frames              |    |
|    |    * Head pose and hand joint tracking via XR Hands          |    |
|    |    * No local tile computation — all rendering on PC         |    |
|    +---------------------------------------------------------------+    |
|                                                                         |
+-------------------------------------------------------------------------+
```

## Scene Composition

All locomotion scenes share a common structural template: a `CesiumGeoreference` rooted at Fort Collins (40.5764°N, 105.0841°W, 1590m), a `Google Photorealistic 3D Tiles` tileset child, an `XR Origin (VR)` with hand tracking prefabs, and a `Directional Light`. Locomotion-specific scripts are attached to a `Locomotion` GameObject under `XR Origin (VR)`. Environmental settings (tileset parameters, lighting, camera configuration) are held consistent across all scenes to ensure observed differences in user experience are attributable to the locomotion method rather than environmental variables.

The scene family breaks down into two tiers. Development scenes (`Viltrum.unity`, `Viltrum Demo.unity`, `PinchToMove.unity`) contain only the locomotion implementation and the geospatial environment. Experiment scenes (`Viltrum Experiment.unity`, `PinchToMove Experiment.unity`) layer the Gauntlet race system on top of the corresponding locomotion scene and add `LocomotionComfortFilter` on the Main Camera.

---

### Viltrum Scenes

`Viltrum.unity` and `Viltrum Demo.unity` house the Viltrumite locomotion implementation. The Demo variant is a polished build of the same scene used for demonstration footage.

**Scene Hierarchy (Viltrum / Viltrum Demo):**

```
Viltrum
├── CesiumGeoreference
│   ├── Google Photorealistic 3D Tiles (Cesium3DTileset + TileQualityController)
│   └── XR Origin (VR)
│       ├── Camera Offset
│       │   ├── Main Camera
│       │   ├── Right Hand Tracking (Prefab)
│       │   └── Left Hand Tracking (Prefab)
│       └── Locomotion
│           ├── FistDetector (Script)
│           └── ViltrumiteController (Script)
└── Directional Light
```

**Locomotion System Architecture:**

| Component | Responsibilities |
|-----------|------------------|
| FistDetector | Monitors `XRHandSubsystem` for fist gestures by measuring fingertip-to-wrist proximity. Exposes `IsRightFist` and `IsLeftFist` boolean states. Visual feedback is provided via hand mesh color modulation. |
| ViltrumiteController | Consumes `FistDetector` state to drive locomotion. When a right-hand fist is detected, the user accelerates in the direction of the right wrist's forward vector. Arm extension (wrist-to-head distance) modulates target velocity up to a configurable speed cap via a quadratic ramp. Exponential smoothing (configurable τ) produces cinematic acceleration and deceleration curves. Terrain floor enforcement via downward raycasting prevents subterranean traversal. |

**Known Limitations:**

*Hand Shaking.* Both hands render with a rapid oscillation that blurs the mesh during normal use. The root cause was not isolated. Investigation focused on two hypotheses: (1) an update loop conflict between Unity's game loop and the XR tracking pose update, where `TrackedPoseDriver` update timing may be mismatched against the `XRHandSubsystem`'s pose write cycle; and (2) a conflict between the XR Hands subsystem joint pose updates and the `SkinnedMeshRenderer`'s `LateUpdate` skinning pass.

*Arm Extension Calibration.* The extension range (`minExtension` / `maxExtension`) used to modulate speed was not empirically calibrated to the developer's physical arm dimensions before the project concluded.

*Hover at Chest.* When the fist is held close to the chest (below `minExtension`), the controller returns early without actively zeroing velocity, resulting in a coast rather than a true hover. Active deceleration to zero in this state was not implemented.

**Tileset Configuration:**

| Parameter | Value | Rationale |
|-----------|-------|-----------|
| maximumScreenSpaceError | 4 | High-fidelity tile selection, viable on PC hardware |
| preloadAncestors | true | Ensures parent tiles are resident before children stream in |
| preloadSiblings | false | Disabled to prevent asymmetric LOD artifacts |
| maximumSimultaneousTileLoads | 48 | Elevated concurrent load count leveraging PC bandwidth |
| maximumCachedBytes | 16 GB | Large cache budget for PC memory |
| loadingDescendantLimit | 48 | Balanced descendant loading depth |
| enforceCulledScreenSpaceError | true | Maintains LOD precision on culled tiles |
| culledScreenSpaceError | 512 | Aggressive culling threshold for off-screen tiles |
| createPhysicsMeshes | false | Disabled to reduce CPU overhead at high tile counts |

**TileQualityController** is attached alongside `Cesium3DTileset` and applies `maximumScreenSpaceError` and `culledScreenSpaceError` in `Awake` to enforce a consistent LOD policy across all scenes.

---

### Viltrum Experiment Scene

`Viltrum Experiment.unity` extends the Viltrum scene with the Gauntlet race system and the comfort vignette. See the Gauntlet System section below for a full description of the Gauntlet components.

**Scene Hierarchy (Viltrum Experiment):**

```
Viltrum Experiment
├── CesiumGeoreference
│   ├── Google Photorealistic 3D Tiles (Cesium3DTileset + TileQualityController)
│   └── XR Origin (VR)
│       ├── Camera Offset
│       │   ├── Main Camera (+ LocomotionComfortFilter)
│       │   ├── Right Hand Tracking (Prefab)
│       │   └── Left Hand Tracking (Prefab)
│       └── Locomotion
│           ├── FistDetector (Script)
│           └── ViltrumiteController (Script)
├── Directional Light
└── GAUNTLET_CSU_CU
    ├── GauntletManager (Script)
    ├── GauntletPath (Script)
    ├── GauntletHUD
    ├── Gate_0  (GauntletRing + CesiumGlobeAnchor)
    ├── Gate_1  (GauntletRing + CesiumGlobeAnchor)
    ├── ...
    └── Gate_25 (GauntletRing + CesiumGlobeAnchor)
```

---

### PinchToMove Scene

`PinchToMove.unity` implements stroke-based pinch locomotion. The mechanic is inspired by the scroll-wheel interaction paradigm: discrete, chainable input strokes that compound in effect with successive repetitions. The system is complete through Phase 2.5.

**Scene Hierarchy (PinchToMove):**

```
PinchToMove
├── CesiumGeoreference
│   ├── Google Photorealistic 3D Tiles (Cesium3DTileset + TileQualityController)
│   └── XR Origin (VR)
│       ├── Camera Offset
│       │   ├── Main Camera
│       │   ├── Right Hand Tracking (Prefab)
│       │   └── Left Hand Tracking (Prefab)
│       └── Locomotion
│           ├── PinchDetector (Script)
│           └── PinchToMoveController (Script)
└── Directional Light
```

**Locomotion System Architecture:**

| Component | Responsibilities |
|-----------|------------------|
| PinchDetector | Monitors `MetaAimHand` (via `XRHandSubsystem`) for middle-thumb pinch state and strength. Exposes `IsPinching` (bool), `PinchStrength` (float 0–1), and `PinchMidpointPosition` (world-space average of MiddleTip and ThumbTip joint positions). Onset and release events are surfaced as edge-triggered callbacks. Hysteresis via separate onset and release thresholds prevents boundary chatter. |
| PinchToMoveController | Consumes `PinchDetector` events to execute stroke-based locomotion. Travel direction is determined live by PCA over accumulated pinch midpoint samples. Stroke arc drives base speed. A chain multiplier with multiplicative growth compounds across successive strokes within the chain window. Residual-based Y suppression dampens unintentional vertical drift from arc-y strokes. Exponential deceleration follows each stroke end. Terrain floor enforcement mirrors the Viltrum implementation. |

**Stroke Lifecycle:**

A single locomotion unit — a *stroke* — progresses through the following stages:

1. **Onset.** The user pinches (middle finger to thumb). The pinch midpoint (average of MiddleTip and ThumbTip positions) is recorded as `strokeOrigin`.
2. **Active.** While pinched, midpoint positions are accumulated each frame. A PCA line of best fit is continuously computed through all accumulated samples; its principal axis is the live travel direction, signed by net displacement from `strokeOrigin` (come-hither = forward, push-away = reverse). Locomotion begins as soon as minimum arc and sample thresholds are exceeded — the system does not wait for pinch release.
3. **End.** The stroke ends on either of two triggers: (a) the hand settles — cumulative midpoint displacement across the last `settlementFrameWindow` frames falls below `settlementDisplacementThreshold`; or (b) the pinch is released. On stroke end, target velocity is set to zero and exponential deceleration begins.
4. **Re-initiation.** If the hand settles while still pinched and then begins moving again, a new stroke initiates automatically from a fresh `strokeOrigin`. No re-pinch is required.

**Stroke Power Inputs:**

| Input | Description | Notes |
|-------|-------------|-------|
| Stroke arc | World-space displacement magnitude from `strokeOrigin` to the current midpoint at peak PCA sample | Larger arcs yield higher base speed than small arcs |
| Chain multiplier | Scalar applied to base speed; grows multiplicatively per committed stroke within the chain window | See configurable parameters below |

**Stroke Direction:**

The travel direction is the principal axis of the PCA line fitted through accumulated midpoint samples, signed by the net displacement from `strokeOrigin`. A come-hither motion (pulling toward the body) moves the user in the fitted stroke direction; a push-away (extending the arm out) moves the user in the inverse direction. The direction updates continuously while the stroke is active, tracking the overall trajectory of the hand through space.

**Chain Multiplier — Configurable Parameters:**

| Parameter | Inspector Field | Description |
|-----------|-----------------|-------------|
| Chain window | `chainWindowSeconds` | Maximum elapsed time between stroke end and the next pinch onset for the chain to remain active. Exceeding this resets the multiplier to 1.0. |
| Multiplier growth | `chainMultiplierGrowthFactor` | Multiplicative factor applied per committed stroke within the chain window. |
| Multiplier cap | `chainMultiplierCap` | Upper bound on the chain multiplier. |
| Multiplier decay rate | `chainMultiplierDecayRate` | Rate at which the multiplier decays toward 1.0 per second during idle. |

**Y Suppression:**

The PCA residual — mean perpendicular distance of samples from the fitted line — serves as a curvature proxy to suppress unintentional vertical drift from arc-y strokes. High-residual strokes have their Y travel component dampened proportionally; low-residual strokes pass Y through unmodified, preserving intentional vertical locomotion.

| Parameter | Inspector Field | Description |
|-----------|-----------------|-------------|
| Full suppression threshold | `maxResidualForFullSuppression` | Residual at which Y is fully zeroed (default 0.04m). |
| No suppression threshold | `minResidualForNoSuppression` | Residual below which Y is untouched (default 0.01m). |

**User Precision Considerations:**

`strokeOrigin` is re-latched fresh on each pinch onset, so each stroke is self-referential. Chaining is gated exclusively on the elapsed time between strokes, not on spatial proximity to any prior hand position.

**Tileset Configuration:** Identical to Viltrum scenes. See Viltrum Scenes section above.

---

### PinchToMove Experiment Scene

`PinchToMove Experiment.unity` extends the PinchToMove scene with the Gauntlet race system and the comfort vignette, mirroring the structure of `Viltrum Experiment.unity` with `PinchDetector` and `PinchToMoveController` in place of the Viltrumite components.

---

## Gauntlet System

The Gauntlet system is the measurement layer for comparative locomotion analysis. Each Experiment scene contains a georeferenced ring course — 26 rings (`Gate_0` through `Gate_25`) distributed along the CSU-to-CU corridor (Fort Collins to Boulder), positioned using `CesiumGlobeAnchor` components and laid out with `GauntletRingDistributor`. Flying through `Gate_0` starts the race; subsequent rings must be cleared in order. A camera-parented HUD tracks elapsed time, gate progress, and current speed.

**Gauntlet Scripts:**

| Script | Responsibilities |
|--------|------------------|
| GauntletRingDistributor | Editor-only tool (`Tools > Gauntlet > Distribute Rings`). Distributes rings geodesically from CSU (40.5764°N, 105.0841°W, 1850m) to CU (40.0076°N, 105.2659°W, 1850m) with seeded random lateral and vertical offsets. Rotates each ring so its opening faces toward the next gate. |
| GauntletPath | Sequential ring-passing state machine. Holds an ordered list of `GauntletRing` references; race begins automatically when `Gate_0` is passed. Fires `OnRaceStarted`, `OnProgressChanged`, `OnGateMissed`, and `OnRaceFinished` events consumed by `GauntletHUD`. |
| GauntletRing | Individual gate ring. Builds its own procedural torus mesh via `RingMeshBuilder`. Detects gate passage via a plane-crossing check: the sign of the dot product between the camera-to-ring vector and the ring's up axis changes when the user flies through the plane. Maintains four visual states: Passive (dim pink), Ready (bright pink), Missed (flashing red), Passed (green). |
| GauntletHUD | Camera-parented world-space HUD. Displays path name, elapsed race timer, gate progress, current speed in mph, and a missed-gate flash. On race completion, an animated results panel expands into view. Speed is read from whichever locomotion controller is assigned in the Inspector — `ViltrumiteController` or `PinchToMoveController`. |
| GauntletManager | Thin coordinator that wires `GauntletPath` events to `GauntletHUD` callbacks in `Awake`. |
| RingMeshBuilder | Static utility that generates a parameterized torus mesh (major radius, minor radius, segment counts) for `GauntletRing`. No MonoBehaviour dependency. |

---

## Comfort System

`LocomotionComfortFilter` is attached to the Main Camera in both Experiment scenes. It reads the current speed from whichever locomotion controller is assigned and writes a proportional intensity value to the `ComfortVignette` material, which `OnRenderImage` applies as a fullscreen post-processing pass. The speed thresholds (`comfortSpeed`, `maxEffectSpeed`) are calibrated per-scene in the Inspector to match the velocity scale of each locomotion method.

`ComfortVignette.shader` is stereo-aware: `_TempleShift` and `_HorizontalSquash` shift the elliptical vignette falloff laterally per eye to account for the nasal bridge of the headset, preventing the vignette from cutting into the binocular overlap zone at low intensity.

---

## Rendering and Lighting

All scenes utilize Unity's default skybox material with a directional light positioned at a 50° altitude and −30° azimuth, producing elongated shadows characteristic of late-afternoon illumination. The warm color temperature (6570K) enhances the realism of the photogrammetric tile textures.

**Camera Configuration:**

| Parameter | Value |
|-----------|-------|
| Near Clip Plane | 0.01m |
| Far Clip Plane | 100,000m |
| Field of View | 60° |
| HDR | Enabled |
| MSAA | Enabled |

The extended far clip plane accommodates world-scale rendering, while the minimal near clip plane preserves close-range interaction fidelity.

