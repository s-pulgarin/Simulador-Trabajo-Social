using System.IO;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    // Verificación visual: renderiza vistas a altura de ojos y las compone en una hoja de contacto PNG.
    public static class ArtViewSheet
    {
        public static string Render(string path, Vector3[] eyes, Vector3[] targets, int columns = 3,
            int width = 640, int height = 360, float fov = 70f)
        {
            var rows = (eyes.Length + columns - 1) / columns;
            var sheet = new Texture2D(width * columns, height * rows, TextureFormat.RGB24, false);
            var holder = new GameObject("TmpViewSheetCam");
            var camera = holder.AddComponent<Camera>();
            camera.fieldOfView = fov;
            camera.nearClipPlane = 0.05f;
            var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            try
            {
                camera.targetTexture = target;
                var cell = new Texture2D(width, height, TextureFormat.RGB24, false);
                for (var i = 0; i < eyes.Length; i++)
                {
                    holder.transform.position = eyes[i];
                    holder.transform.LookAt(targets[i]);
                    camera.Render();
                    RenderTexture.active = target;
                    cell.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                    RenderTexture.active = null;
                    var column = i % columns;
                    var row = rows - 1 - i / columns;
                    sheet.SetPixels(column * width, row * height, width, height, cell.GetPixels());
                }
                Object.DestroyImmediate(cell);
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
                File.WriteAllBytes(path, sheet.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = null;
                Object.DestroyImmediate(target);
                Object.DestroyImmediate(holder);
                Object.DestroyImmediate(sheet);
            }
            return Path.GetFullPath(path);
        }
    }
}
