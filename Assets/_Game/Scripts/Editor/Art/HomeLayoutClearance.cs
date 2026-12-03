using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HomeLayoutClearance
    {
        public static List<string> Validate(HospitalLayoutData layout)
        {
            var errors = new List<string>();
            ValidateStructure(layout, errors);
            var blockers = layout.elements.Where(IsObstacle).ToArray();
            foreach (var passage in layout.elements.Where(item => item.type == "passage"))
            {
                var width = passage.id == "entry" ? 1f : 0.9f;
                var lane = new Rect(passage.x - width / 2f, passage.z - 0.6f, width, 1.2f);
                foreach (var item in blockers.Where(item => item != passage && item.type != "wall"))
                {
                    if (lane.Overlaps(Footprint(item)))
                        errors.Add(item.id + ": bloquea carril " + passage.id);
                }
            }
            foreach (var item in layout.elements.Where(item => !string.IsNullOrEmpty(item.anchorKey)))
            {
                var routes = layout.routes.Where(route => route.anchorKey == item.anchorKey).ToArray();
                if (routes.Length != 1 || routes[0].points == null || routes[0].points.Count < 2)
                {
                    errors.Add(item.id + ": falta ruta unica spawn/anclaje");
                    continue;
                }
                var points = routes[0].points;
                var zone = layout.zones.FirstOrDefault(candidate => candidate.locationId == "home");
                if (zone == null || Vector3.Distance(points[0], zone.spawn) > 0.01f)
                    errors.Add(item.id + ": ruta no empieza en spawn");
                var standing = points[points.Count - 1];
                var bounds = HospitalLayoutClearance.InteractionBounds(item);
                var eye = standing + Vector3.up * 1.6f;
                if (Vector3.Distance(eye, bounds.ClosestPoint(eye)) > 2f)
                    errors.Add(item.id + ": distancia de interaccion mayor que 2 m");
                for (var i = 0; i < points.Count; i++)
                {
                    if (!IsInside(layout, points[i])) errors.Add(item.id + ": ruta fuera de suelo");
                    foreach (var obstacle in blockers)
                    {
                        var rect = Footprint(obstacle);
                        var start = i == 0 ? points[0] : points[i - 1];
                        if (SegmentDistance(rect, start, points[i]) < 0.35f - 0.001f)
                            errors.Add(item.id + ": ruta/espacio libre 0.7 m bloqueado por " + obstacle.id);
                    }
                }
                var target = bounds.ClosestPoint(eye);
                foreach (var obstacle in blockers.Where(candidate => candidate != item &&
                    candidate.type == "wall"))
                {
                    var wall = PhysicalBounds(obstacle);
                    var delta = target - eye;
                    if (wall.IntersectRay(new Ray(eye, delta.normalized), out var distance) &&
                        distance < delta.magnitude - 0.01f)
                        errors.Add(item.id + ": linea de vision bloqueada por " + obstacle.id);
                }
            }
            foreach (var person in layout.elements.Where(item => item.type == "character"))
            {
                foreach (var prop in layout.elements.Where(item => (item.type == "prop" || item.type == "wall") &&
                    item.id != person.seatId && item.y < 1.9f && item.WorldSize.y > 0.3f))
                {
                    if (HospitalLayoutClearance.PropDistance(person, prop) < 0.8f - 0.001f)
                        errors.Add(person.id + ": espacio 0.8 m insuficiente ante " + prop.id);
                }
            }
            return errors;
        }

        static void ValidateStructure(HospitalLayoutData layout, List<string> errors)
        {
            if (Mathf.Abs(layout.ceilingHeight - 2.6f) > 0.001f)
                errors.Add("Home: techo debe medir 2.6 m");
            var people = layout.elements.Where(item => item.type == "character").ToArray();
            if (people.Length != 2 || people.Count(item => item.characterIndex == 8 &&
                item.anchorKey == "Npc_joaquin") != 1 || people.Count(item => item.characterIndex == 7 &&
                item.anchorKey == "Npc_neighbor") != 1)
                errors.Add("Home: personajes deben ser unicamente Joaquin 8 y vecina 7");
            foreach (var wall in layout.elements.Where(item => item.type == "wall"))
            {
                var rect = Footprint(wall);
                if (rect.yMin < 4f && rect.yMax > 4f && rect.xMax > 0.2f && rect.xMin < 8.8f &&
                    rect.width > rect.height)
                    errors.Add(wall.id + ": muro entre sala y hall");
            }
            foreach (var subzone in layout.subzones)
            {
                var room = layout.rooms.SingleOrDefault(candidate => candidate.id == subzone.room);
                if (room == null || subzone.x0 >= subzone.x1 || subzone.z0 >= subzone.z1 ||
                    !room.Contains(subzone.x0, subzone.z0) || !room.Contains(subzone.x1, subzone.z1))
                    errors.Add(subzone.id + ": subzona fuera de habitacion");
            }
            var zones = layout.zones.Where(zone => zone.locationId == "home").ToArray();
            if (zones.Length != 1)
            {
                errors.Add("home: requiere una zona unica");
                return;
            }
            var zoneBounds = new Bounds(zones[0].center, zones[0].size);
            foreach (var room in layout.rooms)
            {
                foreach (var point in new[] { new Vector3(room.x0, 1f, room.z0),
                    new Vector3(room.x1, 1f, room.z1) })
                    if (!zoneBounds.Contains(point)) errors.Add(room.id + ": fuera de LocationZone home");
            }
            if (!zoneBounds.Contains(zones[0].spawn + Vector3.up))
                errors.Add("home: spawn fuera de LocationZone");
        }

        public static Bounds PhysicalBounds(HospitalElementData item)
        {
            var bounds = new Bounds(item.Position + Vector3.up * item.WorldSize.y / 2f, item.WorldSize);
            if (item.type == "character") return HospitalLayoutClearance.InteractionBounds(item);
            if (!string.IsNullOrEmpty(item.anchorKey))
                bounds.Encapsulate(HospitalLayoutClearance.InteractionBounds(item));
            return bounds;
        }

        static bool IsObstacle(HospitalElementData item)
        {
            return item.y < 1.9f && item.WorldSize.y > 0.08f &&
                (item.type == "wall" || item.type == "prop" || item.type == "character" ||
                    item.type == "procedural_cane");
        }

        static Rect Footprint(HospitalElementData item)
        {
            var bounds = PhysicalBounds(item);
            return Rect.MinMaxRect(bounds.min.x, bounds.min.z, bounds.max.x, bounds.max.z);
        }

        static bool IsInside(HospitalLayoutData layout, Vector3 point)
        {
            return layout.rooms.Any(room => room.Contains(point.x, point.z));
        }

        static float SegmentDistance(Rect rect, Vector3 start, Vector3 end)
        {
            // Sample at 2 cm; subtract one sample length so the test is conservative at corners.
            var count = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(start, end) / 0.02f));
            var distance = float.MaxValue;
            for (var i = 0; i <= count; i++)
            {
                var point = Vector3.Lerp(start, end, (float)i / count);
                var dx = Mathf.Max(rect.xMin - point.x, 0f, point.x - rect.xMax);
                var dz = Mathf.Max(rect.yMin - point.z, 0f, point.z - rect.yMax);
                distance = Mathf.Min(distance, new Vector2(dx, dz).magnitude);
            }
            return distance - 0.01f;
        }
    }
}
