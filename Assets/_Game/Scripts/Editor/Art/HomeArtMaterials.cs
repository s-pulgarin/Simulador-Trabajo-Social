using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HomeArtMaterials
    {
        public static readonly IReadOnlyDictionary<string, Color> Palette = new Dictionary<string, Color>
        {
            { "Cream", Hex("#EADFC8") },
            { "Beige", Hex("#D8C7A5") },
            { "Wood", Hex("#A57B4F") },
            { "Ceiling", Hex("#F5EFDF") },
            { "Olive", Hex("#85835A") },
            { "Terracotta", Hex("#B77352") },
            { "Mustard", Hex("#B9A16B") },
            { "Linen", Hex("#E6DCC4") },
            { "Ceramic", Hex("#E9E2D4") },
            { "Dark", Hex("#29251F") },
            { "Bread", Hex("#C69148") },
            { "Coffee", Hex("#302016") },
            { "Pavement", Hex("#ADA292") },
            { "Asphalt", Hex("#69645C") }
        };

        static Color Hex(string text)
        {
            ColorUtility.TryParseHtmlString(text, out var color);
            return color;
        }

        public static Material Solid(string category)
        {
            var material = HospitalArtMaterials.Solid("Home/" + category, Palette[category]);
            foreach (var property in material.GetTexturePropertyNames()) material.SetTexture(property, null);
            material.DisableKeyword("_NORMALMAP");
            material.DisableKeyword("_PARALLAXMAP");
            material.DisableKeyword("_DETAIL_MULX2");
            material.SetFloat("_Smoothness", 0.12f);
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssetIfDirty(material);
            return material;
        }

        public static void GeneratePalette()
        {
            foreach (var category in Palette.Keys) Solid(category);
        }

        public static string Category(HospitalElementData item)
        {
            var name = (item.asset ?? "").ToLowerInvariant();
            if (item.type == "wall") return item.room == "bath" ? "Beige" : "Cream";
            if (item.type == "ceiling") return "Ceiling";
            if (item.id == "counter" || item.id == "sink" || item.id == "pantry") return "Cream";
            if (item.type == "floor") return item.room == "exterior" ? "Pavement" : "Wood";
            if (name.Contains("curtain")) return "Linen";
            if (name.Contains("rug") || name.Contains("mat")) return "Terracotta";
            if (name.Contains("armchair")) return "Mustard";
            if (name.Contains("sofa") || name.Contains("cushion")) return "Olive";
            if (name.Contains("bath_") || name.Contains("appl_") || name.Contains("ware_")) return "Ceramic";
            return "Wood";
        }

        public static void Apply(HospitalElementData item, GameObject instance)
        {
            if (string.IsNullOrEmpty(item.asset)) return;
            var category = Category(item);
            if (item.type == "wall" || item.type == "ceiling")
            {
                foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
                    renderer.sharedMaterials = renderer.sharedMaterials.Select(_ => Solid(category)).ToArray();
                return;
            }
            // Preserve small family decorations, food labels, foliage and reflective surfaces.
            var name = (item.asset ?? "").ToLowerInvariant();
            if (name.Contains("decor_") || name.Contains("plant_") || name.Contains("food_") ||
                name.Contains("mirror") || name.Contains("monitor")) return;
            foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
            {
                renderer.sharedMaterials = renderer.sharedMaterials.Select(source =>
                {
                    if (source == null) return Solid(category);
                    if (source.name.ToLowerInvariant().Contains("glass")) return source;
                    AssetDatabase.TryGetGUIDAndLocalFileIdentifier(source, out string guid, out long localId);
                    var copy = HospitalArtMaterials.Copy(source,
                        "Home/Copies/" + category + "_" + guid + "_" + localId);
                    copy.SetColor("_BaseColor", Palette[category]);
                    // The shared atlas contains cold colors; use a solid category on furniture/walls.
                    if (copy.HasProperty("_BaseMap") && item.type != "floor") copy.SetTexture("_BaseMap", null);
                    copy.SetFloat("_Smoothness", 0.15f);
                    EditorUtility.SetDirty(copy);
                    AssetDatabase.SaveAssetIfDirty(copy);
                    return copy;
                }).ToArray();
            }
        }
    }
}
