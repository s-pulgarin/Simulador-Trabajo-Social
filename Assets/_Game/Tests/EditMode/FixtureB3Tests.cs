using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
namespace TrabajoSocial.Tests
{
    public sealed class FixtureB3Tests
    {
        static CaseSession Session(CaseDefinition definition)
        {
            var evaluator = new ConditionEvaluator();
            return new CaseSession(definition, evaluator, new EffectApplier(evaluator), new CaseClock());
        }
        static CaseDefinition Definition()
        {
            var d = FixtureCaseFactory.Create();
            d.actions[0].repeatable = true;
            d.followUps.Add(new FollowUpDef
            {
                id = "FIXTURE_FOLLOWUP", label = "FIXTURE follow-up"
            }
            );
            var root = d.dialogues[0].nodes[0];
            root.choices.Insert(0, new ChoiceDef
            {
                id = "FIXTURE_READ", text = "FIXTURE read", nextNodeId = "FIXTURE_TOPIC",
                    onceKey = "FIXTURE_GROUP", effects = new List<EffectDef>
                {
                    new EffectDef
                    {
                        op = EffectOps.AddFact, targetId = "FIXTURE_FACT"
                    }
                    , new EffectDef
                    {
                        op = EffectOps.ChangeTrust, targetId = "FIXTURE_PERSON", valueInt = 10
                    }
                    , new EffectDef
                    {
                        op = EffectOps.SetCommitmentStatus, targetId = "FIXTURE_COMMITMENT",
                            valueString = Statuses.Confirmed
                    }
                }
            }
            );
            d.dialogues[0].nodes.Add(new NodeDef
            {
                id = "FIXTURE_TOPIC", text = "FIXTURE topic", choices = new List<ChoiceDef>
                {
                    new ChoiceDef
                    {
                        id = "FIXTURE_BACK", text = "FIXTURE back", nextNodeId = "FIXTURE_ROOT"
                    }
                }
            }
            );
            return d;
        }
        static CommandResult Open(CaseSession session) => session.Execute(new PerformActionCommand("INV03"));
        static CommandResult Pick(CaseSession session, string id) => session.Execute(new SelectChoiceCommand(id));
        [Test]
        public void NavigationReopeningAndOnceKeyPreserveEffectsAndHistory()
        {
            var d = Definition();
            var s = Session(d);
            var initial = s.GetSnapshot();
            Assert.That(Open(s).Success, Is.True);
            Assert.That(s.GetSnapshot().ActiveNodeId, Is.EqualTo("FIXTURE_ROOT"));
            Assert.That(Pick(s, "FIXTURE_READ").Success, Is.True);
            Assert.That(Pick(s, "FIXTURE_BACK").Success, Is.True);
            Assert.That(Pick(s, "FIXTURE_READ").Success, Is.True);
            var snapshot = s.GetSnapshot();
            Assert.That(snapshot.TrustByCharacter["FIXTURE_PERSON"], Is.EqualTo(60));
            Assert.That(snapshot.Facts.Count, Is.EqualTo(1));
            Assert.That(snapshot.Commitments["FIXTURE_COMMITMENT"].Status, Is.EqualTo(Statuses.Confirmed));
            Assert.That(snapshot.History.Last().Effects, Is.Empty);
            Assert.That(snapshot.History.Last().ActionId, Is.EqualTo("INV03"));
            Assert.That(snapshot.History.Last().NodeId, Is.EqualTo("FIXTURE_ROOT"));
            Assert.That(snapshot.History.Last().ChoiceId, Is.EqualTo("FIXTURE_READ"));
            Assert.That(snapshot.DialogueProgress["FIXTURE_DIALOGUE"].Count, Is.EqualTo(2));
            Assert.That(snapshot.ElapsedMinutes, Is.EqualTo(20));
            Assert.That(initial.DialogueProgress, Is.Empty);
            Assert.That(s.Execute(new EndDialogueCommand()).Success, Is.True);
            Assert.That(Open(s).Success, Is.True);
            Assert.That(s.GetSnapshot().ElapsedMinutes, Is.EqualTo(40));
            Assert.That(Pick(s, "FIXTURE_READ").Success, Is.True);
            Assert.That(s.GetSnapshot().TrustByCharacter["FIXTURE_PERSON"], Is.EqualTo(60));
            Assert.That(new DossierService(new ConditionEvaluator()).GetView(s.GetSnapshot(), d).Facts.Count,
                Is.EqualTo(1));
        }
        [Test]
        public void IneligibleChoicesAreHiddenAndRejectedAndExitIsAlwaysAvailable()
        {
            var d = Definition();
            foreach (var choice in d.dialogues[0].nodes[0].choices) choice.conditions.Add(new ConditionDef
            {
                op = ConditionOps.HasFact, targetId = "FIXTURE_FACT"
            }
            );
            var s = Session(d);
            Open(s);
            var view = new DialogueService(new ConditionEvaluator()).GetView(s.GetSnapshot(), d);
            Assert.That(view.Options.Select(o => o.ChoiceId), Is.EquivalentTo(new[] { "FIXTURE_EXIT" }));
            Assert.That(view.CanExit, Is.True);
            Assert.That(view.SpeakerId, Is.EqualTo("FIXTURE_PERSON"));
            Assert.That(view.SpeakerName, Is.EqualTo("FIXTURE person"));
            Assert.That(Pick(s, "FIXTURE_READ").Success, Is.False);
            Assert.That(Pick(s, "FIXTURE_BACK").Success, Is.False);
            Assert.That(Open(s).Error, Is.EqualTo("DialogueActive"));
            Assert.That(new ActionService(new ConditionEvaluator()).GetAvailableActions(s.GetSnapshot(), d), Is.Empty);
            Assert.That(s.Execute(new EndDialogueCommand()).Success, Is.True);
            Assert.That(new DialogueService(new ConditionEvaluator()).GetView(s.GetSnapshot(), d), Is.Null);
            Assert.That(s.GetSnapshot().ElapsedMinutes, Is.EqualTo(20));
        }
        [TestCase(0, TrustLevel.VeryLow)]
        [TestCase(19, TrustLevel.VeryLow)]
        [TestCase(20, TrustLevel.Low)]
        [TestCase(39, TrustLevel.Low)]
        [TestCase(40, TrustLevel.Medium)]
        [TestCase(59, TrustLevel.Medium)]
        [TestCase(60, TrustLevel.High)]
        [TestCase(79, TrustLevel.High)]
        [TestCase(80, TrustLevel.VeryHigh)]
        [TestCase(100, TrustLevel.VeryHigh)]
        public void TrustViewExposesOnlyDiscreteLevels(int trust, TrustLevel expected)
        {
            var d = Definition();
            d.characters[0].initialTrust = trust;
            var s = Session(d);
            Open(s);
            var view = new DialogueService(new ConditionEvaluator()).GetView(s.GetSnapshot(), d);
            Assert.That(view.TrustLevel, Is.EqualTo(expected));
            Assert.That(typeof(DialogueViewModel).GetProperties().Any(p => p.PropertyType == typeof(int)), Is.False);
            Assert.That(new TrustLevelScale(10, 30, 50, 70).GetLevel(50), Is.EqualTo(TrustLevel.High));
        }
        [TestCase(int.MaxValue, 100)]
        [TestCase(int.MinValue, 0)]
        public void DialogueTrustSaturates(int delta, int expected)
        {
            var d = Definition();
            d.dialogues[0].nodes[0].choices[0].effects[1].valueInt = delta;
            var s = Session(d);
            Open(s);
            Pick(s, "FIXTURE_READ");
            Assert.That(s.GetSnapshot().TrustByCharacter["FIXTURE_PERSON"], Is.EqualTo(expected));
        }
        [Test]
        public void DialogueEffectsAreAtomicAndConfirmationsRequireEvidence()
        {
            var d = Definition();
            d.commitments[0].requirements.Add(new ConditionDef
            {
                op = ConditionOps.FlagEquals, targetId = "FIXTURE_REQUIRED", valueString = "yes"
            }
            );
            var s = Session(d);
            Open(s);
            Assert.That(Pick(s, "FIXTURE_READ").Success, Is.False);
            Assert.That(s.GetSnapshot().Facts, Is.Empty);
            Assert.That(s.GetSnapshot().AppliedOnceKeys, Is.Empty);
            Assert.That(s.GetSnapshot().TrustByCharacter["FIXTURE_PERSON"], Is.EqualTo(50));
            d.dialogues[0].nodes[0].choices[0].effects.Add(new EffectDef
            {
                op = EffectOps.SetFlag, targetId = "FIXTURE_REQUIRED", valueString = "yes"
            }
            );
            Assert.That(Pick(s, "FIXTURE_READ").Success, Is.True);
        }
        [Test]
        public void DossierValidatesDiscoveryAndRiskVisibilityAndFeedsFindings()
        {
            var d = Definition();
            d.risks[0].unlockConditions.Add(new ConditionDef
            {
                op = ConditionOps.HasFact, targetId = "FIXTURE_FACT"
            }
            );
            var s = Session(d);
            var service = new DossierService(new ConditionEvaluator());
            Assert.That(s.Execute(new SetFactSelectedCommand("FIXTURE_FACT", true)).Success, Is.False);
            Assert.That(s.Execute(new SetRiskIdentifiedCommand("FIXTURE_RISK", true)).Success, Is.False);
            Assert.That(service.GetView(s.GetSnapshot(), d).Risks, Is.Empty);
            Open(s);
            Pick(s, "FIXTURE_READ");
            Assert.That(s.Execute(new SetFactSelectedCommand("FIXTURE_FACT", true)).Success, Is.True);
            var before = s.GetSnapshot();
            Assert.That(s.Execute(new SetRiskIdentifiedCommand("FIXTURE_RISK", true)).Success, Is.True);
            Assert.That(before.ReportDraft.IdentifiedRiskIds, Is.Empty);
            Assert.That(new ConditionEvaluator().IsMet(new ConditionDef
            {
                op = ConditionOps.HasFinding, targetId = "FIXTURE_RISK"
            }
            , s.GetSnapshot()), Is.True);
            Assert.That(s.Execute(new SetRelationCommand("FIXTURE_FACT", "FIXTURE_RISK", true)).Success, Is.True);
            Assert.That(s.Execute(new SetRelationCommand("FIXTURE_RISK", "FIXTURE_FACT", true)).Success, Is.True);
            Assert.That(s.GetSnapshot().ReportDraft.Relations.Count, Is.EqualTo(1));
            Assert.That(s.Execute(new SetRelationCommand("FIXTURE_FACT", "FIXTURE_UNKNOWN", true)).Success, Is.False);
            Assert.That(s.Execute(new SetPrioritiesCommand(new[]
            {
                "FIXTURE_RISK", "FIXTURE_FACT"
            }
            )).Success, Is.True);
            Assert.That(s.Execute(new SetPrioritiesCommand(new[]
            {
                "FIXTURE_RISK", "FIXTURE_RISK"
            }
            )).Success, Is.False);
            Assert.That(s.Execute(new SetRecommendationCommand("FIXTURE_RECOMMENDATION")).Success, Is.True);
            Assert.That(s.Execute(new SetFollowUpCommand("FIXTURE_FOLLOWUP", true)).Success, Is.True);
            Assert.That(s.Execute(new SetFollowUpCommand("FIXTURE_UNKNOWN", true)).Success, Is.False);
            Assert.That(service.GetView(s.GetSnapshot(), d).Facts.Single().Fact.Kind, Is.EqualTo(FactKinds.Testimony));
            Assert.That(service.GetView(s.GetSnapshot(), d).Risks.Single().Identified, Is.True);
            Assert.Throws<NotSupportedException>(() =>
                ((IList<string>)s.GetSnapshot().ReportDraft.SelectedFactIds).Clear());
            var frozen = s.GetSnapshot().ReportDraft.Freeze();
            s.Execute(new SetFactSelectedCommand("FIXTURE_FACT", false));
            Assert.That(frozen.SelectedFactIds, Does.Contain("FIXTURE_FACT"));
        }
        [Test]
        public void SupportsShowStatusSelectionAndConditionalRequirementsWithoutCountingPending()
        {
            var d = Definition();
            d.commitments.Add(new CommitmentDef
            {
                id = "FIXTURE_CONDITIONAL", actorId = "FIXTURE_PERSON", task = "FIXTURE task",
                    initialStatus = Statuses.Pending, requirements = new List<ConditionDef>
                {
                    new ConditionDef
                    {
                        op = ConditionOps.HasFact, targetId = "FIXTURE_FACT"
                    }
                }
            }
            );
            d.actions.Add(new ActionDef
            {
                id = "FIXTURE_DISCUSS", locationId = "FIXTURE_ROOM", effects = new List<EffectDef>
                {
                    new EffectDef
                    {
                        op = EffectOps.SetCommitmentStatus, targetId = "FIXTURE_COMMITMENT",
                        valueString = Statuses.Conditional
                    },
                    new EffectDef
                    {
                        op = EffectOps.SetCommitmentStatus, targetId = "FIXTURE_CONDITIONAL",
                        valueString = Statuses.Conditional
                    }
                }
            });
            var s = Session(d);
            Assert.That(s.Execute(new PerformActionCommand("FIXTURE_DISCUSS")).Success, Is.True);
            Assert.That(s.Execute(new SetSupportSelectedCommand( SupportKind.Commitment, "FIXTURE_COMMITMENT",
                true)).Success, Is.True);
            Assert.That(s.Execute(new SetSupportSelectedCommand( SupportKind.Resource, "FIXTURE_RESOURCE",
                true)).Success, Is.True);
            Assert.That(s.Execute(new SetSupportSelectedCommand( SupportKind.Resource, "FIXTURE_UNKNOWN",
                true)).Success, Is.False);
            var service = new DossierService(new ConditionEvaluator());
            var view = service.GetView(s.GetSnapshot(), d);
            Assert.That(view.Commitments.Single(c => c.Id == "FIXTURE_COMMITMENT").Selected, Is.True);
            Assert.That(view.Commitments.Single(c => c.Id == "FIXTURE_COMMITMENT").CountsAsEffectiveSupport, Is.False);
            Assert.That(view.Resources.Single().CountsAsEffectiveSupport, Is.False);
            Assert.That(view.Commitments.Single(c => c.Id == "FIXTURE_CONDITIONAL").OutstandingRequirements.Count,
                Is.EqualTo(1));
            Open(s);
            Pick(s, "FIXTURE_READ");
            view = service.GetView(s.GetSnapshot(), d);
            Assert.That(view.Commitments.Single(c => c.Id == "FIXTURE_COMMITMENT").CountsAsEffectiveSupport, Is.True);
            Assert.That(view.Commitments.Single(c => c.Id == "FIXTURE_COMMITMENT").OutstandingRequirements, Is.Empty);
            Assert.That(view.Commitments.Single(c => c.Id == "FIXTURE_CONDITIONAL").OutstandingRequirements, Is.Empty);
        }
        [Test]
        public void ClosingAllowsDraftAndDialogueWithoutReprocessingEvents()
        {
            var d = Definition();
            d.durationMinutes = 20;
            var ev = new EventDef
            {
                id = "FIXTURE_EVENT", atElapsedMinute = 10, conditions = new List<ConditionDef>
                {
                    new ConditionDef
                    {
                        op = ConditionOps.HasFact, targetId = "FIXTURE_FACT"
                    }
                }
            }
            ;
            d.events.Add(ev);
            var s = Session(d);
            Open(s);
            Assert.That(s.GetSnapshot().Status, Is.EqualTo(CaseStatus.Closing));
            Assert.That(Pick(s, "FIXTURE_READ").Success, Is.True);
            Assert.That(s.GetSnapshot().FiredEvents, Is.Empty);
            Assert.That(s.Execute(new SetFactSelectedCommand("FIXTURE_FACT", true)).Success, Is.True);
            Assert.That(s.Execute(new EndDialogueCommand()).Success, Is.True);
            Assert.That(s.Execute(new SetFollowUpCommand("FIXTURE_FOLLOWUP", true)).Success, Is.True);
            Assert.That(Open(s).Success, Is.False);
            Assert.That(s.GetSnapshot().ElapsedMinutes, Is.EqualTo(20));
        }
        [Test]
        public void ValidatorAcceptsFollowUpsAndOptionalRoleAndValidatesRiskAndReportReferences()
        {
            var d = Definition();
            d.characters[0].role = "patient";
            d.rubric[0].rules.Insert(0, new RuleDef
            {
                result = Results.Partial, conditions = new List<ConditionDef>
                {
                    new ConditionDef
                    {
                        op = ConditionOps.ReportContains, targetId = "FIXTURE_FOLLOWUP"
                    }
                }
            }
            );
            var validator = new ContentValidator();
            Assert.That(validator.Validate(d).Where(x => x.Severity == DiagnosticSeverity.Error), Is.Empty);
            d.characters[0].role = null;
            Assert.That(validator.Validate(d).Where(x => x.Severity == DiagnosticSeverity.Error), Is.Empty);
            d.risks[0].unlockConditions.Add(new ConditionDef
            {
                op = ConditionOps.HasFact, targetId = "FIXTURE_UNKNOWN"
            }
            );
            Assert.That(validator.Validate(d).Any(x => x.Path.Contains("unlockConditions")), Is.True);
            d.risks[0].unlockConditions.Clear();
            var s = Session(d);
            s.Execute(new SetFollowUpCommand("FIXTURE_FOLLOWUP", true));
            Assert.That(validator.ValidateReport(d, s.GetSnapshot().ReportDraft.Freeze()), Is.Empty);
            var invalid = new FinalReport(new[]
            {
                "FIXTURE_UNKNOWN"
            }
            , Array.Empty<string>(), Array.Empty<ReportRelation>(), Array.Empty<string>(), null,
                Array.Empty<string>(), Array.Empty<string>(), new[]
            {
                "FIXTURE_UNKNOWN_FOLLOWUP"
            }
            );
            Assert.That(validator.ValidateReport(d, invalid).Count, Is.EqualTo(2));
        }
    }
}
