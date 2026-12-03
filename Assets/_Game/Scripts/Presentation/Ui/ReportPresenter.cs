using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Interaction;
using TrabajoSocial.Presentation.Ui.Widgets;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class ReportPresenter : ScrollModalPresenter, IClosingFlow
    {
        [SerializeField] DossierPresenter dossier;
        [SerializeField] ResultsPresenter results;
        CaseSession observed;
        bool timeoutShown;
        bool confirming;
        bool submitting;

        protected override void StateChanged(CaseSnapshot snapshot)
        {
            if (observed != Services.Session)
            {
                observed = Services.Session;
                timeoutShown = false;
            }
            if (IsOpen && !submitting) Refresh();
        }

        protected override void Update()
        {
            base.Update();
            if (Services == null || timeoutShown || Services.Modals.MovementBlocked) return;
            var snapshot = Services.Session.GetSnapshot();
            if (snapshot.Status != CaseStatus.Closing || snapshot.RemainingMinutes > 0 ||
                !string.IsNullOrEmpty(snapshot.ActiveDialogueId)) return;
            Open();
            if (IsOpen) timeoutShown = true;
        }

        public override void Open()
        {
            if (Services == null || Services.Session.GetSnapshot().Status == CaseStatus.Finished) return;
            confirming = false;
            base.Open();
        }

        protected override void Render()
        {
            UiBuilder.Text(Content, "Revisión y cierre del caso", 36f);
            var snapshot = Services.Session.GetSnapshot();
            if (snapshot.Status == CaseStatus.Closing && snapshot.RemainingMinutes == 0)
                UiBuilder.Text(Content, "Se agotó la ventana de tiempo: revisa tu plan y presenta el informe");
            var view = Services.Dossier.GetView(snapshot, Services.Definition);
            ReportDraftView.Render(Content, view);
            if (confirming)
            {
                ConfirmDialog.Create(Content, "Una vez presentado no podrás modificar el informe", Submit, () =>
                {
                    confirming = false;
                    Refresh();
                });
                return;
            }
            UiBuilder.Text(Content, "Recomendación", 30f);
            foreach (var item in view.Recommendations)
                ToggleRow.Create(Content, item.Label, view.Selection.RecommendationId == item.Id,
                    selected => Execute(new SetRecommendationCommand(selected ? item.Id : "")));
            UiBuilder.Button(Content, "Editar expediente", () =>
            {
                Close();
                dossier.Open();
            }).interactable = dossier != null;
            UiBuilder.Button(Content, "Presentar informe", () =>
            {
                confirming = true;
                Refresh();
            }).interactable = results != null;
            UiBuilder.Button(Content, "Volver", Close);
        }

        void Submit()
        {
            if (submitting) return;
            submitting = true;
            try
            {
                var snapshot = Services.Session.GetSnapshot();
                if (!string.IsNullOrEmpty(snapshot.ActiveDialogueId))
                {
                    NotifyError("Termina la entrevista antes de presentar el informe.");
                    return;
                }
                if (snapshot.Status == CaseStatus.Active)
                {
                    var begin = Services.Session.Execute(new BeginClosingCommand());
                    if (!begin.Success)
                    {
                        NotifyError(begin.Error);
                        return;
                    }
                }
                var result = Services.Session.Execute(new SubmitReportCommand());
                if (!result.Success)
                {
                    NotifyError(result.Error);
                    return;
                }
                var evaluation = Services.Evaluation.Evaluate(result.Snapshot, Services.Definition);
                Close();
                results.Show(evaluation);
            }
            finally
            {
                submitting = false;
            }
        }
    }
}
