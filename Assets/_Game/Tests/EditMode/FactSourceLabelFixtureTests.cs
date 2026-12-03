using NUnit.Framework;
using TrabajoSocial.Presentation.Ui;

namespace TrabajoSocial.Tests
{
    public sealed class FactSourceLabelFixtureTests
    {
        [TestCase("observation", "Joaquín", "Observación directa en vivienda")]
        [TestCase("testimony", "Joaquín", "Joaquín")]
        [TestCase("record", "Medicina interna", "Medicina interna")]
        public void Fixture_SourceLabelPreservesSourceExceptForObservations(
            string kind, string source, string expected)
        {
            Assert.That(CaseUiLabels.FactSourceLabel(kind, source), Is.EqualTo(expected));
        }
    }
}
