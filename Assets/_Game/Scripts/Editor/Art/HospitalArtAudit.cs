using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HospitalArtAudit
    {
        public static Vector3 Overlap(Bounds a, Bounds b)
        {
            return Vector3.Min(a.max, b.max) - Vector3.Max(a.min, b.min);
        }

        public static bool Intersects(Bounds a, Bounds b)
        {
            a.Expand(new Vector3(0f, -0.04f, 0f));
            b.Expand(new Vector3(0f, -0.04f, 0f));
            var overlap = Overlap(a, b);
            return overlap.x > 0.05f && overlap.y > 0.05f && overlap.z > 0.05f;
        }

        public static bool Allowed(HospitalElementData a, Bounds boundsA, HospitalElementData b, Bounds boundsB)
        {
            if (a.supportId == b.id && Mathf.Abs(boundsA.min.y - boundsB.max.y) <= 0.02f) return true;
            if (b.supportId == a.id && Mathf.Abs(boundsB.min.y - boundsA.max.y) <= 0.02f) return true;
            var seat = HospitalArtOrientation.IsSeat(a.asset) ? a : b;
            var table = seat == a ? b : a;
            var name = (table.asset ?? "").ToLowerInvariant();
            if (!HospitalArtOrientation.IsSeat(seat.asset) ||
                (!name.Contains("table") && !name.Contains("desk"))) return false;
            var overlap = Overlap(boundsA, boundsB);
            var direction = Quaternion.Euler(0f, seat.yaw, 0f) * Vector3.forward;
            var seatBounds = seat == a ? boundsA : boundsB;
            var tableBounds = seat == a ? boundsB : boundsA;
            return Vector3.Dot(tableBounds.center - seatBounds.center, direction) > 0f &&
                (Mathf.Abs(direction.x) > Mathf.Abs(direction.z) ? overlap.x : overlap.z) <= 0.3f;
        }

        public static Vector2 HeightRange(HospitalElementData item)
        {
            var name = (item.asset ?? "").ToLowerInvariant();
            if (HospitalArtOrientation.IsSeat(name)) return new Vector2(0.8f, 1.1f);
            if (name.Contains("office_desk")) return new Vector2(0.7f, 0.8f);
            if (name.Contains("hospital_bed")) return new Vector2(0.5f, 1f);
            if (name.Contains("heart_monitor")) return new Vector2(0.2f, 0.8f);
            if (name.Contains("medicine_cabinet")) return new Vector2(1.2f, 2.1f);
            return new Vector2(0.005f, 2.6f);
        }

        public static List<string> Inspect(HospitalLayoutData layout, IReadOnlyDictionary<string, Bounds> bounds)
        {
            var findings = new List<string>();
            var props = layout.elements.Where(item => HospitalArtComposer.IsComposedProp(item) &&
                bounds.ContainsKey(item.id)).ToArray();
            foreach (var item in props)
            {
                var actual = bounds[item.id];
                var expected = item.y;
                if (!string.IsNullOrEmpty(item.supportId) && bounds.ContainsKey(item.supportId))
                    expected = bounds[item.supportId].max.y;
                var deviation = actual.min.y - expected;
                if (Mathf.Abs(deviation) > 0.02f)
                    findings.Add(item.id + ": base desviada " + deviation.ToString("F3") + " m");
                var range = HeightRange(item);
                if (actual.size.y < range.x || actual.size.y > range.y)
                    findings.Add(item.id + ": altura " + actual.size.y.ToString("F3") +
                        " m; rango " + range);
                if ((item.asset ?? "").Contains("heart_monitor") && string.IsNullOrEmpty(item.supportId))
                    findings.Add(item.id + ": monitor sin soporte declarado");
                if (item.wallMounted)
                {
                    var room = layout.rooms.Single(candidate => candidate.id == item.room);
                    var mounted = HospitalArtOrientation.MountPosition(room, actual.center, actual.size,
                        layout.wallThickness);
                    if (Vector2.Distance(new Vector2(mounted.x, mounted.z),
                        new Vector2(actual.center.x, actual.center.z)) > 0.025f)
                        findings.Add(item.id + ": accesorio separado/enterrado en muro");
                }
            }
            for (var a = 0; a < props.Length; a++)
            {
                for (var b = a + 1; b < props.Length; b++)
                {
                    var left = props[a];
                    var right = props[b];
                    if (Intersects(bounds[left.id], bounds[right.id]) &&
                        !Allowed(left, bounds[left.id], right, bounds[right.id]))
                        findings.Add(left.id + " / " + right.id + ": intersección >5 cm");
                }
            }
            return findings;
        }

        public static void Report(HospitalLayoutData layout, Transform props)
        {
            var bounds = new Dictionary<string, Bounds>();
            foreach (var item in layout.elements.Where(HospitalArtComposer.IsComposedProp))
            {
                var root = props.Find("Prop_" + item.id);
                if (root != null) bounds.Add(item.id, HospitalArtGeometry.Bounds(root.gameObject));
            }
            var findings = Inspect(layout, bounds);
            var scene = string.IsNullOrEmpty(layout.scene) ? "Hospital" : layout.scene;
            foreach (var finding in findings) Debug.LogWarning(scene + " auditoría: " + finding);
            Debug.Log(scene + " auditoría: " + bounds.Count + " props; hallazgos=" + findings.Count +
                ". Arquitectura excluida; bounds reales; tolerancias base 2 cm/solape 5 cm.");
        }
    }
}
