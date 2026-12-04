using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Editor.Art;
using UnityEngine;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class ArtP1FixtureTests
    {
        static HospitalLayoutData Home()
        {
            return HospitalLayoutLoader.Load(HospitalLayoutLoader.HomeLayoutPath);
        }

        static void Props(HospitalLayoutData layout, Transform parent)
        {
            HospitalArtOrientation.BeginBuild();
            foreach (var item in layout.elements.Where(item => item.type == "prop"))
            {
                var anchor = HospitalArtGeometry.Group("Prop_" + item.id, parent);
                anchor.position = item.Position;
                var visual = string.IsNullOrEmpty(item.asset) ? HospitalArtDetails.Build(item, anchor) :
                    HospitalArtGeometry.Instantiate(item.asset, anchor, "Visual",
                        item.Position, HospitalArtOrientation.Rotation(item), item.scale);
                if (layout.scene == "Home") HomeArtDetails.AlignKitchen(item, visual);
                if (item.wallMounted)
                {
                    var room = layout.rooms.Single(candidate => candidate.id == item.room);
                    HospitalArtGeometry.AlignBase(visual, HospitalArtOrientation.MountPosition(room,
                        item.Position, HospitalArtGeometry.Bounds(visual).size, layout.wallThickness));
                }
            }
            HospitalArtComposer.PlaceSupportedProps(layout, parent);
        }

        [Test]
        public void HomeWallsAndCeilingsHaveFlatGeometryAndUntexturedOwnMaterialsFixture()
        {
            var layout = Home();
            layout.elements = layout.elements.Where(item => item.type == "wall" ||
                item.type == "ceiling").ToList();
            var root = new GameObject("FIXTURE_P1_Plaster");
            try
            {
                HomeArtArchitecture.Build(layout, root.transform);
                foreach (var item in layout.elements)
                {
                    var wall = root.transform.Find(item.id);
                    Assert.That(wall.GetComponent<MeshFilter>().sharedMesh.name, Is.EqualTo("Cube"));
                    var material = wall.GetComponent<Renderer>().sharedMaterial;
                    Assert.That(UnityEditor.AssetDatabase.GetAssetPath(material),
                        Does.StartWith("Assets/_Art/Materials/Home/"));
                    Assert.That(material.GetTexturePropertyNames().All(name => material.GetTexture(name) == null));
                    Assert.That(material.GetFloat("_Smoothness"), Is.LessThanOrEqualTo(0.15f));
                    var actual = material.GetColor("_BaseColor");
                    var expected = HomeArtMaterials.Palette[HomeArtMaterials.Category(item)];
                    Assert.That(actual.r, Is.EqualTo(expected.r).Within(0.004f));
                    Assert.That(actual.g, Is.EqualTo(expected.g).Within(0.004f));
                    Assert.That(actual.b, Is.EqualTo(expected.b).Within(0.004f));
                }
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [TestCase(true)]
        [TestCase(false)]
        public void RealPropsAuditHasNoP1BaseOrIntersectionFindingsFixture(bool home)
        {
            var layout = home ? Home() : HospitalLayoutLoader.Load();
            var root = new GameObject("FIXTURE_P1_Audit");
            try
            {
                Props(layout, root.transform);
                if (home) HomeArtDetails.Finish(layout, root.transform);
                var bounds = layout.elements.Where(item => item.type == "prop").ToDictionary(
                    item => item.id, item => HospitalArtGeometry.Bounds(
                        root.transform.Find("Prop_" + item.id).gameObject));
                var ids = home ? new[] { "hob", "bookshelf", "books", "counter", "oven", "pantry",
                    "cereal", "pasta", "jar", "worktop", "sink", "fridge" } :
                    new[] { "office_SM_LPI_Office_Desk_01_46", "office_SM_LPI_Office_Wastebasket_01_65" };
                var findings = HospitalArtAudit.Inspect(layout, bounds).Where(finding => ids.Any(id =>
                    finding.StartsWith(id + ":") || finding.StartsWith(id + " / ") ||
                    finding.Contains(" / " + id + ":"))).ToArray();
                Assert.That(findings, Is.Empty, string.Join("\n", findings));
                if (home) Assert.That(HomeLayoutClearance.Validate(layout), Is.Empty);
                else Assert.That(HospitalLayoutClearance.Validate(layout), Is.Empty);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void KitchenFormsContinuousRunWithMatchingWorkSurfacesFixture()
        {
            var layout = Home();
            var root = new GameObject("FIXTURE_P1_Kitchen");
            try
            {
                Props(layout, root.transform);
                Bounds Bounds(string id)
                {
                    return HospitalArtGeometry.Bounds(root.transform.Find("Prop_" + id).gameObject);
                }
                var run = new[] { "oven", "sink", "counter", "fridge", "pantry" };
                for (var index = 0; index < run.Length - 1; index++)
                {
                    var left = Bounds(run[index]);
                    var right = Bounds(run[index + 1]);
                    Assert.That(right.min.z - left.max.z, Is.InRange(-0.005f, 0.05f));
                    Assert.That(Mathf.Abs(right.max.x - left.max.x), Is.LessThan(0.04f));
                }
                Assert.That(Bounds("worktop").max.y, Is.EqualTo(0.9f).Within(0.005f));
                Assert.That(Bounds("oven").max.y, Is.EqualTo(0.9f).Within(0.005f));
                var sink = root.transform.Find("Prop_sink/Visual").gameObject;
                Assert.That(HospitalArtPose.SupportHeight(sink, 0.65f, 1f, 0.86f),
                    Is.EqualTo(0.9f).Within(0.015f));
                var fridge = layout.elements.Single(item => item.id == "fridge");
                Assert.That(fridge.Position, Is.EqualTo(new Vector3(8.5f, 0f, 3.4f)));
                Assert.That(fridge.anchorKey, Is.EqualTo("Observation_OBS_FRIDGE"));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void WardrobeFrontPointsIntoAccessibleBedroomFixture()
        {
            var layout = Home();
            var wardrobe = layout.elements.Single(item => item.id == "wardrobe");
            var root = new GameObject("FIXTURE_P1_Wardrobe");
            try
            {
                var visual = HospitalArtGeometry.Instantiate(wardrobe.asset, root.transform, "Visual",
                    wardrobe.Position, HospitalArtOrientation.Rotation(wardrobe), wardrobe.scale);
                var filter = visual.GetComponent<MeshFilter>();
                using (var data = UnityEditor.MeshUtility.AcquireReadOnlyMeshData(filter.sharedMesh))
                using (var vertices = new Unity.Collections.NativeArray<Vector3>(data[0].vertexCount,
                    Unity.Collections.Allocator.Temp))
                {
                    data[0].GetVertices(vertices);
                    var handles = vertices.ToArray().Where(point => Mathf.Abs(point.x) > 0.04f &&
                        Mathf.Abs(point.x) < 0.09f && point.y > 0.88f && point.y < 1.15f).ToArray();
                    Assert.That(handles, Is.Not.Empty, "Tiradores reales del armario");
                    Assert.That(handles.Average(point => point.z), Is.LessThan(-0.25f));
                }
                var front = visual.transform.TransformDirection(Vector3.back);
                Assert.That(Vector3.Angle(front, Vector3.left), Is.LessThan(0.1f));
                var bounds = HospitalArtGeometry.Bounds(visual);
                var bed = layout.elements.Single(item => item.id == "bed");
                Assert.That(bounds.min.x - (bed.x + bed.WorldSize.x / 2f), Is.GreaterThan(0.7f));
                Assert.That(bounds.min.z, Is.GreaterThan(6.6f), "Carril de puerta libre");
                Assert.That(HomeLayoutClearance.Validate(layout), Is.Empty);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void NeighborRealFaceLooksTowardArrivalSpawnFixture()
        {
            var layout = Home();
            var item = layout.elements.Single(element => element.characterIndex == 7);
            var spawn = layout.zones.Single(zone => zone.locationId == "home").spawn;
            Assert.That(item.faceTarget.x, Is.EqualTo(spawn.x));
            Assert.That(item.faceTarget.z, Is.EqualTo(spawn.z));
            var root = new GameObject("FIXTURE_P1_Neighbor");
            try
            {
                HospitalArtCharacters.Build(item, layout, root.transform, root.transform);
                var model = root.transform.Find("Npc_" + item.id).GetChild(0).gameObject;
                var approach = spawn - item.Position;
                approach.y = 0f;
                Assert.That(Vector3.Angle(HospitalArtPose.FaceForward(model), approach), Is.LessThan(20f));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void ElenaRealShoeVerticesRemainAboveSheetWithExistingPoseConstraintsFixture()
        {
            var layout = HospitalLayoutLoader.Load();
            var root = new GameObject("FIXTURE_P1_Shoes");
            try
            {
                var bed = layout.elements.Single(item => item.asset.EndsWith("/hospital_bed.fbx"));
                var anchor = HospitalArtGeometry.Group("Prop_" + bed.id, root.transform);
                var visual = HospitalArtGeometry.Instantiate(bed.asset, anchor, "Visual",
                    bed.Position, bed.Rotation, bed.scale);
                var elena = layout.elements.Single(item => item.anchorKey == "Npc_elena");
                HospitalArtCharacters.Build(elena, layout, root.transform, root.transform);
                var model = root.transform.Find("Npc_" + elena.id).GetChild(0).gameObject;
                var mattress = HospitalArtPose.MattressHeight(visual);
                var feet = new HospitalArtFootMesh(model).MinimumHeights();
                Assert.That(float.IsInfinity(feet.x) || float.IsInfinity(feet.y), Is.False,
                    "Se deben medir vertices reales de ambos zapatos");
                Assert.That(feet.x, Is.GreaterThanOrEqualTo(mattress + 0.0009f));
                Assert.That(feet.y, Is.GreaterThanOrEqualTo(mattress + 0.0009f));
                Assert.That(HospitalArtPose.BedPoseViolation(model,
                    HospitalArtGeometry.Bounds(visual), mattress), Is.Zero);
                TestContext.WriteLine("Suela izquierda/derecha sobre colchon: " + (feet - Vector2.one * mattress));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
