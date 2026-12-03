using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Scenes;

namespace TrabajoSocial.Tests
{
    public sealed class SessionPresentationStateFixtureTests
    {
        [Test]
        public void InterconsultaIsRememberedOnlyForItsSession()
        {
            var first = new SessionPresentationState();
            Assert.That(first.InterconsultaShown, Is.False);
            first.MarkInterconsultaShown();
            first.MarkInterconsultaShown();
            Assert.That(first.InterconsultaShown, Is.True);
            Assert.That(new SessionPresentationState().InterconsultaShown, Is.False);
        }

        [Test]
        public void RepeatedSnapshotsDoNotRepeatDisplayedEvents()
        {
            var definition = new CaseDefinition
            {
                id = "FIXTURE_presentation",
                startLocationId = "FIXTURE_office",
                durationMinutes = 480
            };
            definition.locations.Add(new LocationDef { id = "FIXTURE_office" });
            definition.actions.Add(new ActionDef
            {
                id = "FIXTURE_action",
                locationId = "FIXTURE_office",
                costMinutes = 20
            });
            definition.events.Add(new EventDef
            {
                id = "FIXTURE_event",
                atElapsedMinute = 10,
                text = "FIXTURE event text"
            });
            var services = GameServicesFactory.Create(definition);
            var result = services.Session.Execute(new PerformActionCommand("FIXTURE_action"));
            Assert.That(result.Success, Is.True, result.Error);
            var state = new SessionPresentationState();
            var message = state.NextEvent(result.Snapshot);
            Assert.That(message.Id, Is.EqualTo("FIXTURE_event"));
            state.MarkEventShown(message.Id);
            Assert.That(state.NextEvent(services.Session.GetSnapshot()), Is.Null);
            Assert.That(new SessionPresentationState().NextEvent(result.Snapshot), Is.Not.Null);
            services.Restart();
            Assert.That(new SessionPresentationState().NextEvent(services.Session.GetSnapshot()), Is.Null);
        }
    }
}
