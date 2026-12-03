using System;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Ui;

namespace TrabajoSocial.Tests
{
    public sealed class FixtureC2UiTests
    {
        [TestCase(0, "00:00")]
        [TestCase(480, "08:00")]
        [TestCase(605, "10:05")]
        [TestCase(1439, "23:59")]
        [TestCase(1440, "00:00")]
        [TestCase(-1, "23:59")]
        public void ClockUsesTwentyFourHourTime(int minute, string expected)
        {
            Assert.That(ClockFormatter.Format(minute), Is.EqualTo(expected));
        }

        [TestCase(TrustLevel.VeryLow, 1)]
        [TestCase(TrustLevel.Low, 2)]
        [TestCase(TrustLevel.Medium, 3)]
        [TestCase(TrustLevel.High, 4)]
        [TestCase(TrustLevel.VeryHigh, 5)]
        public void EachTrustLevelHasOneDistinctSegmentCount(TrustLevel level, int expected)
        {
            Assert.That(TrustBarMapper.Segments(level), Is.EqualTo(expected));
        }

        [Test]
        public void DialogueViewKeepsTrustSeparateFromSpeakerAndNarrative()
        {
            var definition = FixtureCaseFactory.Create();
            definition.characters[0].initialTrust = 87;
            var evaluator = new ConditionEvaluator();
            var session = new CaseSession(definition, evaluator, new EffectApplier(evaluator), new CaseClock());
            Assert.That(session.Execute(new PerformActionCommand("INV03")).Success, Is.True);
            var view = new DialogueService(evaluator).GetView(session.GetSnapshot(), definition);
            Assert.That(view.SpeakerName, Is.EqualTo("FIXTURE person"));
            Assert.That(view.Text, Is.EqualTo("FIXTURE text"));
            Assert.That(view.TrustLevel, Is.EqualTo(TrustLevel.VeryHigh));
            foreach (TrustLevel level in Enum.GetValues(typeof(TrustLevel)))
            {
                Assert.That(TrustBarMapper.Label(level), Does.Not.Match(@"\d"));
                Assert.That(TrustBarMapper.Label(level), Does.StartWith("Confianza"));
            }
        }
    }
}
