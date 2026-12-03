using TrabajoSocial.Domain;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class EventMessagePresenter : ScrollModalPresenter
    {
        PendingEvent current;
        public override int Priority => 10;

        protected override void Render()
        {
            UiBuilder.Text(Content, "Mensaje", 36f);
            UiBuilder.Text(Content, current?.Text ?? string.Empty);
            UiBuilder.Button(Content, "Cerrar", Close);
        }

        protected override void Update()
        {
            base.Update();
            if (IsOpen || Services == null || Bootstrapper?.Flow == null ||
                Services.Modals.MovementBlocked) return;
            if (!Bootstrapper.Flow.Presentation.InterconsultaShown) return;
            var snapshot = Services.Session.GetSnapshot();
            if (!string.IsNullOrEmpty(snapshot.ActiveDialogueId)) return;
            current = Bootstrapper.Flow.Presentation.NextEvent(snapshot);
            if (current == null) return;
            Open();
            if (IsOpen) Bootstrapper.Flow.Presentation.MarkEventShown(current.Id);
        }
    }
}
