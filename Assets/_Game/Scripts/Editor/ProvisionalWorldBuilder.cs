using System.Collections.Generic;
using TMPro;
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
            var geometry = new GameObject("ProvisionalGeometry").transform;
            geometry.SetParent(wiring.Root, false);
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
                    Prop(locationAnchors, plans[i], position, wiring, prop);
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
        }

        static void Prop(Transform parent, ProvisionalInteraction plan, Vector3 position,
            ProvisionalSceneWiring wiring, Material material)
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
            var visual = new GameObject("ProvisionalVisual");
            visual.transform.SetParent(root.transform, false);
            var mesh = GameObject.CreatePrimitive(character ? PrimitiveType.Capsule : PrimitiveType.Cube);
            mesh.name = "Mesh";
            mesh.transform.SetParent(visual.transform, false);
            mesh.transform.localScale = character ? new Vector3(scale.x, scale.y * 0.5f, scale.z) : scale;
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
