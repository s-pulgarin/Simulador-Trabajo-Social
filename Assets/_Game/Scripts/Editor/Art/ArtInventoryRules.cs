using System;
using System.Collections.Generic;

namespace TrabajoSocial.Editor.Art
{
    public static class ArtInventoryRules
    {
        private static readonly string[][] Categories =
        {
            new[] { "camilla", "stretcher", "gurney", "camilla" },
            new[] { "cama", "bed", "cama" },
            new[] { "silla", "chair", "stool", "seat", "silla" },
            new[] { "mesa", "table", "desk", "mesa" },
            new[] { "monitor", "monitor", "screen", "display" },
            new[] { "armario", "cabinet", "wardrobe", "locker", "cupboard", "armario" },
            new[] { "personaje", "character", "patient", "doctor", "nurse", "personaje" },
            new[] { "pared", "wall", "pared" },
            new[] { "suelo", "floor", "suelo" },
            new[] { "puerta", "door", "puerta" },
            new[] { "ventana", "window", "ventana" },
            new[] { "decoración", "plant", "poster", "picture", "decoration", "vase", "decor" }
        };

        public static string Category(string name)
        {
            var value = (name ?? string.Empty).ToLowerInvariant();
            foreach (var category in Categories)
            {
                for (var i = 1; i < category.Length; i++)
                {
                    if (value.Contains(category[i])) return category[0];
                }
            }

            return "otro";
        }

        public static string ShaderCompatibility(string name)
        {
            if (string.IsNullOrEmpty(name) || name == "Hidden/InternalErrorShader") return "roto";
            if (name == "Universal Render Pipeline/Lit" || name == "Universal Render Pipeline/Simple Lit" ||
                name == "Universal Render Pipeline/Unlit") return "OK";
            if (name.StartsWith("Standard", StringComparison.Ordinal) ||
                name.StartsWith("Legacy Shaders/", StringComparison.Ordinal) ||
                name.StartsWith("Sprites/", StringComparison.Ordinal) ||
                name.StartsWith("Particles/", StringComparison.Ordinal)) return "requiere conversión";
            return "revisar";
        }

        public static string Pivot(float minimumY, float maximumY)
        {
            var tolerance = Math.Max(0.005f, Math.Abs(maximumY - minimumY) * 0.02f);
            if (Math.Abs(minimumY) <= tolerance) return "base";
            if (Math.Abs((minimumY + maximumY) * 0.5f) <= tolerance) return "centro";
            return "otro";
        }

        public static List<string> Flags(float x, float y, float z, long triangles,
            float importScale, string pivot)
        {
            var flags = new List<string>();
            if (x > 6f || y > 6f || z > 6f || x < 0.03f || y < 0.03f || z < 0.03f)
                flags.Add("escala sospechosa");
            if (triangles > 5000) flags.Add("muchas tris");
            if (Math.Abs(importScale - 1f) > 0.0001f) flags.Add("escala de importación distinta de 1");
            if (pivot != "base") flags.Add("pivote no en la base");
            return flags;
        }
    }
}
