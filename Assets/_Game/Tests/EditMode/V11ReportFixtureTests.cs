using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Infrastructure;
using UnityEngine;

namespace TrabajoSocial.Tests
{
    public sealed class V11ReportFixtureTests
    {
        private const string Fact = "FIXTURE_FACT";
        private const string Risk = "FIXTURE_RISK";

        private static ConditionDef Relates(string a = Fact, string b = Risk)
        {
            return new ConditionDef { op = ConditionOps.ReportRelates, targetId = a, valueString = b };
        }

        private static ConditionDef Priority(string id, int rank, bool negate = false)
        {
            return new ConditionDef
            {
                op = ConditionOps.ReportPriorityAtMost, targetId = id, valueInt = rank, negate = negate
            };
        }

        private static CaseSnapshot Snapshot(bool report, string[] priorities = null)
        {
            var definition = FixtureCaseFactory.Create();
            var state = new CaseState(definition);
            if (report)
            {
                state.FinalReport = new FinalReport(new[] { Fact }, new[] { Risk },
                    new[] { new ReportRelation(Fact, Risk) }, priorities ?? Array.Empty<string>(), "",
                    Array.Empty<string>(), Array.Empty<string>(), Array.Empty<string>());
            }
            return new CaseSnapshot(state, definition);
        }

        [Test]
        public void FIXTURE_BothOperationsAreFalseBeforeFinalReport()
        {
            var evaluator = new ConditionEvaluator();
            Assert.That(evaluator.IsMet(Relates(), Snapshot(false)), Is.False);
            Assert.That(evaluator.IsMet(Priority(Risk, 1), Snapshot(false)), Is.False);
        }

        [TestCase(Fact, Risk, true)]
        [TestCase(Risk, Fact, true)]
        [TestCase("FIXTURE_OTHER", Risk, false)]
        public void FIXTURE_RelationMatchesEitherDirection(string a, string b, bool expected)
        {
            Assert.That(new ConditionEvaluator().IsMet(Relates(a, b), Snapshot(true)), Is.EqualTo(expected));
        }

        [TestCase(Risk, 1, true)]
        [TestCase("FIXTURE_THIRD", 2, false)]
        [TestCase("FIXTURE_THIRD", 3, true)]
        [TestCase("FIXTURE_ABSENT", 5, false)]
        public void FIXTURE_PriorityUsesOneBasedPosition(string id, int rank, bool expected)
        {
            var snapshot = Snapshot(true, new[] { Risk, "FIXTURE_SECOND", "FIXTURE_THIRD" });
            Assert.That(new ConditionEvaluator().IsMet(Priority(id, rank), snapshot), Is.EqualTo(expected));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void FIXTURE_NegationIncludesEmptyPriorities(bool empty)
        {
            var priorities = empty ? Array.Empty<string>() : new[] { Risk, "FIXTURE_OTHER" };
            Assert.That(new ConditionEvaluator().IsMet(
                Priority("FIXTURE_OTHER", 1, true), Snapshot(true, priorities)), Is.True);
        }

        [Test]
        public void FIXTURE_AnyOfSupportsBothHandlersAndNegation()
        {
            var condition = new ConditionDef
            {
                anyOf = new List<AnyOfItemDef>
                {
                    new AnyOfItemDef { op = ConditionOps.ReportRelates, targetId = Fact, valueString = Risk },
                    new AnyOfItemDef
                    {
                        op = ConditionOps.ReportPriorityAtMost, targetId = Risk, valueInt = 1, negate = true
                    }
                }
            };
            var evaluator = new ConditionEvaluator();
            Assert.That(evaluator.IsMet(condition, Snapshot(true)), Is.True);
            condition.negate = true;
            Assert.That(evaluator.IsMet(condition, Snapshot(true)), Is.False);
            var relates = Relates();
            relates.negate = true;
            Assert.That(evaluator.IsMet(relates, Snapshot(true)), Is.False);
        }

        [TestCase("reportRelates", "FIXTURE_MISSING", Risk, 0, "targetId")]
        [TestCase("reportRelates", "FIXTURE_COMMITMENT", Risk, 0, "targetId")]
        [TestCase("reportRelates", Fact, "", 0, "valueString")]
        [TestCase("reportRelates", Fact, "FIXTURE_MISSING", 0, "valueString")]
        [TestCase("reportRelates", Fact, "FIXTURE_RESOURCE", 0, "valueString")]
        [TestCase("reportRelates", Fact, Fact, 0, "valueString")]
        [TestCase("reportPriorityAtMost", "FIXTURE_MISSING", "", 1, "targetId")]
        [TestCase("reportPriorityAtMost", Fact, "", 0, "valueInt")]
        [TestCase("reportPriorityAtMost", Risk, "", -1, "valueInt")]
        public void FIXTURE_InvalidArgumentsHavePathsAtEitherLevel(
            string op, string target, string value, int number, string field)
        {
            foreach (var grouped in new[] { false, true })
            {
                var definition = FixtureCaseFactory.Create();
                var condition = new ConditionDef
                {
                    op = op, targetId = target, valueString = value, valueInt = number
                };
                if (grouped)
                {
                    condition = new ConditionDef
                    {
                        anyOf = new List<AnyOfItemDef>
                        {
                            new AnyOfItemDef
                            {
                                op = op, targetId = target, valueString = value, valueInt = number
                            }
                        }
                    };
                }
                definition.actions[0].conditions.Add(condition);
                var path = "actions[INV03].conditions[0]" + (grouped ? ".anyOf[0]." : ".") + field;
                Assert.That(new ContentValidator().Validate(definition).Any(d =>
                    d.Severity == DiagnosticSeverity.Error && d.Path == path), Is.True, path);
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void FIXTURE_RepositoryRequiresExplicitPriorityInteger(bool grouped)
        {
            var definition = FixtureCaseFactory.Create();
            var condition = Priority(Risk, 1);
            if (grouped)
            {
                condition = new ConditionDef
                {
                    anyOf = new List<AnyOfItemDef>
                    {
                        new AnyOfItemDef { op = ConditionOps.ReportPriorityAtMost, targetId = Risk, valueInt = 1 }
                    }
                };
            }
            definition.actions[0].conditions.Add(condition);
            var json = JsonUtility.ToJson(definition).Replace("\"valueInt\":1,", "");
            var exception = Assert.Throws<CaseContentException>(() => Load(json));
            var path = "actions[0].conditions[0]" + (grouped ? ".anyOf[0]." : ".") + "valueInt";
            Assert.That(exception.Diagnostics.Any(d => d.Path == path), Is.True);
        }

        [Test]
        public void FIXTURE_RepositoryAcceptsBothOperationsInsideAnyOfAndLegacySchemaOne()
        {
            var definition = FixtureCaseFactory.Create();
            Assert.That(new ContentValidator().Validate(Load(JsonUtility.ToJson(definition))), Is.Empty);
            definition.actions[0].conditions.Add(new ConditionDef
            {
                anyOf = new List<AnyOfItemDef>
                {
                    new AnyOfItemDef { op = ConditionOps.ReportRelates, targetId = Fact, valueString = Risk },
                    new AnyOfItemDef { op = ConditionOps.ReportPriorityAtMost, targetId = Risk, valueInt = 2 }
                }
            });
            var loaded = Load(JsonUtility.ToJson(definition));
            Assert.That(loaded.schemaVersion, Is.EqualTo(1));
            Assert.That(new ContentValidator().Validate(loaded), Is.Empty);
        }

        [TestCase(false, Results.Partial)]
        [TestCase(true, Results.Satisfactory)]
        public void FIXTURE_RubricChangesOnlyWhenRelationIsSubmitted(bool relation, string expected)
        {
            var definition = FixtureCaseFactory.Create();
            definition.actions[0].dialogueId = "";
            definition.actions[0].effects.Add(new EffectDef { op = EffectOps.AddFact, targetId = Fact });
            definition.rubric[0].rules[0].result = Results.Partial;
            definition.rubric[0].rules.Insert(0, new RuleDef
            {
                result = Results.Satisfactory, feedback = "FIXTURE relation", conditions = { Relates() }
            });
            var evaluator = new ConditionEvaluator();
            var session = new CaseSession(definition, evaluator, new EffectApplier(evaluator), new CaseClock());
            Assert.That(session.Execute(new PerformActionCommand("INV03")).Success, Is.True);
            Assert.That(session.Execute(new SetFactSelectedCommand(Fact, true)).Success, Is.True);
            Assert.That(session.Execute(new SetRiskIdentifiedCommand(Risk, true)).Success, Is.True);
            if (relation)
                Assert.That(session.Execute(new SetRelationCommand(Fact, Risk, true)).Success, Is.True);
            Assert.That(evaluator.IsMet(Relates(), session.GetSnapshot()), Is.False);
            Assert.That(session.Execute(new SubmitReportCommand()).Success, Is.True);
            var result = new EvaluationService(evaluator).Evaluate(session.GetSnapshot(), definition);
            Assert.That(result.Dimensions[0].Result, Is.EqualTo(expected));
        }

        private static CaseDefinition Load(string json)
        {
            return new JsonCaseRepository(new FixtureSource(json), new ContentValidator()).Load("fixture_case");
        }

        private sealed class FixtureSource : ICaseTextSource
        {
            private readonly string json;

            public FixtureSource(string json)
            {
                this.json = json;
            }

            public string GetJson(string caseId) => json;
        }
    }
}
