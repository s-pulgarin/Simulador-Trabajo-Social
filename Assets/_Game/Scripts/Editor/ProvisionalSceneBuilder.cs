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
        static readonly string[] SceneNames = { "MainMenu", "Hospital", "Home" };
        static bool importingTmp;

        [MenuItem("Tools/Trabajo Social/Build Provisional Scenes")]
        public static void BuildProvisionalScenes()
        {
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
                var source = AssetDatabase.LoadAssetAtPath<TextAsset>(RealJsonPath) ??
                    AssetDatabase.LoadAssetAtPath<TextAsset>(ContentJsonPath);
                if (source == null) throw new InvalidOperationException("No se encontró el JSON del caso.");
                var header = JsonUtility.FromJson<CaseDefinition>(source.text.TrimStart('\uFEFF', ' ', '\r', '\n'));
                if (header == null) throw new InvalidOperationException("El JSON no contiene un caso.");
                var definition = new JsonCaseRepository(new BuildTextSource(source.text),
                    new ContentValidator()).Load(header.id);
                if (!EnsureTmp()) return;
                Folder(SceneFolder);
                Folder(ArtFolder);
                var floor = MaterialAsset("Floor", new Color(0.32f, 0.38f, 0.4f));
                var wall = MaterialAsset("Wall", new Color(0.72f, 0.76f, 0.74f));
                var prop = MaterialAsset("Props", new Color(0.17f, 0.43f, 0.53f));
                var catalog = WriteCatalog(source, definition.id);
                var routes = definition.locations.Select(location => new LocationRoute
                {
                    locationId = location.id,
                    sceneName = ProvisionalScenePlan.SceneFor(location.id),
                    spawnPointId = "spawn:" + location.id
                }).ToList();
                foreach (var name in SceneNames)
                {
                    var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                    var light = new GameObject("Directional Light").AddComponent<Light>();
                    light.type = LightType.Directional;
                    light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                    light.intensity = 1f;
                    var composer = new GameObject("SceneComposer").AddComponent<SceneComposer>();
                    SceneBuildSerialization.Set(composer, "fallbackCatalog", catalog);
                    SceneBuildSerialization.Set(composer, "fallbackCaseId", definition.id);
                    SceneBuildSerialization.Set(composer, "fallbackRoutes", routes);
                    var wiring = new ProvisionalSceneWiring(composer);
                    if (name == "MainMenu")
                    {
                        var root = new GameObject("Bootstrapper").AddComponent<GameBootstrapper>();
                        SceneBuildSerialization.Set(root, "catalog", catalog);
                        SceneBuildSerialization.Set(root, "caseId", definition.id);
                        SceneBuildSerialization.Set(root, "menuScene", "MainMenu");
                        SceneBuildSerialization.Set(root, "hospitalScene", "Hospital");
                        SceneBuildSerialization.Set(root, "homeScene", "Home");
                        SceneBuildSerialization.Set(root, "locationRoutes", routes);
                        SceneBuildSerialization.Set(composer, "bootstrapper", root);
                        new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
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
                    if (!EditorSceneManager.SaveScene(scene, SceneFolder + "/" + name + ".unity"))
                        throw new InvalidOperationException("No se pudo guardar " + name);
                }
                var paths = SceneNames.Select(name => SceneFolder + "/" + name + ".unity").ToArray();
                EditorBuildSettings.scenes = paths.Select(path => new EditorBuildSettingsScene(path, true))
                    .Concat(EditorBuildSettings.scenes.Where(scene => !paths.Contains(scene.path))).ToArray();
                EditorSceneManager.OpenScene(paths[0], OpenSceneMode.Single);
                Debug.Log("Escenas provisionales reconstruidas: MainMenu, Hospital, Home. Caso: " +
                    definition.id + ". JSON: " + AssetDatabase.GetAssetPath(source));
            }
            catch (Exception exception)
            {
                Debug.LogError("Build Provisional Scenes: " + exception.Message);
            }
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
                Debug.Log("TMP: importación silenciosa iniciada; la construcción continuará al terminar.");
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
            EditorApplication.delayCall += () =>
            {
                if (TMP_Settings.instance == null || TMP_Settings.defaultFontAsset == null ||
                    Shader.Find("TextMeshPro/Distance Field") == null)
                    Debug.LogError("TMP: faltan recursos esenciales después de importar.");
                else BuildProvisionalScenes();
            };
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
            AssetDatabase.SaveAssetIfDirty(catalog);
            return catalog;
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
