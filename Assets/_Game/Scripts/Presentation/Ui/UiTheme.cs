using TMPro;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    // Única fuente de verdad del estilo visual: paleta, tipografía y escala de tamaños.
    public static class UiTheme
    {
        public static readonly Color Primary = Hex("243E47");
        public static readonly Color Secondary = Hex("527C80");
        public static readonly Color Paper = Hex("F5F2EB");
        public static readonly Color Accent = Hex("D5A66C");
        public static readonly Color Alert = Hex("A64D48");

        public static readonly Color PrimaryDeep = Hex("162A31");
        public static readonly Color PrimarySoft = Hex("33535D");
        public static readonly Color PaperDark = Hex("E6DFCF");
        public static readonly Color PaperLine = Hex("D2C9B4");
        public static readonly Color PaperCard = Hex("FBF9F4");
        public static readonly Color Ink = Hex("1D2D33");
        public static readonly Color InkSoft = Hex("566A70");
        public static readonly Color OnDark = Paper;
        public static readonly Color OnDarkSoft = Hex("B7C6C8");
        public static readonly Color AccentDeep = Hex("8A5E24");
        public static readonly Color AccentTint = Hex("F4E6CE");
        public static readonly Color AlertTint = Hex("F1DCD9");
        public static readonly Color SecondaryTint = Hex("DCE8E7");

        public const float Display = 88f;
        public const float Title = 46f;
        public const float Heading = 34f;
        public const float Subheading = 28f;
        public const float Body = 27f;
        public const float Small = 22f;
        public const float Caption = 19f;

        static TMP_FontAsset body;
        static TMP_FontAsset bold;

        public static TMP_FontAsset BodyFont => body != null ? body : body = Load("UiFonts/Roboto-Regular SDF");
        public static TMP_FontAsset BoldFont => bold != null ? bold : bold = Load("UiFonts/Roboto-Bold SDF");

        static TMP_FontAsset Load(string path)
        {
            var font = Resources.Load<TMP_FontAsset>(path);
            return font != null ? font : TMP_Settings.defaultFontAsset;
        }

        public static Color Hex(string value)
        {
            return ColorUtility.TryParseHtmlString("#" + value, out var color) ? color : Color.magenta;
        }

        public static Color WithAlpha(Color color, float alpha) => new Color(color.r, color.g, color.b, alpha);
    }
}
