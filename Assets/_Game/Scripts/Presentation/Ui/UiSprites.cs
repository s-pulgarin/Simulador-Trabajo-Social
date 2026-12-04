using System;
using System.Collections.Generic;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    public enum UiIcon { None, Check, Cross, Clock, Half, Exclaim, Dash, Dot, Circle, Ring }

    // Sprites sencillos generados por código (sin dependencias de arte): paneles redondeados, aros e iconos.
    public static class UiSprites
    {
        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        static Texture2D gradient;

        public static Sprite Rounded => Get("rounded", () => Slice(32, 7f, 0f, 9));
        public static Sprite Ring => Get("ring", () => Slice(32, 7f, 2f, 9));
        public static Sprite RingThick => Get("ringThick", () => Slice(32, 7f, 3.5f, 9));
        public static Sprite Square => Get("square", () => Slice(8, 0f, 0f, 0));
        public static Sprite Icon(UiIcon icon) => Get("icon" + icon, () => Glyph(icon));

        static Sprite Get(string key, Func<Sprite> create)
        {
            if (Cache.TryGetValue(key, out var sprite) && sprite != null) return sprite;
            sprite = create();
            Cache[key] = sprite;
            return sprite;
        }

        static Texture2D NewTexture(int size)
        {
            return new Texture2D(size, size, TextureFormat.RGBA32, true)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
        }

        static Sprite Slice(int size, float radius, float thickness, int border)
        {
            var texture = NewTexture(size);
            var half = size * 0.5f;
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var px = Mathf.Abs(x + 0.5f - half) - (half - radius);
                var py = Mathf.Abs(y + 0.5f - half) - (half - radius);
                var distance = new Vector2(Mathf.Max(px, 0f), Mathf.Max(py, 0f)).magnitude +
                    Mathf.Min(Mathf.Max(px, py), 0f) - radius;
                var alpha = Mathf.Clamp01(0.5f - distance);
                if (thickness > 0f) alpha *= Mathf.Clamp01(distance + thickness + 0.5f);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
            texture.SetPixels32(pixels);
            texture.Apply(true, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(border, border, border, border));
        }

        static float Segment(Vector2 p, Vector2 a, Vector2 b)
        {
            var ab = b - a;
            var t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            return Vector2.Distance(p, a + ab * t);
        }

        static Sprite Glyph(UiIcon icon)
        {
            const int size = 64;
            var texture = NewTexture(size);
            var centre = new Vector2(32f, 32f);
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var p = new Vector2(x + 0.5f, y + 0.5f);
                var d = 1000f;
                switch (icon)
                {
                    case UiIcon.Check:
                        d = Mathf.Min(Segment(p, new Vector2(15f, 33f), new Vector2(27f, 21f)),
                            Segment(p, new Vector2(27f, 21f), new Vector2(50f, 46f))) - 3.5f;
                        break;
                    case UiIcon.Cross:
                        d = Mathf.Min(Segment(p, new Vector2(18f, 18f), new Vector2(46f, 46f)),
                            Segment(p, new Vector2(18f, 46f), new Vector2(46f, 18f))) - 3.5f;
                        break;
                    case UiIcon.Clock:
                        d = Mathf.Min(Mathf.Abs(Vector2.Distance(p, centre) - 25f) - 2.5f,
                            Mathf.Min(Segment(p, centre, new Vector2(32f, 46f)),
                                Segment(p, centre, new Vector2(43f, 26f))) - 2.5f);
                        break;
                    case UiIcon.Half:
                        d = Mathf.Abs(Vector2.Distance(p, centre) - 25f) - 2.5f;
                        if (p.x < 32f) d = Mathf.Min(d, Vector2.Distance(p, centre) - 19f);
                        break;
                    case UiIcon.Exclaim:
                        d = Mathf.Min(Segment(p, new Vector2(32f, 28f), new Vector2(32f, 49f)) - 3.5f,
                            Vector2.Distance(p, new Vector2(32f, 16f)) - 4.5f);
                        break;
                    case UiIcon.Dash:
                        d = Segment(p, new Vector2(18f, 32f), new Vector2(46f, 32f)) - 3.5f;
                        break;
                    case UiIcon.Dot:
                        d = Vector2.Distance(p, centre) - 14f;
                        break;
                    case UiIcon.Circle:
                        d = Vector2.Distance(p, centre) - 30f;
                        break;
                    case UiIcon.Ring:
                        d = Mathf.Abs(Vector2.Distance(p, centre) - 28f) - 2f;
                        break;
                }
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(0.5f - d) * 255f));
            }
            texture.SetPixels32(pixels);
            texture.Apply(true, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        // Degradado horizontal de opaco (izquierda) a transparente (derecha), para velos de lectura.
        public static Texture2D HorizontalGradient()
        {
            if (gradient != null) return gradient;
            gradient = new Texture2D(256, 1, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.HideAndDontSave
            };
            for (var x = 0; x < 256; x++)
            {
                var t = x / 255f;
                var u = Mathf.Clamp01((t - 0.36f) / 0.6f);
                var alpha = 1f - u * u * (3f - 2f * u);
                gradient.SetPixel(x, 0, new Color(1f, 1f, 1f, alpha));
            }
            gradient.Apply(false, true);
            return gradient;
        }
    }
}
