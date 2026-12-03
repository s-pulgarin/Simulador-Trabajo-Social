using System;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Editor.Art;
using UnityEngine;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class HospitalArtK6FixtureTests
    {
        [Test]
        public void ReceptionistPrefabFaceAndLayoutYawPointToEntrance()
        {
            var layout = HospitalLayoutLoader.Load();
            var item = layout.elements.Single(element => element.characterIndex == 4);
            var parent = new GameObject("FIXTURE_Receptionist");
            try
            {
                var model = HospitalArtGeometry.Instantiate(HospitalArtRules.CharacterPath(4),
                    parent.transform, "FIXTURE_Character04", item.Position, item.Rotation, item.scale);
                var target = new Vector3(3f - item.x, 0f, 2f - item.z);
                Assert.That(Vector3.Angle(HospitalArtPose.FaceForward(model), target), Is.LessThan(15f));
                Assert.That(Vector3.Angle(item.Rotation * Vector3.forward, target), Is.LessThan(0.01f));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void AddedDecorationsRemainInsideRoomsAndOutsideLanes()
        {
            var layout = HospitalLayoutLoader.Load();
            Assert.That(HospitalLayoutClearance.Validate(layout), Is.Empty);
            foreach (var item in layout.elements.Where(element => element.id.Contains("_k6_")))
            {
                var room = layout.rooms.Single(candidate => candidate.id == item.room);
                var size = item.type == "sign" ? item.Rotation *
                    Vector3.Scale(new Vector3(2.5f, 0.34f, 0.04f), item.scale) : item.WorldSize;
                Assert.That(room.Contains(item.x - Mathf.Abs(size.x) / 2f,
                    item.z - Mathf.Abs(size.z) / 2f), Is.True, item.id);
                Assert.That(room.Contains(item.x + Mathf.Abs(size.x) / 2f,
                    item.z + Mathf.Abs(size.z) / 2f), Is.True, item.id);
                Assert.That(item.collider, Is.EqualTo("none"), item.id);
                Assert.That(item.anchorKey, Is.Empty, item.id);
            }
        }

        [Test]
        public void DoctorHasRequiredFurnitureClearanceAndOriginalPositionIsRejected()
        {
            var layout = HospitalLayoutLoader.Load();
            var doctor = layout.elements.Single(item => item.anchorKey == "Npc_doctor");
            Assert.That(doctor.characterIndex, Is.EqualTo(6));
            Assert.That(HospitalLayoutClearance.ValidateDoctorSpace(layout), Is.Empty);
            foreach (var prop in layout.elements.Where(item => item.type == "prop" &&
                item.room == doctor.room && item.WorldSize.y > 0.3f))
            {
                TestContext.WriteLine(prop.id + ": " + HospitalLayoutClearance.PropDistance(doctor, prop));
            }
            doctor.x = 15.65f;
            doctor.z = 4.6f;
            Assert.That(HospitalLayoutClearance.ValidateDoctorSpace(layout), Is.Not.Empty);
        }

        [Test]
        public void RealElenaPoseFitsBedIncludingFeetAndKeepsInteractionLaneFree()
        {
            var layout = HospitalLayoutLoader.Load();
            var root = new GameObject("FIXTURE_ElenaBed");
            try
            {
                var props = HospitalArtGeometry.Group("FIXTURE_Props", root.transform);
                var bed = layout.elements.Single(item => item.asset.EndsWith("/hospital_bed.fbx"));
                var anchor = HospitalArtGeometry.Group("Prop_" + bed.id, props);
                var visual = HospitalArtGeometry.Instantiate(bed.asset, anchor, "Visual",
                    bed.Position, bed.Rotation, bed.scale);
                var elena = layout.elements.Single(item => item.anchorKey == "Npc_elena");
                HospitalArtCharacters.Build(elena, layout, root.transform, props);
                var model = root.transform.Find("Npc_" + elena.id).GetChild(0).gameObject;
                var bounds = HospitalArtPose.PosedBounds(model);
                var bedBounds = HospitalArtGeometry.Bounds(visual);
                var mattress = HospitalArtPose.MattressHeight(visual);
                Assert.DoesNotThrow(() => HospitalArtPose.ValidateBedBounds(bounds, bedBounds, mattress));
                TestContext.WriteLine("Elena: margen=" + HospitalArtPose.BedMargin(bounds, bedBounds) +
                    "; pies/cuerpo sobre colchón=" + (bounds.min.y - mattress));
                var actual = model.transform.parent.position;
                elena.x = actual.x;
                elena.z = actual.z;
                Assert.That(HospitalLayoutClearance.Validate(layout), Is.Empty);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void BedValidationRejectsSideFootAndBelowMattressFixture()
        {
            var bed = new Bounds(new Vector3(0f, 0.5f, 0f), new Vector3(2f, 1f, 1f));
            var body = new Bounds(new Vector3(0f, 1f, 0f), new Vector3(1.5f, 0.5f, 0.5f));
            Assert.DoesNotThrow(() => HospitalArtPose.ValidateBedBounds(body, bed, 0.7f));
            foreach (var offset in new[] { Vector3.right, Vector3.forward, Vector3.down })
            {
                var invalid = body;
                invalid.center += offset;
                Assert.Throws<InvalidOperationException>(() =>
                    HospitalArtPose.ValidateBedBounds(invalid, bed, 0.7f));
            }
        }
    }
}
