using System;
using UnityEditor;
using UnityEngine;

namespace TrabajoSocial.Editor.Audio
{
    [InitializeOnLoad]
    public sealed class AudioImportConfigurator : AssetPostprocessor
    {
        const string AudioFolder = "Assets/_Game/Resources/Audio/";

        static AudioImportConfigurator()
        {
            EditorApplication.delayCall += ConfigureExisting;
        }

        void OnPreprocessAudio()
        {
            if (IsGameAudio(assetPath)) Configure((AudioImporter)assetImporter);
        }

        static bool IsGameAudio(string path)
        {
            return path.StartsWith(AudioFolder, StringComparison.Ordinal) &&
                path.EndsWith(".wav", StringComparison.OrdinalIgnoreCase);
        }

        static bool Configure(AudioImporter importer)
        {
            var ambience = System.IO.Path.GetFileNameWithoutExtension(importer.assetPath).StartsWith("amb_",
                StringComparison.Ordinal);
            var expected = ambience ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            var settings = importer.defaultSampleSettings;
            var compression = ambience ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM;
            if (settings.loadType == expected && settings.compressionFormat == compression) return false;
            settings.loadType = expected;
            settings.compressionFormat = compression;
            importer.defaultSampleSettings = settings;
            return true;
        }

        static void ConfigureExisting()
        {
            if (!AssetDatabase.IsValidFolder(AudioFolder.TrimEnd('/'))) return;
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { AudioFolder.TrimEnd('/') }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!IsGameAudio(path)) continue;
                var importer = AssetImporter.GetAtPath(path) as AudioImporter;
                if (importer != null && Configure(importer)) importer.SaveAndReimport();
            }
        }
    }
}
