using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Tests
{
    public sealed class QaCorrectionsFixtureTests
    {
        sealed class FixtureEffectsCommand : ICaseCommand
        {
            internal readonly EffectDef[] Effects;

            internal FixtureEffectsCommand(params EffectDef[] effects)
            {
                Effects = effects;
            }
        }

        static void FixtureRegisterEffects(CaseSession session)
        {
            session.Register<FixtureEffectsCommand>((command, context) =>
            {
                foreach (var effect in command.Effects) context.Apply(effect);
            });
        }

        static void FixtureApply(CaseSession session, params EffectDef[] effects)
        {
            Assert.That(session.Execute(new FixtureEffectsCommand(effects)).Success, Is.True);
        }

        static EffectDef FixtureEffect(string op, string id, string value = "")
        {
            return new EffectDef { op = op, targetId = id, valueString = value };
        }

        static void FixtureExecute(CaseSession session, ICaseCommand command)
        {
            var result = session.Execute(command);
            Assert.That(result.Success, Is.True, result.Error);
        }

        static GameServices FixtureDialogue()
        {
            var definition = FixtureCaseFactory.Create();
            definition.actions[0].repeatable = true;
            var dialogue = definition.dialogues[0];
            var root = dialogue.nodes[0];
            root.choices.Insert(0, new ChoiceDef
            {
                id = "FIXTURE_TOPIC", text = "FIXTURE topic", nextNodeId = "FIXTURE_MIDDLE"
            });
            dialogue.nodes.Add(new NodeDef
            {
                id = "FIXTURE_MIDDLE", text = "FIXTURE middle", choices = new List<ChoiceDef>
                {
                    new ChoiceDef { id = "FIXTURE_READ", nextNodeId = "FIXTURE_LEAF" },
                    new ChoiceDef { id = "FIXTURE_EARLY_BACK", nextNodeId = root.id },
                    new ChoiceDef { id = "FIXTURE_MIDDLE_END", endDialogue = true }
                }
            });
            dialogue.nodes.Add(new NodeDef
            {
                id = "FIXTURE_LEAF", text = "FIXTURE last answer", choices = new List<ChoiceDef>
                {
                    new ChoiceDef { id = "FIXTURE_BACK", nextNodeId = root.id },
                    new ChoiceDef { id = "FIXTURE_LEAF_END", endDialogue = true }
                }
            });
            var services = GameServicesFactory.Create(definition);
            FixtureRegisterEffects(services.Session);
            return services;
        }

        static IReadOnlyList<string> FixtureOptions(GameServices services)
        {
            return services.Dialogue.GetView(services.Session.GetSnapshot(), services.Definition)
                .Options.Select(o => o.ChoiceId).ToList();
        }

        static void FixtureRead(GameServices services)
        {
            FixtureExecute(services.Session, new PerformActionCommand("INV03"));
            FixtureExecute(services.Session, new SelectChoiceCommand("FIXTURE_TOPIC"));
            FixtureExecute(services.Session, new SelectChoiceCommand("FIXTURE_READ"));
        }

        [Test]
        public void FixtureDossierActionsIgnoreLocationButExecutionRequiresIt()
        {
            var player = new RealCasePlayer();
            var view = player.Services.Dossier.GetView(player.State, player.Definition);
            Assert.That(view.Commitments, Is.Empty);
            var action = view.UnlockedActions.Single(a => a.Id == "INV03");
            Assert.That(action.LocationId, Is.EqualTo("hospital_room"));
            Assert.That(player.State.CurrentLocationId, Is.EqualTo("hospital_office"));
            Assert.That(player.Session.Execute(new PerformActionCommand("INV03")).Success, Is.False);
            player.Do("INV03");
            Assert.That(player.Services.Actions.GetAccess(player.Definition.actions.Single(a => a.id == "INV03"),
                player.State), Is.EqualTo(ActionAccess.Available));
        }

        [Test]
        public void FixtureMeetingAccessRequiresAppointmentThenTime()
        {
            var player = new RealCasePlayer();
            var action = player.Definition.actions.Single(a => a.id == "INV05_MEET");
            Assert.That(player.Services.Actions.GetAccess(action, player.State), Is.EqualTo(ActionAccess.Unknown));
            player.Talk("INV03", "D_ELENA_Q001", "D_ELENA_Q004");
            player.Talk("INV05", "D_DAUGHTER_CALL_Q001");
            Assert.That(player.Services.Actions.GetAccess(action, player.State), Is.EqualTo(ActionAccess.Waiting));
            player.AdvanceTo(240);
            Assert.That(player.Services.Actions.GetAccess(action, player.State), Is.EqualTo(ActionAccess.Available));
        }

        [Test]
        public void FixtureAccessCompletedTimeBudgetAndCompoundConditions()
        {
            var definition = FixtureCaseFactory.Create();
            definition.actions[0].dialogueId = "";
            var services = GameServicesFactory.Create(definition);
            var action = definition.actions[0];
            FixtureExecute(services.Session, new PerformActionCommand(action.id));
            Assert.That(services.Actions.GetAccess(action, services.Session.GetSnapshot()),
                Is.EqualTo(ActionAccess.Completed));
            action.repeatable = true;
            action.costMinutes = 480;
            Assert.That(services.Actions.GetAccess(action, services.Session.GetSnapshot()),
                Is.EqualTo(ActionAccess.Waiting));
            Assert.That(services.Actions.GetUnlockedActions(services.Session.GetSnapshot(), definition), Is.Empty);
            Assert.That(services.Dossier.GetView(services.Session.GetSnapshot(), definition)
                .UnlockedActions.Single().UnavailableReason, Is.EqualTo("InsufficientTime"));
            action.conditions.Add(new ConditionDef
            {
                anyOf = new List<AnyOfItemDef>
                {
                    new AnyOfItemDef { op = ConditionOps.TimeAtLeast, valueInt = 240 },
                    new AnyOfItemDef { op = ConditionOps.HasFact, targetId = "FIXTURE_FACT" }
                }
            });
            Assert.That(services.Actions.GetAccess(action, services.Session.GetSnapshot()),
                Is.EqualTo(ActionAccess.Unknown));
            action.conditions.Clear();
            action.conditions.Add(new ConditionDef { op = ConditionOps.TimeAtLeast, valueInt = 0, negate = true });
            Assert.That(services.Actions.GetAccess(action, services.Session.GetSnapshot()),
                Is.EqualTo(ActionAccess.Unknown));
            FixtureExecute(services.Session, new BeginClosingCommand());
            Assert.That(services.Actions.GetAccess(action, services.Session.GetSnapshot()),
                Is.EqualTo(ActionAccess.Unknown));
        }

        [Test]
        public void FixtureCommitmentsAppearOnlyAfterDiscussion()
        {
            var services = FixtureDialogue();
            var session = services.Session;
            Assert.That(services.Dossier.GetView(session.GetSnapshot(), services.Definition).Commitments, Is.Empty);
            Assert.That(session.Execute(new SetSupportSelectedCommand(SupportKind.Commitment,
                "FIXTURE_COMMITMENT", true)).Success, Is.False);
            FixtureApply(session, FixtureEffect(EffectOps.SetCommitmentStatus,
                "FIXTURE_COMMITMENT", Statuses.Conditional));
            var support = services.Dossier.GetView(session.GetSnapshot(), services.Definition).Commitments.Single();
            Assert.That(support.Status, Is.EqualTo(Statuses.Conditional));
            Assert.That(support.CountsAsEffectiveSupport, Is.False);
            FixtureExecute(session, new SetSupportSelectedCommand(SupportKind.Commitment,
                "FIXTURE_COMMITMENT", true));
        }

        [TestCase("S_ELENA", "F_001")]
        [TestCase("S_JOAQUIN", "F_J_MOB")]
        [TestCase("S_CONTACT", "F_E_CONTACT")]
        [TestCase("S_PROTECTION", "F_E_FEAR")]
        [TestCase("S_BUDGET", "F_PENSION")]
        public void FixtureRealFollowUpRequiresKnownFact(string followUpId, string factId)
        {
            // Requested risk-equivalent unlocks are pending content validation by the user.
            var player = new RealCasePlayer();
            FixtureRegisterEffects(player.Session);
            Assert.That(player.Services.Dossier.GetView(player.State, player.Definition).FollowUps, Is.Empty);
            Assert.That(player.Session.Execute(new SetFollowUpCommand(followUpId, true)).Success, Is.False);
            FixtureApply(player.Session, FixtureEffect(EffectOps.AddFact, factId));
            Assert.That(player.Services.Dossier.GetView(player.State, player.Definition).FollowUps
                .Select(f => f.Id), Does.Contain(followUpId));
            FixtureExecute(player.Session, new SetFollowUpCommand(followUpId, true));
        }

        [Test]
        public void FixtureFollowUpConditionsValidateReferencesAndEmptyListIsVisible()
        {
            var definition = FixtureCaseFactory.Create();
            definition.followUps.Add(new FollowUpDef { id = "FIXTURE_FOLLOW" });
            var services = GameServicesFactory.Create(definition);
            Assert.That(services.Dossier.GetView(services.Session.GetSnapshot(), definition).FollowUps.Count,
                Is.EqualTo(1));
            definition.followUps[0].unlockConditions.Add(new ConditionDef
            {
                op = ConditionOps.HasFact, targetId = "FIXTURE_MISSING"
            });
            Assert.That(new ContentValidator().Validate(definition).Any(d =>
                d.Path.Contains("followUps[FIXTURE_FOLLOW].unlockConditions")), Is.True);
        }

        [Test]
        public void FixtureLeafShowsLastAnswerAndImplicitMenuAndExplicitReturnStillWorks()
        {
            var services = FixtureDialogue();
            FixtureRead(services);
            var view = services.Dialogue.GetView(services.Session.GetSnapshot(), services.Definition);
            Assert.That(view.Text, Is.EqualTo("FIXTURE last answer"));
            // The fully read topic is retired; the remaining menu (here only the exit) is shown without «Volver».
            Assert.That(view.Options.Select(o => o.ChoiceId), Does.Not.Contain("FIXTURE_TOPIC"));
            Assert.That(view.Options.Select(o => o.ChoiceId), Does.Not.Contain("FIXTURE_BACK"));
            Assert.That(view.Options.Select(o => o.ChoiceId), Does.Contain("FIXTURE_EXIT"));
            // Old explicit commands remain valid in the domain.
            FixtureExecute(services.Session, new SelectChoiceCommand("FIXTURE_BACK"));
            Assert.That(services.Session.GetSnapshot().ActiveNodeId, Is.EqualTo("FIXTURE_ROOT"));
        }

        [Test]
        public void FixtureCompletedTopicPersistsAcrossReopeningAndLeavesOnlyExit()
        {
            var services = FixtureDialogue();
            FixtureRead(services);
            Assert.That(FixtureOptions(services), Is.EquivalentTo(new[] { "FIXTURE_EXIT" }));
            FixtureExecute(services.Session, new EndDialogueCommand());
            FixtureExecute(services.Session, new PerformActionCommand("INV03"));
            Assert.That(FixtureOptions(services), Is.EquivalentTo(new[] { "FIXTURE_EXIT" }));
            FixtureExecute(services.Session, new SelectChoiceCommand("FIXTURE_EXIT"));
            Assert.That(services.Session.GetSnapshot().ActiveDialogueId, Is.Null);
        }

        [Test]
        public void FixtureAbandoningBeforeLeafDoesNotCompleteTopic()
        {
            var services = FixtureDialogue();
            FixtureExecute(services.Session, new PerformActionCommand("INV03"));
            FixtureExecute(services.Session, new SelectChoiceCommand("FIXTURE_TOPIC"));
            FixtureExecute(services.Session, new EndDialogueCommand());
            FixtureExecute(services.Session, new PerformActionCommand("INV03"));
            Assert.That(FixtureOptions(services), Does.Contain("FIXTURE_TOPIC"));
        }

        [Test]
        public void FixtureSingleForwardTopicIsNotAnAutomaticReturn()
        {
            var services = FixtureDialogue();
            var dialogue = services.Definition.dialogues[0];
            dialogue.entryNodeId = "FIXTURE_ENTRY";
            dialogue.nodes.Add(new NodeDef
            {
                id = "FIXTURE_ENTRY", choices = new List<ChoiceDef>
                {
                    new ChoiceDef { id = "FIXTURE_ENTER", nextNodeId = "FIXTURE_ROOT" },
                    new ChoiceDef { id = "FIXTURE_ENTRY_END", endDialogue = true }
                }
            });
            FixtureExecute(services.Session, new PerformActionCommand("INV03"));
            FixtureExecute(services.Session, new SelectChoiceCommand("FIXTURE_ENTER"));
            Assert.That(FixtureOptions(services), Does.Contain("FIXTURE_TOPIC"));
            Assert.That(FixtureOptions(services), Does.Not.Contain("FIXTURE_READ"));
        }

        [Test]
        public void FixtureOnceKeyTopicIsRetiredWhenCompletedAndStaysRetiredAfterReopening()
        {
            var services = FixtureDialogue();
            services.Definition.dialogues[0].nodes[0].choices[0].onceKey = "FIXTURE_ONCE";
            FixtureRead(services);
            FixtureExecute(services.Session, new EndDialogueCommand());
            FixtureExecute(services.Session, new PerformActionCommand("INV03"));
            Assert.That(FixtureOptions(services), Does.Not.Contain("FIXTURE_TOPIC"));
        }

        [TestCase(EffectOps.SetCommitmentStatus, "FIXTURE_COMMITMENT", Statuses.Rejected)]
        [TestCase(EffectOps.SetResourceStatus, "FIXTURE_RESOURCE", Statuses.Rejected)]
        [TestCase(EffectOps.SetPreference, "FIXTURE_PREFERENCE", "yes")]
        public void FixtureManagementBranchRemainsAvailable(string op, string target, string value)
        {
            var services = FixtureDialogue();
            services.Definition.dialogues[0].nodes[1].choices[0].effects.Add(FixtureEffect(op, target, value));
            FixtureRead(services);
            Assert.That(FixtureOptions(services), Does.Contain("FIXTURE_TOPIC"));
        }

        [Test]
        public void FixtureTopicReappearsWhenNewQuestionUnlocks()
        {
            var services = FixtureDialogue();
            var dialogue = services.Definition.dialogues[0];
            dialogue.nodes[1].choices.Insert(0, new ChoiceDef
            {
                id = "FIXTURE_NEW_QUESTION", nextNodeId = "FIXTURE_NEW_LEAF",
                conditions = new List<ConditionDef>
                {
                    new ConditionDef { op = ConditionOps.HasFact, targetId = "FIXTURE_FACT" }
                }
            });
            dialogue.nodes.Add(new NodeDef
            {
                id = "FIXTURE_NEW_LEAF", choices = new List<ChoiceDef>
                {
                    new ChoiceDef { id = "FIXTURE_NEW_BACK", nextNodeId = "FIXTURE_ROOT" },
                    new ChoiceDef { id = "FIXTURE_NEW_END", endDialogue = true }
                }
            });
            FixtureRead(services);
            Assert.That(FixtureOptions(services), Does.Not.Contain("FIXTURE_TOPIC"));
            FixtureApply(services.Session, FixtureEffect(EffectOps.AddFact, "FIXTURE_FACT"));
            Assert.That(FixtureOptions(services), Does.Contain("FIXTURE_TOPIC"));
        }

        [Test]
        public void FixtureLeafAddsItsExitWhenDestinationHasNone()
        {
            var services = FixtureDialogue();
            services.Definition.dialogues[0].nodes[0].choices.RemoveAll(c => c.endDialogue);
            FixtureRead(services);
            Assert.That(FixtureOptions(services), Is.EquivalentTo(new[] { "FIXTURE_LEAF_END" }));
            FixtureExecute(services.Session, new SelectChoiceCommand("FIXTURE_LEAF_END"));
        }

        [TestCase(false, "EV_TAXI")]
        [TestCase(true, "EV_TAXI_MEET")]
        public void FixtureRealEventCarriesHospitalMessageTitle(bool appointment, string eventId)
        {
            var player = new RealCasePlayer();
            if (appointment)
            {
                player.Talk("INV03", "D_ELENA_Q001", "D_ELENA_Q004");
                player.Talk("INV05", "D_DAUGHTER_CALL_Q001");
            }
            player.AdvanceTo(120);
            var message = player.State.PendingEvents.Single(e => e.Id == eventId);
            Assert.That(message.Title, Is.EqualTo("Mensaje recibido por el hospital"));
            Assert.That(message.Text, Does.StartWith("La hija de Elena dejó este mensaje en el hospital: «"));
            Assert.That(new PendingEvent("FIXTURE_EVENT", "FIXTURE text", 0).Title, Is.Empty);
        }
    }
}
