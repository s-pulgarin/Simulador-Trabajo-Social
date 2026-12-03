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
            UiBuilder.Text(Content, "Pausa", 36f);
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
                });
                return;
            }
            UiBuilder.Button(Content, "Reanudar", Close);
            UiBuilder.Button(Content, "Configuración", () =>
            {
                Close();
                settings.Show(Open);
            }).interactable = settings != null;
            if (CaseUiLabels.CanCloseCase(Services.Session.GetSnapshot().Status))
                UiBuilder.Button(Content, "Cerrar caso", () =>
                {
                    Close();
                    report.Open();
                }).interactable = report != null;
            UiBuilder.Button(Content, "Volver al menú", () =>
            {
                confirming = true;
                Refresh();
            });
        }
    }
}
