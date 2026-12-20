# Batch 5 — Procedural Cave Generation

A seeded runtime cave generator for Unity 6. The expanded layout is roughly five times the original route length, with wide branching passages, large open chambers, generated underground water pools and cyan pool lighting. It builds an interior wall mesh and optional MeshCollider for GorillaLocomotion-style exploration.

## Files

- `Runtime/Generation/ProceduralCaveGenerator.cs`

Namespace: `Monko.Generation`

No Photon PUN 2 or GorillaLocomotion API is required by this generator. It creates ordinary Unity geometry, so it can be used in another Unity project too.

## Quick setup

1. Create an empty GameObject in a test scene, for example `Generated Cave`.
2. Add `ProceduralCaveGenerator`. Unity automatically adds the required MeshFilter, MeshRenderer and MeshCollider.
3. Assign a cave rock material to **Cave Material**. A simple opaque URP Lit or Standard material is fine.
4. Keep **Generate On Start** enabled to build the cave when entering Play Mode, or disable it and use the component context menu **Generate Cave**.
5. Press Play. The entrance starts near the GameObject origin and the main tunnel runs generally forward.
6. Move the GameObject to place the cave in your level. Use a scale of (1, 1, 1) while tuning it; change the generation values rather than scaling the object heavily.
7. If players should collide with the cave walls, keep **Create Mesh Collider** enabled.

## Inspector settings

| Setting | What it changes |
|---|---|
| Seed | Same seed and settings produce the same layout. Change it for a different cave. |
| Main Tunnel Segments | Number of connected sections in the main passage. |\n| Chamber Count | Number of large open caverns added along the main route. |\n| Chamber Radius | Approximate radius of each open cavern. |\n| Chamber Vertical Variation | How far chamber centres can shift above/below the route. |\n| Generate Water Pools | Adds a shallow water surface and cyan point light in each generated chamber. |\n| Water Height In Chamber | Controls the water surface height relative to the chamber. |\n| Water Colour | Tint and transparency of generated water. |\n| Water Material | Optional custom material; leave empty to create a simple transparent material. |
| Branch Count | Number of side passages to grow from the main route. |
| Branch Segments | Length of each branch, measured in sections. |
| Segment Length | Approximate distance between path points. |
| Main Tunnel Radius | Width/height scale of the main passage. |
| Branch Radius | Width/height scale of side passages. |
| Radius Variation | Random variation in tunnel size. |
| Turn Variation | Maximum random horizontal turn per section. |
| Vertical Variation | Maximum random pitch change per section. |
| Voxel Size | Mesh detail. Smaller values create more geometry and take longer to generate. |
| Maximum Grid Points | Safety limit for the 3D sampling grid. The generator increases voxel size if the grid would exceed this limit. |
| Cave Material | Material used by the generated wall mesh. |
| Create Mesh Collider | Adds collision to the generated cave surface. |

## Example configuration

The default preset is now a large exploration layout: 26 main sections at 12 units each (about 312 units of main route), 8 branches, 5 open chambers and water pools. The old route was about 70 units, so the new main route is approximately 4.5 times longer; the overall playable area grows further through the branches and chambers. Use this preset as a starting point:

- Seed: `7421`
- Main Tunnel Segments: `16`
- Branch Count: `3`
- Branch Segments: `6`
- Segment Length: `5`
- Main Tunnel Radius: `3.5`
- Branch Radius: `2.5`
- Voxel Size: `0.8`

To make a tighter horror cave, reduce the radii to around 2–2.5 and use more branches. To make a large social/exploration cave, increase the main radius and segment count. Increase Chamber Count/Radius for more open areas, or disable Generate Water Pools if you want dry caverns.

## Changing the namespace for your own project

The script uses:

```csharp
namespace Monko.Generation
{
    public class ProceduralCaveGenerator : MonoBehaviour
    {
        // ...
    }
}
```

You can keep that namespace, or rename it to one used by your project, for example `MyGame.WorldGeneration`.

1. Change `namespace Monko.Generation` to `namespace MyGame.WorldGeneration`.
2. Search your project for `using Monko.Generation;` and replace it with `using MyGame.WorldGeneration;`.
3. Update any fully qualified references such as `Monko.Generation.ProceduralCaveGenerator`.
4. Keep the file named `ProceduralCaveGenerator.cs` while the public class is named `ProceduralCaveGenerator`.
5. Do not remove `using UnityEngine;` or `using UnityEngine.Rendering;`; those are Unity namespaces, not MONKO namespaces.

The namespace does not need to match the folder name. If you remove the namespace wrapper entirely, remove or update all references to it too.

## Expanded cave layout and water\n\nThe generator adds spherical chamber volumes to the same scalar field as the tunnels, so the walls open into large connected rooms. Each chamber can receive a circular water surface and a cyan point light. Water is decorative only: it has no swimming, buoyancy, ripple simulation, sound or underwater post-processing. Assign a custom transparent material through **Water Material** if your render pipeline needs a specific shader setup.\n\nThe default scale is much larger than the original. Because the mesh samples a 3D volume, a five-times-longer cave can use substantially more memory and CPU even when the voxel size is increased. Test generation time and headset performance early; for production, consider editor-time baking and chunked meshes.\n\n## How the generator works

It creates a deterministic network of rounded tunnel segments from the seed. A 3D scalar field represents the walkable empty space. Marching tetrahedra extracts the boundary of that space into a mesh. Because the tunnel segments are combined into one field, branch passages join the main passage rather than being separate disconnected tube objects.

The first passage is clipped at the mesh boundary to form an entrance. The far ends of generated branches are closed naturally by the rounded tunnel ends.

## Important notes and limitations

- This is runtime mesh generation, not an editor-time cave painting tool.
- Generation can take a few seconds on slower VR hardware. Generate once at scene startup or bake/save the resulting mesh in an editor workflow for production.
- Lower **Voxel Size** means more detail but substantially more CPU time, memory and mesh triangles. With the expanded layout, start around 1.5–2.0. Smaller values create more geometry and take longer to generate.
- The generator creates cave walls/collision, broad cavern chambers, simple flat water pools and cyan pool lights. It does not generate realistic flowing water, underwater swimming physics, rocks, stalactites, props, NavMesh or cave decorations; those need separate systems.
- The output is local geometry. It is not automatically synchronised by Photon. For multiplayer, generate from identical settings/seed on every client or generate once and distribute a baked asset; do not send the full mesh over RPC.
- The generated mesh is one surface. Very large caves may need multiple chunks to stay within VR performance budgets.
- This code has been source-reviewed but has not been compiled or play-tested inside Unity in this environment. Test it in a small scene before using it in your main map.

## Troubleshooting

- **No mesh appears:** check the Console, increase tunnel radius, and reduce voxel size. Make sure the GameObject has a valid material assigned.
- **Cave is too blocky:** reduce Voxel Size gradually (for example, 1.0 to 0.8).
- **Generation takes too long:** increase Voxel Size, reduce segment/branch counts, or lower Maximum Grid Points.
- **Walls have no collision:** enable Create Mesh Collider and ensure the cave object is not on an ignored collision layer.
- **Cave is dark inside:** add lights or baked lighting and use a material with an appropriate interior colour/normal response.
