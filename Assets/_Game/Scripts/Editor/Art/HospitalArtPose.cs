using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HospitalArtPose
    {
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
