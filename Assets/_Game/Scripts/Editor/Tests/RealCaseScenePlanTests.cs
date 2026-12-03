using System.IO;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Domain;
using UnityEngine;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class RealCaseScenePlanTests
    {
        CaseDefinition definition;

        [SetUp]
        public void LoadRealCase()
        {
            var path = Path.Combine(UnityEngine.Application.dataPath, "_Game/Content/Case01/case.json");
            definition = JsonUtility.FromJson<CaseDefinition>(File.ReadAllText(path).TrimStart('\uFEFF'));
        }

        [Test]
        public void EveryActionHasExactlyOneInteractionAtItsLocation()
        {
            Assert.That(ProvisionalScenePlan.UnassignedActions(definition), Is.Empty);
            foreach (var action in definition.actions)
            {
                var plans = ProvisionalScenePlan.Interactions(definition, action.locationId);
                Assert.That(plans.Count(item => item.ActionIds.Contains(action.id)), Is.EqualTo(1), action.id);
            }
        }

        [TestCase("hospital_office", "INV09", ProvisionalInteractionKind.Door)]
        [TestCase("home", "MOVE_RETURN", ProvisionalInteractionKind.Door)]
        [TestCase("hospital_office", "INV05_MEET", ProvisionalInteractionKind.Meeting)]
        [TestCase("hospital_office", "INV01", ProvisionalInteractionKind.Document)]
        public void AssignsDedicatedPhysicalTargets(string location, string action, ProvisionalInteractionKind kind)
        {
            var target = ProvisionalScenePlan.Interactions(definition, location)
                .Single(item => item.ActionIds.Contains(action));
            Assert.That(target.Kind, Is.EqualTo(kind));
        }

        [Test]
        public void EachHomeObservationHasItsOwnObject()
        {
            var targets = ProvisionalScenePlan.Interactions(definition, "home")
                .Where(item => item.Kind == ProvisionalInteractionKind.Observation).ToArray();
            Assert.That(targets.Length, Is.EqualTo(5));
            Assert.That(targets.All(item => item.ActionIds.Length == 1), Is.True);
            Assert.That(targets.SelectMany(item => item.ActionIds), Is.EquivalentTo(new[]
            {
                "OBS_FRIDGE", "OBS_KITCHEN", "OBS_CANE", "OBS_BATH", "OBS_BED"
            }));
        }

        [Test]
        public void PhoneContainsAllCallsAndExcludesTheMeeting()
        {
            var phone = ProvisionalScenePlan.Interactions(definition, "hospital_office")
                .Single(item => item.Kind == ProvisionalInteractionKind.Phone);
            Assert.That(phone.ActionIds, Is.EquivalentTo(new[]
            {
                "INV04", "INV05", "INV06", "INV07", "INV08", "INT03", "INT04", "INT05",
                "INT05_HOMECARE", "INT05_TEMP"
            }));
        }

        [TestCase("hospital_room", "INV03", "INT01", "INT02", "INT06")]
        [TestCase("medical_station", "INV02", "INT07", "INT08", null)]
        public void GroupsAllInPersonActions(string location, string first, string second, string third, string fourth)
        {
            var character = ProvisionalScenePlan.Interactions(definition, location)
                .Single(item => item.Kind == ProvisionalInteractionKind.Character);
            Assert.That(character.ActionIds, Is.EquivalentTo(new[] { first, second, third, fourth }
                .Where(item => item != null)));
        }
    }
}
