using System;
using System.Collections.Generic;
using NUnit.Framework;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Tests
{
    public sealed class ConditionEvaluatorTests
    {
        [Test]
        public void EveryRegisteredConditionUsesTheReadModelAndSupportsComposition()
        {
            var definition = FixtureCaseFactory.Create();
            var state = new CaseState(definition);
            state.Facts.Add("FIXTURE_FACT", new FactRecord(definition.facts[0], 0));
            state.PlayerFindings.Add("FIXTURE_RISK");
            state.CompletedActions.Add("INV03", 1);
            state.Preferences.Add("FIXTURE_PREFERENCE", "yes");
            state.Flags.Add("FIXTURE_FLAG", "yes");
            state.ElapsedMinutes = 10;
            var evaluator = new ConditionEvaluator();
            var conditions = new List<ConditionDef>
            {
                new ConditionDef { op = ConditionOps.HasFact, targetId = "FIXTURE_FACT" },
                new ConditionDef { op = ConditionOps.HasFinding, targetId = "FIXTURE_RISK" },
                new ConditionDef { op = ConditionOps.TrustAtLeast, targetId = "FIXTURE_PERSON", valueInt = 50 },
                new ConditionDef { op = ConditionOps.ActionDone, targetId = "INV03" },
                new ConditionDef { op = ConditionOps.CommitmentStatus, targetId = "FIXTURE_COMMITMENT", valueString = Statuses.Pending },
                new ConditionDef { op = ConditionOps.ResourceStatus, targetId = "FIXTURE_RESOURCE", valueString = Statuses.Conditional },
                new ConditionDef { op = ConditionOps.PreferenceEquals, targetId = "FIXTURE_PREFERENCE", valueString = "yes" },
                new ConditionDef { op = ConditionOps.FlagEquals, targetId = "FIXTURE_FLAG", valueString = "yes" },
                new ConditionDef { op = ConditionOps.TimeAtLeast, valueInt = 10 }
            };
            var snapshot = new CaseSnapshot(state, definition);
            Assert.That(evaluator.AreAllMet(conditions, snapshot), Is.True);
            Assert.That(evaluator.AreAllMet(new List<ConditionDef>(), snapshot), Is.True);
            var missing = new ConditionDef { op = ConditionOps.HasFact, targetId = "FIXTURE_MISSING" };
            var group = new ConditionDef
            {
                anyOf = new List<AnyOfItemDef>
                {
                    new AnyOfItemDef { op = missing.op, targetId = missing.targetId },
                    new AnyOfItemDef { op = conditions[0].op, targetId = conditions[0].targetId }
                }
            };
            Assert.That(evaluator.IsMet(group, snapshot), Is.True);
            group.negate = true;
            Assert.That(evaluator.IsMet(group, snapshot), Is.False);
            conditions.Add(missing);
            Assert.That(evaluator.AreAllMet(conditions, snapshot), Is.False);
            Assert.Throws<InvalidOperationException>(() => evaluator.IsMet(new ConditionDef { op = "FIXTURE_UNKNOWN" }, snapshot));
        }

        [Test]
        public void ReportConditionsReadAllFiveSelectionsAndRecommendation()
        {
            var definition = FixtureCaseFactory.Create();
            var state = new CaseState(definition);
            var evaluator = new ConditionEvaluator();
            var reportCondition = new ConditionDef { op = ConditionOps.ReportContains, targetId = "FIXTURE_FACT" };
            var recommendation = new ConditionDef { op = ConditionOps.RecommendationEquals, valueString = "FIXTURE_RECOMMENDATION" };
            Assert.That(evaluator.IsMet(reportCondition, new CaseSnapshot(state, definition)), Is.False);
            Assert.That(evaluator.IsMet(recommendation, new CaseSnapshot(state, definition)), Is.False);
            state.FinalReport = new FinalReport(new[] { "FIXTURE_FACT" }, new[] { "FIXTURE_RISK" }, new ReportRelation[0], new string[0],
                "FIXTURE_RECOMMENDATION", new[] { "FIXTURE_COMMITMENT" }, new[] { "FIXTURE_RESOURCE" }, new[] { "FIXTURE_FOLLOWUP" });
            var snapshot = new CaseSnapshot(state, definition);
            foreach (var id in new[] { "FIXTURE_FACT", "FIXTURE_RISK", "FIXTURE_COMMITMENT", "FIXTURE_RESOURCE", "FIXTURE_FOLLOWUP" })
            {
                reportCondition.targetId = id;
                Assert.That(evaluator.IsMet(reportCondition, snapshot), Is.True, id);
            }
            Assert.That(evaluator.IsMet(recommendation, snapshot), Is.True);
        }

        [Test]
        public void CloneCopiesNestedDialogueProgressAndClockUsesOpenClosedInterval()
        {
            var definition = FixtureCaseFactory.Create();
            var state = new CaseState(definition);
            state.DialogueProgress.Add("FIXTURE_DIALOGUE", new HashSet<string> { "FIXTURE_ROOT" });
            var copy = state.Clone();
            copy.DialogueProgress["FIXTURE_DIALOGUE"].Add("FIXTURE_OTHER");
            Assert.That(state.DialogueProgress["FIXTURE_DIALOGUE"].Count, Is.EqualTo(1));
            var clock = new CaseClock();
            var events = new[] { new EventDef { id = "FIXTURE_A", atElapsedMinute = 10 }, new EventDef { id = "FIXTURE_B", atElapsedMinute = 20 } };
            Assert.That(clock.EventsCrossed(events, 10, 20, new string[0]).Count, Is.EqualTo(1));
            Assert.That(clock.EventsCrossed(events, 0, 20, new[] { "FIXTURE_A", "FIXTURE_B" }), Is.Empty);
            Assert.That(CaseClock.MinuteOfDay(1430, 30), Is.EqualTo(20));
            Assert.That(CaseClock.Remaining(10, 20), Is.Zero);
        }
    }
}
