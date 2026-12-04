namespace TrabajoSocial.Presentation.Ui
{
    public sealed class DialogueInputGate
    {
        bool armed;

        public void Reset()
        {
            armed = false;
        }

        // Pass true while held; observing a release after Reset arms the next fresh press.
        public bool CanAccept(bool keyDown, bool keyHeldSinceShow)
        {
            if (!keyHeldSinceShow) armed = true;
            if (!armed || !keyDown) return false;
            armed = false;
            return true;
        }
    }
}
