using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Player;
using TrabajoSocial.Presentation.Ui.Widgets;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class PausePresenter : ScrollModalPresenter
    {
        [SerializeField] PlayerInputReader input;
        [SerializeField] SettingsPresenter settings;
        [SerializeField] ReportPresenter report;
        bool confirming;
        protected override Vector2 PanelMin => new Vector2(0.34f, 0.3f);
        protected override Vector2 PanelMax => new Vector2(0.66f, 0.7f);
        protected override float HeaderHeight => 118f;

        protected override void OnEnable()
        {
            base.OnEnable();
            if (input != null) input.PauseRequested += Toggle;
        }

        protected override void OnDisable()
        {
            if (input != null) input.PauseRequested -= Toggle;
            base.OnDisable();
        }

        void Toggle()
        {
            if (Services == null || EscapeHandledThisFrame || IsOpen || Services.Modals.MovementBlocked) return;
            if (Services.Session.GetSnapshot().Status == CaseStatus.Finished) return;
            confirming = false;
            Open();
        }

        protected override void Render()
        {
            HeaderTitle("Pausa", "Caso en curso");
            if (confirming)
            {
                ConfirmDialog.Create(Content, "¿Volver al menú? Se perderá el progreso de esta partida.", () =>
                {
                    Close();
                    Bootstrapper.Flow.ReturnToMenu();
                }, () =>
                {
                    confirming = false;
                    Refresh();
                }, Skin);
                return;
            }
            UiBuilder.Button(Content, "Reanudar", Close, Skin.Primary);
            UiBuilder.Button(Content, "Configuración", () =>
            {
                Close();
                settings.Show(Open);
            }, Skin.Secondary).interactable = settings != null;
            if (CaseUiLabels.CanCloseCase(Services.Session.GetSnapshot().Status))
                UiBuilder.Button(Content, "Cerrar caso", () =>
                {
                    Close();
                    report.Open();
                }, Skin.Secondary).interactable = report != null;
            UiBuilder.Button(Content, "Volver al menú", () =>
            {
                confirming = true;
                Refresh();
            }, Skin.Secondary);
        }
    }
}
