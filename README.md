# MONKO SCRIPT HUB

A modular Unity 6 toolkit for Gorilla Tag-style VR projects using **GorillaLocomotion** and **Photon PUN 2**.

> Reusable feature modules and examples. Import only the folders you need.

## Supported stack

- Unity 6
- GorillaLocomotion-style hand-driven movement
- Photon PUN 2 for multiplayer
- C# scripts configured through the Unity Inspector

## Repository layout

```
MONKO-SCRIPT-HUB/
├── Runtime/
│   ├── Player/
│   ├── Interactions/
│   └── Visuals/
├── Documentation/
└── Samples/
```

## Multiplayer design

PUN 2 handles networking. MONKO modules do not create a second networking layer.

- **Local movement:** your existing GorillaLocomotion.Player remains responsible for local locomotion.
- **Remote avatars:** synchronise avatar presentation (head and hands), not another player's local physics rig.
- **Networked interactions:** use PhotonView ownership and network state for shared objects.
- **Visual features:** nameplates, colours, indicators and effects should not take control of locomotion.

## Initial modules

| Module | Purpose |
|---|---|
| NetworkAvatarPoseSync | Synchronises remote avatar root, head and hand poses |
| PunGrabbable | Ownership-based shared object grabbing and throwing |
| PunPlayerNameplate | Displays the Photon player's nickname above their avatar |

## Setup

1. Create or open a Unity 6 project.
2. Import your GorillaLocomotion package.
3. Import Photon PUN 2 using the official Photon package.
4. Open the PUN Wizard and configure your App ID.
5. Add scripts from `Runtime` to your project.
6. Follow the module guides in `Documentation`.

## Compatibility notes

- Keep the local GorillaLocomotion player separate from the networked avatar representation.
- Do not network the local tracked rig as if it were a standard CharacterController.
- PUN 2 synchronises network state; it does not make arbitrary Unity physics deterministic.
- Networked grabbing requires a PhotonView and an ownership-transfer mode that permits transfer.
- Test with two clients before using modules in a live game.

## License

Add a license before redistributing this repository or accepting community contributions.
