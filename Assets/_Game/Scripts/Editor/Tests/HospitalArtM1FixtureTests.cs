using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Editor.Art;
using UnityEngine;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class HospitalArtM1FixtureTests
    {
        [TestCase(0f, 180f)]
        [TestCase(90f, 90f)]
        [TestCase(180f, 0f)]
        [TestCase(270f, 270f)]
        public void SyntheticBackDeterminesCompensatingOffset(float backYaw, float expected)
        {
            var vertices = new List<Vector3>();
            var rotate = Quaternion.Euler(0f, backYaw, 0f);
            foreach (var x in new[] { -0.3f, 0.3f })
            {
                foreach (var z in new[] { -0.25f, 0.25f })
                {
                    vertices.Add(rotate * new Vector3(x, 0f, z));
                    vertices.Add(rotate * new Vector3(x, 0.45f, z));
                }
                vertices.Add(rotate * new Vector3(x, 0.7f, 0.25f));
                vertices.Add(rotate * new Vector3(x, 1f, 0.25f));
            }
            var offset = HospitalArtOrientation.SeatOffset(vertices);
            Assert.That(offset, Is.EqualTo(expected).Within(0.01f));
            var front = rotate * Vector3.back;
            Assert.That(Vector3.Angle(Quaternion.Euler(0f, offset, 0f) * front,
                Vector3.forward), Is.LessThan(0.01f));
        }

        [Test]
        public void FaceTargetOverridesYawAndCoincidentTargetKeepsFallback()
        {
            var layout = new HospitalLayoutData();
            var chair = new HospitalElementData
            {
                id = "FIXTURE_chair", yaw = 90f, x = 7.3f, z = 5.1f,
                faceTarget = new LayoutFaceTargetData { x = 7.3f, z = 4.25f }
            };
            layout.elements.Add(chair);
            HospitalLayoutLoader.ResolveFacing(layout);
            Assert.That(chair.yaw, Is.EqualTo(180f).Within(0.01f));
            chair.faceTarget.z = chair.z;
            Assert.That(HospitalArtOrientation.FaceYaw(chair.Position, chair.faceTarget, 73f), Is.EqualTo(73f));
        }

        [TestCase("", false, 90f)]
        [TestCase(",\"faceTarget\":null", false, 90f)]
        [TestCase(",\"faceTarget\":{\"x\":0,\"z\":0}", true, 243.43495f)]
        [TestCase(",\"faceTarget\":{\"x\":2,\"z\":3}", true, 0f)]
        [TestCase(",\"faceTarget\":{\"x\":2,\"z\":1}", true, 90f)]
        public void LoadingOptionalFaceTargetPreservesPresenceAndExplicitOriginFixture(
            string targetJson, bool hasTarget, float expectedYaw)
        {
            var path = Path.Combine(Path.GetTempPath(), "FIXTURE_layout_" + Path.GetRandomFileName() + ".json");
            try
            {
                File.WriteAllText(path, "{\"schemaVersion\":1,\"rooms\":[{\"id\":\"FIXTURE_room\"," +
                    "\"x0\":-4,\"x1\":4,\"z0\":-4,\"z1\":4}],\"elements\":[{" +
                    "\"id\":\"FIXTURE_sign\",\"type\":\"sign\",\"room\":\"FIXTURE_room\"," +
                    "\"x\":2,\"z\":1,\"yaw\":90" + targetJson + "}]}");
                var layout = HospitalLayoutLoader.Load(path);
                var item = layout.elements.Single();
                Assert.That(item.faceTarget != null, Is.EqualTo(hasTarget));
                Assert.That(item.yaw, Is.EqualTo(expectedYaw).Within(0.001f));
                Assert.That(item.scale, Is.EqualTo(Vector3.one));
                Assert.That(layout.moduleSize, Is.EqualTo(2f));
                Assert.That(layout.fallbacks, Is.Empty);
                HospitalLayoutLoader.ResolveFacing(layout);
                Assert.That(item.yaw, Is.EqualTo(expectedYaw).Within(0.001f));
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        [TestCase(0.2f, 3f, 90f)]
        [TestCase(5.8f, 3f, 270f)]
        [TestCase(3f, 0.2f, 0f)]
        [TestCase(3f, 5.8f, 180f)]
        public void NearestWallFacesInwardsAndBoundsTouchInnerFace(float x, float z, float yaw)
        {
            var room = new HospitalRoomData { id = "FIXTURE_room", x1 = 6f, z1 = 6f };
            var position = new Vector3(x, 1.2f, z);
            var normal = HospitalArtOrientation.WallNormal(room, position);
            Assert.That(HospitalArtOrientation.Yaw(normal), Is.EqualTo(yaw).Within(0.01f));
            var size = new Vector3(0.2f, 0.3f, 0.2f);
            var mounted = HospitalArtOrientation.MountPosition(room, position, size, 0.3f);
            Assert.That(mounted.y, Is.EqualTo(position.y));
            var edge = mounted - normal * 0.1f;
            var distance = Mathf.Min(edge.x, 6f - edge.x, edge.z, 6f - edge.z);
            Assert.That(distance, Is.EqualTo(0.155f).Within(0.001f));
        }

        [Test]
        public void OverlapsIgnoreContactAndSmallPenetrationsButDetectDeepIntersections()
        {
            var a = new Bounds(Vector3.zero, Vector3.one);
            Assert.That(HospitalArtAudit.Intersects(a, new Bounds(Vector3.right, Vector3.one)), Is.False);
            Assert.That(HospitalArtAudit.Intersects(a, new Bounds(Vector3.right * 0.96f, Vector3.one)), Is.False);
            Assert.That(HospitalArtAudit.Intersects(a, new Bounds(Vector3.right * 0.8f, Vector3.one)), Is.True);
            Assert.That(HospitalArtAudit.Intersects(a, new Bounds(Vector3.up * 0.94f, Vector3.one)), Is.False);
        }

        [Test]
        public void ChairExceptionRequiresFacingTableAndAtMostThirtyCentimeters()
        {
            var chair = new HospitalElementData { id = "FIXTURE_chair", asset = "waiting_chair.fbx" };
            var table = new HospitalElementData { id = "FIXTURE_table", asset = "table.fbx" };
            var a = new Bounds(Vector3.zero, Vector3.one);
            var b = new Bounds(Vector3.forward * 0.8f, Vector3.one);
            Assert.That(HospitalArtAudit.Allowed(chair, a, table, b), Is.True);
            chair.yaw = 180f;
            Assert.That(HospitalArtAudit.Allowed(chair, a, table, b), Is.False);
            chair.yaw = 0f;
            b.center = Vector3.forward * 0.5f;
            Assert.That(HospitalArtAudit.Allowed(chair, a, table, b), Is.False);
        }

        [Test]
        public void AuditReportsFloatingPropsAndDoesNotHideIncorrectSupportHeight()
        {
            var layout = new HospitalLayoutData();
            var support = new HospitalElementData { id = "FIXTURE_table", type = "prop", y = 0f };
            var monitor = new HospitalElementData
            {
                id = "FIXTURE_monitor", type = "prop", asset = "heart_monitor.fbx", supportId = support.id
            };
            layout.elements.Add(support);
            layout.elements.Add(monitor);
            var bounds = new Dictionary<string, Bounds>
            {
                { support.id, new Bounds(Vector3.up * 0.4f, new Vector3(1f, 0.8f, 1f)) },
                { monitor.id, new Bounds(Vector3.up * 1.3f, Vector3.one * 0.4f) }
            };
            Assert.That(HospitalArtAudit.Inspect(layout, bounds).Any(f => f.Contains("base desviada")), Is.True);
            var corrected = bounds[monitor.id];
            corrected.center = Vector3.up;
            bounds[monitor.id] = corrected;
            Assert.That(HospitalArtAudit.Inspect(layout, bounds), Is.Empty);
        }

        [Test]
        public void RevisedLayoutKeepsRoomsLanesVisitSpacingAndRequiredRemovals()
        {
            var layout = HospitalLayoutLoader.Load();
            Assert.That(HospitalLayoutLoader.Validate(layout), Is.Empty);
            Assert.That(HospitalLayoutClearance.Validate(layout), Is.Empty);
            Assert.That(layout.elements.Any(e => e.id.Contains("medical_station_wall_sink")), Is.False);
            Assert.That(layout.elements.Any(e => e.room == "elena_room" &&
                (e.asset.Contains("Armchair") || e.asset.Contains("wheelchair"))), Is.False);
            var chairs = layout.elements.Where(e => e.room == "elena_room" &&
                e.asset.EndsWith("waiting_chair.fbx")).ToArray();
            Assert.That(chairs.Length, Is.EqualTo(2));
            Assert.That(Vector3.Distance(chairs[0].Position, chairs[1].Position), Is.GreaterThanOrEqualTo(1f));
            var bed = layout.elements.Single(e => e.asset.EndsWith("hospital_bed.fbx"));
            foreach (var chair in chairs)
            {
                Assert.That(HospitalLayoutClearance.PropDistance(chair, bed) - chair.WorldSize.z / 2f,
                    Is.GreaterThanOrEqualTo(0.6f));
                Assert.That(chair.faceTarget, Is.Not.Null);
            }
            var monitor = layout.elements.Single(e => e.asset.EndsWith("heart_monitor.fbx"));
            Assert.That(monitor.supportId, Is.EqualTo("elena_room_bedside_table_69"));
            Assert.That(layout.elements.Single(e => e.id == "corridor_waiting_bench_109").yaw, Is.EqualTo(270f));
        }
    }
}
