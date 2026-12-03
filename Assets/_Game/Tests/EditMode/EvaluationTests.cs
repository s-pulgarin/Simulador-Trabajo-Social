using System;
using System.IO;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Infrastructure;

namespace TrabajoSocial.Tests
{
    public sealed class EvaluationTests
    {
        private static CaseSession Session(CaseDefinition definition)
        {
            var evaluator = new ConditionEvaluator();
            return new CaseSession(definition, evaluator, new EffectApplier(evaluator), new CaseClock());
        }

        private static CaseDefinition Fixture(bool satisfactory, bool critical)
        {
            var definition = FixtureCaseFactory.Create();
            foreach (var dimension in definition.rubric)
            {
                dimension.rules[0].result = satisfactory ? Results.Satisfactory : Results.Partial;
            }
            if (critical) definition.criticalRules.Add(new CriticalRuleDef
            {
                id = "FIXTURE_CRITICAL", feedback = "FIXTURE critical omission",
                conditions = { new ConditionDef
                {
                    op = ConditionOps.ReportContains, targetId = "FIXTURE_RISK", negate = true
                } }
            });
            return definition;
        }

        [TestCase(true, false, Outcome.Favorable)]
        [TestCase(false, false, Outcome.Partial)]
        [TestCase(false, true, Outcome.Insufficient)]
        [TestCase(true, true, Outcome.Insufficient)]
        public void FixtureRoutesAndCriticalOmission(bool satisfactory, bool critical, Outcome expected)
        {
            var definition = Fixture(satisfactory, critical);
            var session = Session(definition);
            var evaluator = new EvaluationService(new ConditionEvaluator());
            Assert.Throws<InvalidOperationException>(() => evaluator.Evaluate(session.GetSnapshot(), definition));
            Assert.That(session.Execute(new BeginClosingCommand()).Success, Is.True);
            Assert.That(session.Execute(new BeginClosingCommand()).Success, Is.False);
            Assert.That(session.GetSnapshot().ElapsedMinutes, Is.Zero);
            Assert.That(session.Execute(new SubmitReportCommand()).Success, Is.True);
            var snapshot = session.GetSnapshot();
            var historyCount = snapshot.History.Count;
            var finalReport = snapshot.FinalReport;
            var draft = snapshot.ReportDraft;
            var result = evaluator.Evaluate(snapshot, definition);
            Assert.That(snapshot.FinalReport, Is.SameAs(finalReport));
            Assert.That(snapshot.ReportDraft, Is.SameAs(draft));
            Assert.That(snapshot.History.Count, Is.EqualTo(historyCount));
            Assert.That(snapshot.ElapsedMinutes, Is.Zero);
            Assert.That(result.Outcome, Is.EqualTo(expected));
            Assert.That(result.TriggeredCriticalRules.Count, Is.EqualTo(critical ? 1 : 0));
            Assert.That(result.Strengths.Count, Is.EqualTo(satisfactory ? 5 : 0));
            Assert.That(result.Omissions.Count, Is.EqualTo((satisfactory ? 0 : 5) + (critical ? 1 : 0)));
            Assert.That(snapshot.FinalReport.SelectedFactIds, Is.Empty);
            Assert.That(snapshot.Status, Is.EqualTo(CaseStatus.Finished));
            Assert.That(snapshot.History.Count, Is.EqualTo(session.GetSnapshot().History.Count));
            Assert.That(session.Execute(new PerformActionCommand("INV03")).Success, Is.False);
            Assert.That(session.Execute(new SetRecommendationCommand("FIXTURE_RECOMMENDATION")).Success, Is.False);
            Assert.That(session.Execute(new SubmitReportCommand()).Success, Is.False);
        }

        [Test]
        public void FrozenReportAndRestartAfterFinished()
        {
            var definition = Fixture(true, false);
            definition.actions[0].effects.Add(new EffectDef
            {
                op = EffectOps.AddFact, targetId = "FIXTURE_FACT"
            });
            definition.actions[0].effects.Add(new EffectDef
            {
                op = EffectOps.ChangeTrust, targetId = "FIXTURE_PERSON", valueInt = 20,
                onceKey = "FIXTURE_ONCE"
            });
            definition.events.Add(new EventDef { id = "FIXTURE_EVENT", atElapsedMinute = 10 });
            definition.actions[0].effects.Add(new EffectDef
            {
                op = EffectOps.SetCommitmentStatus, targetId = "FIXTURE_COMMITMENT",
                valueString = Statuses.Confirmed
            });
            definition.actions[0].effects.Add(new EffectDef
            {
                op = EffectOps.SetResourceStatus, targetId = "FIXTURE_RESOURCE", valueString = Statuses.Confirmed
            });
            definition.actions[0].effects.Add(new EffectDef
            {
                op = EffectOps.SetFlag, targetId = "FIXTURE_FLAG", valueString = "yes"
            });
            definition.actions[0].effects.Add(new EffectDef
            {
                op = EffectOps.SetPreference, targetId = "FIXTURE_PREF", valueString = "yes"
            });
            var session = Session(definition);
            Assert.That(session.Execute(new PerformActionCommand("INV03")).Success, Is.True);
            Assert.That(session.Execute(new SubmitReportCommand()).Success, Is.False);
            Assert.That(session.Execute(new SelectChoiceCommand("FIXTURE_EXIT")).Success, Is.True);
            Assert.That(session.Execute(new SetFactSelectedCommand("FIXTURE_FACT", true)).Success, Is.True);
            Assert.That(session.Execute(new SetRiskIdentifiedCommand("FIXTURE_RISK", true)).Success, Is.True);
            Assert.That(session.Execute(new SetRelationCommand("FIXTURE_FACT", "FIXTURE_RISK", true))
                .Success, Is.True);
            Assert.That(session.Execute(new SetPrioritiesCommand(new[] { "FIXTURE_RISK" })).Success, Is.True);
            Assert.That(session.Execute(new SubmitReportCommand()).Success, Is.True);
            var frozen = session.GetSnapshot();
            Assert.That(new ConditionEvaluator().IsMet(new ConditionDef
            {
                op = ConditionOps.ReportContains, targetId = "FIXTURE_FACT"
            }, frozen), Is.True);
            session.Restart();
            var fresh = session.GetSnapshot();
            Assert.That(fresh.Status, Is.EqualTo(CaseStatus.Active));
            Assert.That(fresh.ElapsedMinutes, Is.Zero);
            Assert.That(fresh.Facts, Is.Empty);
            Assert.That(fresh.CompletedActions, Is.Empty);
            Assert.That(fresh.AppliedOnceKeys, Is.Empty);
            Assert.That(fresh.FiredEvents, Is.Empty);
            Assert.That(fresh.PendingEvents, Is.Empty);
            Assert.That(fresh.DialogueProgress, Is.Empty);
            Assert.That(fresh.ActiveDialogueId, Is.Null.Or.Empty);
            Assert.That(fresh.History, Is.Empty);
            Assert.That(fresh.Flags, Is.Empty);
            Assert.That(fresh.Preferences, Is.Empty);
            Assert.That(fresh.PlayerFindings, Is.Empty);
            Assert.That(fresh.Relations, Is.Empty);
            Assert.That(fresh.Priorities, Is.Empty);
            Assert.That(fresh.Commitments["FIXTURE_COMMITMENT"].Status, Is.EqualTo(Statuses.Pending));
            Assert.That(fresh.Resources["FIXTURE_RESOURCE"].Status, Is.EqualTo(Statuses.Conditional));
            Assert.That(fresh.TrustByCharacter["FIXTURE_PERSON"], Is.EqualTo(50));
            Assert.That(fresh.FinalReport, Is.Null);
            Assert.That(fresh.ReportDraft.SelectedFactIds, Is.Empty);
            Assert.That(frozen.FinalReport.SelectedFactIds, Does.Contain("FIXTURE_FACT"));
        }

        [Test]
        public void FirstMatchingRuleWinsAndReadsFrozenReport()
        {
            var definition = Fixture(false, false);
            definition.rubric[0].rules.Insert(0, new RuleDef
            {
                result = Results.Satisfactory, feedback = "FIXTURE first matching rule",
                conditions = { new ConditionDef
                {
                    op = ConditionOps.ReportContains, targetId = "FIXTURE_RISK"
                } }
            });
            var session = Session(definition);
            Assert.That(session.Execute(new SetRiskIdentifiedCommand("FIXTURE_RISK", true)).Success, Is.True);
            Assert.That(session.Execute(new SubmitReportCommand()).Success, Is.True);
            var snapshot = session.GetSnapshot();
            snapshot.ReportDraft.RiskIds.Clear();
            var result = new EvaluationService(new ConditionEvaluator()).Evaluate(snapshot, definition);
            Assert.That(result.Dimensions[0].Result, Is.EqualTo(Results.Satisfactory));
            Assert.That(result.Dimensions[0].Feedback, Is.EqualTo("FIXTURE first matching rule"));
            Assert.That(snapshot.FinalReport.IdentifiedRiskIds, Does.Contain("FIXTURE_RISK"));
        }

        [Test]
        public void ExampleLoadsFromDiskAndRunsThroughEvaluation()
        {
            var path = Path.Combine(UnityEngine.Application.dataPath,
                "_Game/Content/Case01/case_EJEMPLO_CONTRATO.json");
            var source = new FixtureSource(File.ReadAllText(path));
            var definition = new JsonCaseRepository(source, new ContentValidator())
                .Load("FIXTURE_EJEMPLO_CONTRATO");
            Assert.That(new ContentValidator().Validate(definition), Is.Empty);
            var session = Session(definition);
            Assert.That(session.Execute(new PerformActionCommand("INV01")).Success, Is.True);
            Assert.That(session.Execute(new SelectChoiceCommand("Q_HECHO")).Success, Is.True);
            Assert.That(session.Execute(new SelectChoiceCommand("Q_VOLVER_H")).Success, Is.True);
            Assert.That(session.Execute(new SelectChoiceCommand("Q_PREF")).Success, Is.True);
            Assert.That(session.Execute(new SelectChoiceCommand("Q_FIN_P")).Success, Is.True);
            Assert.That(session.Execute(new PerformActionCommand("INT01")).Success, Is.True);
            Assert.That(session.Execute(new SetFactSelectedCommand("F_T", true)).Success, Is.True);
            Assert.That(session.Execute(new SetRiskIdentifiedCommand("R_A", true)).Success, Is.True);
            Assert.That(session.Execute(new SetSupportSelectedCommand(SupportKind.Commitment, "C_B", true))
                .Success, Is.True);
            Assert.That(session.Execute(new SetFollowUpCommand("S_A", true)).Success, Is.True);
            Assert.That(session.Execute(new SetFollowUpCommand("S_B", true)).Success, Is.True);
            Assert.That(session.Execute(new SubmitReportCommand()).Success, Is.True);
            var snapshot = session.GetSnapshot();
            var result = new EvaluationService(new ConditionEvaluator()).Evaluate(snapshot, definition);
            Assert.That(result.Outcome, Is.EqualTo(Outcome.Favorable));
            Assert.That(snapshot.FiredEvents, Does.Contain("EV_AVISO"));
            Assert.That(snapshot.FinalReport.SelectedFactIds, Does.Contain("F_T"));
        }

        private sealed class FixtureSource : ICaseTextSource
        {
            private readonly string json;

            internal FixtureSource(string json)
            {
                this.json = json;
            }

            public string GetJson(string caseId) => json;
        }
    }
}
