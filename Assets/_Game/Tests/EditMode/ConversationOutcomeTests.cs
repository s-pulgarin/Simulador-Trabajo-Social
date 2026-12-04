using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class ConversationOutcomeTests
    {
        sealed class FixtureEffectsCommand : ICaseCommand
        {
            public IReadOnlyList<EffectDef> Effects { get; }

            public FixtureEffectsCommand(params EffectDef[] effects)
            {
                Effects = effects;
            }
        }

        static CaseDefinition Fixture()
        {
            var def = new CaseDefinition
            {
                id = "FIXTURE_OUTCOMES",
                startLocationId = "FIXTURE_ROOM",
                durationMinutes = 480
            };
            def.characters.Add(new CharacterDef { id = "FIXTURE_ACTOR", name = "FIXTURE_SECRET_NAME" });
            foreach (var id in new[] { "FIXTURE_F1", "FIXTURE_F2" })
                def.facts.Add(new FactDef
                {
                    id = id,
                    text = "FIXTURE_SECRET_TEXT",
                    kind = FactKinds.Observation,
                    sourceId = "FIXTURE_ACTOR"
                });
            foreach (var id in new[] { "FIXTURE_C1", "FIXTURE_C2" })
                def.commitments.Add(new CommitmentDef
                {
                    id = id,
                    task = "FIXTURE_SECRET_TASK",
                    actorId = "FIXTURE_ACTOR",
                    initialStatus = Statuses.Pending
                });
            def.resources.Add(new ResourceDef { id = "FIXTURE_RESOURCE", initialStatus = Statuses.Pending });
            def.risks.Add(new RiskDef { id = "FIXTURE_RISK" });
            def.actions.Add(new ActionDef
            {
                id = "FIXTURE_UNLOCKED",
                conditions = new List<ConditionDef>
                {
                    new ConditionDef { op = "hasFact", targetId = "FIXTURE_F1" }
                }
            });
            def.actions.Add(new ActionDef
            {
                id = "INV09",
                conditions = new List<ConditionDef>
                {
                    new ConditionDef { op = "flagEquals", targetId = "visit_permission", valueString = "yes" }
                }
            });
            return def;
        }

        static CaseSession Session(CaseDefinition def)
        {
            var evaluator = new ConditionEvaluator();
            var session = new CaseSession(def, evaluator, new EffectApplier(evaluator), new CaseClock());
            session.Register<FixtureEffectsCommand>((command, context) =>
            {
                foreach (var effect in command.Effects) context.Apply(effect);
            });
            return session;
        }

        static EffectDef Effect(string op, string id, string value = null)
        {
            return new EffectDef { op = op, targetId = id, valueString = value };
        }

        static void Apply(CaseSession session, params EffectDef[] effects)
        {
            var result = session.Execute(new FixtureEffectsCommand(effects));
            Assert.That(result.Success, Is.True, result.Error);
        }

        [Test]
        public void NoRealChangeProducesNoNotice()
        {
            var def = Fixture();
            var session = Session(def);
            var before = session.GetSnapshot();
            Apply(session);
            Assert.That(ConversationOutcome.Compute(before, session.GetSnapshot(), def), Is.Empty);
        }

        [Test]
        public void GroupsChangesInStableOrderWithoutRevealingContent()
        {
            var def = Fixture();
            var session = Session(def);
            var before = session.GetSnapshot();
            Apply(session,
                Effect("addFact", "FIXTURE_F1"), Effect("addFact", "FIXTURE_F2"),
                Effect("setCommitmentStatus", "FIXTURE_C1", Statuses.Conditional),
                Effect("setCommitmentStatus", "FIXTURE_C2", Statuses.Confirmed),
                Effect("setResourceStatus", "FIXTURE_RESOURCE", Statuses.Confirmed),
                Effect("setFlag", "daughter_meeting", "yes"),
                Effect("setFlag", "visit_permission", "yes"));
            var risk = session.Execute(new SetRiskIdentifiedCommand("FIXTURE_RISK", true));
            Assert.That(risk.Success, Is.True, risk.Error);
            var notices = ConversationOutcome.Compute(before, session.GetSnapshot(), def);
            Assert.That(notices.Select(n => n.Category), Is.EqualTo(new[]
            {
                "dossier", "risks", "actions", "commitments", "resources", "meetings", "visit"
            }));
            Assert.That(notices.All(n => !n.Text.Contains("FIXTURE") && !n.Text.Contains("SECRET")), Is.True);
            Assert.That(notices.Select(n => n.Category).Distinct().Count(), Is.EqualTo(notices.Count));
        }

        [Test]
        public void AlreadyKnownFactsFlagsAndSupportDoNotRepeat()
        {
            var def = Fixture();
            var session = Session(def);
            var effects = new[]
            {
                Effect("addFact", "FIXTURE_F1"),
                Effect("setFlag", "visit_permission", "yes"),
                Effect("setFlag", "daughter_meeting", "yes"),
                Effect("setCommitmentStatus", "FIXTURE_C1", Statuses.Confirmed),
                Effect("setResourceStatus", "FIXTURE_RESOURCE", Statuses.Confirmed)
            };
            Apply(session, effects);
            var before = session.GetSnapshot();
            Apply(session, effects);
            Assert.That(ConversationOutcome.Compute(before, session.GetSnapshot(), def), Is.Empty);
        }

        [Test]
        public void ReturningCommitmentToInitialStatusDoesNotRevealIt()
        {
            var def = Fixture();
            var session = Session(def);
            Apply(session, Effect("setCommitmentStatus", "FIXTURE_C1", Statuses.Conditional));
            var before = session.GetSnapshot();
            Apply(session, Effect("setCommitmentStatus", "FIXTURE_C1", Statuses.Pending));
            Assert.That(ConversationOutcome.Compute(before, session.GetSnapshot(), def), Is.Empty);
        }

        [Test]
        public void ConditionalResourceDoesNotClaimAvailability()
        {
            var def = Fixture();
            var session = Session(def);
            var before = session.GetSnapshot();
            Apply(session, Effect("setResourceStatus", "FIXTURE_RESOURCE", Statuses.Conditional));
            Assert.That(ConversationOutcome.Compute(before, session.GetSnapshot(), def), Is.Empty);
        }

        [Test]
        public void VisitFlagAndActionProduceOnlyOneVisitNotice()
        {
            var def = Fixture();
            var session = Session(def);
            var before = session.GetSnapshot();
            Apply(session, Effect("setFlag", "visit_permission", "yes"));
            var notices = ConversationOutcome.Compute(before, session.GetSnapshot(), def);
            Assert.That(notices.Count(n => n.Category == "visit"), Is.EqualTo(1));
            Assert.That(ConversationOutcome.Compute(session.GetSnapshot(), session.GetSnapshot(), def), Is.Empty);
        }
    }
}
