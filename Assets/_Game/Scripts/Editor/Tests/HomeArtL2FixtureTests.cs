using System.IO;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Domain;
using TrabajoSocial.Editor.Art;
using UnityEngine;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class HomeArtL2FixtureTests
    {
        static HospitalLayoutData Home()
        {
            return HospitalLayoutLoader.Load(HospitalLayoutLoader.HomeLayoutPath);
        }

        [Test]
        public void RealCompositionPlanSupportsEveryElementAndRequiredAssetWithoutException()
        {
            var layout = Home();
            Assert.That(HospitalLayoutLoader.Validate(layout), Is.Empty);
            Assert.DoesNotThrow(() => HomeArtArchitecture.Validate(layout));
            Assert.That(HomeArtDetails.RequiredAssets.All(File.Exists), Is.True);
            Assert.That(layout.elements.Where(HospitalArtComposer.IsComposedProp)
                .Select(item => item.id), Does.Contain("cane").And.Contain("bread").And.Contain("fridge"));
            foreach (var item in layout.elements.Where(item => item.type == "prop"))
                Assert.That(HomeArtMaterials.Palette.ContainsKey(HomeArtMaterials.Category(item)), Is.True, item.id);
        }

        [Test]
        public void AllFiveObservationsThreeConversationsAndReturnHaveVisibleComposedTargets()
        {
            var layout = Home();
            var definition = JsonUtility.FromJson<CaseDefinition>(File.ReadAllText(
                "Assets/_Game/Content/Case01/case.json").TrimStart('\uFEFF'));
            Assert.That(HospitalLayoutLoader.ValidatePlan(layout, definition, "Home"), Is.Empty);
            var actions = definition.actions.Where(item => item.locationId == "home").ToArray();
            Assert.That(actions.Count(item => !string.IsNullOrEmpty(item.dialogueId)), Is.EqualTo(3));
            Assert.That(actions.Count(item => item.id.StartsWith("OBS_")), Is.EqualTo(5));
            foreach (var plan in ProvisionalScenePlan.Interactions(definition, "home"))
            {
                var target = HospitalLayoutLoader.Anchor(layout, "home", plan.LayoutKey);
                Assert.That(target, Is.Not.Null);
                Assert.That(target.type == "character" || HospitalArtComposer.IsComposedProp(target), Is.True);
                Assert.That(!string.IsNullOrEmpty(target.asset) || target.type == "procedural_cane", Is.True);
            }
            Assert.That(layout.elements.Where(item => item.type == "character").Select(item => item.characterIndex),
                Is.EquivalentTo(new[] { 8, 7 }));
            Assert.That(layout.elements.Count(item => (item.asset ?? "").Contains("/11_Food/")), Is.EqualTo(3));
        }

        [Test]
        public void HomePaletteGeneratesNamedWarmMaterialsWithoutHospitalBlue()
        {
            Assert.That(HomeArtMaterials.Palette.Keys, Is.SupersetOf(new[]
                { "Cream", "Beige", "Wood", "Ceiling", "Olive", "Terracotta", "Bread", "Coffee" }));
            foreach (var pair in HomeArtMaterials.Palette)
            {
                Color.RGBToHSV(pair.Value, out var hue, out var saturation, out _);
                Assert.That(saturation > 0.1f && hue > 0.45f && hue < 0.72f, Is.False, pair.Key);
            }
            ColorUtility.TryParseHtmlString("#EADFC8", out var cream);
            ColorUtility.TryParseHtmlString("#D8C7A5", out var beige);
            Assert.That(HomeArtMaterials.Palette["Cream"], Is.EqualTo(cream));
            Assert.That(HomeArtMaterials.Palette["Beige"], Is.EqualTo(beige));
        }

        [Test]
        public void ProceduralCaneFitsBesideRealChairWithGroundedTipAndNineDegreeLean()
        {
            var layout = Home();
            var cane = layout.elements.Single(item => item.id == "cane");
            var chair = layout.elements.Single(item => item.id == "joaquin_chair");
            var profile = HomeArtDetails.CaneProfile();
            var bounds = new Bounds(profile[0], Vector3.zero);
            foreach (var point in profile) bounds.Encapsulate(point);
            bounds.Expand(0.036f);
            bounds.center += cane.Position;
            Assert.That(bounds.min.y, Is.EqualTo(0f).Within(0.001f));
            Assert.That(bounds.size.y, Is.InRange(0.85f, 0.95f));
            Assert.That(bounds.size.x, Is.LessThan(0.2f));
            Assert.That(bounds.size.z, Is.LessThan(0.2f));
            Assert.That(Vector3.Angle(profile[1] - profile[0], Vector3.up), Is.EqualTo(9f).Within(0.01f));
            Assert.That(Vector3.Distance(cane.Position, chair.Position), Is.LessThanOrEqualTo(0.8f));
            Assert.That(HospitalArtAudit.Intersects(bounds,
                new Bounds(chair.Position + Vector3.up * chair.Size.y / 2f, chair.WorldSize)), Is.False);
        }

        [TestCase(0f)]
        [TestCase(90f)]
        public void ChairPoseFixtureKeepsPelvisOnSeatKneesBentAndFeetOnFloor(float yaw)
        {
            var model = new GameObject("FIXTURE_seated_rig");
            try
            {
                Transform Bone(string name, Transform parent, Vector3 position)
                {
                    var bone = new GameObject("FIXTURE:" + name).transform;
                    bone.position = position;
                    bone.SetParent(parent, true);
                    return bone;
                }
                var hips = Bone("Hips", model.transform, Vector3.up * 0.9f);
                var spine = Bone("Spine", hips, Vector3.up * 1.1f);
                var chest = Bone("Spine1", spine, Vector3.up * 1.3f);
                foreach (var sign in new[] { -1f, 1f })
                {
                    var side = sign < 0f ? "Left" : "Right";
                    var thigh = Bone(side + "UpLeg", hips, new Vector3(sign * 0.1f, 0.9f, 0f));
                    var knee = Bone(side + "Leg", thigh, new Vector3(sign * 0.1f, 0.5f, 0f));
                    var foot = Bone(side + "Foot", knee, new Vector3(sign * 0.1f, 0.08f, 0f));
                    Bone(side + "ToeBase", foot, new Vector3(sign * 0.1f, 0.08f, 0.15f));
                    var arm = Bone(side + "Arm", chest, new Vector3(sign * 0.2f, 1.25f, 0f));
                    var elbow = Bone(side + "ForeArm", arm, new Vector3(sign * 0.48f, 1.25f, 0f));
                    Bone(side + "Hand", elbow, new Vector3(sign * 0.75f, 1.25f, 0f));
                }
                HospitalArtPose.PoseOnChair(model, new Vector3(0f, 0.46f, 0f), 0f, yaw);
                Assert.That(hips.position.y, Is.EqualTo(0.4f + 0.06f).Within(0.001f));
                foreach (var side in new[] { "Left", "Right" })
                {
                    var thigh = HospitalArtPose.FindBone(model.transform, side + "UpLeg");
                    var knee = HospitalArtPose.FindBone(model.transform, side + "Leg");
                    var foot = HospitalArtPose.FindBone(model.transform, side + "Foot");
                    Assert.That(knee.position.y, Is.EqualTo(thigh.position.y).Within(0.001f));
                    Assert.That(Vector3.Angle(thigh.position - knee.position, foot.position - knee.position),
                        Is.EqualTo(90f).Within(0.01f));
                    Assert.That(foot.position.y - 0.04f, Is.EqualTo(0f).Within(0.001f));
                }
            }
            finally
            {
                Object.DestroyImmediate(model);
            }
        }
    }
}
