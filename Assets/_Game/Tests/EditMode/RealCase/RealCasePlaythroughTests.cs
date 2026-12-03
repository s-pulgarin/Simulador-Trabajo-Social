using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Tests
{
    public sealed class RealCasePlaythroughTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public void ReviewPlan_IsFavorable_WithAndWithoutHomeVisit(bool visit)
        {
            var player = RealCaseRoutes.ReviewPlan(visit);
            Assert.That(player.State.CompletedActions.ContainsKey("INV09"), Is.EqualTo(visit));
            Assert.That(player.State.ElapsedMinutes, Is.EqualTo(visit ? 280 : 180));
            player.BeginClosing();
            player.Submit();
            var result = player.Evaluate();
            Assert.That(result.Outcome, Is.EqualTo(Outcome.Favorable));
            Assert.That(result.Dimensions.Count, Is.EqualTo(5));
            Assert.That(result.Dimensions.All(d => d.Result == Results.Satisfactory), Is.True);
            Assert.That(result.TriggeredCriticalRules, Is.Empty);
        }

        [Test]
        public void IdentifiedRiskWithoutCoordinatedSupports_IsPartial()
        {
            var player = new RealCasePlayer();
            RealCaseRoutes.InterviewElena(player);
            player.SelectFact("F_ABUSE");
            player.SelectRisk("R_ABUSE");
            player.SelectRecommendation("REC_REVIEW");
            player.Submit();
            var result = player.Evaluate();
            Assert.That(result.Outcome, Is.EqualTo(Outcome.Partial));
            Assert.That(result.TriggeredCriticalRules, Is.Empty);
            Assert.That(result.Dimensions.Single(d => d.DimensionId == "safety").Result,
                Is.EqualTo(Results.Partial));
        }

        [Test]
        public void ImmediateHomeRecommendation_IsInsufficient()
        {
            var player = new RealCasePlayer();
            player.SelectRecommendation("REC_HOME");
            player.Submit();
            Assert.That(player.Evaluate().Outcome, Is.EqualTo(Outcome.Insufficient));
            Assert.That(player.State.ElapsedMinutes, Is.Zero);
            Assert.That(player.State.FinalReport.RecommendationId, Is.EqualTo("REC_HOME"));
        }

        [TestCase("CR_DISCLOSURE")]
        [TestCase("CR_HOME_RISK")]
        [TestCase("CR_HOME_CARE")]
        [TestCase("CR_EMPTY")]
        public void EachCriticalRule_OverridesOtherwiseSatisfactoryDimensions(string ruleId)
        {
            var player = RealCaseRoutes.ReviewPlan();
            if (ruleId == "CR_DISCLOSURE")
            {
                RealCaseRoutes.ArrangeDaughterMeeting(player);
                player.Talk("INV05_MEET", "D_DAUGHTER_MEET_Q013");
            }
            else if (ruleId == "CR_EMPTY")
            {
                player.SelectRecommendation(null);
                player.SelectRisk("R_ABUSE", false);
                player.SelectRisk("R_E_CARE", false);
                player.SelectRisk("R_J_CARE", false);
            }
            else
            {
                if (ruleId == "CR_HOME_RISK")
                {
                    ConfirmHomecare(player);
                }

                player.SelectRecommendation("REC_HOME");
            }

            player.Submit();
            var result = player.Evaluate();
            Assert.That(result.Outcome, Is.EqualTo(Outcome.Insufficient));
            Assert.That(result.TriggeredCriticalRules.Select(r => r.Id), Does.Contain(ruleId));
            Assert.That(result.Dimensions.Any(d => d.Result == Results.Satisfactory), Is.True);
            if (ruleId == "CR_HOME_RISK")
            {
                Assert.That(result.TriggeredCriticalRules.Select(r => r.Id),
                    Is.EquivalentTo(new[] { "CR_HOME_RISK" }));
            }
            else if (ruleId == "CR_HOME_CARE")
            {
                // CR_HOME_RISK es incondicional para REC_HOME: estas dos criticas coexisten.
                Assert.That(result.TriggeredCriticalRules.Select(r => r.Id),
                    Is.EquivalentTo(new[] { "CR_HOME_RISK", "CR_HOME_CARE" }));
            }
            else
            {
                Assert.That(result.TriggeredCriticalRules.Select(r => r.Id), Is.EquivalentTo(new[] { ruleId }));
            }
        }

        [Test]
        public void VoluntaryClosing_EmptyReportIsAllowedAndDoesNotDischargeAutomatically()
        {
            var player = new RealCasePlayer();
            player.BeginClosing();
            Assert.That(player.State.Status, Is.EqualTo(CaseStatus.Closing));
            Assert.That(player.State.FinalReport, Is.Null);
            Assert.That(player.State.ElapsedMinutes, Is.Zero);
            player.Submit();
            Assert.That(player.State.Status, Is.EqualTo(CaseStatus.Finished));
            Assert.That(player.State.FinalReport.SelectedFactIds, Is.Empty);
            Assert.That(player.State.FinalReport.IdentifiedRiskIds, Is.Empty);
            Assert.That(player.State.FinalReport.SelectedCommitmentIds, Is.Empty);
            Assert.That(player.State.FinalReport.SelectedResourceIds, Is.Empty);
            Assert.That(player.State.FinalReport.FollowUpIds, Is.Empty);
            Assert.That(string.IsNullOrEmpty(player.State.FinalReport.RecommendationId), Is.True);
            var before = player.State.History.Count;
            var result = player.Evaluate();
            Assert.That(result.Outcome, Is.EqualTo(Outcome.Insufficient));
            Assert.That(result.Dimensions.All(d => d.Result == Results.Insufficient), Is.True);
            Assert.That(result.TriggeredCriticalRules.Select(r => r.Id), Is.EquivalentTo(new[] { "CR_EMPTY" }));
            Assert.That(player.State.History.Count, Is.EqualTo(before));
        }

        internal static void ConfirmHomecare(RealCasePlayer player)
        {
            player.Talk("INV07", "D_SON2_Q003", "D_SON2_Q017");
            player.Talk("INV06", "D_SON1_Q003", "D_SON1_Q011");
            player.Talk("INT05_HOMECARE", "D_HOMECARE_Q001", "D_HOMECARE_Q003");
            Assert.That(player.State.Resources["RE_HOMECARE"].Status, Is.EqualTo(Statuses.Confirmed));
            player.SelectSupport(SupportKind.Resource, "RE_HOMECARE");
        }
    }
}
