using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class ArtInventoryMenus
    {
        private const string Root = "Assets/_Art/Imported";

        private static string[] ImportedPaths()
        {
            return AssetDatabase.GetAllAssetPaths()
                .Where(p => p.StartsWith(Root + "/", StringComparison.Ordinal) &&
                    !AssetDatabase.IsValidFolder(p))
                .OrderBy(p => p, StringComparer.Ordinal).ToArray();
        }

        [MenuItem("Tools/Trabajo Social/Art/Generate Inventory")]
        public static void GenerateInventory()
        {
            var inventory = new ArtInventoryData();
            foreach (var group in ImportedPaths().GroupBy(p => p.Substring(Root.Length + 1).Split('/')[0]))
            {
                var package = new ArtPackageData { name = group.Key };
                inventory.packages.Add(package);
                foreach (var path in group)
                {
                    try
                    {
                        var extension = Path.GetExtension(path).ToLowerInvariant();
                        var importer = AssetImporter.GetAtPath(path);
                        if (importer is ModelImporter) package.models++;
                        if (extension == ".prefab") package.prefabs++;
                        if (extension == ".mat") package.materials++;
                        if (importer is TextureImporter) package.textures++;
                        var filename = Path.GetFileName(path).ToLowerInvariant();
                        if (filename.Contains("license") || filename.Contains("licence") ||
                            filename.Contains("copyright")) package.licenses.Add(path);
                        if (extension == ".fbx" || extension == ".prefab") package.entries.Add(ReadModel(path));
                    }
                    catch (Exception exception)
                    {
                        package.entries.Add(new ArtModelData
                        {
                            path = path,
                            error = exception.GetType().Name + ": " + exception.Message
                        });
                    }
                }
            }

            var directory = Path.Combine(Directory.GetParent(UnityEngine.Application.dataPath).FullName, "docs");
            Directory.CreateDirectory(directory);
            var encoding = new UTF8Encoding(false);
            File.WriteAllText(Path.Combine(directory, "Inventario_Assets.json"),
                JsonUtility.ToJson(inventory, true), encoding);
            File.WriteAllText(Path.Combine(directory, "Inventario_Assets.md"),
                ArtInventoryReport.Markdown(inventory), encoding);
            var entries = inventory.packages.SelectMany(p => p.entries).ToArray();
            Debug.Log($"Arte: {inventory.packages.Count} paquetes, {entries.Length} modelos/prefabs, " +
                $"{entries.Count(e => e.flags.Count > 0)} con banderas, " +
                $"{entries.Count(e => !string.IsNullOrEmpty(e.error))} errores. Inventario en docs/.");
        }

        [MenuItem("Tools/Trabajo Social/Art/Reserialize Imported Assets")]
        public static void ReserializeImportedAssets()
        {
            var paths = ImportedPaths();
            if (paths.Length > 0)
            {
                AssetDatabase.ForceReserializeAssets(paths, ForceReserializeAssetsOptions.ReserializeAssets);
            }

            Debug.Log($"Arte: {paths.Length} assets reserializados exclusivamente bajo {Root}/.");
        }

        private static ArtModelData ReadModel(string path)
        {
            var result = new ArtModelData
            {
                path = path,
                category = ArtInventoryRules.Category(Path.GetFileNameWithoutExtension(path))
            };
            try
            {
                var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (root == null) throw new InvalidOperationException("No se puede cargar como modelo/prefab.");
                var importer = AssetImporter.GetAtPath(path) as ModelImporter;
                if (importer != null) result.importScale = importer.globalScale;
                var origin = Matrix4x4.TRS(root.transform.position, root.transform.rotation, Vector3.one).inverse;
                var bounds = new Bounds();
                var hasBounds = false;
                foreach (var filter in root.GetComponentsInChildren<MeshFilter>(true))
                {
                    Accumulate(filter.sharedMesh, origin * filter.transform.localToWorldMatrix,
                        result, ref bounds, ref hasBounds);
                }

                foreach (var renderer in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    Accumulate(renderer.sharedMesh, origin * renderer.transform.localToWorldMatrix,
                        result, ref bounds, ref hasBounds);
                }

                if (!hasBounds) throw new InvalidOperationException("No contiene mallas con bounds.");
                result.sizeX = bounds.size.x;
                result.sizeY = bounds.size.y;
                result.sizeZ = bounds.size.z;
                result.baseY = bounds.min.y;
                result.pivot = ArtInventoryRules.Pivot(bounds.min.y, bounds.max.y);
                result.flags = ArtInventoryRules.Flags(result.sizeX, result.sizeY, result.sizeZ,
                    result.triangles, result.importScale, result.pivot);
                foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                {
                    foreach (var material in renderer.sharedMaterials)
                    {
                        var label = material == null ? "(material ausente)" :
                            material.name + " [" + AssetDatabase.GetAssetPath(material) + "]";
                        if (!result.materials.Contains(label)) result.materials.Add(label);
                        var shader = material == null || material.shader == null ? null : material.shader.name;
                        var shaderLabel = shader ?? "(shader ausente)";
                        if (!result.shaders.Contains(shaderLabel)) result.shaders.Add(shaderLabel);
                        var compatibility = material != null && material.shader != null &&
                            !material.shader.isSupported ? "roto" : ArtInventoryRules.ShaderCompatibility(shader);
                        if (Rank(compatibility) > Rank(result.compatibility)) result.compatibility = compatibility;
                    }
                }

                if (result.compatibility == null) result.compatibility = "revisar";
                result.materials.Sort(StringComparer.Ordinal);
                result.shaders.Sort(StringComparer.Ordinal);
            }
            catch (Exception exception)
            {
                result.error = exception.GetType().Name + ": " + exception.Message;
            }

            return result;
        }

        private static int Rank(string value)
        {
            switch (value)
            {
                case "roto": return 4;
                case "requiere conversión": return 3;
                case "revisar": return 2;
                case "OK": return 1;
                default: return 0;
            }
        }

        private static void Accumulate(Mesh mesh, Matrix4x4 matrix, ArtModelData result,
            ref Bounds bounds, ref bool initialized)
        {
            if (mesh == null) return;
            result.vertices += mesh.vertexCount;
            result.submeshes += mesh.subMeshCount;
            for (var i = 0; i < mesh.subMeshCount; i++)
            {
                if (mesh.GetTopology(i) == MeshTopology.Triangles) result.triangles += mesh.GetIndexCount(i) / 3;
            }

            var minimum = mesh.bounds.min;
            var maximum = mesh.bounds.max;
            for (var corner = 0; corner < 8; corner++)
            {
                var point = matrix.MultiplyPoint3x4(new Vector3(
                    (corner & 1) == 0 ? minimum.x : maximum.x,
                    (corner & 2) == 0 ? minimum.y : maximum.y,
                    (corner & 4) == 0 ? minimum.z : maximum.z));
                if (!initialized)
                {
                    bounds = new Bounds(point, Vector3.zero);
                    initialized = true;
                }
                else bounds.Encapsulate(point);
            }
        }
    }
}
