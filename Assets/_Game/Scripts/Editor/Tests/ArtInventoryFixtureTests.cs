using NUnit.Framework;
using TrabajoSocial.Editor.Art;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class ArtInventoryFixtureTests
    {
        [TestCase("FIXTURE_Hospital_Bed", "cama")]
        [TestCase("FIXTURE_CHAIR_02", "silla")]
        [TestCase("FIXTURE_Desk", "mesa")]
        [TestCase("FIXTURE_Gurney", "camilla")]
        [TestCase("FIXTURE_Nurse", "personaje")]
        [TestCase("FIXTURE_Window", "ventana")]
        [TestCase("FIXTURE_Unknown", "otro")]
        public void Fixture_CategoryUsesFilenameKeywords(string name, string expected)
        {
            Assert.That(ArtInventoryRules.Category(name), Is.EqualTo(expected));
        }

        [TestCase("Universal Render Pipeline/Lit", "OK")]
        [TestCase("Universal Render Pipeline/Simple Lit", "OK")]
        [TestCase("Universal Render Pipeline/Unlit", "OK")]
        [TestCase("Standard", "requiere conversión")]
        [TestCase("Legacy Shaders/Diffuse", "requiere conversión")]
        [TestCase("Sprites/Default", "requiere conversión")]
        [TestCase("Particles/Standard Unlit", "requiere conversión")]
        [TestCase(null, "roto")]
        [TestCase("Hidden/InternalErrorShader", "roto")]
        [TestCase("FIXTURE/Custom", "revisar")]
        public void Fixture_ShaderCompatibilityUsesName(string name, string expected)
        {
            Assert.That(ArtInventoryRules.ShaderCompatibility(name), Is.EqualTo(expected));
        }

        [TestCase(0f, 2f, "base")]
        [TestCase(-1f, 1f, "centro")]
        [TestCase(-0.3f, 1.7f, "otro")]
        [TestCase(-0.01f, 1.99f, "base")]
        public void Fixture_PivotIsRelativeToMeshBase(float minimumY, float maximumY, string expected)
        {
            Assert.That(ArtInventoryRules.Pivot(minimumY, maximumY), Is.EqualTo(expected));
        }

        [TestCase(6f, 0.03f, 1f, false)]
        [TestCase(6.01f, 1f, 1f, true)]
        [TestCase(1f, 0.029f, 1f, true)]
        [TestCase(1f, 1f, 7f, true)]
        public void Fixture_ScaleChecksEveryDimension(float x, float y, float z, bool suspicious)
        {
            Assert.That(ArtInventoryRules.Flags(x, y, z, 5000, 1f, "base")
                .Contains("escala sospechosa"), Is.EqualTo(suspicious));
        }

        [Test]
        public void Fixture_FlagsCombineIndependentProblems()
        {
            Assert.That(ArtInventoryRules.Flags(1f, 1f, 1f, 5001, 0.01f, "centro"), Is.EquivalentTo(new[]
            {
                "muchas tris", "escala de importación distinta de 1", "pivote no en la base"
            }));
            Assert.That(ArtInventoryRules.Flags(1f, 1f, 1f, 5000, 1f, "base"), Is.Empty);
        }
    }
}
