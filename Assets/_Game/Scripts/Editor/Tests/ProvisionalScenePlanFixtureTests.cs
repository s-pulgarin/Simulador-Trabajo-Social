using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class ProvisionalScenePlanFixtureTests
    {
        [Test]
        public void BuildIncludesOnlyTheThreePlayableScenesInOrder()
        {
            Assert.That(ProvisionalScenePlan.ScenePaths("FIXTURE/Scenes"), Is.EqualTo(new[]
            {
                "FIXTURE/Scenes/MainMenu.unity",
                "FIXTURE/Scenes/Hospital.unity",
                "FIXTURE/Scenes/Home.unity"
            }));
        }

        [TestCase("FIXTURE_HOME_room", "Home")]
        [TestCase("FIXTURE_ViViEnDa", "Home")]
        [TestCase("FIXTURE_CASA", "Home")]
        [TestCase("FIXTURE_hospital", "Hospital")]
        [TestCase("FIXTURE_office", "Hospital")]
        public void RoutesByLocationId(string locationId, string expected)
        {
            Assert.That(ProvisionalScenePlan.SceneFor(locationId), Is.EqualTo(expected));
        }

        [Test]
        public void GroupsDialoguesByCharacterAndFiltersLocation()
        {
            var definition = Fixture();
            definition.characters.Add(new CharacterDef { id = "FIXTURE_person", name = "FIXTURE Person" });
            definition.dialogues.Add(new DialogueDef { id = "FIXTURE_d1", characterId = "FIXTURE_person" });
            definition.dialogues.Add(new DialogueDef { id = "FIXTURE_d2", characterId = "FIXTURE_person" });
            definition.actions.Add(Action("FIXTURE_a1", "FIXTURE_office", "FIXTURE_d1"));
            definition.actions.Add(Action("FIXTURE_a2", "FIXTURE_office", "FIXTURE_d2"));
            definition.actions.Add(Action("FIXTURE_elsewhere", "FIXTURE_home", "FIXTURE_d1"));
            var result = ProvisionalScenePlan.Interactions(definition, "FIXTURE_office");
            var character = result.Single(item => item.Kind == ProvisionalInteractionKind.Character);
            Assert.That(character.Label, Is.EqualTo("Hablar con FIXTURE Person"));
            Assert.That(character.ActionIds, Is.EqualTo(new[] { "FIXTURE_a1", "FIXTURE_a2" }));
        }

        [Test]
        public void SeparatesTravelFromComputerActions()
        {
            var definition = Fixture();
            var travel = Action("FIXTURE_travel", "FIXTURE_office");
            travel.moveToLocationId = "FIXTURE_home";
            definition.actions.Add(travel);
            definition.actions.Add(Action("FIXTURE_record", "FIXTURE_office"));
            definition.actions.Add(Action("FIXTURE_observe", "FIXTURE_home"));
            var result = ProvisionalScenePlan.Interactions(definition, "FIXTURE_office");
            Assert.That(result.Single(item => item.Kind == ProvisionalInteractionKind.Door).ActionIds,
                Is.EqualTo(new[] { "FIXTURE_travel" }));
            Assert.That(result.Single(item => item.Kind == ProvisionalInteractionKind.Computer).ActionIds,
                Is.EqualTo(new[] { "FIXTURE_record" }));
            Assert.That(result.Any(item => item.Kind == ProvisionalInteractionKind.Phone), Is.False);
        }

        [Test]
        public void EmptyLocationStillOffersComputerForClosing()
        {
            var result = ProvisionalScenePlan.Interactions(Fixture(), "FIXTURE_home");
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].Kind, Is.EqualTo(ProvisionalInteractionKind.Computer));
            Assert.That(result[0].ActionIds, Is.Empty);
        }

        [Test]
        public void AddsPhoneOnlyAtStartWhenThereAreCallsAndNoOtherToolActions()
        {
            var definition = Fixture();
            definition.characters.Add(new CharacterDef { id = "FIXTURE_person" });
            definition.dialogues.Add(new DialogueDef { id = "FIXTURE_call", characterId = "FIXTURE_person" });
            var call = Action("FIXTURE_call_action", "FIXTURE_office", "FIXTURE_call");
            call.title = "FIXTURE LLAMAR";
            definition.actions.Add(call);
            var result = ProvisionalScenePlan.Interactions(definition, "FIXTURE_office");
            Assert.That(result.Single(item => item.Kind == ProvisionalInteractionKind.Phone).ActionIds,
                Is.EqualTo(new[] { "FIXTURE_call_action" }));
            definition.startLocationId = "FIXTURE_home";
            Assert.That(ProvisionalScenePlan.Interactions(definition, "FIXTURE_office")
                .Any(item => item.Kind == ProvisionalInteractionKind.Phone), Is.False);
        }

        [Test]
        public void PlanningIsRepeatableAndDoesNotMutateDefinition()
        {
            var definition = Fixture();
            definition.actions.Add(Action("FIXTURE_a1", "FIXTURE_office"));
            var first = ProvisionalScenePlan.Interactions(definition, "FIXTURE_office");
            var second = ProvisionalScenePlan.Interactions(definition, "FIXTURE_office");
            Assert.That(second.SelectMany(item => item.ActionIds),
                Is.EqualTo(first.SelectMany(item => item.ActionIds)));
            Assert.That(definition.actions.Count, Is.EqualTo(1));
        }

        static CaseDefinition Fixture()
        {
            var definition = new CaseDefinition { id = "FIXTURE_scene_plan", startLocationId = "FIXTURE_office" };
            definition.locations.Add(new LocationDef { id = "FIXTURE_office" });
            definition.locations.Add(new LocationDef { id = "FIXTURE_home" });
            return definition;
        }

        static ActionDef Action(string id, string locationId, string dialogueId = "")
        {
            return new ActionDef { id = id, locationId = locationId, dialogueId = dialogueId };
        }
    }
}
