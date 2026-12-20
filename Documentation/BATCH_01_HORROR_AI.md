# Batch 1 — Horror AI and atmosphere

This batch adds starter modules for creature perception, patrol/chase/search, hiding, sound clues, scare events, silhouettes, spawning and tension audio.

## Requirements

- Unity 6.
- Unity AI Navigation package (com.unity.ai.navigation) for NavMesh baking and NavMeshAgent.
- A baked NavMesh covering the creature's walkable area.
- Player objects tagged Player (or change each component's targetTag / playerTag).
- These examples are local gameplay systems. They do not synchronise AI or scare events over Photon PUN 2.

## 1. Creature patrol, chase and search

1. Create a creature GameObject and add a NavMeshAgent.
2. Add CreatureSense and CreatureBrain to the same object.
3. Bake a NavMesh and ensure the creature starts on it.
4. Create empty GameObjects at patrol locations; assign them to CreatureBrain.patrolPoints in order.
5. Set the agent's radius, height and stopping distance to fit your creature.
6. Set CreatureSense.viewDistance, viewAngle, visionBlockers and eyeOffset.
7. Ensure the vision-blocker mask includes walls and excludes layers that should not block sight. The player layer can be included so the ray can hit the target.
8. Press Play: the creature patrols, chases a visible player, then investigates the last seen or heard position.

The creature needs a valid NavMesh path. This is NavMesh-based AI, not GorillaLocomotion movement.

## 2. Hearing and footstep clues

1. Add NoiseEmitter to the player root or another noisy object.
2. Add FootstepNoiseEmitter to the same object.
3. Set walk and run noise radii.
4. Add Animation Events named Footstep and RunningFootstep to the relevant footstep frames, or call those public methods from your own locomotion/audio code.
5. Creature objects with CreatureSense hear emitted noises inside their effective radius and investigate the source position.

For non-animation events, call NoiseEmitter.MakeNoise() or MakeNoise(float radius) from a door, dropped object or other interaction.

## 3. Hiding spot

1. Create a trigger volume where the player can hide.
2. Add HidingSpot; its collider is set to trigger when Reset is used.
3. Set playerTag to the player's collider tag.
4. Assign only the player render objects you want hidden to visualsToHide.
5. When the tagged player enters, those visuals are disabled and creature vision ignores that player until they leave.
6. The player must leave the trigger to exit. For a button-operated hiding spot, call ExitHidingSpot() from your own interaction script.

This is a simple prototype hiding volume. It does not move the player into a hiding pose or block other gameplay systems.

## 4. Scare director

1. Add ScareDirector to an empty GameObject.
2. Set the cooldown.
3. Add entries to the events array and give each a weight.
4. Expand each entry's UnityEvent and connect scene actions such as playing an audio cue, enabling a light or calling FakeSilhouetteEvent.Play().
5. Call TryTriggerRandomScare() from a trigger, timeline event or game director.

Higher weights are more likely to be selected. A zero-weight event is never selected.

## 5. Fake silhouette event

1. Create a simple silhouette prefab (for example, a dark unlit mesh).
2. Add empty transforms at safe, visible distant locations.
3. Add FakeSilhouetteEvent to a manager and assign the prefab and appearance points.
4. Call Play() directly or from a ScareDirector UnityEvent.
5. Adjust visible duration and whether it faces the player.

The prefab is destroyed after the configured duration.

## 6. Creature spawn director

1. Add CreatureSpawnDirector to a scene manager.
2. Assign a creature prefab that already contains its NavMeshAgent, CreatureSense and CreatureBrain components.
3. Add spawn point transforms that sit on or near the baked NavMesh.
4. Set maxAlive and spawnInterval.
5. Enable spawnOnStart if one creature should appear when the scene begins.

The director tracks creatures it instantiates. It does not currently respawn after a creature is destroyed unless the next interval runs and the cap allows it.

## 7. Creature animation

1. Add an Animator to the creature model.
2. Add float parameter Speed and bool parameters IsChasing and IsSearching to its Animator Controller.
3. Add CreatureAnimationDriver to the same GameObject as the NavMeshAgent.
4. Assign the Animator and make the parameter names match.
5. Create transitions using those parameters.

If your controller uses different parameter names, change them in the Inspector or leave an unused parameter name blank.

## 8. Proximity tension audio

1. Add an AudioSource to an object in the creature area.
2. Assign a looping tension clip and enable Play On Awake if desired.
3. Add ProximityTensionAudio to the same object.
4. Assign the player Transform, or tag the player Player for automatic lookup.
5. Tune quiet distance, loud distance, max volume and fade speed.

Use a spatial AudioSource if the tension sound should come from a world location; disable spatial blend if it should be a global music layer.

## Troubleshooting

- Creature does not move: check that the NavMesh is baked, the agent is on it, and a patrol point is reachable.
- Creature sees through walls: adjust visionBlockers so solid environment layers are included.
- Creature never sees the player: check the player tag, view distance, view angle and eye/target offsets.
- Footsteps do not attract creatures: confirm the Animation Event calls the exact method name and that the player has both noise components.
- Hiding does not work: ensure the trigger receives the player's tagged collider and the player object used by CreatureSense is the same tagged GameObject.
- Animation does not change: check the Animator parameter spelling and that the driver is on the NavMeshAgent object.
