using NUnit.Framework;
using TrabajoSocial.Editor.Art;
using UnityEngine;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class HospitalArtK3FixtureTests
    {
        [Test]
        public void DoctorRecolorsJacketAndPreservesTypicalSkinFixture()
        {
            var skin = new Color32(0xD9, 0x93, 0x5A, 255);
            var jacket = new Color32(0x9E, 0x2B, 0x25, 255);
            Assert.That(HospitalArtMaterials.RecolorDoctorPixel(skin), Is.EqualTo((Color)skin));
            var white = HospitalArtMaterials.RecolorDoctorPixel(jacket);
            Assert.That(white, Is.Not.EqualTo((Color)jacket));
            Color.RGBToHSV(white, out _, out var saturation, out var value);
            Assert.That(saturation, Is.LessThan(0.1f));
            Assert.That(value, Is.GreaterThan(((Color)jacket).maxColorComponent));
        }

        [Test]
        public void DoctorPreservesDarkHairGlassesPantsAndAlphaFixture()
        {
            foreach (var pixel in new[] { Color.black, new Color(0.1f, 0.04f, 0.02f),
                new Color(0.12f, 0.15f, 0.2f), new Color(0.7f, 0.65f, 0.5f) })
            {
                Assert.That(HospitalArtMaterials.RecolorDoctorPixel(pixel), Is.EqualTo(pixel));
            }
            var red = new Color(0.6f, 0.1f, 0.15f, 0.4f);
            Assert.That(HospitalArtMaterials.RecolorDoctorPixel(red).a, Is.EqualTo(0.4f));
            var blue = new Color(0.5f, 0.7f, 0.9f);
            var green = HospitalArtMaterials.RecolorDoctorPixel(blue);
            Assert.That(green.g, Is.GreaterThan(green.b));
        }

        [Test]
        public void BoneLookupSupportsHumanoidFallbackAndNamespaceFixture()
        {
            var root = new GameObject("FIXTURE_Rig");
            try
            {
                var hips = HospitalArtGeometry.Group("mixamorig:Hips", root.transform);
                var knee = HospitalArtGeometry.Group("OtherNamespace:LeftLeg", hips);
                Assert.That(HospitalArtPose.FindBone(root.transform, "Hips"), Is.SameAs(hips));
                Assert.That(HospitalArtPose.FindBone(root.transform, "LeftLeg"), Is.SameAs(knee));
                Assert.That(HospitalArtPose.FindBone(root.transform, "Head"), Is.Null);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void BedPoseRaisesThighsAndLeavesKneesNearlyStraightFixture()
        {
            var thigh = HospitalArtPose.LegDirection(80f);
            var shin = HospitalArtPose.LegDirection(90f);
            Assert.That(Vector3.Angle(thigh, Vector3.down), Is.EqualTo(80f).Within(0.01f));
            Assert.That(Vector3.Angle(thigh, shin), Is.EqualTo(10f).Within(0.01f));
            Assert.That(shin.z, Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void MattressMeasurementExcludesHeadboardAndBottomFixture()
        {
            var root = new GameObject("FIXTURE_Bed");
            try
            {
                HospitalArtGeometry.Cube("FIXTURE_Mattress", root.transform, Vector3.up * 0.6f,
                    new Vector3(1f, 0.2f, 2f), Quaternion.identity, null, false);
                HospitalArtGeometry.Cube("FIXTURE_Headboard", root.transform, new Vector3(0f, 0.5f, -1f),
                    new Vector3(1f, 1f, 0.05f), Quaternion.identity, null, false);
                Assert.That(HospitalArtPose.MattressHeight(root), Is.EqualTo(0.7f).Within(0.011f));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
