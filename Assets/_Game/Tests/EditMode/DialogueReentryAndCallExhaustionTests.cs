using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Tests
{
    public sealed class DialogueReentryAndCallExhaustionTests
    {
        static readonly FieldInfo SessionState = typeof(CaseSession).GetField("state",
            BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly MethodInfo PendingMatters = typeof(DialogueService).Assembly
            .GetType("TrabajoSocial.Application.DialogueBranches")
            .GetMethod("HasPendingMatters", BindingFlags.Static | BindingFlags.NonPublic);
        readonly ConditionEvaluator evaluator = new ConditionEvaluator();

        static void ForkState(CaseSession session, Action<CaseState> prepare)
        {
            var draft = ((CaseState)SessionState.GetValue(session)).Clone();
            prepare(draft);
            SessionState.SetValue(session, draft);
        }

        bool Pending(DialogueDef dialogue, CaseSnapshot snapshot)
        {
            return (bool)PendingMatters.Invoke(null, new object[] { dialogue, snapshot, evaluator });
        }

        static void Require(CommandResult result)
        {
            Assert.That(result.Success, Is.True, result.Error);
        }

        static void Pick(CaseSession session, string choiceId)
        {
            Require(session.Execute(new SelectChoiceCommand(choiceId)));
        }

        static void InitialElena(RealCasePlayer player)
        {
            player.Do("INV03");
            Pick(player.Session, "EL_001_R03");
            Pick(player.Session, "EL_004_R02");
            Assert.That(player.State.Facts.ContainsKey("F_J_LIMIT_E"), Is.True);
            Assert.That(player.State.Facts.ContainsKey("F_HOME"), Is.False);
            Pick(player.Session, "EL_013_R05");
            player.End();
        }

        static IEnumerable<string> Options(RealCasePlayer player)
        {
            return player.Services.Dialogue.GetView(player.State, player.Definition).Options.Select(o => o.ChoiceId);
        }

        [Test]
        public void ElenaHomeRemainsReachableOnThirdAndFourthInterview()
        {
            var player = new RealCasePlayer();
            InitialElena(player);
            var call = player.Definition.actions.Single(a => a.id == "INV04");
            for (var visit = 2; visit <= 4; visit++)
            {
                Assert.That(player.Services.Actions.GetAccess(call, player.State, player.Definition),
                    Is.Not.EqualTo(ActionAccess.Available), "INV04 still requires F_HOME");
                player.Do("INV03");
                Assert.That(Options(player), Does.Contain("EL_AGAIN_R02"), "Visit " + visit);
                Assert.That(V3TestNavigation.Plan(player.Session, player.Definition, "EL_110_R01"), Is.Not.Null);
                Pick(player.Session, "EL_AGAIN_R02");
                Assert.That(player.State.ActiveNodeId, Is.EqualTo("EL_110"));
                if (visit == 4)
                {
                    Pick(player.Session, "EL_110_R01");
                    Assert.That(player.State.Facts.ContainsKey("F_HOME"), Is.True);
                }
                else
                {
                    Pick(player.Session, "EL_110_R13");
                }
                player.End();
            }
            Assert.That(player.Services.Actions.GetAccess(call, player.State, player.Definition),
                Is.EqualTo(ActionAccess.Available));
        }

        void GreedyInterview(CaseSession session, CaseDefinition definition)
        {
            var service = new DialogueService(evaluator);
            for (var step = 0; step < 500; step++)
            {
                var state = session.GetSnapshot();
                var view = service.GetView(state, definition);
                var node = definition.dialogues.Single(d => d.id == state.ActiveDialogueId)
                    .nodes.Single(n => n.id == state.ActiveNodeId);
                var choice = view.Options.FirstOrDefault(o => node.choices.Single(c => c.id == o.ChoiceId)
                    .repeat != "always");
                if (choice == null)
                {
                    Require(session.Execute(new EndDialogueCommand()));
                    return;
                }
                Pick(session, choice.ChoiceId);
            }
            Assert.Fail("FIXTURE: greedy interview exceeded 500 choices");
        }

        void Exhaust(CaseSession session, CaseDefinition definition, ActionDef action)
        {
            var service = new ActionService(evaluator);
            var dialogue = definition.dialogues.Single(d => d.id == action.dialogueId);
            for (var interview = 0; interview < 40; interview++)
            {
                // FIXTURE fork: isolate exhaustion from the workday limit, preserving dialogue state.
                ForkState(session, s => s.ElapsedMinutes = 0);
                if (!Pending(dialogue, session.GetSnapshot())) return;
                Assert.That(service.GetAccess(action, session.GetSnapshot(), definition),
                    Is.EqualTo(ActionAccess.Available), action.id + " interview " + interview);
                Require(session.Execute(new SetLocationCommand(action.locationId)));
                Require(session.Execute(new PerformActionCommand(action.id)));
                GreedyInterview(session, definition);
            }
            Assert.That(Pending(dialogue, session.GetSnapshot()), Is.False, action.id + " after 40 interviews");
        }

        [Test]
        public void ExhaustedElenaHubsDisappearAndCannotFarmFactsOrTrust()
        {
            var player = new RealCasePlayer();
            InitialElena(player);
            var action = player.Definition.actions.Single(a => a.id == "INV03");
            Exhaust(player.Session, player.Definition, action);
            var before = player.State;
            for (var visit = 0; visit < 2; visit++)
            {
                player.Do("INV03");
                Assert.That(Options(player), Does.Not.Contain("EL_AGAIN_R02"));
                Assert.That(Options(player), Does.Not.Contain("EL_AGAIN_R03"));
                foreach (var hub in new[] { "EL_AGAIN_R02", "EL_AGAIN_R03" })
                    Assert.That(player.Session.Execute(new SelectChoiceCommand(hub)).Success, Is.False);
                player.End();
            }
            Assert.That(player.State.Facts.Keys, Is.EquivalentTo(before.Facts.Keys));
            Assert.That(player.State.TrustByCharacter, Is.EquivalentTo(before.TrustByCharacter));
        }

        static IEnumerable<string> CallIds()
        {
            return new RealCasePlayer().Definition.actions.Where(a => a.channel == "call").Select(a => a.id);
        }

        [TestCaseSource(nameof(CallIds))]
        public void EveryRealCallIsAvailableWhilePendingAndRejectedWithoutCostWhenExhausted(string actionId)
        {
            var player = new RealCasePlayer();
            ForkState(player.Session, s =>
            {
                foreach (var id in new[] { "F_HOME", "F_NEIGHBOR", "F_E_FEAR", "F_J_FOOD", "F_001" })
                    s.Facts[id] = new FactRecord(player.Definition.facts.Single(f => f.id == id), 0);
            });
            var action = player.Definition.actions.Single(a => a.id == actionId);
            var dialogue = player.Definition.dialogues.Single(d => d.id == action.dialogueId);
            Assert.That(evaluator.AreAllMet(action.conditions, player.State), Is.True);
            Assert.That(Pending(dialogue, player.State), Is.True);
            Assert.That(player.Services.Actions.GetAccess(action, player.State, player.Definition),
                Is.EqualTo(ActionAccess.Available));
            Exhaust(player.Session, player.Definition, action);
            Assert.That(Pending(dialogue, player.State), Is.False);
            Assert.That(player.Services.Actions.GetAccess(action, player.State, player.Definition),
                Is.EqualTo(ActionAccess.Completed));
            Assert.That(player.Services.Actions.GetUnlockedActions(player.State, player.Definition)
                .Select(a => a.Id), Does.Not.Contain(actionId));
            Assert.That(player.Services.Actions.GetAvailableActions(player.State, player.Definition)
                .Select(a => a.Id), Does.Not.Contain(actionId));
            Assert.That(player.Services.Dossier.GetView(player.State, player.Definition).UnlockedActions
                .Select(a => a.Id), Does.Not.Contain(actionId));
            var before = player.State;
            var rejected = player.Session.Execute(new PerformActionCommand(actionId));
            Assert.That(rejected.Success, Is.False);
            Assert.That(rejected.Error, Is.EqualTo("ActionUnavailable: " + actionId));
            Assert.That(player.State.ElapsedMinutes, Is.EqualTo(before.ElapsedMinutes));
            Assert.That(player.State.History.Count, Is.EqualTo(before.History.Count));
            Assert.That(player.State.DialogueSessions, Is.EquivalentTo(before.DialogueSessions));
        }

        static ChoiceDef FixtureChoice(string id, string to, string repeat = "onceSession")
        {
            return new ChoiceDef
            {
                id = id,
                text = "FIXTURE option",
                repeat = repeat,
                branches = new List<BranchDef> { new BranchDef { to = to } }
            };
        }

        static CaseDefinition CallFixture()
        {
            var definition = FixtureCaseFactory.Create();
            var action = definition.actions[0];
            action.channel = "call";
            action.repeatable = true;
            var dialogue = definition.dialogues[0];
            dialogue.reentryNodeId = dialogue.entryNodeId;
            var root = dialogue.nodes[0];
            root.choices.Clear();
            var topic = FixtureChoice("FIXTURE_TOPIC", "FIXTURE_FIN");
            topic.branches[0].effects.Add(new EffectDef
            {
                op = EffectOps.ChangeTrust,
                targetId = "FIXTURE_PERSON",
                valueInt = 1
            });
            topic.branches.Add(new BranchDef
            {
                to = "FIXTURE_FIN",
                conditions = new List<ConditionDef>
                {
                    new ConditionDef { op = ConditionOps.HasFact, targetId = "FIXTURE_FACT" }
                }
            });
            root.choices.Add(topic);
            root.choices.Add(FixtureChoice("FIXTURE_EXIT", "FIXTURE_FIN", "always"));
            dialogue.nodes.Add(new NodeDef { id = "FIXTURE_FIN", @auto = "FIN" });
            return definition;
        }

        [Test]
        public void SameCallReactivatesForSecondBatchOnlyAfterEligibilityChangesAndAnnouncesIt()
        {
            var definition = CallFixture();
            var services = GameServicesFactory.Create(definition);
            var session = services.Session;
            var action = definition.actions[0];
            var dialogue = definition.dialogues[0];
            Require(session.Execute(new PerformActionCommand(action.id)));
            var before = session.GetSnapshot();
            Pick(session, "FIXTURE_TOPIC");
            Assert.That(Pending(dialogue, session.GetSnapshot()), Is.False);
            Require(session.Execute(new EndDialogueCommand()));
            var exhausted = session.GetSnapshot();
            Assert.That(ConversationOutcome.Compute(before, exhausted, definition).Any(n => n.Category == "actions"),
                Is.False, "Exhaustion must not announce a new action");
            Assert.That(services.Actions.GetAccess(action, exhausted, definition), Is.EqualTo(ActionAccess.Completed));
            Assert.That(services.Actions.GetAccess(action, exhausted), Is.EqualTo(ActionAccess.Available),
                "Legacy signature remains compatible");
            Assert.That(session.Execute(new PerformActionCommand(action.id)).Success, Is.False);
            ForkState(session, s => s.Facts.Add("FIXTURE_FACT", new FactRecord(definition.facts[0], 0)));
            Assert.That(Pending(dialogue, session.GetSnapshot()), Is.True);
            Assert.That(services.Actions.GetAccess(action, session.GetSnapshot(), definition),
                Is.EqualTo(ActionAccess.Available));
            Assert.That(ConversationOutcome.Compute(exhausted, session.GetSnapshot(), definition)
                .Any(n => n.Category == "actions"), Is.True);
            Require(session.Execute(new PerformActionCommand(action.id)));
            Pick(session, "FIXTURE_TOPIC");
            Require(session.Execute(new EndDialogueCommand()));
            Assert.That(Pending(dialogue, session.GetSnapshot()), Is.False);
            Assert.That(services.Actions.GetAccess(action, session.GetSnapshot(), definition),
                Is.EqualTo(ActionAccess.Completed));
            Assert.That(session.GetSnapshot().DialogueSessions[dialogue.id], Is.EqualTo(2));
        }

        [TestCase("")]
        [TestCase("destinationNotVisitedSession")]
        public void FreshIgnoresSessionChoicesAndDestinationVisitsButNormalViewDoesNot(string guard)
        {
            var definition = CallFixture();
            var dialogue = definition.dialogues[0];
            var root = dialogue.nodes[0];
            var hub = FixtureChoice("FIXTURE_HUB", "FIXTURE_HUB_NODE");
            hub.branches[0].guard = guard;
            root.choices.Insert(0, hub);
            var node = new NodeDef { id = "FIXTURE_HUB_NODE" };
            node.choices.Add(FixtureChoice("FIXTURE_BACK", root.id, "always"));
            node.choices.Add(FixtureChoice("FIXTURE_PENDING", "FIXTURE_FIN"));
            dialogue.nodes.Add(node);
            var services = GameServicesFactory.Create(definition);
            Require(services.Session.Execute(new PerformActionCommand(definition.actions[0].id)));
            Pick(services.Session, "FIXTURE_TOPIC");
            Require(services.Session.Execute(new EndDialogueCommand()));
            Require(services.Session.Execute(new PerformActionCommand(definition.actions[0].id)));
            Pick(services.Session, "FIXTURE_HUB");
            Pick(services.Session, "FIXTURE_BACK");
            var state = services.Session.GetSnapshot();
            Assert.That(services.Dialogue.GetView(state, definition).Options.Select(o => o.ChoiceId),
                Does.Not.Contain("FIXTURE_HUB"));
            Assert.That(Pending(dialogue, state), Is.True);
            Assert.That(DialogueGuards.IsMet("destinationNotVisitedSession", dialogue.id, node.id, state), Is.False);
            Assert.That(DialogueGuards.IsMet("destinationNotVisitedSession", dialogue.id, node.id, state, true),
                Is.True);
        }

        [Test]
        public void TakenFirstBranchWithEffectsCannotReopenAsNavigationForPendingDestination()
        {
            var definition = CallFixture();
            var dialogue = definition.dialogues[0];
            var topic = dialogue.nodes[0].choices[0];
            topic.branches[0].to = "FIXTURE_PENDING_NODE";
            topic.branches[1].conditions.Clear();
            var node = new NodeDef { id = "FIXTURE_PENDING_NODE" };
            node.choices.Add(FixtureChoice("FIXTURE_PENDING", "FIXTURE_FIN"));
            dialogue.nodes.Add(node);
            var services = GameServicesFactory.Create(definition);
            Require(services.Session.Execute(new PerformActionCommand(definition.actions[0].id)));
            Pick(services.Session, "FIXTURE_TOPIC");
            Assert.That(services.Session.GetSnapshot().ActiveNodeId, Is.EqualTo(node.id));
            Require(services.Session.Execute(new EndDialogueCommand()));
            Assert.That(Pending(dialogue, services.Session.GetSnapshot()), Is.False,
                "The first eligible branch has effects, even though a later eligible branch has none");
        }

        [Test]
        public void TakenNavigationCycleWithoutPendingContentTerminatesAndAlwaysDoesNotCount()
        {
            var definition = CallFixture();
            var dialogue = definition.dialogues[0];
            var root = dialogue.nodes[0];
            root.choices[0].branches[0].effects.Clear();
            root.choices[0].branches[0].to = "FIXTURE_CYCLE";
            root.choices[0].branches.RemoveAt(1);
            var cycle = new NodeDef { id = "FIXTURE_CYCLE" };
            cycle.choices.Add(FixtureChoice("FIXTURE_BACK", root.id));
            cycle.choices.Add(FixtureChoice("FIXTURE_ALWAYS", "FIXTURE_FIN", "always"));
            dialogue.nodes.Add(cycle);
            var services = GameServicesFactory.Create(definition);
            Require(services.Session.Execute(new PerformActionCommand(definition.actions[0].id)));
            Pick(services.Session, "FIXTURE_TOPIC");
            Pick(services.Session, "FIXTURE_BACK");
            Assert.That(Pending(dialogue, services.Session.GetSnapshot()), Is.False);
            Require(services.Session.Execute(new EndDialogueCommand()));
            Assert.That(services.Actions.GetAccess(definition.actions[0], services.Session.GetSnapshot(), definition),
                Is.EqualTo(ActionAccess.Completed));
        }
    }
}
