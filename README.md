# xr-training-core

A small Unity foundation for training and simulation apps that run **in VR (Meta Quest 3, HTC Vive via OpenXR) and in normal desktop mode** from the same scene.

It ships with **TurboTraining**, a demo built on top of the core: a step-by-step turbo compressor start-up trainer with scoring, hints and session logging.

> **Honest label:** TurboTraining is a simplified, illustrative training demo. The 10-step procedure is invented and generic. It is not a real operating procedure and is not affiliated with any company.

## Idea

Gameplay code never reads controllers, mouse or keyboard directly. It talks to one interface, `IInputProvider`, and a `RigSwitcher` picks the matching rig at startup.

| Piece | Purpose |
|---|---|
| `IInputProvider` | One input contract: move, look, select, grab, aim ray |
| `XRInputProvider` | Headset controllers via `UnityEngine.XR` (OpenXR) |
| `DesktopInputProvider` | Mouse, keyboard, gamepad |
| `RigSwitcher` | Starts the XR rig if an XR display is running, else the desktop rig (`-desktop` forces desktop) |
| `SimpleLocomotion` | Continuous movement for both modes |
| `SimpleInteractor` | Ray select and grab for both modes |
| `Grabbable`, `Interactable` | Components that mark objects as grabbable or selectable |

## TurboTraining demo

A desktop-mode training scenario in `Assets/TurboTraining`. The trainee works through a 10-step start-up procedure on a simplified compressor skid, and the app scores the run.

### Architecture

```mermaid
flowchart LR
    Input[Mouse click / E key] --> Interactable
    Interactable -- "OnActivated(id)" --> SM[Procedure state machine]
    Data[Procedure step data] --> SM
    SM --> UI[Instruction panel and end screen]
    SM --> Score[Scoring]
    SM --> Log[SessionLogger]
    Log --> Json[xAPI-style JSON]
    Log --> Csv[Evaluation CSV]
```

### The procedure (illustrative)

1. Check lube oil level
2. Start auxiliary lube oil pump
3. Check lube oil pressure above minimum
4. Open seal gas supply
5. Verify suction valve open
6. Verify discharge valve closed
7. Open recycle valve
8. Start driver
9. Monitor vibration and bearing temperature
10. Slowly close recycle valve and open discharge valve

### How it works

- **Scene:** the plant is blocked out from labelled primitives (skid base, compressor casing, motor, pipes, valves, gauges, pump button, control panel).
- **Interaction:** each object has an `Interactable` with a string id and raises `OnActivated(id)`. On desktop, click or press **E** on the highlighted object.
- **Procedure:** steps are defined as data (`stepId`, `instruction`, `requiredInteractableId`, `hint`, `weight`). The state machine advances on the correct action. A wrong action counts as an error, and a hint appears after every second error.
- **UI:** instruction panel with the current step, progress (x of 10), timer and error count, plus an end screen with score and restart.
- **Scoring:** starts at 100, minus 5 per error, minus 2 per hint used, minus 1 per 10 seconds over the target time. Minimum 0. Pass at 70 or above.
- **Logging:** every event (started, completed, failed, hint) is recorded with timestamp, anonymous user id, step id and result, and exported to `Application.persistentDataPath` at the end of each run. Field names follow the xAPI style (actor, verb, object, result, timestamp). This is **xAPI-style, not xAPI-certified**.
- **Evaluation mode:** sessions can be exported to one CSV (completion time and errors per run) to look at the learning curve across repeated runs.

### Results

The learning-curve chart (completion time and errors per run) and a 90-second demo video are not published yet. They will be added here.

### Known limits

- Desktop mode only. VR input for TurboTraining is on the roadmap.
- Illustrative procedure and simplified primitive models, not a faithful plant model.
- Logging is local file export only. There is no server upload.

## Requirements

- Unity 2022 LTS or Unity 6, with the **Universal Render Pipeline**
- Packages: **Input System**, **XR Plug-in Management**, **OpenXR** (with the Meta Quest feature group for Quest builds), **XR Interaction Toolkit** (for the XR Origin rig)

## Setup

1. Create a URP project and install the packages above. Enable OpenXR in XR Plug-in Management (PC and Android tabs).
2. Copy `Assets/XRTrainingCore` into your project.
3. **XR rig prefab:** add an XR Origin (from XR Interaction Toolkit), then on its root add `XRInputProvider` (set `aimTransform` to the right controller), `SimpleLocomotion` (rigRoot = root, head = main camera, mouse look off) and `SimpleInteractor` (holdPoint = an empty child of the right controller).
4. **Desktop rig prefab:** an empty root with a child Camera, then add `DesktopInputProvider` (aimCamera = that camera), `SimpleLocomotion` (rigRoot = root, head = camera, mouse look on) and `SimpleInteractor` (holdPoint = an empty child of the camera, about 1.5 m forward).
5. In the scene, add an empty object with `RigSwitcher` and assign both rigs.
6. Add a floor, a few cubes with `Grabbable`, and a cube with `Interactable`.

To run the TurboTraining demo, open the TurboTraining scene in `Assets/Scenes/SampleScene.unity` and press Play.

## Quest 3 build notes

Android platform, IL2CPP, ARM64, Vulkan or OpenGLES3, URP with a mobile-friendly quality level, OpenXR with the Meta Quest Support feature. Profile with the Unity Profiler and OVR Metrics Tool.

## Roadmap

- [x] Dual-mode input and rig layer
- [x] TurboTraining desktop demo with scoring and hints
- [x] xAPI-style local session logging (JSON)
- [ ] REST upload of session analytics
- [ ] VR mode for TurboTraining
- [ ] Digital twin data layer (simulated sensor data, alarms, trends)
- [ ] Profiling notes with before/after numbers
- [ ] Hand-tracking input provider
- [ ] WebGL desktop-mode build

## License

See [LICENSE](LICENSE).