# Batch 3 — Interactive world systems

This batch adds reusable local interaction systems for doors, keys, mechanisms, moving geometry, pickups and course progression.

## Included scripts

| Script | Purpose |
|---|---|
| `PhysicsDoor` | Smooth hinge-style door with open/close events |
| `KeyInventory` | Stores key IDs on a player object |
| `KeyPickup` | Adds a key ID when the player enters its trigger |
| `KeyLock` | Checks for a matching key and optionally consumes it |
| `PressurePlate` | Fires press/release events while allowed colliders overlap |
| `BreakableProp` | Health-based prop that swaps to optional fragment prefabs |
| `MovingPlatform` | Moves between two authored points |
| `LeverSwitch` | Toggle state with a moving visual and UnityEvents |
| `ElevatorController` | Moves a platform to one of several floor transforms |
| `CollectibleItem` | Reports an item ID and amount when collected |
| `CheckpointBeacon` | Stores the current local checkpoint transform |
| `TimedCourseManager` | Starts and finishes a local time trial |

## General setup

1. Copy the `Runtime/Interactions` scripts into your Unity project's matching folder.
2. For trigger-based scripts, make sure the trigger collider is enabled. At least one object in a trigger pair needs a Rigidbody for reliable Unity trigger callbacks; your GorillaLocomotion player setup may already provide one.
3. Set the player's tag to `Player`, or change each script's Player Tag / Required Tag field to match your project.
4. Connect UnityEvents in the Inspector to doors, audio, lights, UI, animations or other scene systems.
5. Test with the actual GorillaLocomotion rig. These scripts detect Unity colliders; they do not replace hand tracking or locomotion.

## Door and key setup

### Door
- Add `PhysicsDoor` to the door object.
- Create a hinge pivot at the edge of the door and assign it to **Hinge**. The door mesh should be a child of that pivot.
- Adjust **Open Angle** and **Move Duration**.
- Call `ToggleDoor()` from a hand interaction, UI button or UnityEvent. Call `SetOpen(true)` to open directly.

This is a transform-driven hinge animation, not a Rigidbody/HingeJoint simulation. For a physically simulated door, use a Unity HingeJoint and drive its motor separately.

### Keys and locks
- Add `KeyInventory` to the player root.
- Add a trigger collider and `KeyPickup` to each key. Give each key a unique **Key Id**, such as `BlueKey`.
- Add a trigger collider and `KeyLock` to the lock area. Set **Required Key Id** to the exact same string.
- Optionally assign a `PhysicsDoor` and choose whether the key is consumed.

The player's entering collider must resolve to the object that has `KeyInventory` through `GetComponentInParent`.

## Mechanisms

### Pressure plate
Add a trigger collider and `PressurePlate`. Set **Required Tag** to Player for player-only activation, or enable **Accept Any Collider** for props too. Connect **On Pressed** and **On Released** to mechanisms. It tracks multiple colliders, so one hand leaving does not release the plate while another collider remains inside.

### Lever
Add `LeverSwitch` to a parent object and assign a child mesh/pivot to **Lever Visual**. Set the local Euler angles for off/on. Connect **On Turned On/Off** to a door, platform or elevator. Call `Toggle()`, `TurnOn()` or `TurnOff()` from your interaction script.

### Breakable prop
Add `BreakableProp` to the prop root. Assign an optional intact visual and fragment prefabs. Call `Damage(amount)` from your existing hit/contact logic. Fragment prefabs can contain Rigidbody components; the script applies a small outward impulse and cleans them up after the configured lifetime. This is a generic prop-break system, not a glass shader or realistic fracture simulator.

## Moving geometry

### Moving platform
Create two empty transforms at the platform's endpoints. Add `MovingPlatform` to the platform and assign **Point A** and **Point B**. Enable **Move On Start**, then use `StartMoving()`, `StopMoving()` or `ToggleMovement()` from events.

The platform transform is moved directly. It does not automatically carry a GorillaLocomotion player or network-sync its position. Add your own rider/authority handling if needed.

### Elevator
Create a platform and one empty transform for each floor. Add `ElevatorController` to a manager object, assign **Platform** and populate **Floors** in order. Call `GoToFloor(index)` from floor buttons; indices start at zero. Use **On Floor Reached** for arrival sounds or indicators.

## Pickups, checkpoints and time trials

### Collectible
Add a trigger collider and `CollectibleItem`. Set the item ID and amount. Connect **On Collected** to your own inventory/currency manager. This script reports the pickup; it does not create or save an inventory.

### Checkpoint
Add a trigger collider and `CheckpointBeacon`. Optionally assign a separate **Respawn Point** transform. When the player enters, the static `CheckpointBeacon.CurrentCheckpoint` is updated. Your respawn manager must read this transform and handle the GorillaLocomotion rig reset. Call `ClearCheckpoint()` to clear it.

### Timed course
Add `TimedCourseManager` to a scene manager. Call `BeginCourse()` from the start trigger and `FinishCourse()` from the finish trigger. **On Course Finished** receives the elapsed seconds. Call `ResetCourse()` to stop the current run.

## Important multiplayer notes

All Batch 3 scripts are local scene logic. They do not synchronise door state, pickups, checkpoints, platforms or course times over Photon PUN 2. For a shared room, choose one authority for each object and replicate the resulting state with a PhotonView/RPC or room/player properties. Do not let every client independently spawn fragments or award a shared collectible.

## Troubleshooting

- **Trigger never fires:** confirm Is Trigger, collider layers, Rigidbody participation and the exact tag.
- **Key never unlocks:** check that KeyInventory is on the player or one of its parents, and that key IDs match exactly (case-sensitive).
- **Door rotates around its centre:** assign a hinge pivot at the edge and parent the door mesh under it.
- **Platform jitters:** avoid moving a Rigidbody platform by transform while physics is simulating. This starter moves transforms directly; a Rigidbody-based implementation should use MovePosition in FixedUpdate.
- **Collectible fires more than once:** keep the built-in one-shot behaviour enabled; ensure the player tag is on the collider entering the trigger or its parent.
- **Checkpoint does not respawn the player:** the beacon only stores a Transform. Your own respawn code must reposition and reinitialise your GorillaLocomotion rig safely.

These are starter implementations. They have been added to the repository and source-checked, but must still be compiled and play-tested in your Unity 6 project.
