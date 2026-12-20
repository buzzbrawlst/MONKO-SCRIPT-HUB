# Unity 6 + Photon PUN 2 setup

## Dependencies

- Unity 6
- Photon PUN 2
- Your existing GorillaLocomotion package

PUN 2 is imported into the Unity project separately. This repository does not bundle Photon binaries or SDK source files.

## Configure Photon

1. Create a Photon application using the PUN application type in the Photon dashboard.
2. Copy its App ID.
3. Open the PUN Wizard in Unity.
4. Paste the App ID and apply the settings.
5. Set a nickname before joining a room:

```csharp
using Photon.Pun;

PhotonNetwork.NickName = "Player";
```

## Recommended player prefab

Use a networked visual avatar separate from the local movement controller:

```
NetworkPlayer (PhotonView)
├── AvatarRoot
├── HeadVisual
├── LeftHandVisual
├── RightHandVisual
└── Nameplate
```

The local player's tracked head and hands are assigned to the synchroniser on their own network avatar. Remote players receive interpolated visual poses.

## PhotonView configuration

### NetworkAvatarPoseSync
- Add a PhotonView to the network player root.
- Add NetworkAvatarPoseSync to the same object.
- Add the script to the PhotonView's Observed Components list.
- Spawn the prefab through PhotonNetwork.Instantiate.

### PunGrabbable
- Add a PhotonView and Rigidbody to the object.
- Add PunGrabbable.
- Set PhotonView **Ownership Transfer** to **Takeover** for this starter implementation.
- Add the script to the PhotonView's Observed Components list.
- Spawn the object as a network object.

## Test checklist

- Test with two separate clients.
- Confirm each client sees the other player's head and hands.
- Confirm only the owner drives a networked object's physics.
- Test grabbing, releasing and throwing under latency.
- Test leaving a room while an object is held.
- Keep authoritative gameplay decisions server-side where possible. PUN 2 uses a client-hosted room model; the Master Client is not a dedicated server.

## Compatibility

The starter code targets the PUN 2 API and Unity 6 C#. Your GorillaLocomotion scripts remain the source of truth for local hand-driven movement.
