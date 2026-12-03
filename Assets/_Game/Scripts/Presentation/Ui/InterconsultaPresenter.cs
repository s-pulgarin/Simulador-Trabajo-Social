using TrabajoSocial.Presentation.Composition;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class InterconsultaPresenter : ScrollModalPresenter
    {
        [SerializeField] TextAsset interconsulta;
        public override int Priority => 20;

        protected override void Render()
        {
            UiBuilder.Text(Content, "Interconsulta", 36f);
            UiBuilder.Text(Content, interconsulta != null ? interconsulta.text : string.Empty);
            UiBuilder.Button(Content, "Comenzar/Cerrar", Close);
        }

        public override void BindContext(GameBootstrapper root)
        {
            base.BindContext(root);
            ShowInitial();
        }

        void ShowInitial()
        {
            if (Services == null || Bootstrapper?.Flow == null || interconsulta == null) return;
            var state = Bootstrapper.Flow.Presentation;
            if (state.InterconsultaShown || Services.Modals.MovementBlocked ||
                Services.Session.GetSnapshot().CurrentLocationId != Services.Definition.startLocationId) return;
            Open();
            if (IsOpen) state.MarkInterconsultaShown();
        }

        protected override void Update()
        {
            base.Update();
            ShowInitial();
        }
    }
}
