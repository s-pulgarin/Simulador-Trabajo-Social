using NUnit.Framework;
using TrabajoSocial.Presentation.Ui;

namespace TrabajoSocial.Editor.Tests
{
    public sealed class DialogueInputGateTests
    {
        [Test]
        public void HeldOpeningPressCannotCompleteText()
        {
            var gate = new DialogueInputGate();
            gate.Reset();
            Assert.That(gate.CanAccept(true, true), Is.False);
            Assert.That(gate.CanAccept(false, true), Is.False);
            Assert.That(gate.CanAccept(false, false), Is.False);
            Assert.That(gate.CanAccept(true, true), Is.True);
        }

        [Test]
        public void ResetAtNewNodeRequiresAnotherRelease()
        {
            var gate = new DialogueInputGate();
            gate.CanAccept(false, false);
            Assert.That(gate.CanAccept(true, true), Is.True);
            gate.Reset();
            Assert.That(gate.CanAccept(true, true), Is.False);
            Assert.That(gate.CanAccept(false, true), Is.False);
            gate.CanAccept(false, false);
            Assert.That(gate.CanAccept(true, true), Is.True);
        }

        [Test]
        public void CompletingTextCannotAlsoContinueWithoutAFreshPress()
        {
            var gate = new DialogueInputGate();
            gate.CanAccept(false, false);
            Assert.That(gate.CanAccept(true, true), Is.True);
            Assert.That(gate.CanAccept(true, true), Is.False);
            gate.CanAccept(false, false);
            Assert.That(gate.CanAccept(false, false), Is.False);
            Assert.That(gate.CanAccept(true, true), Is.True);
        }
    }
}
