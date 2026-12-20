using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Monko.Generation
{
    /// <summary>
    /// Generates a walkable cave network as a single interior mesh.
    /// The cave is the union of rounded tunnel segments; marching tetrahedra
    /// extracts the wall surface so branches merge into the main passage.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
    public class ProceduralCaveGenerator : MonoBehaviour
    {
        [Header("Generation")]
        [Min(0)] public int seed = 12345;
        public bool generateOnStart = true;
        [Min(3)] public int mainTunnelSegments = 26;
        [Min(0)] public int branchCount = 8;
        [Min(2)] public int branchSegments = 12;

        [Header("Tunnel Shape")]
        [Min(0.5f)] public float segmentLength = 12f;
        [Min(1f)] public float mainTunnelRadius = 6.5f;
        [Min(0f)] public float branchRadius = 5f;
        [Range(0f, 1f)] public float radiusVariation = 0.18f;
        [Range(0f, 45f)] public float turnVariation = 18f;
        [Range(0f, 20f)] public float verticalVariation = 7f;

        [Header("Open Chambers")]
        [Min(0)] public int chamberCount = 5;
        [Min(8f)] public float chamberRadius = 15f;
        [Range(0f, 1f)] public float chamberVerticalVariation = 0.35f;

        [Header("Underground Water")]
        public bool generateWaterPools = true;
        [Range(0.1f, 0.9f)] public float waterHeightInChamber = 0.32f;
        public Color waterColour = new Color(0.08f, 0.48f, 0.62f, 0.72f);
        [Min(0f)] public float waterPlaneInset = 1.5f;
        public Material waterMaterial;

        [Header("Mesh Quality")]
        [Min(0.35f)] public float voxelSize = 1.8f;
        [Min(10000)] public int maximumGridPoints = 180000;
        public bool createMeshCollider = true;
        public Material caveMaterial;

        private struct TunnelSegment
        {
            public Vector3 A;
            public Vector3 B;
            public float RadiusA;
            public float RadiusB;

            public TunnelSegment(Vector3 a, Vector3 b, float radiusA, float radiusB)
            {
                A = a;
                B = b;
                RadiusA = radiusA;
                RadiusB = radiusB;
            }
        }

        private static readonly int[,] Tetrahedra =
        {
            { 0, 5, 1, 6 },
            { 0, 1, 2, 6 },
            { 0, 2, 3, 6 },
            { 0, 3, 7, 6 },
            { 0, 7, 4, 6 },
            { 0, 4, 5, 6 }
        };

        private static readonly int[,] TetraEdges =
        {
            { 0, 1 }, { 0, 2 }, { 0, 3 },
            { 1, 2 }, { 1, 3 }, { 2, 3 }
        };

        private Mesh generatedMesh;\n        private Material generatedWaterMaterial;\n        private readonly List<Vector3> generatedChambers = new List<Vector3>();\n        private readonly List<GameObject> generatedExtras = new List<GameObject>();

        private void Start()
        {
            if (generateOnStart)
                Generate();
        }

        private void OnValidate()
        {
            mainTunnelSegments = Mathf.Max(3, mainTunnelSegments);
            branchCount = Mathf.Max(0, branchCount);
            branchSegments = Mathf.Max(2, branchSegments);
            segmentLength = Mathf.Max(0.5f, segmentLength);
            mainTunnelRadius = Mathf.Max(1f, mainTunnelRadius);
            branchRadius = Mathf.Max(0.5f, branchRadius);
            voxelSize = Mathf.Max(0.35f, voxelSize);
            maximumGridPoints = Mathf.Max(10000, maximumGridPoints);
        }

        [ContextMenu("Generate Cave")]
        public void Generate()
        {
            ClearGeneratedExtras();\n            List<TunnelSegment> segments = BuildTunnelNetwork();
            if (segments.Count == 0)
                return;

            Bounds bounds = CalculateBounds(segments);
            Vector3 min = bounds.min;
            Vector3 max = bounds.max;

            // Clip the first end of the main passage at the mesh boundary to create
            // an open entrance instead of a rounded, sealed tunnel end.
            min.z = -0.25f;

            float resolution = voxelSize;
            int sx, sy, sz;
            CalculateGridSize(min, max, resolution, out sx, out sy, out sz);

            long pointCount = (long)sx * sy * sz;
            if (pointCount > maximumGridPoints)
            {
                float scale = Mathf.Pow((float)pointCount / maximumGridPoints, 1f / 3f);
                resolution *= scale * 1.03f;
                CalculateGridSize(min, max, resolution, out sx, out sy, out sz);
                Debug.LogWarning("Cave grid was larger than the configured limit. Voxel size was increased to " + resolution.ToString("F2") + " to keep generation manageable.", this);
            }

            float[] field = new float[sx * sy * sz];
            for (int z = 0; z < sz; z++)
            {
                for (int y = 0; y < sy; y++)
                {
                    for (int x = 0; x < sx; x++)
                    {
                        Vector3 point = min + new Vector3(x * resolution, y * resolution, z * resolution);
                        field[GridIndex(x, y, z, sx, sy)] = SampleField(point, segments);
                    }
                }
            }

            List<Vector3> vertices = new List<Vector3>();
            List<Vector3> normals = new List<Vector3>();
            List<int> triangles = new List<int>();
            BuildSurface(field, min, resolution, sx, sy, sz, segments, vertices, normals, triangles);

            if (vertices.Count == 0)
            {
                Debug.LogWarning("Cave generation produced no surface. Try increasing the tunnel radius or reducing voxel size.", this);
                return;
            }

            Mesh mesh = new Mesh();
            mesh.name = "Generated Cave";
            mesh.indexFormat = vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();

            MeshFilter filter = GetComponent<MeshFilter>();
            MeshRenderer renderer = GetComponent<MeshRenderer>();
            MeshCollider meshCollider = GetComponent<MeshCollider>();

            if (generatedMesh != null)
            {
                if (Application.isPlaying)
                    Destroy(generatedMesh);
                else
                    DestroyImmediate(generatedMesh);
            }

            generatedMesh = mesh;
            filter.sharedMesh = mesh;
            if (caveMaterial != null)
                renderer.sharedMaterial = caveMaterial;

            if (createMeshCollider)
            {
                meshCollider.sharedMesh = null;
                meshCollider.sharedMesh = mesh;
            }
            else
            {
                meshCollider.sharedMesh = null;
            }

            if (generateWaterPools)\n                GenerateWaterFeatures();\n\n            Debug.Log("Large cave generated: " + segments.Count + " tunnel/chamber volumes, " + vertices.Count / 3 + " surface triangles, " + generatedExtras.Count + " water features, voxel size " + resolution.ToString("F2") + ".", this);
        }

        [ContextMenu("Clear Generated Cave")]
        public void ClearGeneratedCave()
        {
            ClearGeneratedExtras();\n            GetComponent<MeshFilter>().sharedMesh = null;
            GetComponent<MeshCollider>().sharedMesh = null;
            if (generatedMesh != null)
            {
                if (Application.isPlaying)
                    Destroy(generatedMesh);
                else
                    DestroyImmediate(generatedMesh);
                generatedMesh = null;
            }
        }

        private List<TunnelSegment> BuildTunnelNetwork()
        {
            System.Random random = new System.Random(seed);
            List<TunnelSegment> segments = new List<TunnelSegment>();
            List<Vector3> mainPath = new List<Vector3>();

            BuildPath(Vector3.zero, Vector3.forward, mainTunnelSegments, mainTunnelRadius, random, segments, mainPath);

            for (int branch = 0; branch < branchCount; branch++)
            {
                if (mainPath.Count < 5)
                    break;

                int startIndex = random.Next(2, mainPath.Count - 2);
                Vector3 origin = mainPath[startIndex];
                Vector3 forward = (mainPath[startIndex + 1] - mainPath[startIndex - 1]).normalized;
                float yaw = (float)(random.NextDouble() * 130.0 - 65.0);
                float pitch = (float)(random.NextDouble() * 18.0 - 9.0);
                Vector3 direction = Quaternion.Euler(pitch, yaw, 0f) * forward;

                BuildPath(origin, direction, branchSegments, branchRadius, random, segments, null);
            }

            return segments;
        }

        private void BuildPath(Vector3 start, Vector3 initialDirection, int count, float baseRadius,
            System.Random random, List<TunnelSegment> output, List<Vector3> pathPoints)
        {
            Vector3 position = start;
            Vector3 direction = initialDirection.normalized;
            float previousRadius = baseRadius * RandomRadiusMultiplier(random);

            if (pathPoints != null)
                pathPoints.Add(position);

            for (int i = 0; i < count; i++)
            {
                float yaw = (float)(random.NextDouble() * 2.0 - 1.0) * turnVariation;
                float pitch = (float)(random.NextDouble() * 2.0 - 1.0) * verticalVariation;
                direction = (Quaternion.Euler(pitch, yaw, 0f) * direction).normalized;

                Vector3 next = position + direction * segmentLength;
                float nextRadius = baseRadius * RandomRadiusMultiplier(random);
                output.Add(new TunnelSegment(position, next, previousRadius, nextRadius));

                position = next;
                previousRadius = nextRadius;
                if (pathPoints != null)
                    pathPoints.Add(position);
            }
        }

        private float RandomRadiusMultiplier(System.Random random)
        {
            double variation = (random.NextDouble() * 2.0 - 1.0) * radiusVariation;
            return 1f + (float)variation;
        }

        private Bounds CalculateBounds(List<TunnelSegment> segments)
        {
            Vector3 min = segments[0].A;
            Vector3 max = segments[0].A;

            for (int i = 0; i < segments.Count; i++)
            {
                TunnelSegment segment = segments[i];
                float radius = Mathf.Max(segment.RadiusA, segment.RadiusB) + voxelSize * 2f;
                Vector3 padding = Vector3.one * radius;
                min = Vector3.Min(min, Vector3.Min(segment.A - padding, segment.B - padding));
                max = Vector3.Max(max, Vector3.Max(segment.A + padding, segment.B + padding));
            }

            return new Bounds((min + max) * 0.5f, max - min);
        }

        private static void CalculateGridSize(Vector3 min, Vector3 max, float resolution,
            out int sx, out int sy, out int sz)
        {
            sx = Mathf.Max(2, Mathf.CeilToInt((max.x - min.x) / resolution) + 1);
            sy = Mathf.Max(2, Mathf.CeilToInt((max.y - min.y) / resolution) + 1);
            sz = Mathf.Max(2, Mathf.CeilToInt((max.z - min.z) / resolution) + 1);
        }

        private static int GridIndex(int x, int y, int z, int sx, int sy)
        {
            return x + sx * (y + sy * z);
        }

        private static float SampleField(Vector3 point, List<TunnelSegment> segments)
        {
            float best = float.NegativeInfinity;

            for (int i = 0; i < segments.Count; i++)
            {
                TunnelSegment segment = segments[i];
                Vector3 ab = segment.B - segment.A;
                float lengthSquared = ab.sqrMagnitude;
                float t = lengthSquared > 0.0001f
                    ? Mathf.Clamp01(Vector3.Dot(point - segment.A, ab) / lengthSquared)
                    : 0f;

                Vector3 closest = segment.A + ab * t;
                float radius = Mathf.Lerp(segment.RadiusA, segment.RadiusB, t);
                float insideValue = radius - Vector3.Distance(point, closest);
                if (insideValue > best)
                    best = insideValue;
            }

            return best;
        }


        private void GenerateWaterFeatures()
        {
            if (generatedChambers.Count == 0)
                return;

            Material mat = waterMaterial != null ? waterMaterial : GetDefaultWaterMaterial();
            for (int i = 0; i < generatedChambers.Count; i++)
            {
                Vector3 centre = generatedChambers[i];
                float radius = chamberRadius * 0.72f;
                float surfaceY = centre.y - chamberRadius * (1f - waterHeightInChamber);
                GameObject pool = new GameObject("Cave Water Pool " + (i + 1));
                pool.transform.SetParent(transform, false);
                pool.transform.localPosition = new Vector3(centre.x, surfaceY, centre.z);
                pool.transform.localRotation = Quaternion.identity;
                MeshFilter filter = pool.AddComponent<MeshFilter>();
                MeshRenderer renderer = pool.AddComponent<MeshRenderer>();
                filter.sharedMesh = CreateWaterDisc(radius - waterPlaneInset);
                renderer.sharedMaterial = mat;
                generatedExtras.Add(pool);

                // A soft cyan point light gives the water a readable edge in dark caves.
                GameObject glow = new GameObject("Water Glow " + (i + 1));
                glow.transform.SetParent(transform, false);
                glow.transform.localPosition = new Vector3(centre.x, surfaceY + 0.15f, centre.z);
                Light light = glow.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = new Color(0.12f, 0.62f, 0.78f);
                light.intensity = 1.1f;
                light.range = radius * 1.4f;
                generatedExtras.Add(glow);
            }
        }

        private Material CreateDefaultWaterMaterial()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.name = "Generated Cave Water";\n            generatedWaterMaterial = material;
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", waterColour);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", waterColour);
            if (material.HasProperty("_Surface"))
                material.SetFloat("_Surface", 1f);
            if (material.HasProperty("_Blend"))
                material.SetFloat("_Blend", 0f);
            if (material.HasProperty("_Mode"))
            {
                material.SetFloat("_Mode", 3f);
                material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetInt("_ZWrite", 0);
                material.EnableKeyword("_ALPHABLEND_ON");
                material.renderQueue = 3000;
            }
            return material;
        }

        private static Mesh CreateWaterDisc(float radius)
        {
            int sides = 48;
            Vector3[] vertices = new Vector3[sides + 1];
            Vector2[] uv = new Vector2[sides + 1];
            int[] triangles = new int[sides * 3];
            vertices[0] = Vector3.zero;
            uv[0] = new Vector2(0.5f, 0.5f);
            for (int i = 0; i < sides; i++)
            {
                float angle = Mathf.PI * 2f * i / sides;
                float x = Mathf.Cos(angle) * radius;
                float z = Mathf.Sin(angle) * radius;
                vertices[i + 1] = new Vector3(x, 0f, z);
                uv[i + 1] = new Vector2(0.5f + x / (radius * 2f), 0.5f + z / (radius * 2f));
                int next = (i + 1) % sides;
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = next + 1;
            }
            Mesh mesh = new Mesh();
            mesh.name = "Cave Water Surface";
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            return mesh;
        }

        private void ClearGeneratedExtras()
        {
            for (int i = generatedExtras.Count - 1; i >= 0; i--)
            {
                GameObject item = generatedExtras[i];
                if (item != null)
                {
                    MeshFilter filter = item.GetComponent<MeshFilter>();
                    if (filter != null && filter.sharedMesh != null)
                    {
                        if (Application.isPlaying) Destroy(filter.sharedMesh);
                        else DestroyImmediate(filter.sharedMesh);
                    }
                    if (Application.isPlaying) Destroy(item);
                    else DestroyImmediate(item);
                }
            }
            generatedExtras.Clear();
        }

        private void BuildSurface(float[] field, Vector3 min, float resolution, int sx, int sy, int sz,
            List<TunnelSegment> segments, List<Vector3> vertices, List<Vector3> normals, List<int> triangles)
        {
            Vector3[] cubePoints = new Vector3[8];
            float[] cubeValues = new float[8];
            Vector3[] tetraPoints = new Vector3[4];
            float[] tetraValues = new float[4];
            Vector3[] intersections = new Vector3[4];
            float[] intersectionAngles = new float[4];

            for (int z = 0; z < sz - 1; z++)
            {
                for (int y = 0; y < sy - 1; y++)
                {
                    for (int x = 0; x < sx - 1; x++)
                    {
                        SetCubeCorner(0, x, y, z, field, min, resolution, sx, sy, cubePoints, cubeValues);
                        SetCubeCorner(1, x + 1, y, z, field, min, resolution, sx, sy, cubePoints, cubeValues);
                        SetCubeCorner(2, x + 1, y + 1, z, field, min, resolution, sx, sy, cubePoints, cubeValues);
                        SetCubeCorner(3, x, y + 1, z, field, min, resolution, sx, sy, cubePoints, cubeValues);
                        SetCubeCorner(4, x, y, z + 1, field, min, resolution, sx, sy, cubePoints, cubeValues);
                        SetCubeCorner(5, x + 1, y, z + 1, field, min, resolution, sx, sy, cubePoints, cubeValues);
                        SetCubeCorner(6, x + 1, y + 1, z + 1, field, min, resolution, sx, sy, cubePoints, cubeValues);
                        SetCubeCorner(7, x, y + 1, z + 1, field, min, resolution, sx, sy, cubePoints, cubeValues);

                        for (int t = 0; t < 6; t++)
                        {
                            for (int corner = 0; corner < 4; corner++)
                            {
                                int cubeIndex = Tetrahedra[t, corner];
                                tetraPoints[corner] = cubePoints[cubeIndex];
                                tetraValues[corner] = cubeValues[cubeIndex];
                            }

                            PolygoniseTetra(tetraPoints, tetraValues, intersections, intersectionAngles, resolution, segments, vertices, normals, triangles);
                        }
                    }
                }
            }
        }

        private static void SetCubeCorner(int corner, int x, int y, int z, float[] field,
            Vector3 min, float resolution, int sx, int sy, Vector3[] points, float[] values)
        {
            points[corner] = min + new Vector3(x * resolution, y * resolution, z * resolution);
            values[corner] = field[GridIndex(x, y, z, sx, sy)];
        }

        private static void PolygoniseTetra(Vector3[] points, float[] values, Vector3[] intersections,
            float[] intersectionAngles, float resolution, List<TunnelSegment> segments,
            List<Vector3> vertices, List<Vector3> normals, List<int> triangles)
        {
            int count = 0;
            for (int edge = 0; edge < 6; edge++)
            {
                int a = TetraEdges[edge, 0];
                int b = TetraEdges[edge, 1];
                bool insideA = values[a] >= 0f;
                bool insideB = values[b] >= 0f;

                if (insideA == insideB)
                    continue;

                float denominator = values[a] - values[b];
                float t = Mathf.Abs(denominator) > 0.000001f ? values[a] / denominator : 0.5f;
                intersections[count++] = Vector3.LerpUnclamped(points[a], points[b], t);
            }

            if (count < 3)
                return;

            if (count == 4)
            {
                Vector3 centre = (intersections[0] + intersections[1] + intersections[2] + intersections[3]) * 0.25f;
                Vector3 normal = EstimateGradient(centre, resolution, segments);
                if (normal.sqrMagnitude < 0.0001f)
                    normal = Vector3.up;
                normal.Normalize();

                Vector3 axis = Vector3.Cross(normal, Vector3.up);
                if (axis.sqrMagnitude < 0.001f)
                    axis = Vector3.Cross(normal, Vector3.right);
                axis.Normalize();
                Vector3 secondAxis = Vector3.Cross(normal, axis).normalized;

                for (int i = 0; i < 4; i++)
                    intersectionAngles[i] = Mathf.Atan2(Vector3.Dot(intersections[i] - centre, secondAxis), Vector3.Dot(intersections[i] - centre, axis));

                for (int i = 1; i < 4; i++)
                {
                    Vector3 point = intersections[i];
                    float angle = intersectionAngles[i];
                    int j = i - 1;
                    while (j >= 0 && intersectionAngles[j] > angle)
                    {
                        intersections[j + 1] = intersections[j];
                        intersectionAngles[j + 1] = intersectionAngles[j];
                        j--;
                    }
                    intersections[j + 1] = point;
                    intersectionAngles[j + 1] = angle;
                }

                AddOrientedTriangle(intersections[0], intersections[1], intersections[2], resolution, segments, vertices, normals, triangles);
                AddOrientedTriangle(intersections[0], intersections[2], intersections[3], resolution, segments, vertices, normals, triangles);
            }
            else
            {
                AddOrientedTriangle(intersections[0], intersections[1], intersections[2], resolution, segments, vertices, normals, triangles);
            }
        }

        private static void AddOrientedTriangle(Vector3 a, Vector3 b, Vector3 c, float resolution,
            List<TunnelSegment> segments, List<Vector3> vertices, List<Vector3> normals, List<int> triangles)
        {
            Vector3 centre = (a + b + c) / 3f;
            Vector3 inward = EstimateGradient(centre, resolution, segments);
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), inward) < 0f)
            {
                Vector3 swap = b;
                b = c;
                c = swap;
            }

            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            Vector3 normalA = EstimateGradient(a, resolution, segments);
            Vector3 normalB = EstimateGradient(b, resolution, segments);
            Vector3 normalC = EstimateGradient(c, resolution, segments);
            normals.Add(normalA.sqrMagnitude > 0.0001f ? normalA.normalized : inward.normalized);
            normals.Add(normalB.sqrMagnitude > 0.0001f ? normalB.normalized : inward.normalized);
            normals.Add(normalC.sqrMagnitude > 0.0001f ? normalC.normalized : inward.normalized);
            triangles.Add(start);
            triangles.Add(start + 1);
            triangles.Add(start + 2);
        }

        private static Vector3 EstimateGradient(Vector3 point, float resolution, List<TunnelSegment> segments)
        {
            float step = Mathf.Max(0.05f, resolution * 0.25f);
            float x = SampleField(point + Vector3.right * step, segments) - SampleField(point - Vector3.right * step, segments);
            float y = SampleField(point + Vector3.up * step, segments) - SampleField(point - Vector3.up * step, segments);
            float z = SampleField(point + Vector3.forward * step, segments) - SampleField(point - Vector3.forward * step, segments);
            return new Vector3(x, y, z);
        }
    }
}