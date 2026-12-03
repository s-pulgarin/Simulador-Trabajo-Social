using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Tests
{
    public sealed class CaseSessionTests
    {
        private sealed class FixtureReadCommand : ICaseCommand { }

        [Test]
        public void RegisteredCommandsExtendSessionAndNotificationsRejectReentrantCommands()
        {
            var definition = FixtureCaseFactory.Create();
            var session = Session(definition);
            var validated = false;
            session.Register<FixtureReadCommand>((command, context) =>
            {
                Assert.That(validated, Is.True);
                context.Apply(new EffectDef { op = EffectOps.SetPreference, targetId = "FIXTURE_PREFERENCE", valueString = "yes" });
            }, (command, snapshot) => validated = true);
            CommandResult reentrant = null;
            session.StateChanged += snapshot => reentrant = Run(session, "INV03");
            var result = session.Execute(new FixtureReadCommand());
            Assert.That(result.Success, Is.True);
            Assert.That(result.Snapshot.ElapsedMinutes, Is.Zero);
            Assert.That(result.Snapshot.Preferences["FIXTURE_PREFERENCE"], Is.EqualTo("yes"));
            Assert.That(reentrant.Error, Is.EqualTo("CommandInProgress"));
            Assert.That(session.GetSnapshot().CompletedActions, Is.Empty);
        }

        private static CaseSession Session(CaseDefinition definition)
        {
            var conditions = new ConditionEvaluator();
            return new CaseSession(definition, conditions, new EffectApplier(conditions), new CaseClock());
        }

        private static ActionDef Action(CaseDefinition definition, string id, int cost = 10)
        {
            var action = new ActionDef { id = id, title = "FIXTURE action", costMinutes = cost, repeatable = true };
            definition.actions.Add(action);
            return action;
        }

        private static CommandResult Run(CaseSession session, string id)
        {
            return session.Execute(new PerformActionCommand(id));
        }

        [TestCase("INV01", "INV02")]
        [TestCase("INV02", "INV01")]
        public void InitialActionsWorkInEitherOrderAndFactsUnlockActions(string first, string second)
        {
            var definition = FixtureCaseFactory.Create();
            Action(definition, "INV01").effects.Add(new EffectDef { op = EffectOps.AddFact, targetId = "FIXTURE_FACT" });
            Action(definition, "INV02");
            Action(definition, "INV04").conditions.Add(new ConditionDef { op = ConditionOps.HasFact, targetId = "FIXTURE_FACT" });
            var session = Session(definition);
            var service = new ActionService(new ConditionEvaluator());
            Assert.That(service.GetAvailableActions(session.GetSnapshot(), definition).Select(a => a.Id), Does.Not.Contain("INV04"));
            Assert.That(Run(session, first).Success, Is.True);
            Assert.That(Run(session, second).Success, Is.True);
            Assert.That(service.GetAvailableActions(session.GetSnapshot(), definition).Select(a => a.Id), Does.Contain("INV04"));
        }

        [Test]
        public void FactsAndOnceKeysDeduplicateAndTrustSaturates()
        {
            var definition = FixtureCaseFactory.Create();
            var action = Action(definition, "INV01");
            action.effects.Add(new EffectDef { op = EffectOps.AddFact, targetId = "FIXTURE_FACT" });
            action.effects.Add(new EffectDef { op = EffectOps.ChangeTrust, targetId = "FIXTURE_PERSON", valueInt = int.MaxValue, onceKey = "FIXTURE_ONCE" });
            Action(definition, "INV02").effects.Add(new EffectDef { op = EffectOps.ChangeTrust, targetId = "FIXTURE_PERSON", valueInt = int.MinValue });
            var session = Session(definition);
            Run(session, "INV01");
            Assert.That(session.GetSnapshot().TrustByCharacter["FIXTURE_PERSON"], Is.EqualTo(100));
            Run(session, "INV02");
            Run(session, "INV01");
            var snapshot = session.GetSnapshot();
            Assert.That(snapshot.TrustByCharacter["FIXTURE_PERSON"], Is.Zero);
            Assert.That(snapshot.Facts.Count, Is.EqualTo(1));
            Assert.That(snapshot.Facts["FIXTURE_FACT"].DiscoveredAt, Is.Zero);
            Assert.That(snapshot.AppliedOnceKeys.Count, Is.EqualTo(1));
            Assert.That(snapshot.CompletedActions["INV01"], Is.EqualTo(2));
        }

        [Test]
        public void DialogueOpeningChargesOnceAndReadingDoesNotAdvanceTime()
        {
            var definition = FixtureCaseFactory.Create();
            var session = Session(definition);
            var before = session.GetSnapshot();
            var result = Run(session, "INV03");
            Assert.That(result.Success, Is.True);
            Assert.That(result.ActiveDialogueId, Is.EqualTo("FIXTURE_DIALOGUE"));
            Assert.That(result.Snapshot.ElapsedMinutes, Is.EqualTo(20));
            var service = new ActionService(new ConditionEvaluator());
            service.GetAvailableActions(session.GetSnapshot(), definition);
            session.GetSnapshot();
            Assert.That(session.GetSnapshot().ElapsedMinutes, Is.EqualTo(20));
            Assert.That(before.ElapsedMinutes, Is.Zero);
            Assert.That(Run(session, "INV03").Success, Is.False);
            Assert.That(session.GetSnapshot().ElapsedMinutes, Is.EqualTo(20));
        }

        [Test]
        public void VisitRoundTripCostsThirtyMinutesEachWay()
        {
            var definition = FixtureCaseFactory.Create();
            definition.locations.Add(new LocationDef { id = "FIXTURE_HOME" });
            var outbound = Action(definition, "INV01", 30);
            outbound.locationId = "FIXTURE_ROOM";
            outbound.moveToLocationId = "FIXTURE_HOME";
            var inbound = Action(definition, "INV02", 30);
            inbound.locationId = "FIXTURE_HOME";
            inbound.moveToLocationId = "FIXTURE_ROOM";
            var session = Session(definition);
            Assert.That(Run(session, "INV02").Success, Is.False);
            Assert.That(Run(session, "INV01").Success, Is.True);
            Assert.That(session.GetSnapshot().CurrentLocationId, Is.EqualTo("FIXTURE_HOME"));
            Assert.That(Run(session, "INV02").Success, Is.True);
            Assert.That(session.GetSnapshot().ElapsedMinutes, Is.EqualTo(60));
            Assert.That(session.GetSnapshot().MinuteOfDay, Is.EqualTo(540));
            Assert.That(session.GetSnapshot().CurrentLocationId, Is.EqualTo("FIXTURE_ROOM"));
        }

        [Test]
        public void CrossedEventsFireOnceInMinuteThenOrdinalIdOrder()
        {
            var definition = FixtureCaseFactory.Create();
            Action(definition, "INV01", 30);
            foreach (var item in new[] { ("FIXTURE_Z", 10), ("FIXTURE_B", 5), ("FIXTURE_A", 5) })
            {
                var ev = new EventDef { id = item.Item1, atElapsedMinute = item.Item2, text = "FIXTURE event" };
                ev.effects.Add(new EffectDef { op = EffectOps.SetFlag, targetId = "FIXTURE_LAST", valueString = ev.id });
                definition.events.Add(ev);
            }
            var session = Session(definition);
            Run(session, "INV01");
            Run(session, "INV01");
            var snapshot = session.GetSnapshot();
            Assert.That(snapshot.PendingEvents.Select(e => e.Id), Is.EqualTo(new[] { "FIXTURE_A", "FIXTURE_B", "FIXTURE_Z" }));
            Assert.That(snapshot.PendingEvents.All(e => e.Text == "FIXTURE event"), Is.True);
            Assert.That(snapshot.Flags["FIXTURE_LAST"], Is.EqualTo("FIXTURE_Z"));
            Assert.That(snapshot.FiredEvents.Count, Is.EqualTo(3));
        }

        [Test]
        public void ExcessCostRejectsWithoutChangesAndExactLimitCloses()
        {
            var definition = FixtureCaseFactory.Create();
            definition.durationMinutes = 20;
            Action(definition, "INV01", 21).effects.Add(new EffectDef { op = EffectOps.AddFact, targetId = "FIXTURE_FACT" });
            var session = Session(definition);
            var result = Run(session, "INV01");
            Assert.That(result.Error, Is.EqualTo("InsufficientTime"));
            Assert.That(result.Snapshot.ElapsedMinutes, Is.Zero);
            Assert.That(result.Snapshot.Facts, Is.Empty);
            Assert.That(result.Snapshot.CanOfferClosing, Is.True);
            Assert.That(Run(session, "INV03").Snapshot.Status, Is.EqualTo(CaseStatus.Closing));
            Assert.That(Run(session, "INV03").Success, Is.False);
            Assert.That(session.GetSnapshot().FinalReport, Is.Null);
            Assert.That(session.GetSnapshot().Commitments["FIXTURE_COMMITMENT"].Status, Is.EqualTo(Statuses.Pending));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void InvalidEffectRollsBackActionOrEventAndDoesNotNotify(bool inEvent)
        {
            var definition = FixtureCaseFactory.Create();
            var action = Action(definition, "INV01");
            action.effects.Add(new EffectDef { op = EffectOps.AddFact, targetId = "FIXTURE_FACT", onceKey = "FIXTURE_KEY" });
            var invalid = new EffectDef { op = "FIXTURE_UNKNOWN" };
            if (inEvent)
            {
                var ev = new EventDef { id = "FIXTURE_EVENT", atElapsedMinute = 5 };
                ev.effects.Add(invalid);
                definition.events.Add(ev);
            }
            else action.effects.Add(invalid);
            var session = Session(definition);
            var notifications = 0;
            session.StateChanged += s => notifications++;
            Assert.That(Run(session, "INV01").Success, Is.False);
            var snapshot = session.GetSnapshot();
            Assert.That(snapshot.Facts, Is.Empty);
            Assert.That(snapshot.AppliedOnceKeys, Is.Empty);
            Assert.That(snapshot.History, Is.Empty);
            Assert.That(snapshot.CompletedActions, Is.Empty);
            Assert.That(snapshot.FiredEvents, Is.Empty);
            Assert.That(snapshot.ElapsedMinutes, Is.Zero);
            Assert.That(notifications, Is.Zero);
            action.effects.Remove(invalid);
            definition.events.Clear();
            Assert.That(Run(session, "INV01").Success, Is.True);
            Assert.That(notifications, Is.EqualTo(1));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ConfirmedRequiresRequirementsOnResultingState(bool resource)
        {
            var definition = FixtureCaseFactory.Create();
            var requirement = new ConditionDef { op = ConditionOps.HasFact, targetId = "FIXTURE_FACT" };
            if (resource) definition.resources[0].requirements.Add(requirement);
            else definition.commitments[0].requirements.Add(requirement);
            var action = Action(definition, "INV01");
            action.effects.Add(new EffectDef { op = resource ? EffectOps.SetResourceStatus : EffectOps.SetCommitmentStatus,
                targetId = resource ? "FIXTURE_RESOURCE" : "FIXTURE_COMMITMENT", valueString = Statuses.Confirmed });
            var session = Session(definition);
            Assert.That(Run(session, "INV01").Success, Is.False);
            Assert.That(session.GetSnapshot().ElapsedMinutes, Is.Zero);
            action.effects.Add(new EffectDef { op = EffectOps.AddFact, targetId = "FIXTURE_FACT" });
            Assert.That(Run(session, "INV01").Success, Is.True);
        }

        [Test]
        public void RestartRestoresInitialStateAndSnapshotsRejectMutation()
        {
            var definition = FixtureCaseFactory.Create();
            var action = Action(definition, "INV01");
            action.effects.Add(new EffectDef { op = EffectOps.AddFact, targetId = "FIXTURE_FACT" });
            action.effects.Add(new EffectDef { op = EffectOps.ChangeTrust, targetId = "FIXTURE_PERSON", valueInt = 10, onceKey = "FIXTURE_KEY" });
            action.effects.Add(new EffectDef { op = EffectOps.SetCommitmentStatus, targetId = "FIXTURE_COMMITMENT", valueString = Statuses.Confirmed });
            definition.events.Add(new EventDef { id = "FIXTURE_EVENT", atElapsedMinute = 5 });
            var session = Session(definition);
            var initial = session.GetSnapshot();
            Run(session, "INV01");
            var snapshot = session.GetSnapshot();
            Assert.Throws<NotSupportedException>(() => ((IDictionary<string, int>)snapshot.TrustByCharacter)["FIXTURE_PERSON"] = 0);
            Assert.Throws<NotSupportedException>(() => ((IList<HistoryEntry>)snapshot.History).Clear());
            Assert.Throws<NotSupportedException>(() => ((IList<string>)snapshot.History[0].Effects).Clear());
            Assert.That(initial.Facts, Is.Empty);
            session.Restart();
            var clean = session.GetSnapshot();
            Assert.That(clean.ElapsedMinutes, Is.Zero);
            Assert.That(clean.Status, Is.EqualTo(CaseStatus.Active));
            Assert.That(clean.Facts, Is.Empty);
            Assert.That(clean.History, Is.Empty);
            Assert.That(clean.CompletedActions, Is.Empty);
            Assert.That(clean.AppliedOnceKeys, Is.Empty);
            Assert.That(clean.FiredEvents, Is.Empty);
            Assert.That(clean.PendingEvents, Is.Empty);
            Assert.That(clean.ActiveDialogueId, Is.Null);
            Assert.That(clean.TrustByCharacter["FIXTURE_PERSON"], Is.EqualTo(50));
            Assert.That(clean.Commitments["FIXTURE_COMMITMENT"].Status, Is.EqualTo(Statuses.Pending));
            Assert.That(snapshot.Facts.Count, Is.EqualTo(1));
        }
    }
}
