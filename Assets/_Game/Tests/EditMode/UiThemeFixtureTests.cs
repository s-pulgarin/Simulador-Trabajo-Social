using NUnit.Framework;
using TrabajoSocial.Presentation.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace TrabajoSocial.Tests
{
    // Identidad visual centralizada: paleta aprobada, tipografía con español y estados de botón.
    public sealed class UiThemeFixtureTests
    {
        static void Near(Color actual, string hex)
        {
            var expected = UiTheme.Hex(hex);
            Assert.That(actual.r, Is.EqualTo(expected.r).Within(0.004f));
            Assert.That(actual.g, Is.EqualTo(expected.g).Within(0.004f));
            Assert.That(actual.b, Is.EqualTo(expected.b).Within(0.004f));
        }

        [Test]
        public void ApprovedPaletteFixture()
        {
            Near(UiTheme.Primary, "243E47");
            Near(UiTheme.Secondary, "527C80");
            Near(UiTheme.Paper, "F5F2EB");
            Near(UiTheme.Accent, "D5A66C");
            Near(UiTheme.Alert, "A64D48");
        }

        [Test]
        public void FontsCoverSpanishCharactersFixture()
        {
            foreach (var font in new[] { UiTheme.BodyFont, UiTheme.BoldFont })
            {
                Assert.That(font, Is.Not.Null);
                foreach (var character in "ÁÉÍÓÚÜÑáéíóúüñ¿¡«»—…")
                    Assert.That(font.HasCharacter(character, true), Is.True,
                        font.name + " sin glifo " + character);
            }
        }

        [Test]
        public void ButtonStatesChangeColorAndDisableFixture()
        {
            var root = new GameObject("FIXTURE_UiButton", typeof(RectTransform));
            try
            {
                var button = (UiButton)UiBuilder.Button(root.transform, "Prueba", () => { }, UiButtonKind.Card);
                var back = button.GetComponent<Image>();
                var normal = back.color;
                button.Toggled = true;
                Assert.That(back.color, Is.Not.EqualTo(normal), "seleccionado distinto de normal");
                button.Toggled = false;
                Assert.That(back.color, Is.EqualTo(normal));
                button.interactable = false;
                Assert.That(back.color, Is.Not.EqualTo(normal), "deshabilitado distinto de normal");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
