# Car Demo

![Demo](demo_gif.gif)

Unity 6 driving demo with wheel-based physics, ordered checkpoints, reset-to-last-checkpoint, and on-screen progress UI.

**Unity version:** 6000.5.9f1

## Features

- Drivable vehicle using `WheelCollider` physics with rear-wheel drive
- Three checkpoints that must be passed in order (1 → 2 → 3)
- Wrong checkpoint feedback when order is skipped
- Reset to the last valid checkpoint
- Checkpoint progress UI on a Canvas
- Chase camera with smooth follow

## Controls

### Keyboard (Editor / desktop)

| Key | Action |
|-----|--------|
| W / Up | Accelerate |
| S / Down | Reverse |
| A / D or Left / Right | Steer |
| R | Reset to last checkpoint |

### Mobile (optional)

Wire UI buttons to `TouchDriveControls` on the Canvas:

- `SetSteerLeft` / `SetSteerRight`
- `SetAccelerate` / `SetBrake`
- `ResetToCheckpoint`

Assign the `TouchDriveControls` reference on the Car's `CarScript` component.

## UI flow

| Progress | Display |
|----------|---------|
| Game start | `Start` |
| After checkpoint 1 | `Checkpoint 1` |
| After checkpoint 2 | `Checkpoint 2` |
| After checkpoint 3 | `All checkpoints passed` |
| Wrong order | `Wrong checkpoint` |

## Project structure

```
Assets/Scripts/
├── CarScript.cs          # Driving input, motor, steering, brakes
├── WheelScript.cs        # Wheel mesh visuals (steer + spin)
├── CameraController.cs   # Chase camera
├── Checkpoint.cs         # Trigger detection per checkpoint
├── CheckpointManager.cs  # Order validation, reset, race state
├── CheckpointUI.cs       # Status text on Canvas
└── TouchDriveControls.cs # Mobile touch input
```

## Scene setup

Open `Assets/Scenes/SampleScene.unity`.

### Car

- `CarScript` on the Car object
- Rigidbody and four `WheelCollider`s (rear wheels drive)
- `CarBody` box collider for trigger detection

### Checkpoints

1. Create an empty **CheckpointManager** object with the `CheckpointManager` script
2. Assign the car **Rigidbody** to `Car`
3. Drag **Checkpoint1**, **Checkpoint2**, and **Checkpoint3** into the `Checkpoints` array in order
4. Each checkpoint needs a **Box Collider** with **Is Trigger** enabled

### UI

1. Add a **Canvas** (Screen Space Overlay) with `CheckpointUI`
2. Add a child **UI Text** and assign it to `CheckpointUI` → **Status Text**

### Camera

- `CameraController` on Main Camera
- Assign the **Car** transform and set offset (e.g. `0, 30, -25`)

## Tuning

On **Car** → `CarScript`:

| Field | Default | Notes |
|-------|---------|--------|
| `drivespeed` | 1500 | Motor torque on rear wheels |
| `steerspeed` | 35 | Max steer angle |
| `brakepower` | 500 | Applied when throttle is released |

If the car feels slow, try raising `drivespeed` or lowering the Rigidbody mass.

## Prerequisites

Before running the demo, make sure the following are set up:

1. **Import the Unity package** — In Unity, go to **Assets → Import Package → Custom Package…** and import `demo-vehicle.unitypackage` from the project root. This brings in the scene assets (terrain, track, checkpoints, UI, and related materials).
2. **Install Splines** — The track uses Unity Splines. Install **Splines** (`com.unity.splines`, version 2.9.0 or compatible) via **Window → Package Manager** if it is not already in the project. Also import the **Spline Examples** sample from that package (**Package Manager → Splines → Samples → Import**) so `LoftRoadBehaviour` is available for the road mesh.

## How to run

1. Open the project in Unity 6000.5.9f1 or a compatible Unity 6 editor
2. Import `demo-vehicle.unitypackage` and confirm Splines is installed (see **Prerequisites** above)
3. Open `Assets/FinalScene.unity` (or `Assets/Scenes/SampleScene.unity`)
4. Press **Play**
5. Drive through checkpoints 1 → 2 → 3 in order
