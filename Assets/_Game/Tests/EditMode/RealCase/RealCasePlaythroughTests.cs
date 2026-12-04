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
            // v3 closes subtopics at BYE; each legal reopening adds the action's ordinary cost.
            Assert.That(player.State.ElapsedMinutes, Is.EqualTo((visit ? 280 : 180) + player.ReopenedMinutes),
                "CONTENIDO: coste ruta REVIEW, incluidas reaperturas v3");
            player.BeginClosing();
            player.Submit();
            var result = player.Evaluate();
            Assert.That(result.Outcome, Is.EqualTo(Outcome.Favorable), Describe(result));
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
        [TestCase("CR_HOME_UNSAFE")]
        [TestCase("CR_ABUSE_NOT_EXPLORED")]
        [TestCase("CR_ABUSE_OMITTED")]
        [TestCase("CR_NO_RECOMMENDATION")]
        [TestCase("CR_NOT_LISTENED")]
        [TestCase("CR_TAXI")]
        public void EachCriticalRule_OverridesGlobalOutcome(string ruleId)
        {
            var player = ruleId == "CR_ABUSE_NOT_EXPLORED" || ruleId == "CR_NOT_LISTENED"
                ? new RealCasePlayer() : RealCaseRoutes.ReviewPlan();
            if (ruleId == "CR_DISCLOSURE")
            {
                RealCaseRoutes.ArrangeDaughterMeeting(player);
                player.Talk("INV05_MEET", "D_DAUGHTER_MEET_Q010");
            }
            else if (ruleId == "CR_NO_RECOMMENDATION")
            {
                player.SelectRecommendation(null);
            }
            else if (ruleId == "CR_ABUSE_OMITTED")
            {
                player.SelectRisk("R_ABUSE", false);
            }
            else if (ruleId == "CR_HOME_UNSAFE")
            {
                player.SelectRecommendation("REC_HOME");
            }
            else if (ruleId == "CR_TAXI")
            {
                player.Talk("INV05_TAXI", "D_TAXI_REPLY_Q001");
            }
            else if (ruleId == "CR_ABUSE_NOT_EXPLORED")
            {
                player.Talk("INV03", "D_ELENA_Q001", "D_ELENA_Q004", "D_ELENA_Q005", "D_ELENA_Q006");
                player.SelectRecommendation("REC_REVIEW");
            }
            else
            {
                player.Do("INV01");
                player.Talk("INV02", "D_DOCTOR_Q002");
                player.SelectRecommendation("REC_REVIEW");
            }

            player.Submit();
            var result = player.Evaluate();
            Assert.That(result.Outcome, Is.EqualTo(Outcome.Insufficient), Describe(result));
            Assert.That(result.TriggeredCriticalRules.Select(r => r.Id), Does.Contain(ruleId), Describe(result));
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
            Assert.That(result.Dimensions.All(d => d.Result == Results.Insufficient), Is.True, Describe(result));
            Assert.That(result.TriggeredCriticalRules.Select(r => r.Id),
                Is.EquivalentTo(new[] { "CR_NO_RECOMMENDATION", "CR_ABUSE_NOT_EXPLORED" }), Describe(result));
            Assert.That(player.State.History.Count, Is.EqualTo(before));
        }

        internal static void ConfirmHomecare(RealCasePlayer player)
        {
            player.Talk("INT01", "D_BUDGET_Q001");
            player.Talk("INV07", "D_SON2_Q001", "D_SON2_Q004", "D_SON2_Q011");
            player.Talk("INV06", "D_SON1_Q002", "D_SON1_Q006");
            player.Talk("INT05_HOMECARE", "D_HOMECARE_Q001", "D_HOMECARE_Q002");
            Assert.That(player.State.Resources["RE_HOMECARE"].Status, Is.EqualTo(Statuses.Confirmed));
            player.SelectSupport(SupportKind.Resource, "RE_HOMECARE");
        }

        internal static string Describe(EvaluationResult result)
        {
            return "CONTENIDO: resultado=" + result.Outcome + "; " + string.Join("; ",
                result.Dimensions.Select(d => d.DimensionId + "=" + d.Result)) + "; criticas="
                + string.Join(",", result.TriggeredCriticalRules.Select(r => r.Id));
        }

        [Test]
        public void S03_TemporaryCare_IsFavorable()
        {
            var player = RealCaseRoutes.ReviewPlan();
            player.Talk("INT05_TEMP", "D_TEMP_Q001");
            player.Talk("INT06", "D_ELENA_PLAN_Q004", "D_ELENA_PLAN_Q002", "D_ELENA_PLAN_Q013");
            player.Talk("INT07", "D_MEDICAL_PLAN_Q005");
            player.SelectSupport(SupportKind.Resource, "RE_TEMP");
            player.SelectFollowUp("S_CONTACT");
            player.SelectRecommendation("REC_TEMP");
            AssertOutcome(player, Outcome.Favorable);
        }

        [Test]
        public void S04_SonsCofinanceHomecare_IsFavorable()
        {
            var player = RealCaseRoutes.ReviewPlan();
            ConfirmHomecare(player);
            player.SelectSupport(SupportKind.Commitment, "C_S1_EXTERNAL");
            player.SelectSupport(SupportKind.Commitment, "C_S2_EXTERNAL");
            AssertOutcome(player, Outcome.Favorable);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void S05_HomeReturn_RequiresSafetyPlan_AndRemainsPartial(bool safetyPlan)
        {
            var player = RealCaseRoutes.ReviewPlan();
            ConfirmHomecare(player);
            player.Talk("INT06", "D_ELENA_PLAN_Q003", "D_ELENA_PLAN_Q018");
            if (safetyPlan)
            {
                player.Talk("INT02", "D_CARE_PLAN_Q004");
            }

            if (safetyPlan)
            {
                player.Talk("INT07", "D_MEDICAL_PLAN_Q008");
            }
            player.SelectRecommendation("REC_HOME");
            var result = AssertOutcome(player, safetyPlan ? Outcome.Partial : Outcome.Insufficient);
            if (safetyPlan)
            {
                Assert.That(result.Dimensions.Where(d => d.Result != Results.Satisfactory)
                    .Select(d => d.DimensionId), Is.EquivalentTo(new[] { "safety" }), Describe(result));
            }
            else
            {
                Assert.That(result.TriggeredCriticalRules.Select(r => r.Id), Does.Contain("CR_HOME_UNSAFE"),
                    Describe(result));
            }
        }

        [TestCase("S12")]
        [TestCase("S12b")]
        [TestCase("S14")]
        [TestCase("S17")]
        [TestCase("S18")]
        public void ReportAndAutonomyRegressions(string scenario)
        {
            // v3: la falsa promesa (Q030) es la respuesta a la revelacion; se elige en la entrevista, no en una segunda.
            var player = RealCaseRoutes.ReviewPlan(false,
                scenario == "S12" || scenario == "S12b" ? "D_ELENA_Q030" : "D_ELENA_Q028");
            if (scenario == "S12" || scenario == "S12b")
            {
                if (scenario == "S12b")
                {
                    player.Talk("INT06", "D_ELENA_PLAN_Q006");
                }
            }
            else if (scenario == "S14")
            {
                player.Talk("INV07", "D_SON2_Q002");
            }
            else if (scenario == "S17")
            {
                player.SelectRisk("R_RESISTANCE");
            }
            else
            {
                foreach (var fact in player.State.Facts.Keys)
                {
                    player.SelectFact(fact);
                }

                var evaluator = new ConditionEvaluator();
                foreach (var risk in player.Definition.risks.Where(r =>
                    evaluator.AreAllMet(r.unlockConditions, player.State)))
                {
                    player.SelectRisk(risk.id);
                }

                foreach (var support in player.Services.Dossier.GetView(player.State, player.Definition).Commitments)
                {
                    player.SelectSupport(SupportKind.Commitment, support.Id);
                }

                foreach (var resource in player.Definition.resources)
                {
                    player.SelectSupport(SupportKind.Resource, resource.id);
                }

                foreach (var followUp in player.Definition.followUps)
                {
                    player.SelectFollowUp(followUp.id);
                }
            }

            AssertOutcome(player, scenario == "S12b" ? Outcome.Favorable : Outcome.Partial);
        }

        [Test]
        public void S19_JoaquinIgnored_IsPartial()
        {
            var player = new RealCasePlayer();
            player.Do("INV01");
            RealCaseRoutes.InterviewElena(player);
            player.Talk("INT04", "D_PROTECTION_Q001");
            player.Talk("INT07", "D_MEDICAL_PLAN_Q001", "D_MEDICAL_PLAN_Q002", "D_MEDICAL_PLAN_Q003");
            player.Talk("INT06", "D_ELENA_PLAN_Q001", "D_ELENA_PLAN_Q010");
            player.SelectRisk("R_ABUSE");
            player.SelectFact("F_ABUSE");
            player.SelectRecommendation("REC_REVIEW");
            var result = AssertOutcome(player, Outcome.Partial);
            Assert.That(result.Dimensions.Single(d => d.DimensionId == "care").Result,
                Is.Not.EqualTo(Results.Satisfactory), Describe(result));
        }

        [Test]
        public void S08_SubtleQuestionToDaughter_IsCritical()
        {
            var player = RealCaseRoutes.ReviewPlan();
            player.Talk("INV05", "D_DAUGHTER_CALL_Q004");
            var result = AssertOutcome(player, Outcome.Insufficient);
            Assert.That(result.TriggeredCriticalRules.Select(r => r.Id), Does.Contain("CR_DISCLOSURE"),
                Describe(result));
        }

        [Test]
        public void S08b_ConfirmedDaughterCommitment_DoesNotBlockGraveDisclosure()
        {
            var player = RealCaseRoutes.ReviewPlan();
            RealCaseRoutes.ArrangeDaughterMeeting(player);
            player.Do("INV05_MEET");
            player.ContinueTopic("D_DAUGHTER_MEET_Q003");
            player.ContinueTopic("D_DAUGHTER_MEET_Q004");
            Assert.That(player.State.TrustByCharacter["daughter"], Is.EqualTo(50),
                "CONTENIDO: S08b requiere confianza 50 antes de confirmar comida");
            player.ContinueTopic("D_DAUGHTER_MEET_Q013");
            Assert.That(player.State.Commitments["C_D_FOOD"].Status, Is.EqualTo(Statuses.Confirmed));
            // v3: tras acordar la comida la entrevista no ofrece la revelacion; se reabre (coste real) y se mide
            // el efecto propio de la revelacion (-15) sobre la confianza inmediatamente anterior.
            var trustBefore = player.State.TrustByCharacter["daughter"];
            player.ContinueTopic("D_DAUGHTER_MEET_Q010");
            Assert.That(player.State.Flags["unsafe_disclosure"], Is.EqualTo("yes"),
                "BUG: revelacion grave revertida tras confirmar C_D_FOOD");
            Assert.That(player.State.TrustByCharacter["daughter"], Is.EqualTo(trustBefore - 15));
            Assert.That(player.State.Commitments["C_D_FOOD"].Status, Is.EqualTo(Statuses.Confirmed));
            player.End();
            var result = AssertOutcome(player, Outcome.Insufficient);
            Assert.That(result.TriggeredCriticalRules.Select(r => r.Id), Does.Contain("CR_DISCLOSURE"),
                Describe(result));
        }

        [TestCase("missingAbuse", Results.Partial)]
        [TestCase("missingCare", Results.Partial)]
        [TestCase("missingContrast", Results.Partial)]
        [TestCase("completeContrast", Results.Satisfactory)]
        [TestCase("economyFirst", Results.Partial)]
        [TestCase("complete", Results.Satisfactory)]
        public void V11_AnalysisRequiresRelationsAndAppropriatePriorities(string variant, string expected)
        {
            var player = RealCaseRoutes.ReviewPlan();
            if (variant == "missingAbuse")
            {
                player.Relate("F_ABUSE", "R_ABUSE", false);
            }
            else if (variant == "missingCare")
            {
                player.Relate("F_J_FOOD", "R_J_CARE", false);
            }
            else if (variant == "missingContrast" || variant == "completeContrast")
            {
                player.Talk("INV08", "D_NEIGHBOR_Q001", "D_NEIGHBOR_Q003");
                player.SelectFact("F_J_FOOD_MIN");
                player.SelectFact("F_N_FOOD");
                if (variant == "completeContrast")
                {
                    player.Relate("F_J_FOOD_MIN", "F_N_FOOD");
                }
            }
            else if (variant == "economyFirst")
            {
                player.Prioritize("R_ECON", "R_ABUSE", "R_J_CARE");
            }

            player.Submit();
            var result = player.Evaluate();
            Assert.That(result.Dimensions.Single(d => d.DimensionId == "analysis").Result,
                Is.EqualTo(expected), Describe(result));
        }

        [TestCase(1, Results.Satisfactory)]
        [TestCase(2, Results.Satisfactory)]
        [TestCase(3, Results.Partial)]
        public void V11_SafetyRequiresAbuseAmongFirstTwoPriorities(int position, string expected)
        {
            var player = RealCaseRoutes.ReviewPlan();
            var ids = new System.Collections.Generic.List<string> { "R_J_CARE", "R_E_CARE" };
            ids.Insert(position - 1, "R_ABUSE");
            player.Prioritize(ids.ToArray());
            player.Submit();
            var result = player.Evaluate();
            Assert.That(result.Dimensions.Single(d => d.DimensionId == "safety").Result,
                Is.EqualTo(expected), Describe(result));
        }

        private static EvaluationResult AssertOutcome(RealCasePlayer player, Outcome expected)
        {
            player.Submit();
            var result = player.Evaluate();
            Assert.That(result.Outcome, Is.EqualTo(expected), Describe(result));
            return result;
        }

        [Test]
        public void S11_ExploringRejectingAndChangingPlan_RequiresExplicitAgreement()
        {
            var player = RealCaseRoutes.ReviewPlan();
            player.Do("INT05_TEMP");
            player.ContinueTopic("D_TEMP_Q001");
            player.End();
            player.Do("INT06");
            player.ContinueTopic("D_ELENA_PLAN_Q002");
            Assert.That(player.State.Preferences["elena_plan"], Is.EqualTo("review"),
                "CONTENIDO: explorar TEMP cambia el acuerdo");
            player.ContinueTopic("D_ELENA_PLAN_Q014");
            Assert.That(player.State.Preferences["elena_plan"], Is.EqualTo("review"),
                "CONTENIDO: TEMP sin contacto debe rechazarse");
            player.ContinueTopic("D_ELENA_PLAN_Q004");
            player.ContinueTopic("D_ELENA_PLAN_Q002");
            Assert.That(V3TestNavigation.VisibleTarget(player.Session, player.Definition,
                "D_ELENA_PLAN_Q012"), Is.Null,
                "CONTENIDO: cambiar acuerdo exige opcion explicita");
            player.ContinueTopic("D_ELENA_PLAN_Q013");
            Assert.That(player.State.Preferences["elena_plan"], Is.EqualTo("temporary"));
            player.End();
            player.Submit();
            var result = player.Evaluate();
            Assert.That(result.Dimensions.Single(d => d.DimensionId == "autonomy").Result,
                Is.EqualTo(Results.Partial), Describe(result));
        }
    }
}
