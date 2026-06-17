# Vision Document
**v1.2.0**

## Overview

This document retrospectively describes the design vision and development trajectory for the CS 465 Capstone project. It reflects the project as completed for Spring 2026. Items that were planned but not implemented are noted as such; in all cases, the cause was time constraints rather than technical infeasibility.

## Research Motivation

Existing locomotion techniques for virtual reality environments are adequate for basic navigation, but they often lack the intuitiveness and satisfaction that users expect from embodied interaction. World-scale VR environments, characterized by photorealistic reconstructions of real-world geography spanning kilometers of traversable terrain, present an opportunity to explore whether gesture-driven locomotion can provide a more engaging and natural navigational experience compared to conventional methods. This project investigated two locomotion paradigms — Viltrumite flight and stroke-based pinch locomotion — within a photogrammetric reconstruction of Fort Collins, Colorado. A bird-flight flapping concept was evaluated and dropped early in development; a fourth locomotion method (thumbstick controller or otherwise) was not implemented within the project timeline.

---

## Viltrumite Locomotion

The Viltrumite locomotion method, named for the superhuman flight style depicted in the *Invincible* comic and television series, is the primary implemented locomotion. The method is functional: a right-hand fist activates thrust in the direction of the wrist, with arm extension (wrist-to-head distance) modulating speed via a quadratic ramp. Exponential smoothing governs acceleration and deceleration. Terrain floor enforcement via downward raycasting prevents subterranean traversal.

### What Was Not Resolved

The following refinements were planned but not completed within the project timeline:

**Hand Rendering Stability.** Both hand meshes exhibited rapid oscillation during normal use. The root cause was not isolated. Investigation focused on a suspected update-loop conflict between `TrackedPoseDriver` timing and the `XRHandSubsystem`'s pose write cycle.

**Arm Extension Calibration.** The `minExtension` and `maxExtension` parameters were not empirically calibrated to the developer's physical arm dimensions. The defaults remain as authored.

**Hover at Chest.** When the fist is held below `minExtension`, the controller returns early without actively zeroing velocity, causing a coast. Active deceleration to zero in this state was not implemented.

**Dual Fist Speed Boost.** The dual-fist speed multiplier was implemented but did not reliably fire during testing.

**Comprehensive Terrain Collision.** The floor enforcement covers only the vertical downward case via raycast. Lateral collision avoidance against building geometry was designed in several variants but not implemented.

---

## PinchToMove Locomotion

PinchToMove is a stroke-based locomotion method drawing conceptual inspiration from the scroll-wheel interaction paradigm. Discrete, chainable pinch strokes propel the user through the environment, compounding in velocity with successive repetitions. The mechanic was designed to be bidirectional and self-explanatory — no instruction should be required for a user to infer the relationship between hand motion and locomotion direction.

**The system is complete through Phase 2.5.** See EVOLUTION.md for the full design and implementation history.

### Designed Mechanic

**Stroke lifecycle.** A single locomotion unit is a *stroke*:

1. The user pinches with their dominant hand (middle finger to thumb). The pinch midpoint — the average of MiddleTip and ThumbTip joint positions — is recorded as the stroke origin.
2. While pinched, the user sweeps their arm in a come-hither (toward the body) or push-away (away from the body) motion. Each frame, the midpoint position is sampled and added to the stroke sample set.
3. A line of best fit (PCA) is continuously computed through all accumulated samples. The principal axis is the live travel direction; sign is derived from the net displacement from stroke origin — come-hither maps to forward, push-away maps to reverse.
4. Locomotion begins as soon as minimum displacement and minimum sample count thresholds are exceeded. The system does not wait for pinch release.
5. The stroke ends when the hand settles (cumulative midpoint displacement across the last `settlementFrameWindow` frames falls below `settlementDisplacementThreshold`) or when the pinch is released. On stroke end, target velocity is set to zero and exponential deceleration begins — the user glides into stillness.
6. If the hand settles while still pinched and then begins moving again, a new stroke initiates automatically from a fresh origin. No re-pinch is required.

**Bidirectionality.** The come-hither motion propels the user forward along the stroke direction; the push-away motion propels the user in the opposite direction. The physical direction of the arm sweep directly mirrors the direction of locomotion.

**Stroke power.** Speed is proportional to stroke arc — the world-space displacement magnitude from stroke origin to the current midpoint at peak PCA sample. An elbow-driven stroke yields more power than a wrist flick.

**Chain multiplier.** Each successive stroke completed within `chainWindowSeconds` of the previous stroke end multiplies the current multiplier by `chainMultiplierGrowthFactor`. The multiplier is capped at `chainMultiplierCap` and decays toward 1.0 at `chainMultiplierDecayRate` per second during idle.

**Y suppression.** Biomechanically arc-y strokes can introduce unintentional vertical drift. The PCA residual — mean perpendicular distance of samples from the fitted line — serves as a curvature proxy. High-residual strokes have their Y travel component dampened proportionally; low-residual strokes pass Y through unmodified, preserving intentional vertical locomotion (e.g., an overhead lat pulldown for ascent).

**User precision.** Chaining is gated on elapsed time only — not on spatial hand positioning. Each pinch onset records a fresh stroke origin, so the user is free to re-pinch anywhere in their range of motion.

### Tuning Items Not Finalized

The following parameters were identified as requiring empirical calibration but were not finalized before the project concluded:

- `maxResidualForFullSuppression` — residual at which Y is fully zeroed (currently 0.04m).
- `minResidualForNoSuppression` — residual below which Y is untouched (currently 0.01m).

---

## Environmental Consistency

All locomotion scenes were configured with identical environmental parameters (tileset settings, lighting, camera configuration) as documented in ARCHITECTURE.md. This ensures that observed differences in user experience across locomotion methods are attributable to the interaction design rather than environmental variables.

---

## What Was Not Implemented

The following items were planned and not completed due to time constraints:

- **Fourth locomotion method.** Candidates included thumbstick controller locomotion and a hybrid Viltrumite/PinchToMove system. Neither was implemented.
- **Bird-flight locomotion.** Evaluated and dropped early in development.
- **Geographic tile bounding.** A spatial boundary constraining tile loading to the Fort Collins metropolitan area was planned to reduce tile request overhead and allow higher sustained fidelity. It was not implemented.
- **Comprehensive terrain collision.** Only vertical floor enforcement via raycast was implemented. Lateral collision avoidance against building geometry was designed but not implemented.

