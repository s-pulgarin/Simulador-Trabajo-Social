using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TrabajoSocial.Editor.Ui
{
    // Genera los TMP_FontAsset (Roboto, Apache 2.0) usados por UiTheme. Atlas dinámico con el español precargado.
    public static class UiFontBuilder
    {
        const string OutputFolder = "Assets/_Game/Resources/UiFonts";
        const string Spanish = "ÁÉÍÓÚÜÑáéíóúüñ¿¡«»·—–…“”‘’€•";

        [MenuItem("Tools/Trabajo Social/Generar fuentes de interfaz")]
        public static void Build()
        {
            Directory.CreateDirectory(OutputFolder);
            Create("Assets/_Game/Art/Fonts/Roboto-Regular.ttf", "Roboto-Regular SDF");
            Create("Assets/_Game/Art/Fonts/Roboto-Bold.ttf", "Roboto-Bold SDF");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        static void Create(string fontPath, string assetName)
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
            var path = OutputFolder + "/" + assetName + ".asset";
            AssetDatabase.DeleteAsset(path);
            var asset = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024,
                AtlasPopulationMode.Dynamic, true);
            asset.name = assetName;
            AssetDatabase.CreateAsset(asset, path);
            asset.atlasTexture.name = assetName + " Atlas";
            AssetDatabase.AddObjectToAsset(asset.atlasTexture, asset);
            if (asset.material != null)
            {
                asset.material.name = assetName + " Material";
                AssetDatabase.AddObjectToAsset(asset.material, asset);
            }
            var basic = new System.Text.StringBuilder();
            for (var c = 32; c < 127; c++) basic.Append((char)c);
            asset.TryAddCharacters(basic + Spanish, out var missing);
            if (!string.IsNullOrEmpty(missing)) Debug.LogWarning(assetName + ": sin glifo para «" + missing + "»");
            asset.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset>();
            EditorUtility.SetDirty(asset);
        }
    }
}
