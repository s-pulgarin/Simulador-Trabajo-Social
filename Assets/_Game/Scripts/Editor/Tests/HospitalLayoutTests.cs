using System.IO;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Domain;
using TrabajoSocial.Editor.Art;
using UnityEngine;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class HospitalLayoutTests
    {
        [Test]
        public void RealLayoutHasValidRoomsPassagesPropsCharactersAndExistingAssets()
        {
            var layout = HospitalLayoutLoader.Load();
            Assert.That(HospitalLayoutLoader.Validate(layout, File.Exists), Is.Empty);
            Assert.That(layout.rooms.Count, Is.EqualTo(5));
            Assert.That(layout.elements.Count(item => item.type == "passage"), Is.EqualTo(4));
            Assert.That(layout.elements.Where(item => item.type == "passage").All(item =>
                string.IsNullOrEmpty(item.asset)), Is.True, "Un vano nunca usa wall_door cerrado.");
            Assert.That(layout.elements.Where(item => item.type == "character")
                .Select(item => item.characterIndex), Is.EqualTo(new[] { 9, 6, 4 }));
        }

        [Test]
        public void RealCaseEveryPlanAnchorHasMatchingLocationOrExplicitFallback()
        {
            var definition = JsonUtility.FromJson<CaseDefinition>(File.ReadAllText(
                "Assets/_Game/Content/Case01/case.json").TrimStart('\uFEFF'));
            var layout = HospitalLayoutLoader.Load();
            Assert.That(HospitalLayoutLoader.ValidatePlan(layout, definition), Is.Empty);
            foreach (var location in definition.locations)
            {
                foreach (var plan in ProvisionalScenePlan.Interactions(definition, location.id))
                {
                    var element = HospitalLayoutLoader.Anchor(layout, location.id, plan.LayoutKey);
                    if (element == null)
                    {
                        Assert.That(HospitalLayoutLoader.IsFallback(layout, location.id, plan.LayoutKey), Is.True,
                            location.id + "/" + plan.AnchorName);
                        continue;
                    }
                    Assert.That(layout.rooms.Single(room => room.locationId == location.id)
                        .Contains(element.x, element.z), Is.True, plan.LayoutKey);
                }
            }
        }

        [Test]
        public void SharedBoundaryIsAllowedButRoomOverlapIsRejectedFixture()
        {
            var layout = Fixture();
            layout.rooms.Add(new HospitalRoomData { id = "FIXTURE_next", x0 = 4, x1 = 8, z0 = 0, z1 = 4 });
            Assert.That(HospitalLayoutLoader.Validate(layout), Is.Empty);
            layout.rooms[1].x0 = 3.9f;
            Assert.That(HospitalLayoutLoader.Validate(layout).Any(error => error.Contains("solapadas")), Is.True);
        }

        [Test]
        public void PassageMustBeOnWallAndModuleCenterFixture()
        {
            var layout = Fixture();
            var passage = new HospitalElementData
            {
                id = "FIXTURE_passage", room = "FIXTURE_room", type = "passage", x = 1, z = 0
            };
            layout.elements.Add(passage);
            Assert.That(HospitalLayoutLoader.Validate(layout), Is.Empty);
            passage.x = 1.2f;
            Assert.That(HospitalLayoutLoader.Validate(layout), Is.Not.Empty);
            passage.x = 1;
            passage.z = 1;
            Assert.That(HospitalLayoutLoader.Validate(layout), Is.Not.Empty);
        }

        [Test]
        public void RejectsBlockedPassageOutOfBoundsMissingAssetAndInvalidCharacterFixture()
        {
            var layout = Fixture();
            layout.elements.Add(new HospitalElementData
            {
                id = "FIXTURE_passage", room = "FIXTURE_room", type = "passage", x = 1, z = 0
            });
            var prop = new HospitalElementData
            {
                id = "FIXTURE_prop", room = "FIXTURE_room", type = "prop", x = 1, z = 0.4f,
                assetSize = Vector3.one, asset = "Assets/_Art/Imported/FIXTURE_missing.prefab"
            };
            layout.elements.Add(prop);
            var errors = HospitalLayoutLoader.Validate(layout, path => false);
            Assert.That(errors.Any(error => error.Contains("bloquea vano")), Is.True);
            Assert.That(errors.Any(error => error.Contains("bounds fuera")), Is.True);
            Assert.That(errors.Any(error => error.Contains("asset no existe")), Is.True);
            prop.type = "character";
            prop.characterIndex = 11;
            Assert.That(HospitalLayoutLoader.Validate(layout).Any(error => error.Contains("characterIndex")), Is.True);
        }

        [Test]
        public void CorridorReservesContinuousOnePointFourMeterLaneFixture()
        {
            var layout = Fixture();
            layout.rooms[0].id = "corridor";
            layout.rooms[0].x1 = 18;
            layout.rooms[0].z1 = 2;
            var prop = new HospitalElementData
            {
                id = "FIXTURE_bench", room = "corridor", type = "prop", x = 5, z = 1,
                assetSize = new Vector3(1.6f, 0.9f, 0.475f)
            };
            layout.elements.Add(prop);
            Assert.That(HospitalLayoutLoader.Validate(layout).Any(error => error.Contains("circulación")), Is.True);
            prop.x = 17;
            Assert.That(HospitalLayoutLoader.Validate(layout), Is.Empty);
        }

        [Test]
        public void MissingAnchorCannotSilentlyBecomeFallbackFixture()
        {
            var definition = new CaseDefinition { id = "FIXTURE_case", startLocationId = "FIXTURE_location" };
            definition.locations.Add(new LocationDef { id = "FIXTURE_location" });
            var layout = Fixture();
            layout.rooms[0].locationId = "FIXTURE_location";
            Assert.That(HospitalLayoutLoader.ValidatePlan(layout, definition), Is.Not.Empty);
            layout.fallbacks.Add(new HospitalFallbackData { locationId = "FIXTURE_location", anchorKey = "*" });
            Assert.That(HospitalLayoutLoader.ValidatePlan(layout, definition), Is.Empty);
        }

        [Test]
        public void BoundsApplyScaleAndFlatDocumentRotationBeforeAnchorYawFixture()
        {
            var item = new HospitalElementData
            {
                id = "FIXTURE_folder", assetSize = new Vector3(2f, 1.68f, 0.06f),
                scale = Vector3.one * 0.16f, rotation = new Vector3(90f, 0f, 0f), yaw = 90f
            };
            Assert.That(item.LocalSize.x, Is.EqualTo(0.32f).Within(0.001f));
            Assert.That(item.LocalSize.y, Is.EqualTo(0.0096f).Within(0.001f));
            Assert.That(item.WorldSize.x, Is.EqualTo(0.2688f).Within(0.001f));
            Assert.That(item.WorldSize.z, Is.EqualTo(0.32f).Within(0.001f));
        }

        [Test]
        public void RealLayoutKeepsAllEntranceLanesSpawnsAndRoutesFree()
        {
            var layout = HospitalLayoutLoader.Load();
            Assert.That(HospitalLayoutClearance.Validate(layout), Is.Empty);
            var meeting = layout.elements.Single(item => item.anchorKey == "Meeting");
            Assert.That(meeting.x, Is.GreaterThanOrEqualTo(10.2f));
            var chairs = layout.elements.Where(item => item.room == "office" &&
                item.asset.EndsWith("/SM_LPI_Seat_Chair_01.prefab")).ToArray();
            Assert.That(chairs.Length, Is.EqualTo(2));
            Assert.That(chairs.All(item => item.x >= 10.2f &&
                Vector3.Distance(item.Position, meeting.Position) < 1f), Is.True);
        }

        [Test]
        public void CharacterInteractionBoxesIgnoreTPoseAndElenaRemainsAboveBed()
        {
            var layout = HospitalLayoutLoader.Load();
            var elena = HospitalLayoutLoader.Anchor(layout, "hospital_room", "Npc_elena");
            var bed = layout.elements.Single(item => item.room == "elena_room" &&
                item.asset.EndsWith("/hospital_bed.fbx"));
            var box = HospitalLayoutClearance.InteractionBounds(elena);
            Assert.That(box.size, Is.EqualTo(new Vector3(1.4f, 1.2f, 1f)));
            Assert.That(Mathf.Abs(box.center.x - bed.x) + box.extents.x,
                Is.LessThanOrEqualTo(bed.WorldSize.x / 2f + 0.001f));
            Assert.That(Mathf.Abs(box.center.z - bed.z) + box.extents.z,
                Is.LessThanOrEqualTo(bed.WorldSize.z / 2f + 0.001f));
            var door = layout.elements.Single(item => item.type == "passage" && item.room == elena.room);
            Assert.That(Vector3.Angle(elena.Rotation * Vector3.forward,
                (door.Position - elena.Position).normalized), Is.LessThan(1f));
            var doctor = HospitalLayoutLoader.Anchor(layout, "medical_station", "Npc_doctor");
            doctor.assetSize = Vector3.one * 100f;
            Assert.That(HospitalLayoutClearance.InteractionBounds(doctor).size,
                Is.EqualTo(new Vector3(1f, 1.8f, 1f)));
        }

        [Test]
        public void OriginalElenaAnchorAndMeetingChairAreRejectedRegressionFixture()
        {
            var layout = HospitalLayoutLoader.Load();
            var elena = HospitalLayoutLoader.Anchor(layout, "hospital_room", "Npc_elena");
            elena.x = 8.3f;
            elena.z = -2f;
            Assert.That(HospitalLayoutClearance.Validate(layout).Any(error =>
                error.Contains(elena.id) && error.Contains("carril")), Is.True);
            var chair = layout.elements.Single(item => item.id == "office_SM_LPI_Seat_Chair_01_59");
            chair.x = 9.55f;
            chair.z = 2.95f;
            chair.yaw = 90f;
            Assert.That(HospitalLayoutClearance.Validate(layout).Any(error =>
                error.Contains(chair.id) && error.Contains("carril")), Is.True);
        }

        [Test]
        public void SpawnRouteAndInteractionMarginAreValidatedFixture()
        {
            var layout = Fixture();
            var room = layout.rooms[0];
            room.locationId = "FIXTURE_location";
            room.spawn = new Vector3(1f, 0f, 3f);
            layout.elements.Add(new HospitalElementData
            {
                id = "FIXTURE_passage", room = room.id, type = "passage", x = 1f, z = 0f
            });
            var prop = new HospitalElementData
            {
                id = "FIXTURE_document", room = room.id, type = "prop", x = 1f, z = 2.5f,
                assetSize = new Vector3(0.2f, 0.1f, 0.2f), y = 0.8f, anchorKey = "FIXTURE_document"
            };
            layout.elements.Add(prop);
            Assert.That(HospitalLayoutClearance.Validate(layout).Any(error =>
                error.Contains("ruta spawn")), Is.True);
            prop.z = 3.3f;
            Assert.That(HospitalLayoutClearance.Validate(layout).Any(error =>
                error.Contains("invade spawn")), Is.True);
            prop.x = 2.04f;
            prop.z = 1f;
            Assert.That(HospitalLayoutClearance.Validate(layout).Any(error =>
                error.Contains("anclaje invade carril")), Is.True);
            prop.x = 2.5f;
            Assert.That(HospitalLayoutClearance.Validate(layout), Is.Empty);
        }

        [Test]
        public void LanesPointIntoRoomsForAllWallDirectionsFixture()
        {
            var room = Fixture().rooms[0];
            var passage = new HospitalElementData { x = 1f, z = 0f };
            Assert.That(HospitalLayoutClearance.Lane(room, passage).center.y, Is.EqualTo(1f));
            passage.z = 4f;
            Assert.That(HospitalLayoutClearance.Lane(room, passage).center.y, Is.EqualTo(3f));
            passage.yaw = 90f;
            passage.x = 0f;
            passage.z = 1f;
            Assert.That(HospitalLayoutClearance.Lane(room, passage).center.x, Is.EqualTo(1f));
            passage.x = 4f;
            Assert.That(HospitalLayoutClearance.Lane(room, passage).center.x, Is.EqualTo(3f));
        }

        static HospitalLayoutData Fixture()
        {
            var result = new HospitalLayoutData();
            result.rooms.Add(new HospitalRoomData { id = "FIXTURE_room", x0 = 0, x1 = 4, z0 = 0, z1 = 4 });
            return result;
        }
    }
}
