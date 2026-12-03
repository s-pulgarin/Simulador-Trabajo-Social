using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Infrastructure;
using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Scenes;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrabajoSocial.Editor
{
    public static class ProvisionalSceneBuilder
    {
        public const string ContentJsonPath = "Assets/_Game/Content/Case01/case_EJEMPLO_CONTRATO.json";
        const string RealJsonPath = "Assets/_Game/Content/Case01/case.json";
        const string CatalogPath = "Assets/_Game/Content/Case01/CaseCatalog.asset";
        internal const string SceneFolder = "Assets/_Game/Scenes";
        const string ArtFolder = "Assets/_Game/Art/Provisional";
        static bool importingTmp;

        [MenuItem("Tools/Trabajo Social/Build Provisional Scenes")]
        public static void BuildProvisionalScenes()
        {
            SceneSetup[] previousSetup = null;
            try
            {
                if (importingTmp)
                {
                    Debug.Log("TMP: esperando la importación de recursos esenciales.");
                    return;
                }
                if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
                    throw new InvalidOperationException("Detén Play y espera a que termine la compilación.");
                for (var i = 0; i < SceneManager.sceneCount; i++)
                {
                    if (SceneManager.GetSceneAt(i).isDirty)
                        throw new InvalidOperationException("Guarda o descarta manualmente las escenas modificadas.");
                }
                previousSetup = EditorSceneManager.GetSceneManagerSetup();
                var source = AssetDatabase.LoadAssetAtPath<TextAsset>(RealJsonPath) ??
                    AssetDatabase.LoadAssetAtPath<TextAsset>(ContentJsonPath);
                if (source == null) throw new InvalidOperationException("No se encontró el JSON del caso.");
                var header = JsonUtility.FromJson<CaseDefinition>(source.text.TrimStart('\uFEFF', ' ', '\r', '\n'));
                if (header == null) throw new InvalidOperationException("El JSON no contiene un caso.");
                var definition = new JsonCaseRepository(new BuildTextSource(source.text),
                    new ContentValidator()).Load(header.id);
                var unassigned = ProvisionalScenePlan.UnassignedActions(definition);
                if (unassigned.Count > 0)
                    Debug.LogError("Acciones sin ubicación física: " + string.Join(", ", unassigned));
                if (!EnsureTmp()) return;
                Folder(SceneFolder);
                Folder(ArtFolder);
                var floor = MaterialAsset("Floor", new Color(0.32f, 0.38f, 0.4f));
                var wall = MaterialAsset("Wall", new Color(0.72f, 0.76f, 0.74f));
                var prop = MaterialAsset("Props", new Color(0.17f, 0.43f, 0.53f));
                var catalog = WriteCatalog(source, definition.id);
                AssetDatabase.SaveAssets();
                var catalogGuid = AssetDatabase.AssetPathToGUID(CatalogPath);
                var routes = definition.locations.Select(location => new LocationRoute
                {
                    locationId = location.id,
                    sceneName = ProvisionalScenePlan.SceneFor(location.id),
                    spawnPointId = "spawn:" + location.id
                }).ToList();
                var paths = ProvisionalScenePlan.ScenePaths(SceneFolder);
                foreach (var path in paths)
                {
                    var name = System.IO.Path.GetFileNameWithoutExtension(path);
                    var exists = AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null;
                    var scene = exists ? EditorSceneManager.OpenScene(path, OpenSceneMode.Single) :
                        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                    PrepareRoots(scene, !exists);
                    var functional = new GameObject(ProvisionalScenePartition.GeneratedRoot);
                    var composer = new GameObject("SceneComposer").AddComponent<SceneComposer>();
                    composer.transform.SetParent(functional.transform, false);
                    SceneBuildSerialization.Set(composer, "fallbackCatalog", catalog);
                    SceneBuildSerialization.Set(composer, "fallbackCaseId", definition.id);
                    SceneBuildSerialization.Set(composer, "fallbackRoutes", routes);
                    var wiring = new ProvisionalSceneWiring(composer);
                    if (name == "MainMenu")
                    {
                        var root = new GameObject("Bootstrapper").AddComponent<GameBootstrapper>();
                        root.transform.SetParent(functional.transform, false);
                        SceneBuildSerialization.Set(root, "catalog", catalog);
                        SceneBuildSerialization.Set(root, "caseId", definition.id);
                        SceneBuildSerialization.Set(root, "menuScene", "MainMenu");
                        SceneBuildSerialization.Set(root, "hospitalScene", "Hospital");
                        SceneBuildSerialization.Set(root, "homeScene", "Home");
                        SceneBuildSerialization.Set(root, "locationRoutes", routes);
                        SceneBuildSerialization.Set(composer, "bootstrapper", root);
                        var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                        camera.transform.SetParent(functional.transform, false);
                        wiring.Menu();
                    }
                    else
                    {
                        wiring.Gameplay();
                        var locations = definition.locations.Where(location =>
                            ProvisionalScenePlan.SceneFor(location.id) == name).ToList();
                        ProvisionalWorldBuilder.Build(definition, locations, wiring, floor, wall, prop);
                    }
                    wiring.Complete();
                    AssetDatabase.SaveAssets();
                    catalog = AssetDatabase.LoadAssetAtPath<CaseCatalog>(
                        AssetDatabase.GUIDToAssetPath(catalogGuid));
                    if (catalog == null) throw new InvalidOperationException("No se pudo recargar el catálogo.");
                    SceneBuildSerialization.Set(composer, "fallbackCatalog", catalog);
                    if (name == "MainMenu")
                    {
                        var bootstrap = functional.GetComponentInChildren<GameBootstrapper>(true);
                        SceneBuildSerialization.Set(bootstrap, "catalog", catalog);
                    }
                    VerifyScene(scene, catalog, definition.id);
                    EditorSceneManager.MarkSceneDirty(scene);
                    if (!EditorSceneManager.SaveScene(scene, path))
                        throw new InvalidOperationException("No se pudo guardar " + name);
                }
                EditorBuildSettings.scenes = paths.Select(path => new EditorBuildSettingsScene(path, true)).ToArray();
                foreach (var path in paths)
                {
                    var saved = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                    VerifyScene(saved, catalog, definition.id);
                    VerifyActions(saved, definition);
                }
                Debug.Log("Escenas provisionales reconstruidas: MainMenu, Hospital, Home. Caso: " +
                    definition.id + ". JSON: " + AssetDatabase.GetAssetPath(source));
            }
            catch (Exception exception)
            {
                Debug.LogError("Build Provisional Scenes: " + exception.Message);
            }
            finally
            {
                if (previousSetup != null) EditorSceneManager.RestoreSceneManagerSetup(previousSetup);
            }
        }

        static void PrepareRoots(Scene scene, bool firstCreation)
        {
            var roots = scene.GetRootGameObjects();
            if (ProvisionalScenePartition.IsLegacy(roots.Select(root => root.name)))
            {
                if (roots.Any(root => root.name != ProvisionalScenePartition.ArtRoot &&
                    !ProvisionalScenePartition.IsKnownLegacyRoot(root.name)))
                    throw new InvalidOperationException(scene.path +
                        ": formato antiguo con raíces desconocidas; protege el arte antes de migrar.");
                Debug.Log(scene.path + ": migración única del formato antiguo; reconstrucción provisional.");
                foreach (var root in roots.Where(root => root.name != ProvisionalScenePartition.ArtRoot))
                    UnityEngine.Object.DestroyImmediate(root);
                firstCreation = true;
            }
            else
            {
                foreach (var root in roots.Where(root => ProvisionalScenePartition.IsGenerated(root.name)))
                    UnityEngine.Object.DestroyImmediate(root);
            }
            if (scene.GetRootGameObjects().Any(root => root.name == ProvisionalScenePartition.ArtRoot)) return;
            var art = new GameObject(ProvisionalScenePartition.ArtRoot);
            foreach (var category in new[] { "Architecture", "Props", "Lighting", "Characters", "Audio" })
            {
                var child = new GameObject(category);
                child.transform.SetParent(art.transform, false);
                if (category != "Lighting" || !firstCreation) continue;
                var light = new GameObject("Directional Light").AddComponent<Light>();
                light.transform.SetParent(child.transform, false);
                light.type = LightType.Directional;
                light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                light.intensity = 1f;
            }
        }

        [MenuItem("Tools/Trabajo Social/Toggle Provisional Geometry")]
        public static void ToggleProvisionalGeometry()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var scene = SceneManager.GetActiveScene();
            var targets = scene.GetRootGameObjects()
                .Where(root => ProvisionalScenePartition.IsGenerated(root.name))
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Where(item => item.name == "ProvisionalGeometry" || item.name == "ProvisionalVisual")
                .Select(item => item.gameObject).ToArray();
            var visible = !targets.Any(target => target.activeSelf);
            foreach (var target in targets)
            {
                Undo.RecordObject(target, "Toggle Provisional Geometry");
                target.SetActive(visible);
            }
            if (targets.Length > 0) EditorSceneManager.MarkSceneDirty(scene);
        }

        static bool EnsureTmp()
        {
            if (TMP_Settings.instance != null && TMP_Settings.defaultFontAsset != null &&
                Shader.Find("TextMeshPro/Distance Field") != null) return true;
            importingTmp = true;
            AssetDatabase.importPackageCompleted += TmpImported;
            AssetDatabase.importPackageFailed += TmpFailed;
            AssetDatabase.importPackageCancelled += TmpCancelled;
            try
            {
                TMP_PackageResourceImporter.ImportResources(true, false, false);
                Debug.Log("TMP importado: vuelve a ejecutar el menú. " +
                    "Espera a que termine la importación antes de reconstruir las escenas.");
            }
            catch
            {
                ClearTmpCallbacks();
                throw;
            }
            return false;
        }

        static void TmpImported(string package)
        {
            if (package != "TMP Essential Resources") return;
            ClearTmpCallbacks();
            Debug.Log("TMP importado: vuelve a ejecutar el menú");
        }

        static void TmpFailed(string package, string error)
        {
            if (package != "TMP Essential Resources") return;
            ClearTmpCallbacks();
            Debug.LogError("TMP: " + error);
        }

        static void TmpCancelled(string package)
        {
            if (package != "TMP Essential Resources") return;
            ClearTmpCallbacks();
            Debug.LogError("TMP: importación cancelada.");
        }

        static void ClearTmpCallbacks()
        {
            importingTmp = false;
            AssetDatabase.importPackageCompleted -= TmpImported;
            AssetDatabase.importPackageFailed -= TmpFailed;
            AssetDatabase.importPackageCancelled -= TmpCancelled;
        }

        static CaseCatalog WriteCatalog(TextAsset source, string caseId)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<CaseCatalog>(CatalogPath);
            if (catalog == null)
            {
                if (AssetDatabase.LoadMainAssetAtPath(CatalogPath) != null)
                    throw new InvalidOperationException("El catálogo tiene un tipo de asset inesperado.");
                catalog = ScriptableObject.CreateInstance<CaseCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }
            var serialized = new SerializedObject(catalog);
            var entries = serialized.FindProperty("entries");
            entries.arraySize = 1;
            var entry = entries.GetArrayElementAtIndex(0);
            entry.FindPropertyRelative("caseId").stringValue = caseId;
            entry.FindPropertyRelative("textAsset").objectReferenceValue = source;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            catalog = AssetDatabase.LoadAssetAtPath<CaseCatalog>(CatalogPath);
            if (catalog == null || !EditorUtility.IsPersistent(catalog))
                throw new InvalidOperationException("No persiste el catálogo en " + CatalogPath);
            var persisted = new SerializedObject(catalog);
            var saved = persisted.FindProperty("entries");
            if (saved.arraySize != 1)
                throw new InvalidOperationException("El catálogo guardado debe contener el caso: " + caseId);
            var savedEntry = saved.GetArrayElementAtIndex(0);
            if (savedEntry.FindPropertyRelative("caseId").stringValue != caseId ||
                savedEntry.FindPropertyRelative("textAsset").objectReferenceValue != source)
                throw new InvalidOperationException("El catálogo guardado no referencia el JSON del caso: " + caseId);
            return catalog;
        }

        static void VerifyScene(Scene scene, CaseCatalog catalog, string caseId)
        {
            var functional = scene.GetRootGameObjects().Single(root =>
                ProvisionalScenePartition.IsGenerated(root.name));
            var composers = functional.GetComponentsInChildren<SceneComposer>(true);
            if (composers.Length != 1)
                throw new InvalidOperationException(scene.path + ": se esperaba un SceneComposer.");
            VerifyBinding(composers[0], "fallbackCatalog", "fallbackCaseId", catalog, caseId, scene.path);
            if (scene.name != "MainMenu") return;
            var roots = functional.GetComponentsInChildren<GameBootstrapper>(true);
            if (roots.Length != 1)
                throw new InvalidOperationException(scene.path + ": se esperaba un GameBootstrapper.");
            VerifyBinding(roots[0], "catalog", "caseId", catalog, caseId, scene.path);
        }

        static void VerifyActions(Scene scene, CaseDefinition definition)
        {
            if (scene.name == "MainMenu") return;
            var functional = scene.GetRootGameObjects().Single(root =>
                ProvisionalScenePartition.IsGenerated(root.name));
            var targets = functional
                .GetComponentsInChildren<TrabajoSocial.Presentation.Interaction.ActionInteractable>(true);
            var assigned = new Dictionary<string, string>();
            foreach (var target in targets)
            {
                if (!target.gameObject.activeInHierarchy || target.GetComponent<Collider>() == null) continue;
                var serialized = new SerializedObject(target);
                var ids = serialized.FindProperty("actionIds");
                var location = target.transform.parent;
                for (var i = 0; i < ids.arraySize; i++)
                    assigned[ids.GetArrayElementAtIndex(i).stringValue] = location.name;
            }
            var missing = definition.actions.Where(action =>
                ProvisionalScenePlan.SceneFor(action.locationId) == scene.name &&
                (!assigned.TryGetValue(action.id, out var location) || location != action.locationId))
                .Select(action => action.id).ToArray();
            if (missing.Length > 0)
                Debug.LogError(scene.path + ": acciones huérfanas: " + string.Join(", ", missing));
            foreach (var group in targets.GroupBy(target => target.GetType().Name))
                Debug.Log(scene.name + ": " + group.Key + " = " + group.Count());
            var plans = definition.locations.Where(location =>
                    ProvisionalScenePlan.SceneFor(location.id) == scene.name)
                .SelectMany(location => ProvisionalScenePlan.Interactions(definition, location.id));
            foreach (var group in plans.GroupBy(plan => plan.Kind))
                Debug.Log(scene.name + ": " + group.Key + " = " + group.Count() +
                    ", acciones = " + group.Sum(plan => plan.ActionIds.Length));
            foreach (var location in definition.locations.Where(item =>
                ProvisionalScenePlan.SceneFor(item.id) == scene.name))
            {
                foreach (var plan in ProvisionalScenePlan.Interactions(definition, location.id))
                {
                    var target = targets.SingleOrDefault(item => item.name == plan.AnchorName &&
                        item.transform.parent.name == location.id);
                    if (target == null)
                    {
                        Debug.LogError(scene.path + ": falta " + plan.Kind + ": " + plan.Label);
                        continue;
                    }
                    var isPhone = target is TrabajoSocial.Presentation.Interaction.ToolInteractable;
                    var isDocument = target is TrabajoSocial.Presentation.Interaction.DocumentInteractable;
                    if ((plan.Kind == ProvisionalInteractionKind.Phone) != isPhone ||
                        (plan.Kind == ProvisionalInteractionKind.Document) != isDocument)
                        Debug.LogError(scene.path + ": tipo de interactuable incorrecto: " + plan.Label);
                }
            }
        }

        static void VerifyBinding(UnityEngine.Object target, string catalogField, string idField,
            CaseCatalog catalog, string caseId, string path)
        {
            var serialized = new SerializedObject(target);
            var reference = serialized.FindProperty(catalogField).objectReferenceValue;
            if (reference == null || reference != catalog)
                throw new InvalidOperationException(path + ": " + target.GetType().Name + "." +
                    catalogField + " quedó nulo o no referencia " + CatalogPath);
            if (serialized.FindProperty(idField).stringValue != caseId)
                throw new InvalidOperationException(path + ": " + idField + " no coincide con el JSON: " + caseId);
        }

        static Material MaterialAsset(string name, Color color)
        {
            var path = ArtFolder + "/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;
            if (AssetDatabase.LoadMainAssetAtPath(path) != null)
                throw new InvalidOperationException("Asset inesperado en " + path);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new InvalidOperationException("No está disponible URP/Lit.");
            var material = new Material(shader) { name = name };
            material.SetColor("_BaseColor", color);
            AssetDatabase.CreateAsset(material, path);
            AssetDatabase.SaveAssetIfDirty(material);
            return material;
        }

        static void Folder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var index = path.LastIndexOf('/');
            var parent = path.Substring(0, index);
            Folder(parent);
            AssetDatabase.CreateFolder(parent, path.Substring(index + 1));
        }

        sealed class BuildTextSource : ICaseTextSource
        {
            readonly string json;

            public BuildTextSource(string json)
            {
                this.json = json;
            }

            public string GetJson(string caseId) => json;
        }
    }
}
