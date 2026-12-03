using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HospitalArtPose
    {
        public static Vector3 FaceForward(GameObject model)
        {
            var head = FindBone(model.transform, "Head");
            var eyes = model.GetComponentsInChildren<Transform>(true)
                .Where(item => item.name.IndexOf("Eye", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    item.GetComponent<Renderer>() != null).ToArray();
            if (head == null || eyes.Length == 0)
            {
                throw new InvalidOperationException(model.name + ": no se puede medir el forward facial.");
            }
            var center = eyes.Aggregate(Vector3.zero, (sum, eye) => sum + eye.position) / eyes.Length;
            var direction = center - head.position;
            direction.y = 0f;
            return direction.normalized;
        }

        public static float BedMargin(Bounds body, Bounds bed)
        {
            return Mathf.Min(body.min.x - bed.min.x, bed.max.x - body.max.x,
                body.min.z - bed.min.z, bed.max.z - body.max.z);
        }

        public static Bounds PosedBounds(GameObject model)
        {
            var result = new Bounds();
            var first = true;
            foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
            {
                if (renderer is SkinnedMeshRenderer skin)
                {
                    var mesh = new Mesh();
                    try
                    {
                        skin.BakeMesh(mesh);
                        foreach (var vertex in mesh.vertices)
                        {
                            var point = skin.transform.TransformPoint(vertex);
                            if (first)
                            {
                                result = new Bounds(point, Vector3.zero);
                                first = false;
                            }
                            result.Encapsulate(point);
                        }
                    }
                    finally
                    {
                        UnityEngine.Object.DestroyImmediate(mesh);
                    }
                }
                else
                {
                    if (first)
                    {
                        result = renderer.bounds;
                        first = false;
                    }
                    result.Encapsulate(renderer.bounds);
                }
            }
            return result;
        }

        public static void ValidateBedBounds(Bounds body, Bounds bed, float mattress)
        {
            if (BedMargin(body, bed) < 0.019f || body.min.y < mattress + 0.009f)
            {
                throw new InvalidOperationException("Elena: cuerpo/pies fuera de cama o bajo colchón. " +
                    "Cuerpo=" + body + "; cama=" + bed + "; colchón=" + mattress);
            }
        }

        public static void FitOnBed(GameObject model, GameObject bed, float mattress)
        {
            var body = PosedBounds(model);
            var limits = HospitalArtGeometry.Bounds(bed);
            const float margin = 0.02f;
            if (body.size.x > limits.size.x - margin * 2f || body.size.z > limits.size.z - margin * 2f)
            {
                throw new InvalidOperationException("Elena: pose demasiado ancha/larga para la cama.");
            }
            var x = Mathf.Clamp(body.center.x, limits.min.x + body.extents.x + margin,
                limits.max.x - body.extents.x - margin);
            var z = Mathf.Clamp(body.center.z, limits.min.z + body.extents.z + margin,
                limits.max.z - body.extents.z - margin);
            model.transform.position += new Vector3(x - body.center.x,
                Mathf.Max(0f, mattress + 0.01f - body.min.y), z - body.center.z);
        }

        public static Vector3 LegDirection(float elevation)
        {
            var radians = elevation * Mathf.Deg2Rad;
            return new Vector3(0f, -Mathf.Cos(radians), Mathf.Sin(radians));
        }

        public static Transform FindBone(Transform root, string name)
        {
            return root.GetComponentsInChildren<Transform>(true).FirstOrDefault(candidate =>
            {
                var actual = candidate.name;
                var separator = actual.LastIndexOf(':');
                return string.Equals(actual.Substring(separator + 1), name, StringComparison.OrdinalIgnoreCase);
            });
        }

        public static float MattressHeight(GameObject bed)
        {
            var bounds = HospitalArtGeometry.Bounds(bed);
            var areas = new Dictionary<int, float>();
            foreach (var filter in bed.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh = filter.sharedMesh;
                if (mesh == null)
                {
                    continue;
                }
                // MeshUtility permite leer la malla importada sin modificar su importador.
                var vertices = UnityEditor.MeshUtility.AcquireReadOnlyMeshData(mesh);
                try
                {
                    var data = vertices[0];
                    using (var positions = new Unity.Collections.NativeArray<Vector3>(data.vertexCount,
                        Unity.Collections.Allocator.Temp))
                    {
                        data.GetVertices(positions);
                        for (var submesh = 0; submesh < data.subMeshCount; submesh++)
                        {
                            var sub = data.GetSubMesh(submesh);
                            if (sub.topology != MeshTopology.Triangles)
                            {
                                continue;
                            }
                            using (var indices = new Unity.Collections.NativeArray<int>(sub.indexCount,
                                Unity.Collections.Allocator.Temp))
                            {
                                data.GetIndices(indices, submesh);
                                for (var index = 0; index < indices.Length; index += 3)
                                {
                                    var a = filter.transform.TransformPoint(positions[indices[index]]);
                                    var b = filter.transform.TransformPoint(positions[indices[index + 1]]);
                                    var c = filter.transform.TransformPoint(positions[indices[index + 2]]);
                                    var center = (a + b + c) / 3f;
                                    var cross = Vector3.Cross(b - a, c - a);
                                    if (cross.normalized.y < 0.98f ||
                                        center.y < bounds.min.y + 0.35f || center.y > bounds.max.y - 0.15f)
                                    {
                                        continue;
                                    }
                                    var key = Mathf.RoundToInt(center.y * 100f);
                                    areas.TryGetValue(key, out var area);
                                    areas[key] = area + cross.magnitude * 0.5f;
                                }
                            }
                        }
                    }
                }
                finally
                {
                    vertices.Dispose();
                }
            }
            if (areas.Count == 0)
            {
                throw new InvalidOperationException(
                    "Elena: no se pudo medir la superficie del colchón de " + bed.name);
            }
            return areas.OrderByDescending(pair => pair.Value)
                .ThenByDescending(pair => pair.Key).First().Key / 100f;
        }
    }
}
