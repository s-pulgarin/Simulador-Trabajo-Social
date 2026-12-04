using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Audio;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class InterconsultaPresenter : ScrollModalPresenter
    {
        [SerializeField] TextAsset interconsulta;
        public override int Priority => 20;
        protected override UiSkin Skin => UiSkin.Paper;
        protected override AudioCueId? OpenCue => AudioCueId.DocOpen;
        protected override AudioCueId? CloseCue => AudioCueId.DocClose;
        protected override Vector2 PanelMin => new Vector2(0.27f, 0.06f);
        protected override Vector2 PanelMax => new Vector2(0.73f, 0.94f);
        protected override float HeaderHeight => 118f;
        protected override float FooterHeight => 104f;
        protected override int ContentPadding => 56;

        protected override void Render()
        {
            HeaderTitle("Hoja de interconsulta", "Documento clínico");
            Write(interconsulta != null ? interconsulta.text : string.Empty);
            FooterButton("Comenzar intervención", Close, Skin.Primary);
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
