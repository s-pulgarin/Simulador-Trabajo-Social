using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HospitalLayoutClearance
    {
        public static Bounds InteractionBounds(HospitalElementData item)
        {
            if (item.type == "door" && (item.anchorKey ?? string.Empty).EndsWith("_Alt"))
            {
                var right = item.Rotation * Vector3.right * 1.24f;
                var forward = item.Rotation * Vector3.forward * 1.1f;
                var size = new Vector3(Mathf.Abs(right.x) + Mathf.Abs(forward.x), 2.4f,
                    Mathf.Abs(right.z) + Mathf.Abs(forward.z));
                return new Bounds(item.Position + Vector3.up * 1.2f +
                    item.Rotation * Vector3.forward * 0.5f, size);
            }
            if (item.interactionSize.sqrMagnitude > 0f)
            {
                return new Bounds(item.Position + item.interactionOffset, item.interactionSize);
            }
            if (item.type == "character")
            {
                var seated = item.anchorKey == "Npc_elena";
                var size = seated ? new Vector3(1.4f, 1.2f, 1f) : new Vector3(1f, 1.8f, 1f);
                return new Bounds(item.Position + Vector3.up * (seated ? 1.25f : 0.9f), size);
            }
            var prop = item.WorldSize;
            return new Bounds(item.Position + Vector3.up * prop.y / 2f,
                new Vector3(prop.x + 0.1f, Mathf.Max(1f, prop.y + 0.1f), prop.z + 0.1f));
        }

        public static List<string> Validate(HospitalLayoutData layout)
        {
            if (layout.scene == "Home") return HomeLayoutClearance.Validate(layout);
            var errors = new List<string>();
            foreach (var item in layout.elements)
            {
                if (item.type == "prop" && item.y < 1.9f)
                {
                    Check(layout, item, new Bounds(item.Position + Vector3.up * item.WorldSize.y / 2f,
                        item.WorldSize), "prop", errors);
                }
                if (!string.IsNullOrEmpty(item.anchorKey))
                {
                    Check(layout, item, InteractionBounds(item), "anclaje", errors);
                }
            }
            errors.AddRange(ValidateDoctorSpace(layout));
            return errors;
        }

        public static float PropDistance(HospitalElementData person, HospitalElementData prop)
        {
            var size = prop.WorldSize;
            var dx = Mathf.Max(0f, Mathf.Abs(person.x - prop.x) - size.x / 2f);
            var dz = Mathf.Max(0f, Mathf.Abs(person.z - prop.z) - size.z / 2f);
            return new Vector2(dx, dz).magnitude;
        }

        public static List<string> ValidateDoctorSpace(HospitalLayoutData layout)
        {
            var errors = new List<string>();
            var doctor = layout.elements.SingleOrDefault(item => item.anchorKey == "Npc_doctor");
            if (doctor == null)
            {
                return errors;
            }
            foreach (var prop in layout.elements.Where(item => item.room == doctor.room &&
                item.type == "prop" && item.WorldSize.y > 0.3f))
            {
                var minimum = prop.asset.EndsWith("/SM_LPI_Office_Desk_01.prefab") ? 0.6f : 0.8f;
                var distance = PropDistance(doctor, prop);
                if (distance < minimum - 0.001f)
                {
                    errors.Add(doctor.id + ": espacio médico insuficiente ante " + prop.id +
                        " (" + distance.ToString("F3") + " m)");
                }
            }
            return errors;
        }

        static void Check(HospitalLayoutData layout, HospitalElementData item, Bounds bounds,
            string kind, List<string> errors)
        {
            var rect = Rect.MinMaxRect(bounds.min.x, bounds.min.z, bounds.max.x, bounds.max.z);
            foreach (var passage in layout.elements.Where(candidate => candidate.type == "passage"))
            {
                var room = layout.rooms.FirstOrDefault(candidate => candidate.id == passage.room);
                if (room == null)
                {
                    continue;
                }
                if (rect.Overlaps(Lane(room, passage)))
                {
                    errors.Add(item.id + ": " + kind + " invade carril " + passage.id);
                }
                if (!string.IsNullOrEmpty(room.locationId) &&
                    SegmentDistance(rect, new Vector2(room.spawn.x, room.spawn.z),
                        new Vector2(passage.x, passage.z)) < 0.5f)
                {
                    errors.Add(item.id + ": " + kind + " invade ruta spawn " + room.id);
                }
            }
            foreach (var room in layout.rooms.Where(candidate => !string.IsNullOrEmpty(candidate.locationId)))
            {
                var spawn = new Vector2(room.spawn.x, room.spawn.z);
                if (Vector2.Distance(spawn, Closest(rect, spawn)) < 0.5f)
                {
                    errors.Add(item.id + ": " + kind + " invade spawn " + room.id);
                }
            }
        }

        public static Rect Lane(HospitalRoomData room, HospitalElementData passage)
        {
            if (Mathf.Abs(Mathf.Sin(passage.yaw * Mathf.Deg2Rad)) < 0.01f)
            {
                var z = Mathf.Abs(passage.z - room.z0) < 0.01f ? passage.z : passage.z - 2f;
                return new Rect(passage.x - 0.9f, z, 1.8f, 2f);
            }
            var x = Mathf.Abs(passage.x - room.x0) < 0.01f ? passage.x : passage.x - 2f;
            return new Rect(x, passage.z - 0.9f, 2f, 1.8f);
        }

        static Vector2 Closest(Rect rect, Vector2 point)
        {
            return new Vector2(Mathf.Clamp(point.x, rect.xMin, rect.xMax),
                Mathf.Clamp(point.y, rect.yMin, rect.yMax));
        }

        static float SegmentDistance(Rect rect, Vector2 start, Vector2 end)
        {
            var delta = end - start;
            var length = delta.magnitude;
            var box = new Bounds(new Vector3(rect.center.x, 0f, rect.center.y),
                new Vector3(rect.width, 2f, rect.height));
            if (length > 0.001f && box.IntersectRay(new Ray(new Vector3(start.x, 0f, start.y),
                new Vector3(delta.x, 0f, delta.y).normalized), out var distance) && distance <= length)
            {
                return 0f;
            }
            var result = Mathf.Min(Vector2.Distance(start, Closest(rect, start)),
                Vector2.Distance(end, Closest(rect, end)));
            foreach (var corner in new[] { rect.min, rect.max,
                new Vector2(rect.xMin, rect.yMax), new Vector2(rect.xMax, rect.yMin) })
            {
                var t = length > 0.001f ? Mathf.Clamp01(Vector2.Dot(corner - start, delta) /
                    delta.sqrMagnitude) : 0f;
                result = Mathf.Min(result, Vector2.Distance(corner, start + delta * t));
            }
            return result;
        }
    }
}
