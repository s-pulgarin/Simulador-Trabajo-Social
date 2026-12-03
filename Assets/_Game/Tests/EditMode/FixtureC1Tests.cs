using System;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Scenes;

namespace TrabajoSocial.Tests
{
    public sealed class FixtureC1Tests
    {
        [Test]
        public void SetLocationChangesOnlyLocationAndHistory()
        {
            var definition = FixtureCaseFactory.Create();
            definition.locations.Add(new LocationDef { id = "FIXTURE_OFFICE", name = "FIXTURE office" });
            var session = GameServicesFactory.Create(definition).Session;
            var before = session.GetSnapshot();
            var result = session.Execute(new SetLocationCommand("FIXTURE_OFFICE"));
            Assert.That(result.Success, Is.True);
            Assert.That(result.Snapshot.CurrentLocationId, Is.EqualTo("FIXTURE_OFFICE"));
            Assert.That(result.Snapshot.ElapsedMinutes, Is.EqualTo(before.ElapsedMinutes));
            Assert.That(result.Snapshot.Facts.Count, Is.EqualTo(before.Facts.Count));
            Assert.That(result.Snapshot.CompletedActions.Count, Is.EqualTo(0));
            Assert.That(result.Snapshot.PendingEvents.Count, Is.EqualTo(0));
        }

        [Test]
        public void UnknownLocationDoesNotCommit()
        {
            var session = GameServicesFactory.Create(FixtureCaseFactory.Create()).Session;
            var result = session.Execute(new SetLocationCommand("FIXTURE_UNKNOWN"));
            Assert.That(result.Success, Is.False);
            Assert.That(result.Snapshot.CurrentLocationId, Is.EqualTo("FIXTURE_ROOM"));
            Assert.That(result.Snapshot.History.Count, Is.Zero);
        }

        [Test]
        public void FinishedRejectsLocationChange()
        {
            var session = GameServicesFactory.Create(FixtureCaseFactory.Create()).Session;
            Assert.That(session.Execute(new BeginClosingCommand()).Success, Is.True);
            Assert.That(session.Execute(new SubmitReportCommand()).Success, Is.True);
            Assert.That(session.Execute(new SetLocationCommand("FIXTURE_ROOM")).Success, Is.False);
        }

        [Test]
        public void ClosingAllowsLocationWithoutTimeCost()
        {
            var session = GameServicesFactory.Create(FixtureCaseFactory.Create()).Session;
            session.Execute(new BeginClosingCommand());
            Assert.That(session.Execute(new SetLocationCommand("FIXTURE_ROOM")).Success, Is.True);
            Assert.That(session.GetSnapshot().ElapsedMinutes, Is.Zero);
        }

        [Test]
        public void ModalLeasesStackAndDisposeIdempotently()
        {
            var state = new ModalState();
            var notifications = 0;
            state.Changed += () => notifications++;
            var first = state.Acquire();
            var second = state.Acquire(true, false);
            first.Dispose();
            first.Dispose();
            Assert.That(state.MovementBlocked, Is.True);
            Assert.That(state.CursorReleased, Is.False);
            second.Dispose();
            Assert.That(state.MovementLocks, Is.Zero);
            Assert.That(state.CursorLocks, Is.Zero);
            Assert.That(notifications, Is.EqualTo(4));
        }

        [Test]
        public void RoutesResolveExactlyAndRejectMissingAndDuplicates()
        {
            var route = new LocationRoute
            {
                locationId = "FIXTURE_ROOM",
                sceneName = "FIXTURE_HOSPITAL",
                spawnPointId = "FIXTURE_SPAWN"
            };
            var map = new LocationRouteMap(new[] { route });
            route.sceneName = "FIXTURE_MUTATED";
            Assert.That(map.Resolve("FIXTURE_ROOM").sceneName, Is.EqualTo("FIXTURE_HOSPITAL"));
            Assert.That(map.Resolve("FIXTURE_ROOM").spawnPointId, Is.EqualTo("FIXTURE_SPAWN"));
            Assert.Throws<InvalidOperationException>(() => map.Resolve("FIXTURE_UNKNOWN"));
            Assert.Throws<ArgumentException>(() => new LocationRouteMap(new[] { route, route }));
            Assert.Throws<ArgumentException>(() => new LocationRouteMap(new[] { new LocationRoute() }));
        }
    }
}
