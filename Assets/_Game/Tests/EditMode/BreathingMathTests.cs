using System;
using System.Reflection;
using NUnit.Framework;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class BreathingMathTests
    {
        static readonly MethodInfo Offset = Type.GetType(
            "TrabajoSocial.Presentation.Characters.BreathingMath, TrabajoSocial.Presentation", true)
            .GetMethod("Offset01");

        static float Sample(float time, float phase, float period)
        {
            return (float)Offset.Invoke(null, new object[] { time, phase, period });
        }

        [Test]
        public void FIXTURE_OffsetStaysWithinUnitRange()
        {
            for (var i = -1000; i <= 1000; i++)
                Assert.That(Sample(i * 0.13f, 1.3f, 4.8f), Is.InRange(-1f, 1f));
        }

        [TestCase(4f)]
        [TestCase(4.8f)]
        public void FIXTURE_OffsetRepeatsAfterOnePeriod(float period)
        {
            Assert.That(Sample(0.7f + period, 1.3f, period),
                Is.EqualTo(Sample(0.7f, 1.3f, period)).Within(0.00001f));
        }

        [Test]
        public void FIXTURE_DifferentPhasesGiveDifferentValues()
        {
            Assert.That(Math.Abs(Sample(0f, 0f, 4f) - Sample(0f, 1.3f, 4f)), Is.GreaterThan(0.5f));
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        public void FIXTURE_InvalidPeriodDisablesOffset(float period)
        {
            Assert.That(Sample(1f, 1.3f, period), Is.Zero);
        }
    }
}
