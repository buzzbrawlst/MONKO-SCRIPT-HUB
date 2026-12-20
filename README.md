# MONKO SCRIPT HUB

A modular Unity 6 toolkit for Gorilla Tag-style VR projects using **GorillaLocomotion** and **Photon PUN 2**.

> Reusable feature modules and examples. Import only the folders you need.

## Supported stack

- Unity 6
- GorillaLocomotion-style hand-driven movement
- Photon PUN 2 for multiplayer
- C# scripts configured through the Unity Inspector

## Browse the catalogue

The searchable web catalogue is in [`index.html`](index.html). To publish it with GitHub Pages, open **Settings → Pages**, choose **Deploy from a branch**, select `main` and `/ (root)`, then save. GitHub will provide the published site URL.

## Repository layout

```
MONKO-SCRIPT-HUB/
├── Runtime/
│   ├── Audio/
│   ├── Horror/
│   ├── Water/
│   ├── Weather/
│   ├── Multiplayer/
│   ├── Interactions/
│   ├── Player/
│   └── Visuals/
├── Documentation/
│   ├── BATCH_01_HORROR_AI.md
│   ├── FEATURE_CATALOGUE.md
│   └── SETUP.md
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
| PunPlayerColourSync | Syncs avatar colour through Photon Custom Properties |
| PunTagVisuals | Broadcasts tag feedback particles and indicators |

See [the feature catalogue](Documentation/FEATURE_CATALOGUE.md) for the roadmap. Batch 1 includes horror AI and atmosphere modules, Batch 2 adds water and weather systems, and Batch 3 adds interactive world systems, and Batch 4 adds Photon multiplayer interactions, while Batch 5 adds large procedural caves with open chambers and underground water pools. Follow the [Batch 1 guide](Documentation/BATCH_01_HORROR_AI.md), [Batch 2 guide](Documentation/BATCH_02_WATER_WEATHER.md) [Batch 3 guide](Documentation/BATCH_03_INTERACTIVE_WORLD.md) and [Batch 4 guide](Documentation/BATCH_04_PHOTON_INTERACTIONS.md) and [Batch 5 guide](Documentation/BATCH_05_PROCEDURAL_CAVES.md) for setup and troubleshooting.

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
- Photon lists PUN 2 as a maintenance/LTS product; existing projects continue to work, but Photon recommends considering Fusion or Quantum for new projects.

## License

Add a license before redistributing this repository or accepting community contributions.
