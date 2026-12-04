using System.Collections.Generic;
using System.Linq;
using TMPro;
using TrabajoSocial.Editor.Art;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Scenes;
using UnityEngine;

namespace TrabajoSocial.Editor
{
    internal static class ProvisionalWorldBuilder
    {
        public static void Build(CaseDefinition definition, IList<LocationDef> locations,
            ProvisionalSceneWiring wiring, Material floor, Material wall, Material prop)
        {
            if (locations.Any(location => ProvisionalScenePlan.SceneFor(location.id) == "Hospital"))
            {
                BuildLayout(definition, locations, wiring, floor, wall, prop, "Hospital");
                return;
            }
            if (locations.Any(location => location.id == "home"))
            {
                BuildLayout(definition, locations, wiring, floor, wall, prop, "Home");
                return;
            }
            var geometry = new GameObject("ProvisionalGeometry").transform;
            geometry.SetParent(wiring.Root, false);
            var artMode = IsArtMode(wiring);
            var interactables = new GameObject("Interactables").transform;
            interactables.SetParent(wiring.Root, false);
            var cursor = 0f;
            var playerPlaced = false;
            foreach (var location in locations)
            {
                var plans = ProvisionalScenePlan.Interactions(definition, location.id);
                var width = Mathf.Max(10f, (plans.Count + 1) * 2.5f);
                var center = new Vector3(cursor + width * 0.5f, 0f, 0f);
                var room = new GameObject(location.id);
                room.transform.SetParent(geometry, false);
                var locationAnchors = new GameObject(location.id).transform;
                locationAnchors.SetParent(interactables, false);
                Cube(room.transform, "Suelo", center + new Vector3(0f, -0.15f, 0f),
                    new Vector3(width, 0.3f, 10f), floor);
                Cube(room.transform, "Pared fondo", center + new Vector3(0f, 1.5f, 5f),
                    new Vector3(width, 3f, 0.2f), wall);
                foreach (var sign in new[] { -1f, 1f })
                {
                    Cube(room.transform, "Pared lateral", center + new Vector3(sign * width * 0.5f, 1.5f, 0f),
                        new Vector3(0.2f, 3f, 10f), wall);
                    var segment = (width - 2f) * 0.5f;
                    Cube(room.transform, "Entrada abierta", center +
                        new Vector3(sign * (1f + segment * 0.5f), 1.5f, -5f),
                        new Vector3(segment, 3f, 0.2f), wall);
                }
                Cube(room.transform, "Dintel", center + new Vector3(0f, 2.7f, -5f),
                    new Vector3(2f, 0.6f, 0.2f), wall);
                Cube(room.transform, "Pasillo", center + new Vector3(0f, -0.15f, -7f),
                    new Vector3(width, 0.3f, 4f), floor);
                Cube(room.transform, "Pared pasillo", center + new Vector3(0f, 1.5f, -9f),
                    new Vector3(width, 3f, 0.2f), wall);
                var zoneRoot = new GameObject("LocationZone " + location.id);
                zoneRoot.transform.SetParent(locationAnchors, false);
                zoneRoot.transform.position = center + Vector3.up * 1.5f;
                var collider = zoneRoot.AddComponent<BoxCollider>();
                collider.isTrigger = true;
                collider.size = new Vector3(width - 0.2f, 3f, 9.8f);
                var zone = wiring.Consumer<LocationZone>(zoneRoot);
                SceneBuildSerialization.Set(zone, "locationId", location.id);
                SceneBuildSerialization.Set(zone, "composer", wiring.Composer);
                var spawn = center + new Vector3(0f, 0.05f, -2.8f);
                wiring.Spawn(locationAnchors, location.id, spawn);
                if (!playerPlaced || location.id == definition.startLocationId)
                {
                    wiring.Player.transform.position = spawn;
                    playerPlaced = true;
                }
                Label(room.transform, string.IsNullOrEmpty(location.name) ? location.id : location.name,
                    center + new Vector3(0f, 2.5f, 4.8f));
                for (var i = 0; i < plans.Count; i++)
                {
                    var position = center + new Vector3((i + 1f) * width / (plans.Count + 1f) - width / 2f,
                        0f, 2f);
                    Prop(locationAnchors, plans[i], position, wiring, prop, artMode: artMode);
                }
                cursor += width;
            }
            if (locations.Count == 0)
            {
                Cube(geometry, "Suelo provisional sin ubicaciones", new Vector3(0f, -0.15f, 0f),
                    new Vector3(12f, 0.3f, 12f), floor);
                wiring.Player.transform.position = Vector3.up * 0.05f;
            }
            else
            {
                foreach (var x in new[] { 0f, cursor })
                    Cube(geometry, "Extremo pasillo", new Vector3(x, 1.5f, -7f),
                        new Vector3(0.2f, 3f, 4f), wall);
            }
            geometry.gameObject.SetActive(!artMode);
        }

        static bool IsArtMode(ProvisionalSceneWiring wiring)
        {
            return wiring.Root.gameObject.scene.GetRootGameObjects().Any(root =>
                root.name == ProvisionalScenePartition.ArtRoot && root.transform.Find("_ArtMode") != null);
        }

        static void BuildLayout(CaseDefinition definition, IList<LocationDef> locations,
            ProvisionalSceneWiring wiring, Material floor, Material wall, Material prop, string scene)
        {
            var path = HospitalLayoutLoader.PathForScene(scene);
            var layout = HospitalLayoutLoader.Load(path);
            var errors = HospitalLayoutLoader.ValidatePlan(layout, definition, scene);
            if (errors.Count > 0)
                throw new System.IO.InvalidDataException(path + ": " + string.Join("; ", errors));
            var geometry = new GameObject("ProvisionalGeometry").transform;
            geometry.SetParent(wiring.Root, false);
            var interactables = new GameObject("Interactables").transform;
            interactables.SetParent(wiring.Root, false);
            var artMode = IsArtMode(wiring);
            foreach (var room in layout.rooms)
            {
                var center = new Vector3((room.x0 + room.x1) / 2f, -0.15f, (room.z0 + room.z1) / 2f);
                Cube(geometry, room.id + " floor", center,
                    new Vector3(room.x1 - room.x0, 0.3f, room.z1 - room.z0), floor);
            }
            foreach (var sign in layout.elements.Where(item => item.type == "sign"))
            {
                Label(geometry, sign.text, sign.Position);
                geometry.GetChild(geometry.childCount - 1).rotation = Quaternion.Euler(0f, sign.yaw, 0f);
            }
            foreach (var element in layout.elements.Where(item =>
                item.type == "wall" || item.type == "window" || item.type == "door" || item.type == "passage"))
            {
                var segment = new GameObject(element.id).transform;
                segment.SetParent(geometry, false);
                segment.position = element.Position;
                segment.rotation = Quaternion.Euler(0f, element.yaw, 0f);
                if (element.type == "passage")
                {
                    var width = element.openingWidth > 0f ? element.openingWidth : layout.passageWidth;
                    var total = element.openingWidth > 0f ? element.Size.x : layout.moduleSize;
                    var height = element.openingHeight > 0f ? element.openingHeight : 2.4f;
                    var side = (total - width) / 2f;
                    foreach (var sign in new[] { -1f, 1f })
                        LocalWall(segment, new Vector3(sign * (width + side) / 2f,
                            layout.ceilingHeight / 2f, 0f),
                            new Vector3(side, layout.ceilingHeight, layout.wallThickness), wall);
                    LocalWall(segment, new Vector3(0f, (height + layout.ceilingHeight) / 2f, 0f),
                        new Vector3(width, layout.ceilingHeight - height, layout.wallThickness), wall);
                }
                else
                    LocalWall(segment, Vector3.up * layout.ceilingHeight / 2f,
                        scene == "Home" ? element.Size :
                            new Vector3(layout.moduleSize, layout.ceilingHeight, layout.wallThickness), wall);
            }
            var placed = false;
            foreach (var location in locations)
            {
                var room = layout.rooms.FirstOrDefault(item => item.locationId == location.id);
                var zone = layout.zones.SingleOrDefault(item => item.locationId == location.id);
                var parent = new GameObject(location.id).transform;
                parent.SetParent(interactables, false);
                if (zone != null)
                {
                    BuildLocation(definition, location, parent, new Vector3(zone.center.x, 0f, zone.center.z),
                        zone.size.x + 0.4f, zone.size.z + 0.4f, zone.spawn, zone.spawnYaw, wiring, ref placed);
                    var zoneObject = parent.Find("LocationZone " + location.id);
                    zoneObject.position = zone.center;
                    zoneObject.GetComponent<BoxCollider>().size = zone.size;
                }
                else if (room == null)
                {
                    Debug.LogWarning(HospitalLayoutLoader.LayoutPath + ": sin habitación " + location.id +
                        "; se usa distribución provisional.");
                    var fallbackGeometry = new GameObject("Fallback " + location.id).transform;
                    fallbackGeometry.SetParent(geometry, false);
                    var fallbackCenter = new Vector3(30f + locations.IndexOf(location) * 30f, 0f, 0f);
                    Cube(fallbackGeometry, "Suelo fallback", fallbackCenter + Vector3.down * 0.15f,
                        new Vector3(20f, 0.3f, 10f), floor);
                    BuildLocation(definition, location, parent, fallbackCenter, 20f, 10f,
                        fallbackCenter + new Vector3(0f, 0f, -2.8f), 0f, wiring, ref placed);
                }
                else
                    BuildLocation(definition, location, parent,
                        new Vector3((room.x0 + room.x1) / 2f, 0f, (room.z0 + room.z1) / 2f),
                        room.x1 - room.x0, room.z1 - room.z0, room.spawn, room.spawnYaw, wiring, ref placed);
                var plans = ProvisionalScenePlan.Interactions(definition, location.id);
                for (var i = 0; i < plans.Count; i++)
                {
                    var item = HospitalLayoutLoader.Anchor(layout, location.id, plans[i].LayoutKey);
                    var center = room == null ? new Vector3(30f + locations.IndexOf(location) * 30f, 0f, 0f) :
                        new Vector3((room.x0 + room.x1) / 2f, 0f, (room.z0 + room.z1) / 2f);
                    var position = center + new Vector3((i - (plans.Count - 1) / 2f) * 2.5f, 0f, 2f);
                    if (item == null)
                        Debug.LogWarning(path + ": " + location.id + "/" +
                            plans[i].AnchorName + ": falta " + plans[i].LayoutKey + "; fallback provisional.");
                    Prop(parent, plans[i], position, wiring, prop, item, artMode);
                    var alternate = layout.elements.SingleOrDefault(element =>
                        element.anchorKey == plans[i].LayoutKey + "_Alt");
                    if (alternate != null)
                    {
                        var anchor = new GameObject("Anchor_Alt");
                        anchor.transform.SetParent(parent.Find(plans[i].AnchorName), false);
                        var bounds = HospitalLayoutClearance.InteractionBounds(alternate);
                        anchor.transform.SetPositionAndRotation(bounds.center, alternate.Rotation);
                        var size = Quaternion.Inverse(alternate.Rotation) * bounds.size;
                        anchor.AddComponent<BoxCollider>().size = new Vector3(
                            Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z));
                    }
                }
            }
            if (scene == "Home") BuildRoutes(layout, definition, wiring.Root);
            geometry.gameObject.SetActive(!artMode);
        }

        static void BuildRoutes(HospitalLayoutData layout, CaseDefinition definition, Transform parent)
        {
            var routes = new GameObject("HomeRoutes").transform;
            routes.SetParent(parent, false);
            foreach (var plan in ProvisionalScenePlan.Interactions(definition, "home"))
            {
                var route = layout.routes.Single(item => item.anchorKey == plan.LayoutKey);
                var root = new GameObject(plan.AnchorName).transform;
                root.SetParent(routes, false);
                for (var i = 0; i < route.points.Count; i++)
                {
                    var waypoint = new GameObject("Waypoint_" + i).transform;
                    waypoint.SetParent(root, false);
                    waypoint.position = route.points[i];
                }
            }
        }

        static void LocalWall(Transform parent, Vector3 position, Vector3 size, Material material)
        {
            var cube = Cube(parent, "Wall", parent.TransformPoint(position), size, material);
            cube.transform.rotation = parent.rotation;
        }

        static void BuildLocation(CaseDefinition definition, LocationDef location, Transform parent,
            Vector3 center, float width, float depth, Vector3 spawn, float yaw,
            ProvisionalSceneWiring wiring, ref bool placed)
        {
            var root = new GameObject("LocationZone " + location.id);
            root.transform.SetParent(parent, false);
            root.transform.position = center + Vector3.up * 1.5f;
            var collider = root.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(width - 0.4f, 3f, depth - 0.4f);
            var zone = wiring.Consumer<LocationZone>(root);
            SceneBuildSerialization.Set(zone, "locationId", location.id);
            SceneBuildSerialization.Set(zone, "composer", wiring.Composer);
            wiring.Spawn(parent, location.id, spawn, yaw);
            if (!placed || location.id == definition.startLocationId)
            {
                wiring.Player.transform.SetPositionAndRotation(spawn, Quaternion.Euler(0f, yaw, 0f));
                placed = true;
            }
        }

        static void Prop(Transform parent, ProvisionalInteraction plan, Vector3 position,
            ProvisionalSceneWiring wiring, Material material, HospitalElementData element = null, bool artMode = false)
        {
            var character = plan.Kind == ProvisionalInteractionKind.Character;
            var root = new GameObject(plan.AnchorName);
            root.transform.SetParent(parent, false);
            root.transform.position = position + Vector3.up;
            var scale = character ? new Vector3(0.75f, 1.8f, 0.75f) :
                plan.Kind == ProvisionalInteractionKind.Door ? new Vector3(1f, 2f, 0.3f) :
                plan.Kind == ProvisionalInteractionKind.Phone ? new Vector3(0.35f, 0.3f, 0.35f) :
                new Vector3(1.4f, 0.3f, 0.8f);
            root.AddComponent<BoxCollider>().size = scale;
            if (element != null)
            {
                position = element.Position;
                root.transform.position = position;
                root.transform.rotation = Quaternion.identity;
                var bounds = HospitalLayoutClearance.InteractionBounds(element);
                var box = root.GetComponent<BoxCollider>();
                box.size = bounds.size;
                box.center = bounds.center - element.Position;
                scale = box.size;
            }
            var visual = new GameObject("ProvisionalVisual");
            visual.transform.SetParent(root.transform, false);
            visual.SetActive(!artMode);
            var mesh = GameObject.CreatePrimitive(character ? PrimitiveType.Capsule : PrimitiveType.Cube);
            mesh.name = "Mesh";
            mesh.transform.SetParent(visual.transform, false);
            mesh.transform.localScale = character ? new Vector3(scale.x, scale.y * 0.5f, scale.z) : scale;
            if (element != null)
            {
                mesh.transform.localPosition = root.GetComponent<BoxCollider>().center;
            }
            Object.DestroyImmediate(mesh.GetComponent<Collider>());
            mesh.GetComponent<Renderer>().sharedMaterial = material;
            wiring.Interactable(root, plan);
            if (plan.Kind == ProvisionalInteractionKind.Meeting)
            {
                Cube(visual.transform, "Silla reunión", position + new Vector3(0f, 0.5f, 1f),
                    new Vector3(0.6f, 0.15f, 0.6f), material);
                Cube(visual.transform, "Respaldo reunión", position + new Vector3(0f, 0.9f, 1.3f),
                    new Vector3(0.6f, 0.8f, 0.15f), material);
                foreach (var side in new[] { -0.5f, 0.5f })
                    Cube(visual.transform, "Pata escritorio", position + new Vector3(side, 0.45f, 0f),
                        new Vector3(0.1f, 0.9f, 0.6f), material);
            }
            Label(visual.transform, plan.Label, position + new Vector3(0f, 2.4f, -0.3f));
        }

        static GameObject Cube(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(parent, false);
            cube.transform.position = position;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = material;
            return cube;
        }

        static void Label(Transform parent, string value, Vector3 position)
        {
            var label = new GameObject("Etiqueta").AddComponent<TextMeshPro>();
            label.transform.SetParent(parent, false);
            label.transform.position = position;
            label.font = TMP_Settings.defaultFontAsset;
            label.text = value;
            label.fontSize = 2f;
            label.alignment = TextAlignmentOptions.Center;
            label.richText = false;
            label.rectTransform.sizeDelta = new Vector2(2.4f, 0.8f);
        }
    }
}
