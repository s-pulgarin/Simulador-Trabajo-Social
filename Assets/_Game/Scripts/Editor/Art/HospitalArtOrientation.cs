using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Collections;
using UnityEditor;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HospitalArtOrientation
    {
        static readonly Dictionary<string, float> Detected = new Dictionary<string, float>();
        static readonly Dictionary<string, float> FurnitureOffsets = new Dictionary<string, float>
        {
            { "Corkboard", 90f },
            { "hospital_bed", 0f },
            { "bedside_table", 0f },
            { "medicine_cabinet", 0f },
            { "ecg_cart", 0f },
            { "SM_LPI_Office_Desk_01", 0f },
            { "SM_LPI_Table_Coffee_01", 0f },
            { "SM_LPI_Storage_Wardrobe_01", 180f }
        };

        public static void BeginBuild()
        {
            Detected.Clear();
        }

        public static bool IsSeat(string asset)
        {
            var name = Path.GetFileNameWithoutExtension(asset ?? "").ToLowerInvariant();
            return name.Contains("seat_") || name.Contains("chair") || name.Contains("bench") ||
                name.Contains("stool") || name.Contains("sofa");
        }

        public static float Yaw(Vector3 direction)
        {
            return Mathf.Repeat(Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg, 360f);
        }

        public static float FaceYaw(Vector3 position, LayoutFaceTargetData target, float fallback)
        {
            var direction = new Vector3(target.x - position.x, 0f, target.z - position.z);
            return direction.sqrMagnitude < 0.000001f ? fallback : Yaw(direction);
        }

        public static Vector3 WallNormal(HospitalRoomData room, Vector3 point)
        {
            var distances = new[] { Mathf.Abs(point.x - room.x0), Mathf.Abs(point.x - room.x1),
                Mathf.Abs(point.z - room.z0), Mathf.Abs(point.z - room.z1) };
            var normals = new[] { Vector3.right, Vector3.left, Vector3.forward, Vector3.back };
            return normals[Array.IndexOf(distances, distances.Min())];
        }

        public static Vector3 MountPosition(HospitalRoomData room, Vector3 position, Vector3 size,
            float wallThickness)
        {
            var normal = WallNormal(room, position);
            var inset = wallThickness / 2f + 0.005f;
            if (normal.x > 0f) position.x = room.x0 + inset + size.x / 2f;
            if (normal.x < 0f) position.x = room.x1 - inset - size.x / 2f;
            if (normal.z > 0f) position.z = room.z0 + inset + size.z / 2f;
            if (normal.z < 0f) position.z = room.z1 - inset - size.z / 2f;
            return position;
        }

        public static float FurnitureOffset(string asset)
        {
            return FurnitureOffsets.TryGetValue(Path.GetFileNameWithoutExtension(asset ?? ""), out var offset)
                ? offset : 0f;
        }

        public static float SeatOffset(IReadOnlyList<Vector3> vertices)
        {
            if (vertices.Count == 0) throw new InvalidOperationException("Asiento sin vértices.");
            var bounds = new Bounds(vertices[0], Vector3.zero);
            foreach (var vertex in vertices) bounds.Encapsulate(vertex);
            var threshold = bounds.min.y + bounds.size.y * 0.55f;
            var massX = 0f;
            var massZ = 0f;
            foreach (var vertex in vertices.Where(vertex => vertex.y > threshold))
            {
                var height = (vertex.y - threshold) / Mathf.Max(bounds.size.y, 0.001f);
                massX += height * (vertex.x - bounds.center.x) / Mathf.Max(bounds.extents.x, 0.001f);
                massZ += height * (vertex.z - bounds.center.z) / Mathf.Max(bounds.extents.z, 0.001f);
            }
            if (Mathf.Max(Mathf.Abs(massX), Mathf.Abs(massZ)) < 0.001f)
            {
                Debug.LogWarning("Hospital orientación: respaldo simétrico/ausente; offset provisional 0°.");
                return 0f;
            }
            var back = Mathf.Abs(massX) > Mathf.Abs(massZ) ? Vector3.right * Mathf.Sign(massX) :
                Vector3.forward * Mathf.Sign(massZ);
            return Mathf.Repeat(-Yaw(-back), 360f);
        }

        public static Quaternion Rotation(HospitalElementData item)
        {
            if (!IsSeat(item.asset))
                return Quaternion.Euler(item.rotation.x, item.yaw + item.rotation.y +
                    FurnitureOffset(item.asset), item.rotation.z);
            if (!Detected.TryGetValue(item.asset, out var offset))
            {
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(item.asset);
                var vertices = new List<Vector3>();
                foreach (var filter in asset.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (filter.sharedMesh == null) continue;
                    using (var meshes = MeshUtility.AcquireReadOnlyMeshData(filter.sharedMesh))
                    {
                        var data = meshes[0];
                        using (var positions = new NativeArray<Vector3>(data.vertexCount, Allocator.Temp))
                        {
                            data.GetVertices(positions);
                            foreach (var position in positions)
                                vertices.Add(asset.transform.InverseTransformPoint(
                                    filter.transform.TransformPoint(position)));
                        }
                    }
                }
                offset = SeatOffset(vertices);
                Detected.Add(item.asset, offset);
                Debug.Log("Hospital orientación: " + item.asset + "; frontOffset=" + offset +
                    "°; respaldo local=" + (Quaternion.Euler(0f, -offset, 0f) * Vector3.back));
            }
            return Quaternion.Euler(item.rotation.x, item.yaw + item.rotation.y + offset, item.rotation.z);
        }
    }
}
