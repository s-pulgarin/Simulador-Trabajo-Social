using NUnit.Framework;
using TrabajoSocial.Presentation.Ui;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class TypewriterTimelineTests
    {
        [Test]
        public void DefaultSpeedRevealsThirtyFiveCharactersPerSecond()
        {
            var timeline = new TypewriterTimeline(new string('a', 70));
            for (var i = 0; i < 100; i++) timeline.Advance(0.01f);
            Assert.That(timeline.VisibleCharacters, Is.EqualTo(35).Within(1));
            Assert.That(timeline.IsComplete, Is.False);
        }

        [TestCase(",", 0.12f)]
        [TestCase(";", 0.18f)]
        [TestCase(":", 0.18f)]
        [TestCase(".", 0.28f)]
        [TestCase("!", 0.28f)]
        [TestCase("?", 0.28f)]
        [TestCase("…", 0.32f)]
        [TestCase("...", 0.32f)]
        [TestCase("\n", 0.2f)]
        public void PunctuationAddsOnePause(string punctuation, float pause)
        {
            var timeline = new TypewriterTimeline(punctuation + "a", 10f);
            timeline.Advance(punctuation.Length * 0.1f);
            Assert.That(timeline.VisibleCharacters, Is.EqualTo(punctuation.Length));
            timeline.Advance(pause + 0.09f);
            Assert.That(timeline.IsComplete, Is.False);
            timeline.Advance(0.011f);
            Assert.That(timeline.IsComplete, Is.True);
        }

        [Test]
        public void ClosingQuotesAndParenthesesDoNotAddAnotherPause()
        {
            var timeline = new TypewriterTimeline(".\")a", 10f);
            timeline.Advance(0.681f);
            Assert.That(timeline.IsComplete, Is.True);
        }

        [Test]
        public void CompleteIsSilentAndIdempotent()
        {
            var timeline = new TypewriterTimeline("FIXTURE, texto");
            timeline.Advance(0.1f);
            Assert.That(timeline.NewCharacters.Count, Is.GreaterThan(0));
            timeline.Complete();
            timeline.Complete();
            Assert.That(timeline.VisibleCharacters, Is.EqualTo(14));
            Assert.That(timeline.IsComplete, Is.True);
            Assert.That(timeline.NewCharacters, Is.Empty);
            timeline.Advance(5f);
            Assert.That(timeline.NewCharacters, Is.Empty);
        }

        [Test]
        public void TagsDoNotConsumeCharacterSlotsAndAdvanceReportsOnlyNewCharacters()
        {
            var timeline = new TypewriterTimeline("<b>ab</b>", 10f);
            timeline.Advance(0.1f);
            Assert.That(timeline.NewCharacters, Is.EqualTo(new[] { 'a' }));
            timeline.Advance(0.1f);
            Assert.That(timeline.VisibleCharacters, Is.EqualTo(2));
            Assert.That(timeline.NewCharacters, Is.EqualTo(new[] { 'b' }));
        }

        [TestCase("")]
        [TestCase(null)]
        [TestCase("<b></b>")]
        public void EmptyVisibleTextCompletesImmediately(string text)
        {
            var timeline = new TypewriterTimeline(text);
            Assert.That(timeline.IsComplete, Is.True);
            Assert.That(timeline.VisibleCharacters, Is.Zero);
        }

        [Test]
        public void FramePartitionDoesNotChangeTimeline()
        {
            var whole = new TypewriterTimeline("FIXTURE... texto, prueba");
            var frames = new TypewriterTimeline("FIXTURE... texto, prueba");
            whole.Advance(0.8f);
            for (var i = 0; i < 80; i++) frames.Advance(0.01f);
            Assert.That(frames.VisibleCharacters, Is.EqualTo(whole.VisibleCharacters));
        }
    }
}
