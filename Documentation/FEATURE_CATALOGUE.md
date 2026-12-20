# Feature catalogue

The catalogue is the planned scope for MONKO SCRIPT HUB. Status:
- **Starter**: source file is already in the repository.
- **Planned**: catalogue entry; implementation and setup guide still to be added.

Multiplayer entries use Photon PUN 2 where shared state is required. Purely local visual effects do not need Photon networking.

## Horror and creatures

1. **Starter** — Creature patrol routes
2. **Starter** — Creature chase state machine
3. **Starter** — Hearing and sound investigation
4. **Starter** — Vision cone detection
5. **Starter** — Search last-known-player position
6. **Starter** — Hiding spot interaction
7. **Starter** — Randomised scare director
8. **Starter** — Fake silhouette events
9. **Planned** — Vent traversal
10. **Planned** — Difficulty director
11. **Starter** — Creature spawn director
12. **Starter** — Footstep clue system
13. **Starter** — Proximity tension audio
14. **Planned** — Environmental scare triggers
15. **Starter** — Creature animation parameter driver

## GorillaLocomotion movement and surfaces

16. **Planned** — Ice surface using Surface.slipPercentage
17. **Planned** — Sticky climbing surface
18. **Planned** — Bounce surface
19. **Planned** — Moving launch pad
20. **Planned** — Wind tunnel volume
21. **Starter** — Water current volume
22. **Planned** — Low-gravity zone adapter
23. **Planned** — Speed boost zone adapter
24. **Planned** — Movement slow zone
25. **Planned** — Climbable rope
26. **Planned** — Swinging vine
27. **Planned** — Zipline interaction
28. **Planned** — Hand-powered elevator
29. **Planned** — Teleport pad with rig reinitialisation option
30. **Planned** — Surface sound selector

## Water and environment

31. **Starter** — Buoyancy volume
32. **Starter** — Underwater post-processing controller
33. **Starter** — Water splash emitter
34. **Starter** — Underwater bubble emitter
35. **Starter** — Waterfall force field
36. **Starter** — Floating debris
37. **Starter** — Rising water event
38. **Starter** — Rain controller
39. **Starter** — Snow particle controller
40. **Starter** — Local fog volume
41. **Starter** — Wind-driven foliage
42. **Starter** — Tree sway
43. **Starter** — Day/night cycle
44. **Starter** — Lightning and thunder
45. **Planned** — Ambient zone mixer

## Interactive world

46. **Starter** — Physics door
47. **Starter** — Key and lock interaction
48. **Starter** — Pressure plate
49. **Planned** — Breakable glass
50. **Starter** — Destructible prop
51. **Planned** — Physics bridge
52. **Planned** — Swing bridge
53. **Starter** — Moving platform
54. **Planned** — Rotating platform
55. **Starter** — Lever and switch
56. **Planned** — Pushable crate
57. **Planned** — Pull handle
58. **Starter** — Elevator controller
59. **Planned** — Hidden passage
60. **Planned** — Secret area detector
61. **Planned** — Falling debris event
62. **Planned** — Trap floor
63. **Starter** — Collectible pickup
64. **Starter** — Checkpoint beacon
65. **Starter** — Timed course manager

## Audio and atmosphere

66. **Planned** — Random ambient sound
67. **Planned** — 3D sound emitter
68. **Planned** — Dynamic music state
69. **Planned** — Echo zone
70. **Planned** — Cave reverb zone
71. **Planned** — Sound lure for creatures
72. **Planned** — Surface-based footstep audio
73. **Planned** — Local wind audio
74. **Planned** — Thunder distance controller
75. **Planned** — Randomised ambience scheduler

## Photon PUN 2 multiplayer visuals and interactions

76. **Starter** — Network avatar head and hand pose sync
77. **Starter** — Photon player nameplate
78. **Starter** — Player colour custom properties
79. **Planned** — Cosmetic visual synchronisation
80. **Planned** — Emote synchronisation
81. **Planned** — Speaking indicator visual
82. **Planned** — Ping display
83. **Planned** — Room player list
84. **Planned** — Join/leave announcements
85. **Planned** — Team colour indicator
86. **Planned** — Spectator marker
87. **Planned** — Networked particle event
88. **Planned** — Shared door and switch state
89. **Planned** — Shared moving platform state
90. **Planned** — Shared collectible state
91. **Starter** — Ownership-based network grabbable
92. **Planned** — Networked throw presentation
93. **Planned** — Networked tag / PvP state
94. **Planned** — Tag cooldown visual
95. **Starter** — Hit/tag feedback effects
96. **Planned** — Round countdown and result UI
97. **Planned** — Team assignment visuals
98. **Planned** — Player respawn effect
99. **Planned** — Networked object interaction prompt
100. **Planned** — Late-join visual state initialisation

## Utility and world systems

101. **Starter** — Procedural cave layout
102. **Planned** — Procedural maze
103. **Planned** — Random map event director
104. **Planned** — Quest tracker
105. **Planned** — Achievement tracker
106. **Planned** — Inventory data model
107. **Planned** — In-world shop UI
108. **Planned** — Boundary warning
109. **Planned** — Save data wrapper
110. **Planned** — VR comfort options

## Photon multiplayer interactions (Batch 4)

111. **Starter** — Shared door state (Master Client controlled)
112. **Starter** — Shared switch state
113. **Starter** — Shared button event with cooldown
114. **Starter** — Networked moving platform pose
115. **Starter** — Shared one-time collectible state
116. **Starter** — Networked particle/audio event
117. **Starter** — Room player roster UI
118. **Starter** — Join/leave announcement feed
119. **Starter** — Networked avatar emote triggers


## Implemented batch guides

- [Batch 1 — Horror AI and atmosphere](BATCH_01_HORROR_AI.md): creature patrol/chase/search, vision and hearing, hiding spots, weighted scares, fake silhouettes, creature spawning, animation parameters, footstep noise and proximity tension audio.
- [Batch 2 — Water, weather and environment](BATCH_02_WATER_WEATHER.md): buoyancy for Rigidbody props, water currents and waterfall forces, underwater Volume blending, splashes, bubbles, floating debris, rising water, rain/snow controls, local fog, wind, tree sway, day/night and lightning.
- [Batch 3 — Interactive world systems](BATCH_03_INTERACTIVE_WORLD.md): hinge doors, key inventory and locks, pressure plates, breakable props, moving platforms, levers, elevators, collectibles, checkpoints and timed courses.\n- [Batch 4 — Photon multiplayer interactions](BATCH_04_PHOTON_INTERACTIONS.md): shared doors, switches, buttons, moving platform state, collectibles, networked effects, room roster, join/leave feed and avatar emotes.
- [Batch 5 — Procedural cave generation](BATCH_05_PROCEDURAL_CAVES.md): seeded large cave networks, wide branching passages, open chambers, decorative underground water pools, generated interior mesh and collision.

A **Starter** entry has a source file in Runtime. Read its batch guide for component setup, Inspector configuration and troubleshooting. Starter means an initial reusable implementation; test it in your own scene and adapt it before shipping.

## Implementation rules

- Each feature gets its own folder with source, setup notes and an example where useful.
- Multiplayer features must identify who owns or controls the state.
- Remote player visuals must not move the local GorillaLocomotion rig.
- Shared Rigidbody objects should have one active physics authority; remote copies should be presentation-only.
- PvP examples in this toolkit focus on tag-style interactions and visual feedback, not weapon systems.
