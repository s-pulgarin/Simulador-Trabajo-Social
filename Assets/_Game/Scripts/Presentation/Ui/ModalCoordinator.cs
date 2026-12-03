namespace TrabajoSocial.Presentation.Ui
{
    public sealed class ModalCoordinator
    {
        ModalPresenterBase current;

        public bool TryOpen(ModalPresenterBase presenter, int priority)
        {
            if (current == presenter) return true;
            if (current != null)
            {
                if (current.Priority >= priority) return false;
                current.Close();
                if (current != null) return false;
            }
            current = presenter;
            return true;
        }

        public void Release(ModalPresenterBase presenter)
        {
            if (current == presenter) current = null;
        }
    }
}
