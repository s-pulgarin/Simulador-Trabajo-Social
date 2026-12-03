using System.Collections.Generic;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Ui;

namespace TrabajoSocial.Tests
{
    public sealed class FixtureC3UiTests
    {
        sealed class FixtureSettingsStore : ISettingsStore
        {
            readonly Dictionary<string, float> values = new Dictionary<string, float>();

            public float Read(string key, float fallback) =>
                values.TryGetValue(key, out var value) ? value : fallback;

            public void Write(string key, float value) => values[key] = value;
        }

        [TestCase("safety", "Seguridad")]
        [TestCase("care", "Cuidados")]
        [TestCase("autonomy", "Autonomía")]
        [TestCase("analysis", "Análisis")]
        [TestCase("intervention", "Intervención")]
        public void DimensionLabels(string id, string expected)
        {
            Assert.That(CaseUiLabels.Dimension(id), Is.EqualTo(expected));
        }

        [TestCase("satisfactory", "Satisfactorio")]
        [TestCase("partial", "Parcial")]
        [TestCase("insufficient", "Insuficiente")]
        public void ResultLabels(string id, string expected)
        {
            Assert.That(CaseUiLabels.Result(id), Is.EqualTo(expected));
        }

        [TestCase("pending", "Pendiente")]
        [TestCase("conditional", "Condicionado")]
        [TestCase("confirmed", "Confirmado")]
        [TestCase("rejected", "Rechazado")]
        public void SupportLabels(string id, string expected)
        {
            Assert.That(CaseUiLabels.Status(id), Is.EqualTo(expected));
        }

        [TestCase(Outcome.Favorable, "Favorable")]
        [TestCase(Outcome.Partial, "Parcial")]
        [TestCase(Outcome.Insufficient, "Insuficiente")]
        public void OutcomeLabels(Outcome value, string expected)
        {
            Assert.That(CaseUiLabels.OutcomeLabel(value), Is.EqualTo(expected));
        }

        [TestCase(CaseStatus.Active, false)]
        [TestCase(CaseStatus.Closing, true)]
        [TestCase(CaseStatus.Finished, false)]
        public void ClosingAccessOnlyVisibleDuringClosing(CaseStatus status, bool expected)
        {
            Assert.That(CaseUiLabels.CanCloseCase(status), Is.EqualTo(expected));
        }

        [TestCase(0, -1, "FIXTURE_A,FIXTURE_B,FIXTURE_C")]
        [TestCase(2, 1, "FIXTURE_A,FIXTURE_B,FIXTURE_C")]
        [TestCase(1, -1, "FIXTURE_B,FIXTURE_A,FIXTURE_C")]
        [TestCase(1, 1, "FIXTURE_A,FIXTURE_C,FIXTURE_B")]
        public void MovingPriorityPreservesItemsAndOriginal(int index, int offset, string expected)
        {
            var original = new[] { "FIXTURE_A", "FIXTURE_B", "FIXTURE_C" };
            Assert.That(string.Join(",", CaseUiLabels.MovePriority(original, index, offset)), Is.EqualTo(expected));
            Assert.That(original, Is.EqualTo(new[] { "FIXTURE_A", "FIXTURE_B", "FIXTURE_C" }));
        }

        [Test]
        public void SettingsRoundTripThroughInjectedStore()
        {
            var store = new FixtureSettingsStore();
            var settings = new GameSettings();
            settings.Load(store);
            settings.Volume = 0.35f;
            settings.TextScale = 1.25f;
            settings.ContentWarningAccepted = true;
            var restored = new GameSettings();
            restored.Load(store);
            Assert.That(restored.Volume, Is.EqualTo(0.35f).Within(0.001f));
            Assert.That(restored.TextScale, Is.EqualTo(1.25f).Within(0.001f));
            Assert.That(restored.ContentWarningAccepted, Is.False);
        }

        [Test]
        public void SettingsClampBeforePersistingAndNotifyScaleListeners()
        {
            var store = new FixtureSettingsStore();
            var settings = new GameSettings();
            settings.Load(store);
            var observed = 0f;
            settings.TextScaleChanged += value => observed = value;
            settings.Volume = -1f;
            settings.TextScale = 5f;
            Assert.That(observed, Is.EqualTo(1.4f).Within(0.001f));
            var restored = new GameSettings();
            restored.Load(store);
            Assert.That(restored.Volume, Is.Zero);
            Assert.That(restored.TextScale, Is.EqualTo(1.4f).Within(0.001f));
        }
    }
}
