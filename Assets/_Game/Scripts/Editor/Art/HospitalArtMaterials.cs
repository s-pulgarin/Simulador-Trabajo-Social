using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HospitalArtMaterials
    {
        const string MaterialRoot = "Assets/_Art/Materials/";
        public const string DoctorTexturePath = "Assets/_Art/Textures/Characters/Character06_Doctor.png";
        static readonly List<string> createdAssets = new List<string>();

        public static IReadOnlyList<string> CreatedAssets => createdAssets;

        public static void BeginBuild()
        {
            createdAssets.Clear();
        }

        public static Material Solid(string name, Color color, bool emission = false)
        {
            var material = Copy(null, name);
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0.12f);
            if (emission)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 1.5f);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            }
            Save(material);
            return material;
        }

        public static Material Copy(Material source, string name)
        {
            var path = MaterialRoot + name + ".mat";
            EnsureFolder(Path.GetDirectoryName(path));
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = source == null ? new Material(Shader.Find("Universal Render Pipeline/Lit")) :
                    new Material(source);
                AssetDatabase.CreateAsset(material, path);
                createdAssets.Add(path);
            }
            else if (source != null)
            {
                material.CopyPropertiesFromMaterial(source);
            }
            material.shader = Shader.Find("Universal Render Pipeline/Lit");
            return material;
        }

        static void EnsureFolder(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                AssetDatabase.Refresh();
            }
        }

        static void Save(Material material)
        {
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssetIfDirty(material);
        }

        public static Color RecolorDoctorPixel(Color pixel)
        {
            Color.RGBToHSV(pixel, out var hue, out var saturation, out var value);
            var degrees = hue * 360f;
            if ((degrees < 20f || degrees > 340f) && saturation > 0.45f && value > 0.25f)
            {
                var shade = Mathf.Lerp(0.42f, 1f, value);
                return new Color(0.96f * shade, 0.95f * shade, 0.9f * shade, pixel.a);
            }
            if (degrees > 190f && degrees < 225f && saturation > 0.12f &&
                saturation < 0.65f && value > 0.55f)
            {
                return new Color(value * 0.52f, value * 0.82f, value * 0.68f, pixel.a);
            }
            return pixel;
        }

        public static void DressDoctor(GameObject model)
        {
            var renderers = model.GetComponentsInChildren<Renderer>(true);
            var sources = renderers.SelectMany(renderer => renderer.sharedMaterials)
                .Where(material => material != null).Distinct().ToArray();
            var atlas = sources.Select(BaseTexture).FirstOrDefault(texture => texture != null);
            if (atlas == null)
            {
                throw new InvalidOperationException("Character06: falta atlas de color para recolorear.");
            }
            var texture = RecolorAtlas(atlas, model);
            var copies = new Dictionary<Material, Material>();
            for (var index = 0; index < sources.Length; index++)
            {
                var source = sources[index];
                if (BaseTexture(source) != atlas)
                {
                    continue;
                }
                var copy = Copy(source, "Characters/Character06_Doctor_" + index);
                copy.SetTexture("_BaseMap", texture);
                copy.SetColor("_BaseColor", Color.white);
                if (copy.HasProperty("_MainTex"))
                {
                    copy.SetTexture("_MainTex", texture);
                }
                Save(copy);
                copies.Add(source, copy);
            }
            foreach (var renderer in renderers)
            {
                if (!(renderer is SkinnedMeshRenderer))
                {
                    continue;
                }
                renderer.sharedMaterials = renderer.sharedMaterials.Select(material =>
                    material != null && copies.TryGetValue(material, out var copy) ? copy : material).ToArray();
            }
            Debug.Log("Character06: copia de atlas recoloreada=" + DoctorTexturePath +
                "; materiales propios=" + copies.Count + "; original/importador conservados.");
        }

        static Texture BaseTexture(Material material)
        {
            var texture = material.HasProperty("_BaseMap") ? material.GetTexture("_BaseMap") : null;
            return texture != null ? texture : material.mainTexture;
        }

        static bool[] GarmentPixels(GameObject model, int width, int height)
        {
            var mask = new bool[width * height];
            var neck = HospitalArtPose.FindBone(model.transform, "Neck");
            var hips = HospitalArtPose.FindBone(model.transform, "Hips");
            if (neck == null || hips == null)
            {
                throw new InvalidOperationException("Character06: faltan cuello/pelvis para proteger el atlas.");
            }
            foreach (var renderer in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var mesh = new Mesh();
                try
                {
                    renderer.BakeMesh(mesh);
                    var positions = mesh.vertices;
                    var uvs = mesh.uv;
                    var indices = mesh.triangles;
                    if (uvs.Length != positions.Length)
                    {
                        throw new InvalidOperationException("Character06: malla sin UV para aislar las prendas.");
                    }
                    for (var index = 0; index < indices.Length; index += 3)
                    {
                        var a = indices[index];
                        var b = indices[index + 1];
                        var c = indices[index + 2];
                        var center = (positions[a] + positions[b] + positions[c]) / 3f;
                        var y = renderer.transform.TransformPoint(center).y;
                        if (y >= neck.position.y - 0.02f || y < hips.position.y - 0.25f)
                        {
                            continue;
                        }
                        var min = Vector2.Min(uvs[a], Vector2.Min(uvs[b], uvs[c]));
                        var max = Vector2.Max(uvs[a], Vector2.Max(uvs[b], uvs[c]));
                        var x0 = Mathf.Clamp(Mathf.FloorToInt(min.x * width) - 1, 0, width - 1);
                        var x1 = Mathf.Clamp(Mathf.CeilToInt(max.x * width) + 1, 0, width - 1);
                        var y0 = Mathf.Clamp(Mathf.FloorToInt(min.y * height) - 1, 0, height - 1);
                        var y1 = Mathf.Clamp(Mathf.CeilToInt(max.y * height) + 1, 0, height - 1);
                        for (var row = y0; row <= y1; row++)
                        {
                            for (var column = x0; column <= x1; column++)
                            {
                                mask[row * width + column] = true;
                            }
                        }
                    }
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(mesh);
                }
            }
            return mask;
        }

        static Texture2D RecolorAtlas(Texture source, GameObject model)
        {
            EnsureFolder("Assets/_Art/Textures/Characters");
            var previous = RenderTexture.active;
            var previousSrgb = GL.sRGBWrite;
            var buffer = RenderTexture.GetTemporary(source.width, source.height, 0,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var readable = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false, false);
            try
            {
                GL.sRGBWrite = QualitySettings.activeColorSpace == ColorSpace.Linear;
                Graphics.Blit(source, buffer);
                RenderTexture.active = buffer;
                readable.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
                readable.Apply();
                var pixels = readable.GetPixels();
                var garments = GarmentPixels(model, source.width, source.height);
                var changed = 0;
                for (var index = 0; index < pixels.Length; index++)
                {
                    var recolored = garments[index] ? RecolorDoctorPixel(pixels[index]) : pixels[index];
                    if (recolored != pixels[index])
                    {
                        changed++;
                    }
                    pixels[index] = recolored;
                }
                readable.SetPixels(pixels);
                readable.Apply();
                var isNew = !File.Exists(DoctorTexturePath);
                File.WriteAllBytes(DoctorTexturePath, readable.EncodeToPNG());
                AssetDatabase.ImportAsset(DoctorTexturePath, ImportAssetOptions.ForceSynchronousImport);
                var importer = (TextureImporter)AssetImporter.GetAtPath(DoctorTexturePath);
                importer.sRGBTexture = true;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.filterMode = source.filterMode;
                importer.wrapMode = source.wrapMode;
                importer.SaveAndReimport();
                if (isNew)
                {
                    createdAssets.Add(DoctorTexturePath);
                }
                Debug.Log("Character06: píxeles recoloreados=" + changed + "/" + pixels.Length);
                return AssetDatabase.LoadAssetAtPath<Texture2D>(DoctorTexturePath);
            }
            finally
            {
                GL.sRGBWrite = previousSrgb;
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(buffer);
                UnityEngine.Object.DestroyImmediate(readable);
            }
        }

        public static void FinishBoard(HospitalElementData item, GameObject instance)
        {
            var whiteboard = item.asset.EndsWith("/Whiteboard.prefab", StringComparison.Ordinal);
            var corkboard = item.asset.EndsWith("/Corkboard.prefab", StringComparison.Ordinal);
            if (!whiteboard && !corkboard)
            {
                return;
            }
            var renderers = instance.GetComponentsInChildren<Renderer>(true);
            if (renderers.SelectMany(renderer => renderer.sharedMaterials)
                .Any(material => material != null && BaseTexture(material) != null))
            {
                return;
            }
            var frame = Solid("Props/Board_Frame", new Color(0.38f, 0.4f, 0.42f));
            var face = Solid(whiteboard ? "Props/Whiteboard_Face" : "Props/Corkboard_Face",
                whiteboard ? new Color(0.94f, 0.94f, 0.91f) : new Color(0.66f, 0.44f, 0.25f));
            foreach (var renderer in renderers)
            {
                renderer.sharedMaterials = renderer.sharedMaterials.Select(material => frame).ToArray();
            }
            var bounds = HospitalArtGeometry.Bounds(instance);
            var size = bounds.size * 0.9f;
            var normal = whiteboard ? Vector3.back : Vector3.right;
            var depth = whiteboard ? bounds.extents.z : bounds.extents.x;
            if (whiteboard)
            {
                size.z = 0.008f;
            }
            else
            {
                size.x = 0.008f;
            }
            HospitalArtGeometry.Cube("Board_Face", instance.transform.parent,
                bounds.center + normal * (depth + 0.005f), size, Quaternion.identity, face, false);
        }
    }
}
