using System.IO;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Domain;
using TrabajoSocial.Editor.Art;
using UnityEngine;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class HomeLayoutTests
    {
        static HospitalLayoutData Home()
        {
            return HospitalLayoutLoader.Load(HospitalLayoutLoader.HomeLayoutPath);
        }

        [Test]
        public void RealHomeUsesExistingAssetsAndApprovedDimensionsAndCharacters()
        {
            var layout = Home();
            Assert.That(HospitalLayoutLoader.Validate(layout, File.Exists), Is.Empty);
            Assert.That(layout.ceilingHeight, Is.EqualTo(2.6f).Within(0.001f));
            Assert.That(layout.moduleSize, Is.EqualTo(1f));
            Assert.That(layout.rooms.Select(room => room.id),
                Is.EquivalentTo(new[] { "open_plan", "bedroom", "bath", "exterior" }));
            Assert.That(layout.subzones.Select(zone => zone.id),
                Is.EquivalentTo(new[] { "living", "kitchen_dining", "hall" }));
            Assert.That(layout.elements.Count, Is.InRange(60, 90));
            Assert.That(layout.elements.Where(item => item.type == "character")
                .Select(item => item.characterIndex), Is.EquivalentTo(new[] { 8, 7 }));
            var joaquin = HospitalLayoutLoader.Anchor(layout, "home", "Npc_joaquin");
            Assert.That(joaquin.pose, Is.EqualTo("seated"));
            Assert.That(layout.elements.Single(item => item.id == joaquin.seatId).asset,
                Does.Contain("Seat_Armchair"));
        }

        [Test]
        public void RealCaseAllNineHomeActionsIncludingFiveObservationsHaveLayoutAnchors()
        {
            var definition = JsonUtility.FromJson<CaseDefinition>(File.ReadAllText(
                "Assets/_Game/Content/Case01/case.json").TrimStart('\uFEFF'));
            var layout = Home();
            Assert.That(HospitalLayoutLoader.ValidatePlan(layout, definition, "Home"), Is.Empty);
            var plans = ProvisionalScenePlan.Interactions(definition, "home");
            var actions = definition.actions.Where(action => action.locationId == "home").ToArray();
            Assert.That(actions.Length, Is.EqualTo(9));
            Assert.That(plans.SelectMany(plan => plan.ActionIds),
                Is.EquivalentTo(actions.Select(action => action.id)));
            Assert.That(plans.Where(plan => plan.Kind == ProvisionalInteractionKind.Observation)
                .SelectMany(plan => plan.ActionIds), Is.EquivalentTo(new[]
                { "OBS_FRIDGE", "OBS_KITCHEN", "OBS_CANE", "OBS_BATH", "OBS_BED" }));
            foreach (var plan in plans)
            {
                Assert.That(HospitalLayoutLoader.Anchor(layout, "home", plan.LayoutKey), Is.Not.Null,
                    plan.AnchorName + "/" + plan.LayoutKey);
                Assert.That(layout.routes.Count(route => route.anchorKey == plan.LayoutKey), Is.EqualTo(1));
            }
            Assert.That(plans.Single(plan => plan.LayoutKey == "Npc_neighbor").ActionIds,
                Is.EquivalentTo(new[] { "INV08_HOME", "INT03_HOME" }));
            Assert.That(layout.fallbacks, Is.Empty);
        }

        [Test]
        public void HomeRoutesDoorsAndInteractionBoundsKeepStandingAndWalkingSpace()
        {
            var layout = Home();
            Assert.That(HospitalLayoutClearance.Validate(layout), Is.Empty);
            var entry = layout.elements.Single(item => item.id == "entry");
            Assert.That(entry.openingWidth, Is.GreaterThanOrEqualTo(1.2f));
            var leaf = HospitalLayoutLoader.Anchor(layout, "home", "Door_MOVE_RETURN");
            Assert.That(leaf.room, Is.EqualTo("exterior"));
            Assert.That(leaf.yaw, Is.EqualTo(90f));
            Assert.That(HospitalLayoutClearance.InteractionBounds(leaf).max.x,
                Is.LessThan(entry.x - 0.5f));
            Assert.That(layout.elements.Where(item => item.type == "passage")
                .All(item => string.IsNullOrEmpty(item.anchorKey)), Is.True);
            Assert.That(layout.zones.Single().size.z, Is.GreaterThanOrEqualTo(13f));
        }

        [Test]
        public void BlockedApproachBlockedEntryAndWrongCeilingAreRejectedFixture()
        {
            var layout = Home();
            layout.elements.Add(new HospitalElementData
            {
                id = "FIXTURE_blocker", type = "prop", room = "open_plan", x = 2.5f, z = 2f,
                assetSize = Vector3.one, collider = "box"
            });
            Assert.That(HomeLayoutClearance.Validate(layout).Any(error => error.Contains("FIXTURE_blocker")),
                Is.True);
            layout.elements.Last().z = 0f;
            Assert.That(HomeLayoutClearance.Validate(layout).Any(error => error.Contains("carril entry")),
                Is.True);
            layout.ceilingHeight = 3f;
            Assert.That(HomeLayoutClearance.Validate(layout).Any(error => error.Contains("2.6")), Is.True);
        }

        [Test]
        public void ClosedLivingHallWallExtraPersonAndMissingRouteAreRejectedFixture()
        {
            var layout = Home();
            layout.elements.Add(new HospitalElementData
            {
                id = "FIXTURE_wall", type = "wall", room = "open_plan", x = 4.5f, z = 4f,
                assetSize = new Vector3(9f, 2.6f, 0.12f)
            });
            layout.elements.Add(new HospitalElementData
            {
                id = "FIXTURE_extra_npc", type = "character", room = "exterior", characterIndex = 10
            });
            layout.routes.RemoveAt(0);
            var errors = HomeLayoutClearance.Validate(layout);
            Assert.That(errors.Any(error => error.Contains("sala y hall")), Is.True);
            Assert.That(errors.Any(error => error.Contains("unicamente")), Is.True);
            Assert.That(errors.Any(error => error.Contains("ruta unica")), Is.True);
        }

        [Test]
        public void HomeOptionalSchemaDoesNotChangeHospitalValidation()
        {
            Assert.That(HospitalLayoutLoader.PathForScene("Hospital"), Is.EqualTo(HospitalLayoutLoader.LayoutPath));
            Assert.That(HospitalLayoutLoader.Validate(HospitalLayoutLoader.Load()), Is.Empty);
        }
    }
}
