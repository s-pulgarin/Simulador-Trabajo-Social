using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Tests
{
    public sealed class ContentValidatorTests
    {
        private ContentValidator validator;
        private CaseDefinition definition;

        [SetUp]
        public void SetUp()
        {
            validator = new ContentValidator();
            definition = FixtureCaseFactory.Create();
        }

        [Test] public void ValidFixtureHasNoDiagnostics() => Assert.That(validator.Validate(definition), Is.Empty);

        [Test]
        public void DuplicateIdHasCatalogPath()
        {
            definition.facts.Add(new FactDef { id = "FIXTURE_FACT", kind = FactKinds.Record });
            ErrorAt("facts[FIXTURE_FACT].id");
        }

        [Test]
        public void IdComparisonIsCaseSensitive()
        {
            definition.locations.Add(new LocationDef { id = "fixture_room" });
            Assert.That(validator.Validate(definition), Is.Empty);
            definition.startLocationId = "Fixture_Room";
            ErrorAt("startLocationId");
        }

        [Test]
        public void MissingActionLocationIsRejected()
        {
            definition.actions[0].locationId = "FIXTURE_MISSING";
            ErrorAt("actions[INV03].locationId");
        }

        [Test]
        public void UnknownOperationIsRejected()
        {
            definition.actions[0].conditions.Add(new ConditionDef { op = "FIXTURE_UNKNOWN" });
            ErrorAt("actions[INV03].conditions[0].op");
        }

        [Test]
        public void MissingEffectTargetIsRejected()
        {
            definition.actions[0].effects.Add(new EffectDef { op = EffectOps.AddFact, targetId = "FIXTURE_MISSING" });
            ErrorAt("actions[INV03].effects[0].targetId");
        }

        [Test]
        public void NodeWithoutChoicesIsRejected()
        {
            definition.dialogues[0].nodes[0].choices.Clear();
            ErrorAt("dialogues[FIXTURE_DIALOGUE].nodes[FIXTURE_ROOT].choices");
        }

        [Test]
        public void InvalidNextNodeIsRejected()
        {
            var choice = Exit;
            choice.endDialogue = false;
            choice.nextNodeId = "FIXTURE_MISSING";
            ErrorAt("dialogues[FIXTURE_DIALOGUE].nodes[FIXTURE_ROOT].choices[0].nextNodeId");
        }

        [TestCase(false, "")]
        [TestCase(true, "FIXTURE_ROOT")]
        public void ChoiceRequiresExactlyOneDestination(bool end, string next)
        {
            Exit.endDialogue = end;
            Exit.nextNodeId = next;
            ErrorAt("dialogues[FIXTURE_DIALOGUE].nodes[FIXTURE_ROOT].choices[0].nextNodeId");
        }

        [Test]
        public void ConditionalExitIsRejected()
        {
            Exit.conditions.Add(new ConditionDef { op = ConditionOps.HasFact, targetId = "FIXTURE_FACT" });
            ErrorAt("dialogues[FIXTURE_DIALOGUE].entryNodeId");
        }

        [Test]
        public void ExitBehindConditionalTransitionIsRejected()
        {
            var next = new NodeDef { id = "FIXTURE_NEXT" };
            next.choices.Add(new ChoiceDef { id = "FIXTURE_FINAL_EXIT", endDialogue = true });
            definition.dialogues[0].nodes.Add(next);
            Exit.endDialogue = false;
            Exit.nextNodeId = next.id;
            Exit.conditions.Add(new ConditionDef { op = ConditionOps.HasFact, targetId = "FIXTURE_FACT" });
            ErrorAt("dialogues[FIXTURE_DIALOGUE].entryNodeId");
        }

        [Test]
        public void CycleWithReachableUnconditionalExitIsAllowed()
        {
            var root = definition.dialogues[0].nodes[0];
            root.choices.Insert(0, new ChoiceDef { id = "FIXTURE_LOOP", nextNodeId = root.id });
            Assert.That(validator.Validate(definition), Is.Empty);
        }

        [Test]
        public void UnreachableExitDoesNotMakeClosedCycleValid()
        {
            Exit.endDialogue = false;
            Exit.nextNodeId = "FIXTURE_ROOT";
            var unreachable = new NodeDef { id = "FIXTURE_UNREACHABLE" };
            unreachable.choices.Add(new ChoiceDef { id = "FIXTURE_UNREACHABLE_EXIT", endDialogue = true });
            definition.dialogues[0].nodes.Add(unreachable);
            ErrorAt("dialogues[FIXTURE_DIALOGUE].entryNodeId");
        }

        [Test]
        public void MissingFinalFallbackIsRejected()
        {
            definition.rubric[0].rules[0].conditions.Add(new ConditionDef { op = ConditionOps.HasFact, targetId = "FIXTURE_FACT" });
            ErrorAt("rubric[safety].rules");
        }

        [Test]
        public void AllFiveDimensionsAreRequired()
        {
            definition.rubric.RemoveAt(0);
            ErrorAt("rubric");
        }

        [Test]
        public void DialogueAndEffectsAreAllowedWithWarning()
        {
            definition.actions[0].effects.Add(new EffectDef { op = EffectOps.ChangeTrust, targetId = "FIXTURE_PERSON", valueInt = -5 });
            var diagnostics = validator.Validate(definition);
            Assert.That(diagnostics.Count, Is.EqualTo(1));
            Assert.That(diagnostics[0].Severity, Is.EqualTo(DiagnosticSeverity.Warning));
        }

        [Test]
        public void NestedOrValidatesEveryChildAndRejectsMixedOp()
        {
            var group = new ConditionDef();
            group.anyOf.Add(new AnyOfItemDef { op = ConditionOps.HasFact, targetId = "FIXTURE_MISSING" });
            definition.actions[0].conditions.Add(group);
            ErrorAt("actions[INV03].conditions[0].anyOf[0].targetId");
            group.op = ConditionOps.HasFact;
            ErrorAt("actions[INV03].conditions[0].op");
        }

        [TestCase(ConditionOps.CommitmentStatus, "FIXTURE_COMMITMENT")]
        [TestCase(ConditionOps.ResourceStatus, "FIXTURE_RESOURCE")]
        public void InvalidStatusValueIsRejected(string op, string target)
        {
            definition.actions[0].conditions.Add(new ConditionDef { op = op, targetId = target, valueString = "FIXTURE_INVALID" });
            ErrorAt("actions[INV03].conditions[0].valueString");
        }

        [TestCase("FIXTURE_FACT")]
        [TestCase("FIXTURE_RISK")]
        [TestCase("FIXTURE_COMMITMENT")]
        [TestCase("FIXTURE_RESOURCE")]
        public void ReportContainsAcceptsEachDefinedCatalog(string target)
        {
            definition.actions[0].conditions.Add(new ConditionDef { op = ConditionOps.ReportContains, targetId = target });
            Assert.That(validator.Validate(definition), Is.Empty);
        }

        [Test]
        public void RecommendationMustExist()
        {
            definition.actions[0].conditions.Add(new ConditionDef { op = ConditionOps.RecommendationEquals, valueString = "FIXTURE_MISSING" });
            ErrorAt("actions[INV03].conditions[0].valueString");
        }

        [TestCase(FactKinds.Testimony, "")]
        [TestCase(FactKinds.Observation, "record")]
        public void NonRecordFactsRequireCharacterSource(string kind, string source)
        {
            definition.facts[0].kind = kind;
            definition.facts[0].sourceId = source;
            ErrorAt("facts[FIXTURE_FACT].sourceId");
        }

        [TestCase("")]
        [TestCase("record")]
        [TestCase("FIXTURE_PERSON")]
        public void RecordFactsAllowSupportedSources(string source)
        {
            definition.facts[0].kind = FactKinds.Record;
            definition.facts[0].sourceId = source;
            Assert.That(validator.Validate(definition), Is.Empty);
        }

        [Test]
        public void BoundaryValuesAndReferencesHaveDiagnostics()
        {
            definition.schemaVersion = 2;
            definition.characters[0].initialTrust = 101;
            definition.actions[0].costMinutes = -1;
            definition.actions[0].moveToLocationId = "FIXTURE_MISSING";
            definition.events.Add(new EventDef { id = "FIXTURE_EVENT", atElapsedMinute = -1 });
            definition.commitments[0].initialStatus = "FIXTURE_INVALID";
            definition.resources[0].initialStatus = "FIXTURE_INVALID";
            ErrorAt("schemaVersion");
            ErrorAt("characters[FIXTURE_PERSON].initialTrust");
            ErrorAt("actions[INV03].costMinutes");
            ErrorAt("actions[INV03].moveToLocationId");
            ErrorAt("events[FIXTURE_EVENT].atElapsedMinute");
            ErrorAt("commitments[FIXTURE_COMMITMENT].initialStatus");
            ErrorAt("resources[FIXTURE_RESOURCE].initialStatus");
        }

        [Test]
        public void NullDefinitionProducesDiagnostic() => Assert.That(validator.Validate(null)[0].Path, Is.EqualTo("$"));

        private ChoiceDef Exit => definition.dialogues[0].nodes[0].choices[0];

        private void ErrorAt(string path) => Assert.That(validator.Validate(definition).Any(d =>
            d.Severity == DiagnosticSeverity.Error && d.Path == path), Is.True, "Expected error at " + path);
    }
}
