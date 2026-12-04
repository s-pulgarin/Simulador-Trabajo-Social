using System;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TrabajoSocial.Editor.Art;
using UnityEngine;
using UnityEngine.TestTools;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class HospitalArtK6FixtureTests
    {
        bool previousVerboseDiagnostics;

        [SetUp]
        public void DisableVerboseDiagnosticsFixture()
        {
            previousVerboseDiagnostics = HospitalArtPose.VerboseDiagnostics;
            HospitalArtPose.VerboseDiagnostics = false;
        }

        [TearDown]
        public void RestoreVerboseDiagnosticsFixture()
        {
            HospitalArtPose.VerboseDiagnostics = previousVerboseDiagnostics;
        }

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
                LogAssert.NoUnexpectedReceived();
                var model = root.transform.Find("Npc_" + elena.id).GetChild(0).gameObject;
                var bounds = HospitalArtPose.PosedBounds(model);
                var bedBounds = HospitalArtGeometry.Bounds(visual);
                var mattress = HospitalArtPose.MattressHeight(visual);
                var hips = HospitalArtPose.FindBone(model.transform, "Hips");
                // N3: tolerancia numérica explícita de 0.1 mm; ningún margen estético adicional.
                Assert.That(HospitalArtRules.ElenaPoseTolerance, Is.EqualTo(0.0001f));
                Assert.That(HospitalArtPose.BedPoseViolation(model, bedBounds, mattress), Is.Zero,
                    "Mismo criterio por restricción que el ajuste y su aviso; residual <= 0.1 mm permitido");
                Assert.That(hips.position.y - mattress, Is.InRange(0.0599f, 0.1801f));
                foreach (var support in HospitalArtPose.SupportPoints(model))
                {
                    Assert.That(support.y - mattress, Is.InRange(-0.0101f, 0.0601f), "Apoyo óseo N3");
                }
                foreach (var point in HospitalArtPose.LapPoints(model))
                {
                    Assert.That(point.y - mattress, Is.GreaterThanOrEqualTo(-0.0101f), "Brazo sobre regazo");
                    Assert.That(HospitalArtPose.BedMargin(new Bounds(point, new Vector3(0.08f, 0f, 0.08f)),
                        bedBounds), Is.GreaterThanOrEqualTo(0.0199f));
                }
                var spine = HospitalArtPose.FindBone(model.transform, "Spine");
                var chest = HospitalArtPose.FindBone(model.transform, "Spine1");
                Assert.That(Vector3.Angle(chest.position - spine.position, Vector3.up),
                    Is.InRange(21.99f, 27.51f), "Inclinación desde vertical N3");
                // Cabeza girada hasta 35 grados respecto a +X: postura natural sobre el respaldo.
                Assert.That(HospitalArtRules.ElenaFaceTolerance, Is.EqualTo(35f));
                Assert.That(Vector3.Angle(HospitalArtPose.FaceForward(model), Vector3.right),
                    Is.LessThanOrEqualTo(HospitalArtRules.ElenaFaceTolerance));
                Assert.That(HospitalArtPose.BedMargin(bounds, bedBounds), Is.GreaterThanOrEqualTo(0.0199f));
                foreach (var side in new[] { "Left", "Right" })
                {
                    var thigh = HospitalArtPose.FindBone(model.transform, side + "UpLeg");
                    var knee = HospitalArtPose.FindBone(model.transform, side + "Leg");
                    var foot = HospitalArtPose.FindBone(model.transform, side + "Foot");
                    var toes = HospitalArtPose.FindBone(model.transform, side + "ToeBase");
                    var arm = HospitalArtPose.FindBone(model.transform, side + "Arm");
                    var elbow = HospitalArtPose.FindBone(model.transform, side + "ForeArm");
                    var hand = HospitalArtPose.FindBone(model.transform, side + "Hand");
                    Assert.That(Vector3.Angle(elbow.position - arm.position, hand.position - elbow.position),
                        Is.InRange(69.99f, 100.01f));
                    Assert.That(Vector3.Angle(knee.position - thigh.position, foot.position - knee.position),
                        Is.InRange(4.99f, 10.01f));
                    Assert.That(Vector3.Angle(toes.position - foot.position, Vector3.right), Is.LessThan(12f));
                }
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

        [TestCase(false)]
        [TestCase(true)]
        public void SyntheticSearchKeepsValidSupportsOrWarnsWithoutThrowingFixture(bool impossible)
        {
            var model = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var bed = GameObject.CreatePrimitive(PrimitiveType.Cube);
            model.name = "FIXTURE_ElenaN3";
            bed.name = "FIXTURE_BedN3";
            model.transform.localScale = Vector3.one * 0.2f;
            bed.transform.position = Vector3.down * 0.5f;
            bed.transform.localScale = new Vector3(3f, 1f, 2f);
            try
            {
                void Bone(string name, Vector3 position)
                {
                    var bone = new GameObject("FIXTURE:" + name).transform;
                    bone.SetParent(model.transform, false);
                    bone.position = position;
                }
                Bone("Hips", Vector3.up * 0.1f);
                Bone("Spine", Vector3.up * 0.14f);
                foreach (var side in new[] { "Left", "Right" })
                {
                    foreach (var name in new[] { "Leg", "Foot", "Hand", "ForeArm" })
                    {
                        // Reproduce el falso apoyo a +0.19347 m observado en Unity.
                        // Geometría real del rig: tobillo ~0.10 m y rodilla ~0.04 m sobre la cadera.
                        var height = name == "Hand" || name == "ForeArm" ? 0.23347f :
                            name == "Foot" ? 0.2f : name == "Leg" ? 0.14f : 0.1f;
                        Bone(side + name, Vector3.up * height +
                            (impossible && name == "Hand" ? Vector3.right * 5f : Vector3.zero));
                    }
                }
                if (impossible)
                {
                    LogAssert.Expect(LogType.Warning, new Regex("Mejor aproximación\\. Elena N3:"));
                }
                var evaluations = 0;
                Assert.DoesNotThrow(() => HospitalArtPose.FitReclinedOnBed(model, bed, 0f,
                    Vector3.up * 0.1f, (pelvis, thigh, knee, ankle, trunk, shoulder, elbow) => evaluations++));
                Assert.That(evaluations, Is.GreaterThan(1));
                LogAssert.NoUnexpectedReceived();
                Assert.That(HospitalArtPose.FindBone(model.transform, "Hips").position.y,
                    Is.InRange(0.0599f, 0.1801f));
                if (!impossible)
                {
                    Assert.That(HospitalArtPose.BedPoseViolation(model, HospitalArtGeometry.Bounds(bed), 0f),
                        Is.Zero);
                    Assert.That(HospitalArtPose.LapPoints(model).All(point => point.y > 0.06f), Is.True,
                        "Las manos elevadas sobre regazo no deben forzar el descenso de pelvis");
                    foreach (var point in HospitalArtPose.SupportPoints(model))
                    {
                        Assert.That(point.y, Is.InRange(-0.0101f, 0.0601f));
                    }
                    Assert.That(HospitalArtPose.PosedBounds(model).min.y, Is.LessThan(-0.01f),
                        "FIXTURE: ropa bajo colchón no invalida apoyos óseos correctos");
                }
                else
                {
                    Assert.That(HospitalArtPose.BedPoseViolation(model, HospitalArtGeometry.Bounds(bed), 0f),
                        Is.GreaterThan(0f), "Una mano fuera de cama sigue siendo inválida");
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(model);
                UnityEngine.Object.DestroyImmediate(bed);
            }
        }

        [Test]
        public void ContactAndLapToleranceMatchSearchCriterionFixture()
        {
            var tolerance = HospitalArtRules.ElenaPoseTolerance;
            Assert.That(HospitalArtPose.SupportViolation(0.06f + tolerance * 0.5f),
                Is.LessThanOrEqualTo(tolerance), "Residual de 0.05 mm aceptable");
            Assert.That(HospitalArtPose.SupportViolation(0.06f + tolerance * 2f),
                Is.GreaterThan(tolerance), "No ocultar apoyos flotantes mediante la suma cuadrática");
            Assert.That(HospitalArtPose.SupportViolation(0.19347f), Is.GreaterThan(tolerance));
            Assert.That(HospitalArtPose.LapViolation(0.19347f), Is.Zero);
            Assert.That(HospitalArtPose.LapViolation(-0.011f), Is.GreaterThan(tolerance));
        }

        [Test]
        public void PelvisCorrectionAllowsEighteenCentimetersWithoutFloatingSupportsFixture()
        {
            var supports = new[] { -0.05f, -0.04f, -0.05f, -0.04f };
            Assert.That(HospitalArtPose.TryPelvisHeight(0.95f, supports, 0.1f, 1f, out var height), Is.True);
            Assert.That(height, Is.InRange(0.14f, 0.16f));
            Assert.That(HospitalArtPose.TryPelvisHeight(0.95f, new[] { 0.05f, -0.05f },
                0.1f, 1f, out _), Is.False, "Elevar pelvis no puede dejar un talón flotando");
            Assert.That(HospitalArtPose.TryPelvisHeight(0.8f, supports, 0.1f, 1f, out _), Is.False);
            Assert.That(HospitalArtPose.TryPelvisHeight(1f, new[] { float.PositiveInfinity },
                0.1f, 1f, out _), Is.False, "No aceptar una región sin muestras");
        }

        [TestCase(-0.009f, true)]
        [TestCase(-0.011f, false)]
        public void MattressPenetrationUsesOneCentimeterToleranceFixture(float clearance, bool valid)
        {
            var bed = new Bounds(Vector3.zero, new Vector3(3f, 1f, 2f));
            var body = new Bounds(new Vector3(0f, 1f + clearance + 0.25f, 0f),
                new Vector3(1f, 0.5f, 0.5f));
            if (valid)
            {
                Assert.DoesNotThrow(() => HospitalArtPose.ValidateBedBounds(body, bed, 1f));
            }
            else
            {
                Assert.Throws<InvalidOperationException>(() => HospitalArtPose.ValidateBedBounds(body, bed, 1f));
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
