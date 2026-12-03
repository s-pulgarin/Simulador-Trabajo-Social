using System.Linq;
using NUnit.Framework;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class ProvisionalScenePartitionFixtureTests
    {
        [TestCase("[GENERATED] Functional", true)]
        [TestCase("[ART] Persistent", false)]
        [TestCase("FIXTURE Artist Light", false)]
        [TestCase("[GENERATED] Functional Copy", false)]
        [TestCase("ProvisionalGeometry", false)]
        public void OnlyTheExactGeneratedRootCanBeReplaced(string name, bool generated)
        {
            Assert.That(ProvisionalScenePartition.IsGenerated(name), Is.EqualTo(generated));
            Assert.That(ProvisionalScenePartition.IsPersistent(name), Is.EqualTo(!generated));
        }

        [Test]
        public void IncrementalPartitionKeepsArtAndForeignRoots()
        {
            var roots = new[]
            {
                "[GENERATED] Functional", "[ART] Persistent", "FIXTURE Volume", "FIXTURE Artist Camera"
            };
            Assert.That(roots.Where(ProvisionalScenePartition.IsPersistent), Is.EqualTo(roots.Skip(1)));
            Assert.That(ProvisionalScenePartition.IsLegacy(roots), Is.False);
        }

        [Test]
        public void LegacyRequiresComposerWithoutGeneratedMarker()
        {
            Assert.That(ProvisionalScenePartition.IsLegacy(new[] { "SceneComposer", "Player" }), Is.True);
            Assert.That(ProvisionalScenePartition.IsLegacy(new[] { "FIXTURE Art" }), Is.False);
            Assert.That(ProvisionalScenePartition.IsLegacy(new[]
            {
                "SceneComposer", "[ART] Persistent"
            }), Is.True);
            Assert.That(ProvisionalScenePartition.IsLegacy(new[]
            {
                "SceneComposer", "[GENERATED] Functional"
            }), Is.False);
            Assert.That(ProvisionalScenePartition.IsKnownLegacyRoot("FIXTURE Art"), Is.False);
            Assert.That(ProvisionalScenePartition.IsKnownLegacyRoot("SceneComposer"), Is.True);
        }
    }
}
