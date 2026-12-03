using System;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Infrastructure;
using UnityEditor;
using UnityEngine;

namespace TrabajoSocial.Tests
{
    public sealed class JsonCaseRepositoryTests
    {
        private const string FixturePath = "Assets/_Game/Tests/EditMode/Fixtures/fixture_minimal.json";

        [Test]
        public void LoadsFixtureTextAssetWithNestedLists()
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(FixturePath);
            Assert.That(asset, Is.Not.Null, "FIXTURE asset must be imported by Unity.");
            var definition = Load(asset.text);
            Assert.That(definition.id, Is.EqualTo("fixture_case"));
            Assert.That(definition.title, Does.StartWith("FIXTURE"));
            Assert.That(definition.dialogues[0].nodes[0].choices[0].effects[0].targetId, Is.EqualTo("FIXTURE_FACT"));
            Assert.That(definition.rubric.Count, Is.EqualTo(5));
            Assert.That(definition.commitments[0].beneficiaryIds[0], Is.EqualTo("FIXTURE_PERSON"));
        }

        [TestCase("{invalid JSON")]
        [TestCase("[]")]
        [TestCase("null")]
        [TestCase("")]
        [TestCase("{} {}")]
        [TestCase("{\"id\":\"one\",\"id\":\"two\"}")]
        public void InvalidJsonProducesContentDiagnostics(string json)
        {
            var exception = Assert.Throws<CaseContentException>(() => Load(json));
            Assert.That(exception.Diagnostics, Is.Not.Empty);
            Assert.That(exception.Diagnostics.All(d => d.Severity == DiagnosticSeverity.Error), Is.True);
        }

        [Test]
        public void BomAndLeadingWhitespaceAreAccepted()
        {
            var json = JsonUtility.ToJson(FixtureCaseFactory.Create());
            Assert.That(Load(" \r\n\uFEFF  " + json).id, Is.EqualTo("fixture_case"));
        }

        [Test]
        public void JsonUtilityDeserializesOneAnyOfGroupWithThreeItems()
        {
            var json = NestedAnyOfJson();
            var direct = JsonUtility.FromJson<CaseDefinition>(json);
            AssertNestedTree(direct);
            AssertNestedTree(Load(json));
        }

        [Test]
        public void NestedOrIsRejectedWithItemPath()
        {
            var json = NestedAnyOfJson().Replace("\"op\":\"timeAtLeast\",\"valueInt\":0",
                "\"anyOf\":[{\"op\":\"hasFact\",\"targetId\":\"FIXTURE_FACT\"}]");
            var exception = Assert.Throws<CaseContentException>(() => Load(json));
            Assert.That(exception.Diagnostics.Any(d => d.Path.EndsWith(".anyOf[1].anyOf")), Is.True);
        }

        [Test]
        public void OrItemRequiresItsIntegerArgument()
        {
            var json = NestedAnyOfJson().Replace(
                "\"op\":\"timeAtLeast\",\"valueInt\":0", "\"op\":\"timeAtLeast\"");
            var exception = Assert.Throws<CaseContentException>(() => Load(json));
            Assert.That(exception.Diagnostics.Any(d => d.Path.EndsWith(".anyOf[1].valueInt")), Is.True);
        }

        [Test]
        public void NullStringsAndNestedListsAreNormalized()
        {
            var json = JsonUtility.ToJson(FixtureCaseFactory.Create())
                .Replace("\"title\":\"FIXTURE - no es contenido final\"", "\"title\":null")
                .Replace("\"anyOf\":[]", "\"anyOf\":null")
                .Replace("\"effects\":[]", "\"effects\":null")
                .Replace("\"events\":[]", "\"events\":null");
            var definition = Load(json);
            Assert.That(definition.title, Is.EqualTo(string.Empty));
            Assert.That(definition.events, Is.Empty);
            Assert.That(definition.dialogues[0].nodes[0].choices[0].effects, Is.Empty);
        }

        [Test]
        public void OmittedStringsAndListsAreNormalized()
        {
            var json = "{\"id\":\"fixture_case\",\"schemaVersion\":1,\"durationMinutes\":480,\"startLocationId\":\"FIXTURE_ROOM\"," +
                "\"locations\":[{\"id\":\"FIXTURE_ROOM\"}],\"rubric\":[" +
                string.Join(",", new[] { "safety", "care", "autonomy", "analysis", "intervention" }.Select(id =>
                    "{\"dimensionId\":\"" + id + "\",\"rules\":[{\"result\":\"insufficient\"}]}")) + "]}";
            var definition = Load(json);
            Assert.That(definition.title, Is.EqualTo(string.Empty));
            Assert.That(definition.dialogues, Is.Empty);
            Assert.That(definition.rubric[0].rules[0].conditions, Is.Empty);
            Assert.That(definition.rubric[0].rules[0].feedback, Is.EqualTo(string.Empty));
        }

        [TestCase("\"valueInt\":3", "")]
        [TestCase("\"valueInt\":3", "\"valueInt\":\"3\"")]
        [TestCase("\"valueInt\":3", "\"valueInt\":3.5")]
        [TestCase("\"valueInt\":3", "\"valueInt\":true")]
        [TestCase("\"valueInt\":3", "\"valueInt\":null")]
        public void MissingOrWrongIntegerTypeIsRejected(string original, string replacement)
        {
            var definition = FixtureCaseFactory.Create();
            definition.actions[0].conditions.Add(new ConditionDef { op = ConditionOps.TimeAtLeast, valueInt = 3 });
            var json = JsonUtility.ToJson(definition);
            json = replacement == "" ? json.Replace(original + ",", "") : json.Replace(original, replacement);
            var exception = Assert.Throws<CaseContentException>(() => Load(json));
            Assert.That(exception.Diagnostics.Any(d => d.Path.EndsWith(".valueInt", StringComparison.Ordinal)), Is.True);
        }

        [Test]
        public void ExplicitZeroIntegerIsValid()
        {
            var definition = FixtureCaseFactory.Create();
            definition.actions[0].conditions.Add(new ConditionDef { op = ConditionOps.TimeAtLeast, valueInt = 0 });
            Assert.That(Load(JsonUtility.ToJson(definition)).actions[0].conditions[0].valueInt, Is.Zero);
        }

        [Test]
        public void RepositoryRejectsValidatorErrors()
        {
            var definition = FixtureCaseFactory.Create();
            definition.actions[0].locationId = "FIXTURE_MISSING";
            var exception = Assert.Throws<CaseContentException>(() => Load(JsonUtility.ToJson(definition)));
            Assert.That(exception.Diagnostics.Any(d => d.Path == "actions[INV03].locationId"), Is.True);
        }

        [Test]
        public void RepositoryAcceptsWarnings()
        {
            var definition = FixtureCaseFactory.Create();
            definition.actions[0].effects.Add(new EffectDef { op = EffectOps.AddFact, targetId = "FIXTURE_FACT" });
            Assert.That(Load(JsonUtility.ToJson(definition)).id, Is.EqualTo("fixture_case"));
        }

        [Test]
        public void RepositoryRejectsMismatchedCaseId()
        {
            var definition = FixtureCaseFactory.Create();
            definition.id = "fixture_other";
            var exception = Assert.Throws<CaseContentException>(() => Load(JsonUtility.ToJson(definition)));
            Assert.That(exception.Diagnostics.Any(d => d.Path == "id"), Is.True);
        }

        [Test]
        public void EachLoadReturnsIndependentDefinition()
        {
            var repository = Repository(JsonUtility.ToJson(FixtureCaseFactory.Create()));
            var first = repository.Load("fixture_case");
            first.characters[0].initialTrust = 0;
            Assert.That(repository.Load("fixture_case").characters[0].initialTrust, Is.EqualTo(50));
        }

        private static string NestedAnyOfJson()
        {
            var json = JsonUtility.ToJson(FixtureCaseFactory.Create());
            var actionStart = json.IndexOf("\"actions\":", StringComparison.Ordinal);
            var conditionsStart = json.IndexOf("\"conditions\":[]", actionStart, StringComparison.Ordinal);
            const string tree = "\"conditions\":[{\"negate\":true,\"anyOf\":[" +
                "{\"op\":\"hasFact\",\"targetId\":\"FIXTURE_FACT\"}," +
                "{\"op\":\"timeAtLeast\",\"valueInt\":0}," +
                "{\"op\":\"hasFact\",\"targetId\":\"FIXTURE_FACT\"}]}]";
            return json.Substring(0, conditionsStart) + tree + json.Substring(conditionsStart + "\"conditions\":[]".Length);
        }

        private static void AssertNestedTree(CaseDefinition definition)
        {
            var root = definition.actions[0].conditions[0];
            Assert.That(root.negate, Is.True);
            Assert.That(root.anyOf.Count, Is.EqualTo(3));
            var leaf = root.anyOf[0];
            Assert.That(leaf.op, Is.EqualTo(ConditionOps.HasFact));
            Assert.That(leaf.targetId, Is.EqualTo("FIXTURE_FACT"));
        }

        private static CaseDefinition Load(string json) => Repository(json).Load("fixture_case");

        private static JsonCaseRepository Repository(string json) => new JsonCaseRepository(new FixtureTextSource(json), new ContentValidator());

        private sealed class FixtureTextSource : ICaseTextSource
        {
            private readonly string json;
            internal FixtureTextSource(string json) { this.json = json; }
            public string GetJson(string caseId) => json;
        }
    }
}
