using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TrabajoSocial.Domain;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HospitalLayoutLoader
    {
        public const string LayoutPath = "Assets/_Art/Layouts/hospital_layout.json";

        public static HospitalLayoutData Load(string path = LayoutPath)
        {
            var layout = JsonUtility.FromJson<HospitalLayoutData>(File.ReadAllText(path).TrimStart('\uFEFF'));
            var errors = Validate(layout);
            if (errors.Count > 0) throw new InvalidDataException(path + ": " + string.Join("; ", errors));
            return layout;
        }

        public static HospitalElementData Anchor(HospitalLayoutData layout, string locationId, string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            return layout.elements.SingleOrDefault(item => item.anchorKey == key &&
                layout.rooms.Any(room => room.id == item.room && room.locationId == locationId));
        }

        public static bool IsFallback(HospitalLayoutData layout, string locationId, string key)
        {
            return layout.fallbacks.Any(item => item.locationId == locationId &&
                (item.anchorKey == "*" || item.anchorKey == key));
        }

        public static List<string> Validate(HospitalLayoutData layout, Func<string, bool> exists = null)
        {
            var errors = new List<string>();
            if (layout == null || layout.schemaVersion != 1 || layout.rooms == null || layout.elements == null ||
                layout.fallbacks == null)
            {
                errors.Add("layout/schemaVersion: esquema inválido");
                return errors;
            }
            exists = exists ?? File.Exists;
            if (layout.ceilingHeight <= 0f || layout.moduleSize <= 0f || layout.passageWidth <= 0f)
                errors.Add("layout: dimensiones inválidas");
            foreach (var group in layout.rooms.GroupBy(room => room.id).Where(group => group.Count() > 1))
                errors.Add("rooms/" + group.Key + ": ID duplicado");
            foreach (var group in layout.elements.GroupBy(item => item.id).Where(group => group.Count() > 1))
                errors.Add("elements/" + group.Key + ": ID duplicado");
            foreach (var group in layout.elements.Where(item => !string.IsNullOrEmpty(item.anchorKey))
                .GroupBy(item => item.anchorKey).Where(group => group.Count() > 1))
                errors.Add("anchors/" + group.Key + ": clave duplicada");
            foreach (var room in layout.rooms)
            {
                if (room.x0 >= room.x1 || room.z0 >= room.z1) errors.Add(room.id + ": rectángulo inválido");
                if (!string.IsNullOrEmpty(room.locationId) && !room.Contains(room.spawn.x, room.spawn.z, 0.2f))
                    errors.Add(room.id + ": spawn fuera de habitación");
                foreach (var other in layout.rooms.Where(other => other != room))
                    if (Mathf.Min(room.x1, other.x1) > Mathf.Max(room.x0, other.x0) + 0.001f &&
                        Mathf.Min(room.z1, other.z1) > Mathf.Max(room.z0, other.z0) + 0.001f)
                        errors.Add(room.id + "/" + other.id + ": habitaciones solapadas");
            }
            foreach (var item in layout.elements)
            {
                var room = layout.rooms.FirstOrDefault(candidate => candidate.id == item.room);
                if (room == null)
                {
                    errors.Add(item.id + ": habitación desconocida " + item.room);
                    continue;
                }
                if (!room.Contains(item.x, item.z)) errors.Add(item.id + ": posición fuera de habitación");
                if (item.characterIndex != 0 && (item.characterIndex < 1 || item.characterIndex > 10))
                    errors.Add(item.id + ": characterIndex fuera de 1..10");
                if (item.type == "character" && item.characterIndex == 0)
                    errors.Add(item.id + ": falta characterIndex");
                if (item.collider != "none" && item.collider != "box" && item.collider != "auto")
                    errors.Add(item.id + ": collider desconocido");
                if (!string.IsNullOrEmpty(item.asset) &&
                    (!item.asset.StartsWith("Assets/_Art/Imported/", StringComparison.Ordinal) ||
                        item.asset.Contains("..") || !exists(item.asset)))
                    errors.Add(item.id + ": asset no existe bajo Imported: " + item.asset);
                if (item.scale.x <= 0f || item.scale.y <= 0f || item.scale.z <= 0f)
                    errors.Add(item.id + ": escala inválida");
                if (item.type == "passage") ValidatePassage(layout, room, item, errors);
                if (item.type == "prop" || item.type == "character") ValidateProp(layout, room, item, errors);
            }
            errors.AddRange(HospitalLayoutClearance.Validate(layout));
            return errors;
        }

        public static List<string> ValidatePlan(HospitalLayoutData layout, CaseDefinition definition)
        {
            var errors = new List<string>();
            foreach (var location in definition.locations)
            {
                var fallback = IsFallback(layout, location.id, "*");
                if (!fallback && !layout.rooms.Any(room => room.locationId == location.id))
                    errors.Add(location.id + ": no tiene habitación ni fallback");
                foreach (var plan in ProvisionalScenePlan.Interactions(definition, location.id))
                {
                    var item = Anchor(layout, location.id, plan.LayoutKey);
                    if (item == null && !IsFallback(layout, location.id, plan.LayoutKey))
                        errors.Add(location.id + "/" + plan.AnchorName + ": falta " + plan.LayoutKey);
                }
            }
            return errors;
        }

        static void ValidatePassage(HospitalLayoutData layout, HospitalRoomData room,
            HospitalElementData item, List<string> errors)
        {
            var horizontal = Mathf.Abs(Mathf.Sin(item.yaw * Mathf.Deg2Rad)) < 0.01f;
            var cardinal = Near(item.yaw / 90f, Mathf.Round(item.yaw / 90f));
            var coordinate = horizontal ? item.x : item.z;
            var onWall = horizontal ? Near(item.z, room.z0) || Near(item.z, room.z1) :
                Near(item.x, room.x0) || Near(item.x, room.x1);
            var within = horizontal ? item.x - 1f >= room.x0 && item.x + 1f <= room.x1 :
                item.z - 1f >= room.z0 && item.z + 1f <= room.z1;
            if (!cardinal || !onWall || !within || !Near((coordinate - layout.moduleSize / 2f) / layout.moduleSize,
                Mathf.Round((coordinate - layout.moduleSize / 2f) / layout.moduleSize)))
                errors.Add(item.id + ": vano fuera de muro/rejilla");
        }

        static void ValidateProp(HospitalLayoutData layout, HospitalRoomData room,
            HospitalElementData item, List<string> errors)
        {
            var size = item.type == "character" ? HospitalLayoutClearance.InteractionBounds(item).size :
                item.WorldSize;
            if (!room.Contains(item.x - size.x / 2f, item.z - size.z / 2f) ||
                !room.Contains(item.x + size.x / 2f, item.z + size.z / 2f))
                errors.Add(item.id + ": bounds fuera de habitación");
            foreach (var passage in layout.elements.Where(candidate => candidate.type == "passage"))
            {
                var horizontal = Mathf.Abs(Mathf.Sin(passage.yaw * Mathf.Deg2Rad)) < 0.01f;
                var halfX = horizontal ? layout.passageWidth / 2f : 0.6f;
                var halfZ = horizontal ? 0.6f : layout.passageWidth / 2f;
                if (Mathf.Abs(item.x - passage.x) < halfX + size.x / 2f &&
                    Mathf.Abs(item.z - passage.z) < halfZ + size.z / 2f)
                    errors.Add(item.id + ": bloquea vano " + passage.id);
            }
            // Reserva continua de 1.4 m hasta la última puerta; el extremo este es aparcamiento.
            if (room.id == "corridor" && item.y < 2.2f && item.x - size.x / 2f < 16f &&
                item.x + size.x / 2f > 1f && item.z + size.z / 2f > 0.3f &&
                item.z - size.z / 2f < 1.7f)
                errors.Add(item.id + ": invade circulación libre de 1.4 m");
        }

        static bool Near(float a, float b) => Mathf.Abs(a - b) < 0.001f;
    }
}
