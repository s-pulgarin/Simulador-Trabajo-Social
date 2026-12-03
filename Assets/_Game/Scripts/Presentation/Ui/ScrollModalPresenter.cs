using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Composition;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    public abstract class ScrollModalPresenter : ModalPresenterBase, IGameContextConsumer
    {
        protected RectTransform Content { get; private set; }
        protected GameBootstrapper Bootstrapper { get; private set; }

        public virtual void BindContext(GameBootstrapper root) => Bootstrapper = root;

        protected override void BuildPanel()
        {
            var scroll = UiBuilder.ScrollList(Panel, "Contenido");
            UiBuilder.Place((RectTransform)scroll.transform, Vector2.zero, Vector2.one, 16f);
            Content = scroll.content;
        }

        protected abstract void Render();

        public override void Open()
        {
            base.Open();
            if (IsOpen) Refresh();
        }

        protected void Refresh()
        {
            Clear(Content);
            Render();
            ApplyTextScale(TextScale);
        }

        protected override void StateChanged(CaseSnapshot snapshot)
        {
            if (IsOpen) Refresh();
        }

        protected void Execute(ICaseCommand command)
        {
            var result = Services.Session.Execute(command);
            if (!result.Success) NotifyError(result.Error);
        }
    }
}
