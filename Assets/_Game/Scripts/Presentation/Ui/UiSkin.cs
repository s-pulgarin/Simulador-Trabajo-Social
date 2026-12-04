using TMPro;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    public enum UiText { Display, Title, Heading, Subheading, Body, Small, Caption, Overline }

    // Paleta de uso por superficie: «Dark» (menús, diálogo, HUD) y «Paper» (expediente, informe, documentos).
    public sealed class UiSkin
    {
        public static readonly UiSkin Dark = new UiSkin
        {
            Surface = UiTheme.WithAlpha(UiTheme.Primary, 0.97f),
            SurfaceRing = UiTheme.WithAlpha(UiTheme.Paper, 0.14f),
            Text = UiTheme.OnDark, TextSoft = UiTheme.OnDarkSoft, Heading = UiTheme.OnDark,
            Overline = UiTheme.Accent, Divider = UiTheme.WithAlpha(UiTheme.Paper, 0.16f),
            HeaderBand = UiTheme.WithAlpha(UiTheme.PrimaryDeep, 0.55f), HeaderText = UiTheme.OnDark,
            FooterBand = UiTheme.WithAlpha(UiTheme.PrimaryDeep, 0.55f),
            Backdrop = UiTheme.WithAlpha(UiTheme.PrimaryDeep, 0.7f),
            Primary = UiButtonKind.Primary, Secondary = UiButtonKind.Secondary, Card = UiButtonKind.Option
        };

        public static readonly UiSkin Paper = new UiSkin
        {
            Surface = UiTheme.Paper, SurfaceRing = UiTheme.PaperLine,
            Text = UiTheme.Ink, TextSoft = UiTheme.InkSoft, Heading = UiTheme.Primary,
            Overline = UiTheme.AccentDeep, Divider = UiTheme.PaperLine,
            HeaderBand = UiTheme.Primary, HeaderText = UiTheme.Paper,
            FooterBand = UiTheme.PaperDark,
            Backdrop = UiTheme.WithAlpha(UiTheme.PrimaryDeep, 0.78f),
            Primary = UiButtonKind.Primary, Secondary = UiButtonKind.PaperSecondary, Card = UiButtonKind.Card
        };

        public Color Surface, SurfaceRing, Text, TextSoft, Heading, Overline, Divider;
        public Color HeaderBand, HeaderText, FooterBand, Backdrop;
        public UiButtonKind Primary, Secondary, Card;

        public TextMeshProUGUI Write(Transform parent, string value, UiText role, Color? color = null)
        {
            float size;
            var bold = false;
            Color tint;
            switch (role)
            {
                case UiText.Display: size = UiTheme.Display; bold = true; tint = Heading; break;
                case UiText.Title: size = UiTheme.Title; bold = true; tint = Heading; break;
                case UiText.Heading: size = UiTheme.Heading; bold = true; tint = Heading; break;
                case UiText.Subheading: size = UiTheme.Subheading; bold = true; tint = Heading; break;
                case UiText.Small: size = UiTheme.Small; tint = TextSoft; break;
                case UiText.Caption: size = UiTheme.Caption; tint = TextSoft; break;
                case UiText.Overline: size = UiTheme.Caption; bold = true; tint = Overline; break;
                default: size = UiTheme.Body; tint = Text; break;
            }
            var text = UiBuilder.Text(parent, value, size, color ?? tint, bold);
            if (role == UiText.Overline)
            {
                text.characterSpacing = 6f;
                text.fontStyle = FontStyles.UpperCase;
            }
            return text;
        }
    }
}
