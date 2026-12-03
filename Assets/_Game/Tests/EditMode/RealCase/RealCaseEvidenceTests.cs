using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Tests
{
    public sealed class RealCaseEvidenceTests
    {
        [TestCase(null, Results.Partial)]
        [TestCase("F_OBS_FRIDGE", Results.Satisfactory)]
        [TestCase("F_J_MOB_SELF", Results.Satisfactory)]
        public void CareEvidenceRelationAloneChangesAnalysis(string evidenceId, string expected)
        {
            var player = RealCaseRoutes.ReviewPlan(visit: true);
            player.Relate("F_J_FOOD", "R_J_CARE", false);
            Assert.That(player.State.ReportDraft.Relations.Any(r =>
                r.FromId == "R_J_CARE" || r.ToId == "R_J_CARE"), Is.False,
                "CONTENIDO: la ruta base debe carecer de relaciones con R_J_CARE.");
            if (evidenceId != null)
            {
                Assert.That(player.State.Facts.ContainsKey(evidenceId), Is.True,
                    "CONTENIDO: la visita no descubre " + evidenceId);
                player.SelectFact(evidenceId);
                player.Relate(evidenceId, "R_J_CARE");
                Assert.That(player.State.ReportDraft.Relations.Count(r =>
                    r.FromId == "R_J_CARE" || r.ToId == "R_J_CARE"), Is.EqualTo(1));
            }

            player.BeginClosing();
            player.Submit();
            var result = player.Evaluate();
            Assert.That(result.Dimensions.Single(d => d.DimensionId == "analysis").Result,
                Is.EqualTo(expected), RealCasePlaythroughTests.Describe(result));
        }
    }
}
