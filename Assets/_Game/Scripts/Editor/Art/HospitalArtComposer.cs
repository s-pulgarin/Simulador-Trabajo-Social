using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace TrabajoSocial.Editor.Art
{
    public static class HospitalArtComposer
    {
        const string ArtRoot = "[ART] Persistent";
        const string FunctionalRoot = "[GENERATED] Functional";

        [MenuItem("Tools/Trabajo Social/Art/Build Hospital Art")]
        public static void BuildHospitalArt()
        {
            BuildSceneArt("Hospital");
        }

        [MenuItem("Tools/Trabajo Social/Art/Build Home Art")]
        public static void BuildHomeArt()
        {
            BuildSceneArt("Home");
        }

        static void BuildSceneArt(string sceneName)
        {
            var home = sceneName == "Home";
            var scene = SceneManager.GetActiveScene();
            if (scene.name != sceneName || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build " + sceneName + " Art: abrir " + sceneName + " en modo edición.");
                return;
            }
            var layout = HospitalLayoutLoader.Load(HospitalLayoutLoader.PathForScene(sceneName));
            ValidateAssets(layout);
            if (Shader.Find("Universal Render Pipeline/Lit") == null || TMP_Settings.defaultFontAsset == null)
            {
                Debug.LogError(sceneName + " Art: faltan shader URP Lit o fuente TMP predeterminada.");
                return;
            }
            HospitalArtMaterials.BeginBuild();
            HospitalArtOrientation.BeginBuild();
            if (home) HomeArtMaterials.GeneratePalette();
            var persistent = scene.GetRootGameObjects().SingleOrDefault(root => root.name == ArtRoot);
            if (persistent == null)
            {
                persistent = new GameObject(ArtRoot);
                SceneManager.MoveGameObjectToScene(persistent, scene);
            }
            var previous = persistent.transform.Find("_Composed");
            if (previous != null)
            {
                UnityEngine.Object.DestroyImmediate(previous.gameObject);
            }
            if (persistent.transform.Find("_ArtMode") == null)
            {
                HospitalArtGeometry.Group("_ArtMode", persistent.transform);
            }
            var composed = HospitalArtGeometry.Group("_Composed", persistent.transform);
            // El layout está expresado en coordenadas mundiales, incluso si ART fue trasladado a mano.
            composed.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            composed.localScale = new Vector3(1f / persistent.transform.lossyScale.x,
                1f / persistent.transform.lossyScale.y, 1f / persistent.transform.lossyScale.z);
            var architecture = HospitalArtGeometry.Group("Architecture", composed);
            var props = HospitalArtGeometry.Group("Props", composed);
            var characters = HospitalArtGeometry.Group("Characters", composed);
            var lighting = HospitalArtGeometry.Group("Lighting", composed);
            var signage = HospitalArtGeometry.Group("Signage", composed);
            try
            {
                if (home) HomeArtArchitecture.Build(layout, architecture);
                else BuildArchitecture(layout, architecture);
                foreach (var item in layout.elements.Where(IsComposedProp))
                {
                    var anchor = HospitalArtGeometry.Group("Prop_" + item.id, props);
                    anchor.position = item.Position;
                    var instance = string.IsNullOrEmpty(item.asset) ?
                        (home ? HomeArtDetails.Build(item, anchor) : HospitalArtDetails.Build(item, anchor)) :
                        HospitalArtGeometry.Instantiate(item.asset, anchor, "Visual",
                            item.Position, HospitalArtOrientation.Rotation(item), item.scale);
                    if (item.wallMounted)
                    {
                        var room = layout.rooms.Single(candidate => candidate.id == item.room);
                        var target = HospitalArtOrientation.MountPosition(room, item.Position,
                            HospitalArtGeometry.Bounds(instance).size, layout.wallThickness);
                        HospitalArtGeometry.AlignBase(instance, target);
                    }
                    if (home)
                    {
                        HomeArtDetails.AlignKitchen(item, instance);
                        HomeArtMaterials.Apply(item, instance);
                    }
                    else HospitalArtMaterials.FinishBoard(item, instance);
                    if (item.collider != "none")
                    {
                        HospitalArtGeometry.Box(instance);
                    }
                    if (!string.IsNullOrEmpty(item.anchorKey))
                    {
                        HospitalArtGeometry.Group("AnchorMark_" + item.anchorKey, anchor);
                    }
                }
                PlaceSupportedProps(layout, props);
                foreach (var item in layout.elements.Where(item => item.type == "character"))
                {
                    HospitalArtCharacters.Build(item, layout, characters, props);
                }
                if (home)
                {
                    HomeArtDetails.Finish(layout, props);
                    HomeArtLighting.Build(layout, lighting);
                }
                else BuildLighting(layout, lighting);
                DiagnoseShaders(composed);
                var removed = HospitalArtGeometry.CleanScripts(composed);
                // TMP es el componente de presentación solicitado; se añade tras limpiar scripts importados.
                foreach (var item in layout.elements.Where(item => item.type == "sign"))
                {
                    if (home) HomeArtDetails.BuildSign(item, signage);
                    else BuildSign(item, signage);
                }
                HospitalArtGeometry.MakeStatic(architecture);
                DisableProvisional(scene, composed);
                HospitalArtAudit.Report(layout, props);
                if (home) HomeArtDetails.Audit(layout, props);
                var groups = new[] { architecture, props, characters, lighting, signage };
                Debug.Log(sceneName + " Art terminado: " + string.Join("; ", groups.Select(group =>
                    group.name + "=" + (group.GetComponentsInChildren<Transform>(true).Length - 1))) +
                    ". Personajes=" + characters.childCount + "; alturas: ver logs Character/pose. " +
                    "MonoBehaviours de terceros eliminados=" + removed + ". " +
                    "Materiales/texturas nuevos=" + HospitalArtMaterials.CreatedAssets.Count + ": " +
                    string.Join(", ", HospitalArtMaterials.CreatedAssets) + ". Escena pendiente de guardar.");
            }
            finally
            {
                EditorSceneManager.MarkSceneDirty(scene);
            }
        }

        public static bool IsComposedProp(HospitalElementData item)
        {
            return item.type == "prop" || item.type == "procedural_cane" || item.type == "procedural_bread";
        }

        public static void PlaceSupportedProps(HospitalLayoutData layout, Transform props)
        {
            var done = new System.Collections.Generic.HashSet<string>();
            foreach (var item in layout.elements.Where(item => item.type == "prop"))
            {
                PlaceSupportedProp(item, layout, props, done,
                    new System.Collections.Generic.HashSet<string>());
            }
        }

        static void PlaceSupportedProp(HospitalElementData item, HospitalLayoutData layout, Transform props,
            System.Collections.Generic.HashSet<string> done, System.Collections.Generic.HashSet<string> pending)
        {
            if (done.Contains(item.id)) return;
            if (!pending.Add(item.id)) throw new InvalidOperationException(item.id + ": ciclo de soportes");
            if (!string.IsNullOrEmpty(item.supportId))
            {
                var support = layout.elements.Single(candidate => candidate.id == item.supportId);
                PlaceSupportedProp(support, layout, props, done, pending);
                var visual = props.Find("Prop_" + item.id).Find("Visual").gameObject;
                var surface = HospitalArtGeometry.Bounds(props.Find("Prop_" + support.id).gameObject);
                var target = item.Position;
                target.y = surface.max.y;
                HospitalArtGeometry.AlignBase(visual, target);
            }
            pending.Remove(item.id);
            done.Add(item.id);
        }

        public static void ValidateAssets(HospitalLayoutData layout)
        {
            foreach (var item in layout.elements.Where(item => !string.IsNullOrEmpty(item.asset)))
            {
                if (AssetDatabase.LoadAssetAtPath<GameObject>(item.asset) == null ||
                    item.assetSize.x <= 0f || item.assetSize.y <= 0f || item.assetSize.z <= 0f)
                {
                    throw new InvalidOperationException(item.id + ": asset o assetSize inválido: " + item.asset);
                }
                var characterPath = HospitalArtRules.CharacterPath(item.characterIndex);
                if (item.type == "character" && AssetDatabase.LoadAssetAtPath<GameObject>(characterPath) == null)
                {
                    throw new InvalidOperationException(item.id + ": no existe el personaje aprobado");
                }
            }
            if (layout.scene == "Home")
            {
                HomeArtArchitecture.Validate(layout);
                return;
            }
            foreach (var path in new[] { "wall_1.fbx", "wall_column.fbx", "floor_1.fbx" })
            {
                if (AssetDatabase.LoadAssetAtPath<GameObject>(HospitalArtRules.ModelRoot + path) == null)
                {
                    throw new InvalidOperationException("Falta módulo arquitectónico: " + path);
                }
            }
        }

        static GameObject FittedModule(string asset, Transform parent, string name, Vector3 position,
            Quaternion rotation, Vector3 size)
        {
            var module = HospitalArtGeometry.Instantiate(HospitalArtRules.ModelRoot + asset, parent,
                name, Vector3.zero, Quaternion.identity, Vector3.one);
            var sourceSize = HospitalArtGeometry.Bounds(module).size;
            module.transform.localScale = Vector3.Scale(module.transform.localScale,
                new Vector3(size.x / sourceSize.x, size.y / sourceSize.y, size.z / sourceSize.z));
            module.transform.rotation = rotation;
            HospitalArtGeometry.AlignBase(module, position);
            HospitalArtGeometry.Box(module);
            return module;
        }

        static void BuildArchitecture(HospitalLayoutData layout, Transform parent)
        {
            foreach (var room in layout.rooms)
            {
                var center = new Vector3((room.x0 + room.x1) / 2f, -0.18f, (room.z0 + room.z1) / 2f);
                var size = new Vector3(room.x1 - room.x0, 0.18f, room.z1 - room.z0);
                if (!layout.elements.Any(item => item.room == room.id && item.type == "floor"))
                {
                    FittedModule("floor_1.fbx", parent, room.id + "_Floor", center, Quaternion.identity, size);
                }
                if (!layout.elements.Any(item => item.room == room.id && item.type == "ceiling"))
                {
                    center.y = layout.ceilingHeight;
                    FittedModule("floor_1.fbx", parent, room.id + "_Ceiling", center,
                        Quaternion.Euler(180f, 0f, 0f), size);
                }
            }
            foreach (var item in layout.elements.Where(item => item.type != "prop" &&
                item.type != "character" && item.type != "light" && item.type != "sign"))
            {
                if (item.type == "passage" || item.type == "door")
                {
                    BuildOpening(item, layout, parent);
                    continue;
                }
                if (item.type == "wall" || item.type == "window")
                {
                    var size = item.Size;
                    var baseHeight = Mathf.Min(layout.moduleSize, size.y);
                    var baseScale = item.scale;
                    baseScale.y = baseHeight / item.assetSize.y;
                    var module = HospitalArtGeometry.Instantiate(item.asset, parent, item.id,
                        item.Position, item.Rotation, baseScale);
                    HospitalArtGeometry.Box(module);
                    if (size.y > baseHeight)
                    {
                        FittedModule("wall_1.fbx", parent, item.id + "_UpperBand",
                            item.Position + Vector3.up * baseHeight, item.Rotation,
                            new Vector3(size.x, size.y - baseHeight, layout.wallThickness));
                    }
                }
                else if (!string.IsNullOrEmpty(item.asset))
                {
                    var module = HospitalArtGeometry.Instantiate(item.asset, parent, item.id,
                        item.Position, item.Rotation, item.scale);
                    HospitalArtGeometry.Box(module);
                }
                else
                {
                    throw new InvalidOperationException(item.id + ": tipo sin asset no soportado " + item.type);
                }
            }
        }

        static void BuildOpening(HospitalElementData item, HospitalLayoutData layout, Transform parent)
        {
            var width = (layout.moduleSize - layout.passageWidth) / 2f;
            foreach (var sign in new[] { -1f, 1f })
            {
                var offset = item.Rotation * new Vector3(sign * (layout.passageWidth + width) / 2f, 0f, 0f);
                FittedModule("wall_column.fbx", parent, item.id + "_Column_" + sign,
                    item.Position + offset, item.Rotation,
                    new Vector3(width, layout.ceilingHeight, layout.wallThickness));
            }
            FittedModule("wall_1.fbx", parent, item.id + "_Lintel", item.Position + Vector3.up * 2.4f,
                item.Rotation, new Vector3(layout.passageWidth, layout.ceilingHeight - 2.4f, layout.wallThickness));
            if (item.type == "door")
            {
                var room = layout.rooms.Single(candidate => candidate.id == item.room);
                var inward = new Vector3((room.x0 + room.x1) / 2f - item.x, 0f,
                    (room.z0 + room.z1) / 2f - item.z);
                var normal = item.Rotation * Vector3.forward;
                normal *= Vector3.Dot(normal, inward) < 0f ? -1f : 1f;
                var center = item.Position + Vector3.up * 1.2f + normal * 0.05f;
                var leaf = HospitalArtMaterials.Solid("Architecture/Door_Leaf", new Color(0.88f, 0.85f, 0.76f));
                HospitalArtGeometry.Cube(item.id + "_ClosedLeaf", parent, center,
                    new Vector3(1.24f, 2.4f, 0.06f), item.Rotation, leaf, true);
                var handle = HospitalArtMaterials.Solid("Architecture/Door_Handle", new Color(0.4f, 0.43f, 0.45f));
                HospitalArtGeometry.Cube(item.id + "_Handle", parent,
                    center + item.Rotation * new Vector3(0.45f, -0.15f, 0f) + normal * 0.065f,
                    new Vector3(0.14f, 0.035f, 0.06f), item.Rotation, handle, false);
            }
        }

        static Material MaterialAsset(string name, Color color, bool emission = false)
        {
            return HospitalArtMaterials.Solid(name, color, emission);
        }

        static void BuildLighting(HospitalLayoutData layout, Transform parent)
        {
            // Luz clínica: blanco neutro, ambiente alto y uniforme, una luz suave por luminaria (sin zonas oscuras ni quemadas).
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.64f, 0.65f);
            RenderSettings.ambientEquatorColor = new Color(0.52f, 0.54f, 0.55f);
            RenderSettings.ambientGroundColor = new Color(0.38f, 0.39f, 0.4f);
            var panel = MaterialAsset("Hospital_LightPanel", new Color(0.97f, 0.98f, 1f), true);
            foreach (var room in layout.rooms)
            {
                var count = room.id == "corridor" ? Mathf.CeilToInt((room.x1 - room.x0) / 3f) : 2;
                var width = room.x1 - room.x0;
                var depth = room.z1 - room.z0;
                var range = Mathf.Max(width / count, depth) * 1.35f;
                for (var index = 0; index < count; index++)
                {
                    var position = new Vector3(Mathf.Lerp(room.x0, room.x1, (index + 0.5f) / count),
                        layout.ceilingHeight - 0.025f, (room.z0 + room.z1) / 2f);
                    HospitalArtGeometry.Cube(room.id + "_Panel_" + index, parent, position,
                        new Vector3(1.2f, 0.05f, 0.3f), Quaternion.identity, panel, false);
                    var lamp = HospitalArtGeometry.Group(room.id + "_PointLight_" + index, parent);
                    lamp.position = position - Vector3.up * 1.1f;
                    var point = lamp.gameObject.AddComponent<Light>();
                    point.type = LightType.Point;
                    point.color = new Color(0.96f, 0.98f, 1f);
                    point.range = range;
                    point.intensity = room.id == "corridor" ? 1.0f : 1.4f;
                    point.shadows = LightShadows.None;
                }
            }
        }

        static void BuildSign(HospitalElementData item, Transform parent)
        {
            var sign = HospitalArtGeometry.Group(item.id, parent);
            sign.SetPositionAndRotation(item.Position, item.Rotation);
            var blue = MaterialAsset("Hospital_SignPlate", new Color(0.07f, 0.19f, 0.25f));
            HospitalArtGeometry.Cube("Plate", sign, item.Position, new Vector3(2.5f, 0.34f, 0.04f),
                item.Rotation, blue, false);
            var label = HospitalArtGeometry.Group("Text", sign);
            label.localPosition = new Vector3(0f, 0f, -0.025f);
            var tmp = label.gameObject.AddComponent<TextMeshPro>();
            tmp.font = TMP_Settings.defaultFontAsset;
            tmp.richText = false;
            var text = item.text.Replace("< ", "<- ").Replace(" >", " ->");
            if (tmp.font != null && !tmp.font.HasCharacters(text))
            {
                text = text.Replace('Á', 'A').Replace('É', 'E').Replace('Í', 'I')
                    .Replace('Ó', 'O').Replace('Ú', 'U').Replace('Ñ', 'N')
                    .Replace('á', 'a').Replace('é', 'e').Replace('í', 'i')
                    .Replace('ó', 'o').Replace('ú', 'u').Replace('ñ', 'n');
                Debug.LogWarning(item.id + ": fuente sin glifos; señal sin tildes.");
            }
            tmp.text = text;
            tmp.fontSize = 1.1f;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 0.45f;
            tmp.fontSizeMax = 1.1f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.rectTransform.sizeDelta = new Vector2(2.35f, 0.28f);
            sign.localScale = item.scale;
        }

        static void DiagnoseShaders(Transform root)
        {
            foreach (var material in root.GetComponentsInChildren<Renderer>(true)
                .SelectMany(renderer => renderer.sharedMaterials).Where(material => material != null).Distinct())
            {
                if (material.shader == null || !material.shader.name.StartsWith("Universal Render Pipeline/",
                    StringComparison.Ordinal))
                {
                    Debug.LogWarning("Hospital Art: revisar shader no URP: " + AssetDatabase.GetAssetPath(material));
                }
            }
        }

        static void DisableProvisional(Scene scene, Transform composed)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name == FunctionalRoot)
                {
                    foreach (var child in root.GetComponentsInChildren<Transform>(true))
                    {
                        if (child.name == "ProvisionalGeometry" || child.name == "ProvisionalVisual")
                        {
                            child.gameObject.SetActive(false);
                        }
                    }
                }
                foreach (var light in root.GetComponentsInChildren<Light>(true))
                {
                    var provisional = root.name == ArtRoot && light.name == "Directional Light" &&
                        light.transform.parent != null && light.transform.parent.name == "Lighting";
                    if (light.type == LightType.Directional && !light.transform.IsChildOf(composed) &&
                        (scene.name != "Home" || provisional))
                    {
                        light.enabled = false;
                    }
                }
            }
        }
    }
}
