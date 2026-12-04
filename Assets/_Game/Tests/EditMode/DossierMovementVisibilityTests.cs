using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class DossierMovementVisibilityTests
    {
        const BindingFlags InternalConstructor = BindingFlags.Instance | BindingFlags.NonPublic;

        // This test assembly references Domain only; keep production assembly references unchanged.
        static object ApplicationObject(string name, params object[] arguments)
        {
            var type = Type.GetType("TrabajoSocial.Application." + name + ", TrabajoSocial.Application", true);
            return Activator.CreateInstance(type, arguments);
        }

        static object Invoke(object target, string method, params object[] arguments)
        {
            return target.GetType().GetMethod(method).Invoke(target, arguments);
        }

        static string[] Ids(object entries)
        {
            return ((IEnumerable)entries).Cast<object>()
                .Select(entry => (string)entry.GetType().GetProperty("Id").GetValue(entry)).ToArray();
        }

        static CaseDefinition Fixture()
        {
            return new CaseDefinition
            {
                id = "FIXTURE_MOVEMENT",
                startLocationId = "FIXTURE_OFFICE",
                durationMinutes = 480,
                actions =
                {
                    new ActionDef
                    {
                        id = "FIXTURE_VISIT", locationId = "FIXTURE_OFFICE",
                        moveToLocationId = "FIXTURE_HOME", costMinutes = 30
                    },
                    new ActionDef
                    {
                        id = "FIXTURE_RETURN", locationId = "FIXTURE_HOME",
                        moveToLocationId = "FIXTURE_OFFICE", costMinutes = 30
                    },
                    new ActionDef
                    {
                        id = "FIXTURE_WAIT", title = "FIXTURE Esperar", description = "FIXTURE description",
                        locationId = "FIXTURE_OFFICE", costMinutes = 30, repeatable = true
                    }
                }
            };
        }

        static CaseSnapshot Snapshot(CaseDefinition definition, string location, bool completed = false)
        {
            var state = typeof(CaseState).GetConstructor(InternalConstructor, null,
                new[] { typeof(CaseDefinition) }, null).Invoke(new object[] { definition });
            typeof(CaseState).GetField("CurrentLocationId", InternalConstructor).SetValue(state, location);
            if (completed)
            {
                var actions = (IDictionary)typeof(CaseState).GetField("CompletedActions", InternalConstructor)
                    .GetValue(state);
                actions.Add("FIXTURE_VISIT", 1);
            }
            return (CaseSnapshot)typeof(CaseSnapshot).GetConstructor(InternalConstructor, null,
                new[] { typeof(CaseState), typeof(CaseDefinition) }, null)
                .Invoke(new[] { state, definition });
        }

        [TestCase("FIXTURE_OFFICE", "FIXTURE_VISIT", "FIXTURE_RETURN")]
        [TestCase("FIXTURE_HOME", "FIXTURE_RETURN", "FIXTURE_VISIT")]
        [TestCase("FIXTURE_ROOM", null, "FIXTURE_VISIT")]
        public void MovementListsFollowLocationWithoutWorldInteraction(string location, string visible, string hidden)
        {
            var definition = Fixture();
            var snapshot = Snapshot(definition, location);
            var evaluator = new TrabajoSocial.Domain.ConditionEvaluator();
            var service = ApplicationObject("ActionService", evaluator);
            var dossier = ApplicationObject("DossierService", evaluator);
            var view = Invoke(dossier, "GetView", snapshot, definition);
            var dossierIds = Ids(view.GetType().GetProperty("UnlockedActions").GetValue(view));
            var unlockedIds = Ids(Invoke(service, "GetUnlockedActions", snapshot, definition));
            var availableIds = Ids(Invoke(service, "GetAvailableActions", snapshot, definition));
            foreach (var ids in new[] { dossierIds, unlockedIds, availableIds })
            {
                Assert.That(ids, Does.Not.Contain(hidden));
                if (visible != null) Assert.That(ids, Does.Contain(visible));
            }
            Assert.That(dossierIds, Does.Contain("FIXTURE_WAIT"));
            Assert.That(Invoke(service, "GetAccess", definition.actions[0], snapshot).ToString(),
                Is.EqualTo("Available"));
        }

        [TestCase("unknown")]
        [TestCase("waiting")]
        [TestCase("completed")]
        public void PhysicalOriginDoesNotRevealNarrativelyBlockedMovement(string access)
        {
            var definition = Fixture();
            if (access == "unknown") definition.actions[0].conditions.Add(new ConditionDef
            {
                op = ConditionOps.HasFact, targetId = "FIXTURE_UNKNOWN_FACT"
            });
            if (access == "waiting") definition.actions[0].conditions.Add(new ConditionDef
            {
                op = ConditionOps.TimeAtLeast, valueInt = 60
            });
            var snapshot = Snapshot(definition, "FIXTURE_OFFICE", access == "completed");
            var evaluator = new TrabajoSocial.Domain.ConditionEvaluator();
            var view = Invoke(ApplicationObject("DossierService", evaluator), "GetView", snapshot, definition);
            Assert.That(Ids(view.GetType().GetProperty("UnlockedActions").GetValue(view)),
                Does.Not.Contain("FIXTURE_VISIT"));
        }

        [TestCase("FIXTURE_OFFICE", true)]
        [TestCase("FIXTURE_HOME", false)]
        public void InsufficientTimeMovementStillRequiresOrigin(string location, bool visible)
        {
            var definition = Fixture();
            definition.durationMinutes = 10;
            var snapshot = Snapshot(definition, location);
            var dossier = ApplicationObject("DossierService", new TrabajoSocial.Domain.ConditionEvaluator());
            var view = Invoke(dossier, "GetView", snapshot, definition);
            var entries = ((IEnumerable)view.GetType().GetProperty("UnlockedActions").GetValue(view))
                .Cast<object>().ToArray();
            Assert.That(Ids(entries).Contains("FIXTURE_VISIT"), Is.EqualTo(visible));
            if (visible)
            {
                var visit = entries.Single(entry => (string)entry.GetType().GetProperty("Id")
                    .GetValue(entry) == "FIXTURE_VISIT");
                Assert.That(visit.GetType().GetProperty("UnavailableReason").GetValue(visit),
                    Is.EqualTo("InsufficientTime"));
            }
        }

        [Test]
        public void WaitViewModelKeepsDescriptionAndSeparateRealCost()
        {
            var definition = Fixture();
            var snapshot = Snapshot(definition, "FIXTURE_OFFICE");
            var service = ApplicationObject("ActionService", new TrabajoSocial.Domain.ConditionEvaluator());
            var entry = ((IEnumerable)Invoke(service, "GetUnlockedActions", snapshot, definition)).Cast<object>()
                .Single(item => (string)item.GetType().GetProperty("Id").GetValue(item) == "FIXTURE_WAIT");
            Assert.That(entry.GetType().GetProperty("Title").GetValue(entry), Is.EqualTo("FIXTURE Esperar"));
            Assert.That(entry.GetType().GetProperty("Description").GetValue(entry),
                Is.EqualTo("FIXTURE description"));
            Assert.That(entry.GetType().GetProperty("CostMinutes").GetValue(entry), Is.EqualTo(30));
        }

        [TestCase("", false)]
        [TestCase("call", false)]
        [TestCase("message", false)]
        [TestCase("meeting", false)]
        [TestCase("FIXTURE_INVALID_CHANNEL", true)]
        [TestCase("Call", true)]
        [TestCase(null, true)]
        public void ChannelValidationUsesExactAllowedValues(string channel, bool invalid)
        {
            var definition = Fixture();
            definition.actions[0].channel = channel;
            var diagnostics = (IEnumerable)Invoke(ApplicationObject("ContentValidator"), "Validate", definition);
            var paths = diagnostics.Cast<Diagnostic>().Select(item => item.Path).ToArray();
            Assert.That(paths.Contains("actions[FIXTURE_VISIT].channel"), Is.EqualTo(invalid));
        }
    }
}
