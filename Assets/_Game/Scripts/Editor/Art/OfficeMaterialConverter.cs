using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace TrabajoSocial.Editor.Art
{
    public static class OfficeMaterialConverter
    {
        public const string OfficeRoot = "Assets/_Art/Imported/LowPolyOfficeEssentials";

        [MenuItem("Tools/Trabajo Social/Art/Convert Office Materials To URP")]
        public static void ConvertOfficeMaterials()
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                Debug.LogError("No está disponible Universal Render Pipeline/Lit.");
                return;
            }
            var count = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { OfficeRoot }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.StartsWith(OfficeRoot + "/", System.StringComparison.Ordinal) ||
                    !path.EndsWith(".mat", System.StringComparison.OrdinalIgnoreCase)) continue;
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (!Convert(material, shader)) continue;
                EditorUtility.SetDirty(material);
                AssetDatabase.SaveAssetIfDirty(material);
                count++;
            }
            Debug.Log("Office Materials To URP: " + count + " materiales convertidos.");
        }

        public static bool Convert(Material material, Shader shader)
        {
            if (material == null || shader == null || material.shader == null) return false;
            var legacyCutout = material.shader.name == "Legacy Shaders/Transparent/Cutout/Diffuse";
            if (material.shader.name != "Standard" && !legacyCutout) return false;
            var texture = material.GetTexture("_MainTex");
            var tiling = material.GetTextureScale("_MainTex");
            var offset = material.GetTextureOffset("_MainTex");
            var color = material.GetColor("_Color");
            var mode = legacyCutout ? 1 : Mathf.RoundToInt(material.GetFloat("_Mode"));
            var metallic = ReadFloat(material, "_Metallic");
            var smoothness = ReadFloat(material, "_Glossiness");
            var cutoff = material.HasProperty("_Cutoff") ? material.GetFloat("_Cutoff") : 0.5f;
            var emission = material.HasProperty("_EmissionColor") ? material.GetColor("_EmissionColor") : Color.black;
            var emissionMap = material.HasProperty("_EmissionMap") ? material.GetTexture("_EmissionMap") : null;
            var metallicMap = material.HasProperty("_MetallicGlossMap") ?
                material.GetTexture("_MetallicGlossMap") : null;
            var smoothnessChannel = ReadFloat(material, "_SmoothnessTextureChannel");
            if (metallicMap != null || smoothnessChannel > 0f)
                smoothness = ReadFloat(material, "_GlossMapScale");
            var normalMap = material.HasProperty("_BumpMap") ? material.GetTexture("_BumpMap") : null;
            var normalScale = material.HasProperty("_BumpScale") ? material.GetFloat("_BumpScale") : 1f;
            var queue = material.renderQueue;
            var flags = material.globalIlluminationFlags;
            var emissionEnabled = material.IsKeywordEnabled("_EMISSION");
            material.shader = shader;
            material.shaderKeywords = System.Array.Empty<string>();
            material.SetTexture("_BaseMap", texture);
            material.SetTextureScale("_BaseMap", tiling);
            material.SetTextureOffset("_BaseMap", offset);
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_SmoothnessTextureChannel", smoothnessChannel);
            material.SetFloat("_Cutoff", cutoff);
            material.SetTexture("_MetallicGlossMap", metallicMap);
            material.SetTexture("_BumpMap", normalMap);
            material.SetFloat("_BumpScale", normalScale);
            material.SetTexture("_EmissionMap", emissionMap);
            material.SetColor("_EmissionColor", emission);
            material.globalIlluminationFlags = flags;
            if (metallicMap != null) material.EnableKeyword("_METALLICSPECGLOSSMAP");
            if (smoothnessChannel > 0f) material.EnableKeyword("_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A");
            if (normalMap != null) material.EnableKeyword("_NORMALMAP");
            if (emissionEnabled) material.EnableKeyword("_EMISSION");
            var transparent = mode >= 2;
            material.SetFloat("_Surface", transparent ? 1f : 0f);
            material.SetFloat("_AlphaClip", mode == 1 ? 1f : 0f);
            material.SetFloat("_Blend", mode == 3 ? 1f : 0f);
            material.SetFloat("_SrcBlend", (float)(transparent && mode != 3 ?
                BlendMode.SrcAlpha : BlendMode.One));
            material.SetFloat("_DstBlend", (float)(transparent ? BlendMode.OneMinusSrcAlpha : BlendMode.Zero));
            material.SetFloat("_ZWrite", transparent ? 0f : 1f);
            material.SetOverrideTag("RenderType", transparent ? "Transparent" :
                mode == 1 ? "TransparentCutout" : "Opaque");
            if (mode == 1) material.EnableKeyword("_ALPHATEST_ON");
            if (transparent) material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            if (mode == 3) material.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            material.SetShaderPassEnabled("ShadowCaster", !transparent);
            material.renderQueue = queue >= 0 ? queue : transparent ? 3000 : mode == 1 ? 2450 : 2000;
            return true;
        }

        static float ReadFloat(Material material, string property)
        {
            return material.HasProperty(property) ? material.GetFloat(property) : 0f;
        }
    }
}
