# Humanoid Procedural Locomotion: Walk & Run Cycles

> **[Watch the Locomotion Demonstration on YouTube](https://youtu.be/jLEOjGhVIos)**

---

## Project Overview
This repository contains two distinct Unity projects demonstrating procedural humanoid locomotion (Walking and Running). Instead of relying on pre-baked animations or standard Animator state machines, all movements are generated dynamically at runtime using mathematical functions, `AnimationCurves`, and vector transformations.

## Core Technical Features

### 1. Procedural Limb Trajectories
The hands and feet positions are calculated in real-time by evaluating custom `AnimationCurves` against a continuous time variable `t`. 
* **Horizontal & Vertical Arcs:** Legs and arms are driven by cyclical curves, offset by specific time phases (e.g., `t` vs `t - 0.5`) to simulate alternating gaits.
* **Local Space Transformations:** Target coordinates are continuously translated relative to the character's local space using `InverseTransformVector` to ensure stable locomotion regardless of world orientation.
* **Diagonal Arm Movement:** The running cycle integrates lateral offset curves (Z-axis) to simulate the natural inward swing of the arms during high-speed movement.

### 2. Multi-Axis Torso & Pelvis Dynamics
To achieve a natural, physically plausible gait, the character's core dynamically adjusts across three distinct axes:
* **Twist (Y-Axis):** Counter-rotation of the torso relative to the legs.
* **Sway (Z-Axis):** Lateral weight-shifting to maintain the center of gravity over the planted foot.
* **Pitch (X-Axis):** Forward inclination, prominently utilized in the running sequence to simulate momentum.

These dynamic adjustments are mathematically combined using Quaternion multiplication to avoid Gimbal Lock:
```csharp
bodyTarget.localRotation = initialRotation * twist * sway * pitch;