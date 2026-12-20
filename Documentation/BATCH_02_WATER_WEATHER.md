# Batch 2 — Water, weather and environment

This batch adds water physics for Rigidbody props, underwater/fog Volume blending, water VFX, rising water, rain/snow controls, wind, tree sway, day/night lighting and lightning.

## Requirements and compatibility

- Unity 6.
- The scripts are ordinary MonoBehaviours and use Unity Physics, ParticleSystem, WindZone, Light and Unity's render-pipeline Volume API.
- For underwater and local fog effects, use URP or HDRP with the appropriate Volume profiles and overrides installed. The scripts only blend the Volume weight; they do not create the profile overrides.
- **GorillaLocomotion note:** the buoyancy, current and waterfall scripts affect Rigidbody props that enter their triggers. They do not apply forces to or replace the GorillaLocomotion player controller. This avoids fighting the hand-based movement update. A player-current adapter needs to be integrated into the Player movement update deliberately.
- These are local scene effects. They are not network-synchronised through Photon PUN 2.

## 1. BuoyancyVolume

1. Create a water GameObject with a BoxCollider sized to the water area.
2. Add BuoyancyVolume. The script automatically marks the BoxCollider as a trigger.
3. Give floating props a non-kinematic Rigidbody and a Collider.
4. Adjust buoyancyStrength and waterDrag. Start around 1.1 and 1.5, then tune by mass and scale.
5. Enter Play mode and drop a prop into the volume.

This is a lightweight arcade buoyancy approximation, not a fluid simulation. Keep the water volume's rotation simple and test with the scale of your props. For stable results, use one main collider per floating Rigidbody.

## 2. WaterCurrentVolume

1. Add a trigger Collider to a current region.
2. Add WaterCurrentVolume.
3. Set localDirection to the direction the water should flow (the direction is relative to the volume by default).
4. Set acceleration and maxSpeed.
5. Move a Rigidbody prop through the trigger to test it.

This affects Rigidbody props only. It does not directly push the GorillaLocomotion player.

## 3. WaterfallForceField

1. Create a trigger volume in front of the waterfall.
2. Add WaterfallForceField.
3. Set the volume's forward direction to the flow direction, or assign a forceDirection Transform.
4. Tune force and upwardLift.
5. Test using a Rigidbody prop.

## 4. UnderwaterVolumeController

1. Create a local Volume in your URP/HDRP scene and disable Is Global.
2. Create a Volume Profile with the underwater overrides you want, such as colour adjustment, fog or depth of field where supported.
3. Add a trigger Collider around the underwater area.
4. Add UnderwaterVolumeController and assign the Volume.
5. Set playerTag to the tag on the collider GameObject that enters the trigger.
6. Tune blendSpeed and targetWeight.

The controller blends Volume.weight in and out. Ensure the player's entering collider has the expected tag; if multiple colliders use the same tag, each enter/exit is counted.

## 5. WaterSplashTrigger

1. Add a trigger Collider at the water boundary.
2. Add WaterSplashTrigger.
3. Assign a ParticleSystem configured as a splash and an optional AudioSource with a splash clip.
4. Set targetTag to the entering object's tag.
5. Choose whether to play a splash on exit.

The particle system is repositioned to the contact point before playing. For multiple simultaneous splashes, use a small particle pool or separate effect instances.

## 6. BubbleEmitter

1. Add a BoxCollider to a water-region object.
2. Add BubbleEmitter and assign a bubble ParticleSystem prefab.
3. Set interval, bubblesPerBurst and randomScale.
4. Make sure the prefab has a short lifetime and an upward velocity over lifetime, or configure its main start speed upward.
5. The emitter creates bursts at random positions inside the box.

The prefab is instantiated for each burst and destroyed after eight seconds. Use a pooled system for very dense scenes.

## 7. FloatingDebris

1. Add FloatingDebris to a non-physics floating prop.
2. Place its pivot at the intended bobbing centre.
3. Tune bobHeight, bobFrequency and rotationAmount.

Do not add a non-kinematic Rigidbody to the same object; this script animates its Transform directly.

## 8. RisingWaterEvent

1. Add RisingWaterEvent to the water surface object.
2. Set riseAmount and duration.
3. Optionally adjust the easing curve.
4. Call BeginRise() from a UnityEvent, button, trigger or Timeline signal.
5. Use onRiseComplete for the event that should happen after the water reaches its target.
6. Call ResetWater() to cancel the current rise. It stops the animation but leaves the water at its current height.

If the water has a trigger volume, make sure that trigger collider is on the same moving object or is parented appropriately so the gameplay volume follows the surface.

## 9. Rain and snow

1. Create a ParticleSystem configured as rain or snow.
2. Add WeatherParticleController to the same object.
3. Set baseEmissionRate and playOnStart.
4. Call SetIntensity(0) to stop emitting, or SetIntensity(1) for the configured base rate.
5. Use EnableWeather() and DisableWeather() to start/stop emission.

Use separate particle prefabs and controllers for rain and snow. Configure particle shape, gravity, collision and renderer settings in the ParticleSystem Inspector.

## 10. LocalFogVolume

1. Create a local Volume with Is Global disabled.
2. Add a fog-capable override to its Volume Profile.
3. Add a trigger Collider around the fog area.
4. Add LocalFogVolume and assign the Volume.
5. Set playerTag and tune fadeSpeed / insideWeight.

Like the underwater controller, this script blends Volume.weight; the visual result comes from your Volume Profile.

## 11. WindZoneController and TreeSway

1. Add a Unity WindZone to the scene and attach WindZoneController.
2. Tune baseMain, gustAmount and gustFrequency.
3. Add TreeSway to a tree pivot placed at the trunk base.
4. Tune swayAngle and swaySpeed.
5. Call WindZoneController.SetIntensity(value) to change the wind's strength at runtime.

TreeSway is a lightweight transform animation. It does not automatically read the WindZone's direction or strength; tune its sway values to match the scene. For large forests, use a vegetation shader or GPU-instanced wind instead.

## 12. DayNightCycle

1. Add DayNightCycle to a scene manager.
2. Assign the directional sun light.
3. Set fullCycleMinutes and startingTime (0 = midnight, 0.25 = sunrise, 0.5 = midday, 0.75 = sunset).
4. Configure sunColour and sunIntensity gradients/curves in the Inspector.
5. Disable run to freeze time, or call SetTimeOfDay(0..1) from another system.

This rotates one directional light. It does not automatically change skyboxes, ambient probes, reflection probes or baked lighting.

## 13. LightningAndThunder

1. Assign a directional Light to lightningLight.
2. Assign an AudioSource with a thunder clip to thunderAudio.
3. Call Strike() from a UnityEvent, weather scheduler or Timeline signal.
4. Tune flashDuration, flashIntensity and thunderDelay.

The thunder delay is a random presentation delay, not a physically calculated distance. The script does not change scene lighting permanently.

## Troubleshooting

- No buoyancy: confirm the prop has a non-kinematic Rigidbody and Collider, and that it enters the water trigger.
- Current/force not applied: confirm the trigger volume overlaps the Rigidbody collider and the Rigidbody is not kinematic.
- No underwater/fog effect: check that the Volume is assigned, local (not global), has a valid Profile, and the active render pipeline supports the overrides.
- No splash: check the target tag is on the collider object entering the trigger and the particle/audio references are assigned.
- Weather particles invisible: inspect the ParticleSystem renderer, simulation space, emission and camera layer settings.
- Day/night appears dark: configure the sunIntensity curve and sunColour gradient; check the directional light is enabled.
