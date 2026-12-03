using NUnit.Framework;
using TrabajoSocial.Presentation.Composition;

namespace TrabajoSocial.Tests
{
    public sealed class BootstrapperResolverFixtureTests
    {
        sealed class FixtureBootstrapper
        {
        }

        [Test]
        public void ActiveRootReplacesSerializedRootWhenReturningToMenu()
        {
            var serialized = new FixtureBootstrapper();
            var active = new FixtureBootstrapper();
            Assert.That(BootstrapperResolver.Resolve(serialized, active), Is.SameAs(active));
        }

        [Test]
        public void ActiveRootBindsWhenSerializedRootWasDestroyedOrRejectedAsDuplicate()
        {
            var active = new FixtureBootstrapper();
            Assert.That(BootstrapperResolver.Resolve(null, active), Is.SameAs(active));
        }

        [Test]
        public void DirectScenePlayKeepsConfiguredFallbackWithoutActiveRoot()
        {
            var configured = new FixtureBootstrapper();
            Assert.That(BootstrapperResolver.Resolve(configured, null), Is.SameAs(configured));
        }

        [Test]
        public void RepeatedResolutionKeepsSameActiveRoot()
        {
            var active = new FixtureBootstrapper();
            var resolved = BootstrapperResolver.Resolve(new FixtureBootstrapper(), active);
            Assert.That(BootstrapperResolver.Resolve(resolved, active), Is.SameAs(active));
        }

        [Test]
        public void MissingRootsAllowFallbackCreation()
        {
            Assert.That(BootstrapperResolver.Resolve<FixtureBootstrapper>(null, null), Is.Null);
        }
    }
}
