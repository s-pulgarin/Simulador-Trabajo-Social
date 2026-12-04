using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace TrabajoSocial.Editor.Ui
{
    // Herramienta de verificación visual: en Play Mode renderiza los canvas elegidos (que son Overlay y
    // no salen en capturas de cámara) sobre la vista del mundo a 1280x720 y 1920x1080.
    public static class UiCaptureTool
    {
        public const string OutputFolder = "capturas_ui";
        static readonly Vector2Int[] Sizes = { new Vector2Int(1920, 1080), new Vector2Int(1280, 720) };

        public static string Capture(string name, string[] canvasNames, bool withWorld = true)
        {
            Directory.CreateDirectory(OutputFolder);
            var canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include);
            Camera world = null;
            foreach (var camera in Camera.allCameras)
                if (camera.name != "TmpUiCam" && (world == null || camera.depth > world.depth)) world = camera;
            var report = new StringBuilder();
            foreach (var size in Sizes)
            {
                var target = new RenderTexture(size.x, size.y, 24, RenderTextureFormat.ARGB32,
                    RenderTextureReadWrite.sRGB);
                var holder = new GameObject("TmpUiCam");
                var ui = holder.AddComponent<Camera>();
                ui.clearFlags = CameraClearFlags.Depth;
                ui.cullingMask = ~0;
                ui.orthographic = true;
                ui.targetTexture = target;
                var saved = new List<(Canvas canvas, bool enabled, RenderMode mode, Camera cam, float plane)>();
                try
                {
                    foreach (var canvas in canvases)
                    {
                        saved.Add((canvas, canvas.enabled, canvas.renderMode, canvas.worldCamera, canvas.planeDistance));
                        var show = System.Array.IndexOf(canvasNames, canvas.name) >= 0;
                        canvas.enabled = show;
                        if (!show) continue;
                        canvas.renderMode = RenderMode.ScreenSpaceCamera;
                        canvas.worldCamera = ui;
                        canvas.planeDistance = 1f;
                    }
                    if (world != null && withWorld)
                    {
                        world.targetTexture = target;
                        world.Render();
                    }
                    else ui.clearFlags = CameraClearFlags.SolidColor;
                    ui.Render();
                    RenderTexture.active = target;
                    var texture = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
                    texture.ReadPixels(new Rect(0, 0, size.x, size.y), 0, 0);
                    texture.Apply();
                    RenderTexture.active = null;
                    var path = OutputFolder + "/" + name + "_" + size.x + "x" + size.y + ".png";
                    File.WriteAllBytes(path, texture.EncodeToPNG());
                    report.AppendLine(Path.GetFullPath(path));
                    Object.DestroyImmediate(texture);
                }
                finally
                {
                    if (world != null) world.targetTexture = null;
                    ui.targetTexture = null;
                    foreach (var item in saved)
                    {
                        item.canvas.renderMode = item.mode;
                        item.canvas.worldCamera = item.cam;
                        item.canvas.planeDistance = item.plane;
                        item.canvas.enabled = item.enabled;
                    }
                    Object.DestroyImmediate(target);
                    Object.DestroyImmediate(holder);
                }
            }
            return report.ToString();
        }
    }
}
