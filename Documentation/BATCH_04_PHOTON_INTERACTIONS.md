# Batch 4 — Photon multiplayer interactions

These modules add shared interaction state and room-level presentation using **Photon PUN 2**. They are designed for Unity 6 and sit alongside your existing GorillaLocomotion controller.

## Included scripts

| Script | Purpose |
|---|---|
| `PunSharedDoorState` | Master Client controls an open/closed hinge state and streams its rotation. |
| `PunSharedSwitch` | Replicates an on/off switch and invokes UnityEvents when its state changes. |
| `PunSharedButton` | Rate-limits presses on the Master Client and broadcasts a one-shot event. |
| `PunNetworkedPlatform` | Master Client moves a platform between two points and streams its pose. |
| `PunSharedCollectible` | A one-time room pickup; the Master Client decides whether it has been collected. |
| `PunNetworkedEffect` | Broadcasts a particle/audio event to all clients. |
| `PunRoomRoster` | Displays the current room's player names and host. |
| `PunJoinLeaveFeed` | Displays local join/leave announcements. |
| `PunEmoteSync` | Broadcasts an indexed Animator trigger for avatar emotes. |

## Requirements

- Unity 6
- Photon PUN 2 imported and configured with a valid App ID
- A connected room for networked calls
- A PhotonView on each object using an RPC or network stream
- For stream-based scripts, add the script itself to the PhotonView's **Observed Components** list

## Shared scene objects

For scene-placed doors and switches:
1. Add a PhotonView to the root GameObject.
2. Add `PunSharedDoorState` or `PunSharedSwitch` to the same root.
3. Add the component to **Observed Components**.
4. Assign the hinge/visual pivot and configure the open/closed rotations.
5. Wire a local hand interaction to call `RequestToggle()`.
6. Connect the UnityEvents to local audio, lights, or other scene reactions.

For runtime-spawned shared objects, create them as room objects from the Master Client so that the Master Client controls the shared state:

```csharp
PhotonNetwork.InstantiateRoomObject(
    "NetworkDoor",
    spawnPosition,
    spawnRotation
);
```

The prefab must be in a folder registered with PUN's prefab pool (normally a Resources folder), and it must contain a PhotonView. Do not also spawn the same shared object independently on every client.

## Shared button

1. Add a PhotonView and `PunSharedButton` to the button root.
2. Connect your local press interaction to `Press()`.
3. Set **Master Cooldown** to prevent rapid repeated activation.
4. Connect **On Pressed By Anyone** to local scene reactions, such as opening a gate or playing an alarm.

The Master Client checks the cooldown and broadcasts the event. This is an event pulse, not a persistent on/off state. Use `PunSharedSwitch` or a dedicated state component when late joiners must see the current state.

## Shared moving platform

1. Add a PhotonView and `PunNetworkedPlatform` to the platform root.
2. Add the component to **Observed Components**.
3. Assign two world-space point Transforms.
4. Set speed and optional path-facing rotation.
5. Spawn it as a room object, or use a scene PhotonView controlled by the Master Client.

Only the Master Client drives the platform. Other clients interpolate the received pose. **This script does not carry the GorillaLocomotion player.** Rider transport requires a separate, carefully integrated movement adapter; do not parent or teleport the tracked rig every frame as a shortcut.

## Shared collectible

1. Add a PhotonView, collider and `PunSharedCollectible` to the pickup.
2. Add the component to **Observed Components**.
3. Assign a child visual object and pickup collider.
4. Call `RequestCollect()` from your local overlap/hand interaction.
5. Connect **On Collected** to your local pickup effects or UI.

The Master Client accepts the first collection request and replicates the collected state. This starter does not implement a persistent player inventory or reward database.

## Networked effects and emotes

- `PunNetworkedEffect`: add a PhotonView, assign a ParticleSystem and optional AudioSource, then call `PlayForEveryone()`.
- `PunEmoteSync`: add a PhotonView to the network avatar, assign its Animator and an allow-list of Animator trigger names, then call `PlayEmote(index)` from the local emote UI. Do not expose arbitrary trigger names to untrusted input.

RPC-only components do not need to be added to **Observed Components**.

## Room UI

- `PunRoomRoster`: add a legacy Unity UI Text component and assign it to **Roster Text**.
- `PunJoinLeaveFeed`: assign a legacy Unity UI Text component to **Feed Text**. The feed clears after its configured lifetime.

These scripts only display room information. They do not create a lobby, join rooms, or replace your existing menu flow.

## Authority and important limitations

- The Master Client is the authority for these starter shared states, but **PUN 2 is client-hosted, not a dedicated authoritative server**. A modified or compromised Master Client can still send incorrect state.
- These examples do not perform automatic distance/line-of-sight validation. Only call interaction methods after your local interaction system confirms the player is in range; add Master Client-side validation for competitive gameplay.
- Master Client migration is not a durable save system. Persist important progression or world state in a trusted backend if it must survive room changes.
- Ensure room objects are spawned once, not separately on every peer.
- Test with two or more clients, including a late joiner, host departure, packet delay and room cleanup.
- Keep the local GorillaLocomotion player separate from network avatar visuals. These scripts do not replace or modify the movement controller.

## Troubleshooting

**A door or switch never updates remotely**
- Confirm its PhotonView is valid and the stream component is in **Observed Components**.
- Ensure the scene object is a scene PhotonView or was spawned as a room object.
- Check that the room is connected and the Master Client is active.

**A runtime shared object is duplicated**
- Spawn it once with `PhotonNetwork.InstantiateRoomObject` from the Master Client. Do not call ordinary local Instantiate on every client.

**A platform moves on one client only**
- Check the PhotonView stream configuration and confirm the Master Client controls the object.
- Confirm both path points are assigned and separated.

**A collectible remains visible**
- Confirm the script is included in Observed Components and that the pickup request is being called from an interaction that runs while in a room.

**An emote trigger does nothing**
- Check the Animator parameter spelling and ensure the selected index is inside the configured allow-list.
