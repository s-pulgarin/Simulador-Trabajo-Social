using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Audio;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class EventMessagePresenter : ScrollModalPresenter
    {
        PendingEvent current;
        protected override AudioCueId? OpenCue => AudioCueId.Event;
        public override int Priority => 10;
        protected override Vector2 PanelMin => new Vector2(0.31f, 0.26f);
        protected override Vector2 PanelMax => new Vector2(0.69f, 0.74f);
        protected override float HeaderHeight => 118f;
        protected override float FooterHeight => 104f;

        protected override void Render()
        {
            HeaderTitle(string.IsNullOrWhiteSpace(current?.Title) ? "Mensaje" : current.Title, "Aviso del caso");
            Write(current?.Text ?? string.Empty);
            FooterButton("Cerrar", Close, Skin.Primary);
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
