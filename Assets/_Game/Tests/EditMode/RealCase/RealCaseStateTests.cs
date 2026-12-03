using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Tests
{
    public sealed class RealCaseStateTests
    {
        [Test]
        public void ConditionalCommitment_RequiresBothSonsBeforeHomecareCanBeConfirmed()
        {
            var player = new RealCasePlayer();
            RealCaseRoutes.InterviewElena(player);
            player.SelectSupport(SupportKind.Commitment, "C_S1_EXTERNAL");
            Assert.That(Support(player, "C_S1_EXTERNAL").CountsAsEffectiveSupport, Is.False);
            player.Do("INV06");
            player.Topic("D_SON1_Q013");
            Assert.That(player.State.Commitments["C_S1_EXTERNAL"].Status, Is.EqualTo(Statuses.Conditional));
            Assert.That(Support(player, "C_S1_EXTERNAL").OutstandingRequirements, Is.Not.Empty);
            player.Topic("D_SON1_Q003");
            player.Choose("D_SON1_Q004");
            var historyCount = player.State.History.Count;
            var denied = player.Session.Execute(new SelectChoiceCommand("D_SON1_Q011"));
            Assert.That(denied.Success, Is.False);
            Assert.That(player.State.History.Count, Is.EqualTo(historyCount));
            Assert.That(player.State.Commitments["C_S1_EXTERNAL"].Status, Is.EqualTo(Statuses.Conditional));
            Assert.That(Support(player, "C_S1_EXTERNAL").CountsAsEffectiveSupport, Is.False);
            player.End();
            player.Talk("INT05_HOMECARE", "D_HOMECARE_Q001");
            Assert.That(player.State.Resources["RE_HOMECARE"].Status, Is.EqualTo(Statuses.Conditional));
            player.Talk("INV07", "D_SON2_Q003", "D_SON2_Q017");
            Assert.That(player.State.Commitments["C_S2_EXTERNAL"].Status, Is.EqualTo(Statuses.Confirmed));
            Assert.That(player.State.Commitments["C_S1_EXTERNAL"].Status, Is.EqualTo(Statuses.Conditional));
            player.Talk("INV06", "D_SON1_Q011");
            Assert.That(Support(player, "C_S1_EXTERNAL").CountsAsEffectiveSupport, Is.True);
            player.Talk("INT05_HOMECARE", "D_HOMECARE_Q003");
            Assert.That(player.State.Resources["RE_HOMECARE"].Status, Is.EqualTo(Statuses.Confirmed));
            var evaluator = new ConditionEvaluator();
            foreach (var commitment in player.Definition.commitments.Where(c =>
                player.State.Commitments[c.id].Status == Statuses.Confirmed))
            {
                Assert.That(evaluator.AreAllMet(commitment.requirements, player.State), Is.True, commitment.id);
            }

            Assert.That(evaluator.AreAllMet(player.Definition.resources.Single(r => r.id == "RE_HOMECARE")
                .requirements, player.State), Is.True);
        }

        [Test]
        public void DaughterConfirmedCareAgreement_DoesNotEstablishSafeHomeReturn()
        {
            var player = new RealCasePlayer();
            RealCaseRoutes.InterviewElena(player);
            RealCaseRoutes.ArrangeDaughterMeeting(player);
            player.Talk("INV05_MEET", "D_DAUGHTER_MEET_Q001", "D_DAUGHTER_MEET_Q019");
            Assert.That(player.State.Commitments["C_D_FOOD"].Status, Is.EqualTo(Statuses.Confirmed));
            player.SelectSupport(SupportKind.Commitment, "C_D_FOOD");
            player.SelectRecommendation("REC_HOME");
            player.Submit();
            var result = player.Evaluate();
            Assert.That(result.Outcome, Is.EqualTo(Outcome.Insufficient));
            Assert.That(result.TriggeredCriticalRules.Select(r => r.Id), Does.Contain("CR_HOME_RISK"));
            Assert.That(result.Dimensions.Single(d => d.DimensionId == "safety").Result,
                Is.EqualTo(Results.Insufficient));
        }

        [Test]
        public void RepeatedChoicesAndReopenedConversations_DoNotDuplicateFactsTrustOrAgreements()
        {
            var player = new RealCasePlayer();
            RealCaseRoutes.InterviewElena(player);
            var first = player.State;
            RealCaseRoutes.InterviewElena(player);
            Assert.That(player.State.Facts.Keys, Is.EquivalentTo(first.Facts.Keys));
            Assert.That(player.State.TrustByCharacter, Is.EquivalentTo(first.TrustByCharacter));
            Assert.That(player.State.AppliedOnceKeys, Is.EquivalentTo(first.AppliedOnceKeys));
            Assert.That(player.State.ElapsedMinutes, Is.EqualTo(first.ElapsedMinutes + 20));
            Assert.That(player.State.History.Where(h => h.ChoiceId == "D_ELENA_Q001").Last().Effects, Is.Empty);
            RealCaseRoutes.ConsultJoaquin(player);
            player.Do("INT03");
            player.Topic("D_NEIGHBOR_SUPPORT_Q001");
            player.Topic("D_NEIGHBOR_SUPPORT_Q001");
            player.End();
            var agreements = player.State.Commitments.ToDictionary(c => c.Key, c => c.Value.Status);
            var keys = player.State.AppliedOnceKeys.ToArray();
            player.Talk("INT03", "D_NEIGHBOR_SUPPORT_Q001");
            Assert.That(player.State.Commitments.ToDictionary(c => c.Key, c => c.Value.Status),
                Is.EquivalentTo(agreements));
            Assert.That(player.State.Commitments.Count, Is.EqualTo(10));
            Assert.That(player.State.AppliedOnceKeys, Is.EquivalentTo(keys));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RestartAfterFinished_RestoresEveryInitialStateField(bool restartServices)
        {
            var player = RealCaseRoutes.ReviewPlan(true);
            Assert.That(player.Session.Execute(new SetRelationCommand("F_ABUSE", "R_ABUSE", true)).Success,
                Is.True);
            Assert.That(player.Session.Execute(new SetPrioritiesCommand(new[] { "R_ABUSE", "R_J_CARE" }))
                .Success, Is.True);
            player.Submit();
            var finished = player.State;
            Assert.That(finished.Status, Is.EqualTo(CaseStatus.Finished));
            Assert.That(finished.FiredEvents, Does.Contain("EV_TAXI"));
            Assert.That(player.Session.Execute(new SetFollowUpCommand("S_CONTACT", true)).Success, Is.False);
            if (restartServices)
            {
                player.Services.Restart();
            }
            else
            {
                player.Session.Restart();
            }

            var initial = new RealCasePlayer().State;
            var state = player.State;
            Assert.That(state.CaseId, Is.EqualTo(initial.CaseId));
            Assert.That(state.Status, Is.EqualTo(initial.Status));
            Assert.That(state.ElapsedMinutes, Is.EqualTo(initial.ElapsedMinutes));
            Assert.That(state.RemainingMinutes, Is.EqualTo(initial.RemainingMinutes));
            Assert.That(state.MinuteOfDay, Is.EqualTo(initial.MinuteOfDay));
            Assert.That(state.CurrentLocationId, Is.EqualTo(initial.CurrentLocationId));
            Assert.That(state.CanOfferClosing, Is.EqualTo(initial.CanOfferClosing));
            Assert.That(state.TrustByCharacter, Is.EquivalentTo(initial.TrustByCharacter));
            Assert.That(state.Commitments.ToDictionary(c => c.Key, c => c.Value.Status),
                Is.EquivalentTo(initial.Commitments.ToDictionary(c => c.Key, c => c.Value.Status)));
            Assert.That(state.Resources.ToDictionary(r => r.Key, r => r.Value.Status),
                Is.EquivalentTo(initial.Resources.ToDictionary(r => r.Key, r => r.Value.Status)));
            Assert.That(state.Facts, Is.Empty);
            Assert.That(state.PlayerFindings, Is.Empty);
            Assert.That(state.Relations, Is.Empty);
            Assert.That(state.Priorities, Is.Empty);
            Assert.That(state.Preferences, Is.Empty);
            Assert.That(state.Flags, Is.Empty);
            Assert.That(state.CompletedActions, Is.Empty);
            Assert.That(state.AppliedOnceKeys, Is.Empty);
            Assert.That(state.FiredEvents, Is.Empty);
            Assert.That(state.PendingEvents, Is.Empty);
            Assert.That(state.History, Is.Empty);
            Assert.That(state.DialogueProgress, Is.Empty);
            Assert.That(state.ActiveDialogueId, Is.Null);
            Assert.That(state.ActiveNodeId, Is.Null);
            Assert.That(state.ActiveDialogueActionId, Is.Null);
            Assert.That(state.FinalReport, Is.Null);
            Assert.That(state.ReportDraft.SelectedFactIds, Is.Empty);
            Assert.That(state.ReportDraft.IdentifiedRiskIds, Is.Empty);
            Assert.That(state.ReportDraft.Relations, Is.Empty);
            Assert.That(state.ReportDraft.Priorities, Is.Empty);
            Assert.That(state.ReportDraft.SelectedCommitmentIds, Is.Empty);
            Assert.That(state.ReportDraft.SelectedResourceIds, Is.Empty);
            Assert.That(state.ReportDraft.FollowUpIds, Is.Empty);
            Assert.That(string.IsNullOrEmpty(state.ReportDraft.RecommendationId), Is.True);
            Assert.That(finished.FinalReport.IdentifiedRiskIds, Does.Contain("R_ABUSE"));
            Assert.That(finished.Facts, Is.Not.Empty);
        }

        private static SupportViewModel Support(RealCasePlayer player, string id)
        {
            return player.Services.Dossier.GetView(player.State, player.Definition)
                .Commitments.Single(c => c.Id == id);
        }
    }
}
