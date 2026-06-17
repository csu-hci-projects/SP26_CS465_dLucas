# CS 465 Capstone: Gesture-Driven Locomotion in World-Scale VR Environments
**v2.0.0**

## Introduction

**Course:** CS 465: Multimodal Interaction for 3D User Interfaces (Spring 2026)  
**Instructor:** Dr. Francisco R. Ortega  
**Student:** Devin Lucas  
**Last Updated:** May 8, 2026  

This repository contains the source code and documentation for my capstone research project investigating gesture-driven locomotion techniques within world-scale virtual reality environments. Built in Unity with Cesium for Unity and streamed 3D Tiles, the project reconstructs Colorado as a large-scale navigable testbed for comparing custom hand-gesture locomotion systems.

The project began with a broader design ambition. My original intent was to implement a multitude of locomotion methods and differentiate between them through both technical analysis and controlled evaluation. Over the course of development, that scope narrowed for practical reasons. The final project centers on two completed locomotion paradigms:

- **Viltrumite locomotion**, a fist-driven aerial flight system
- **PinchToMove**, a stroke-based pinch locomotion system

These two systems were carried through iterative development and ultimately into controlled user-study scenes. Six participants ran the same gauntlet course in each final experiment scene and completed a post-experience survey afterward.

This `README.md` is intentionally concise. Detailed documentation is separated into dedicated project documents, linked below.

## Table of Contents

1. [Introduction](#introduction)
2. [Software and Hardware Requirements](#software-and-hardware-requirements)
3. [Installation Instructions](#installation-instructions)
4. [Documentation](#documentation)
5. [Related Links](#related-links)
6. [References](#references)

## Software and Hardware Requirements

### Hardware

| Component | Specification |
|-----------|---------------|
| VR Headset | Meta Quest 3 |
| Development Machine | Windows 10 (version 1903 or later) or Windows 11 |
| Link Cable | USB-C to USB-C or USB-C to USB-A, USB 3.0 recommended |

### Software

| Component | Version |
|-----------|---------|
| Unity Hub | Latest stable release |
| Unity Editor | v6000.0.31f1 or higher |
| Meta Horizon Link (PC) | Latest stable release |
| Git | Latest stable release |

## Installation Instructions

### Software Setup

1. Open a terminal and navigate to the directory where you want the project stored.
2. Clone the repository:
   ```bash
   git clone https://github.com/csu-hci-projects/SP26_CS465_dLucas.git
   ```
3. Open Unity Hub.
4. Click **Add** → **Add project from disk**.
5. Select the cloned `SP26_CS465_dLucas` directory.
6. Ensure Unity Editor `6000.0.31f1` or later is installed.
7. Open the project in Unity.

### Running Scenes via PC Link

> **Important:** These scenes are intended to run through **Meta Horizon Link** with PC rendering. Running them as a standalone Android build on Quest 3 is not recommended because real-time 3D tile streaming and scene complexity produces severe performance degradation.

#### 1. Initiate Link

1. Open **Meta Horizon Link** on the PC.
2. Connect the Quest 3 to the PC via Link cable.
3. Accept the Link prompt in-headset.
4. Confirm the headset is in the Link environment.

#### 2. Unity Platform and XR Setup

1. In Unity, open **File > Build Profiles**.
2. Set the active platform to **Windows**.
3. Open **Edit > Project Settings > XR Plug-in Management**.
4. Under the **Windows** tab, enable **OpenXR**.
5. In **OpenXR** settings, configure:
   - **Play Mode OpenXR Runtime**: `Oculus OpenXR`
   - **Render Mode**: `Single Pass Instanced`
6. Under **Enabled Interaction Profiles**, add:
   - `Oculus Touch Controller Profile`
7. Under **OpenXR Feature Groups**, enable:
   - Hand Tracking Subsystem
   - Hand Interaction Poses
   - Meta Hand Tracking Aim support if required by the active scene configuration

#### 3. Launch

1. Close Project Settings.
2. Open `Viltrum Experiment.unity` or `PinchToMove Experiment.unity` from `Assets/Scenes/`. These are the primary experiment scenes; each layers the Gauntlet ring course on top of its respective locomotion method.
3. Press **Play** in the Unity Editor.
4. The experience should render in-headset while running on PC hardware.

## Documentation

- [`ARCHITECTURE.md`](ARCHITECTURE.md)  
  Technical structure of the project, including scene composition, script responsibilities, data flow, study-scene setup, and platform-specific implementation concerns.

- [`VISION.md`](VISION.md)  
  Retrospective account of the original project vision, intended locomotion design space, and which planned features or methods did not make the final cut.

- [`EVOLUTION.md`](EVOLUTION.md)  
  First-person development log focused specifically on the evolution of **PinchToMove**.

## Related Links

- [Repository](https://github.com/csu-hci-projects/SP26_CS465_dLucas.git)
- [ARCHITECTURE.md](ARCHITECTURE.md)
- [VISION.md](VISION.md)
- [EVOLUTION.md](EVOLUTION.md)
- [Checkpoint 1 Code Discussion and Project Demonstration](https://youtu.be/YAuNIUb0uPI)
- [Checkpoint 2 Demonstration](https://youtu.be/DDaFD9ownrk)
- [Overleaf](https://www.overleaf.com/read/kcccfsqhmnkw#d56e0b)
- [Capstone High Level Overview](https://youtu.be/9kr6QqYKPrc)

## References

1. Loco Motion Devs. *Superfly*. Steam, 2020.  
2. Andrei, Stoian (Boe). *WorldLens: All-in-One Virtual Travel*. Meta Quest Store, 2024.  
3. Plabst, Lucas, et al. "Order Up! Multimodal Interaction Techniques for Notifications in Augmented Reality." *IEEE Transactions on Visualization and Computer Graphics*, vol. 31, no. 5, 2025.  
4. Satriadi, Kadek Ananta, et al. "Augmented Reality Map Navigation with Freehand Gestures." *2019 IEEE Conference on Virtual Reality and 3D User Interfaces (VR)*, IEEE, 2019.  
5. Weissker, Tim, et al. "Try This for Size: Multi-Scale Teleportation in Immersive Virtual Reality." *IEEE Transactions on Visualization and Computer Graphics*, vol. 30, no. 5, 2024.  
6. Williams, Adam S., et al. "Understanding Multimodal User Gesture and Speech Behavior for Object Manipulation in Augmented Reality Using Elicitation." *IEEE Transactions on Visualization and Computer Graphics*.

*Additional capstone-specific context, rationale, and implementation detail are documented in the companion markdown files listed above.*
