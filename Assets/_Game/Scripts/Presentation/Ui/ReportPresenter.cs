using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Audio;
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

        protected override UiSkin Skin => UiSkin.Paper;
        protected override AudioCueId? OpenCue => AudioCueId.DocOpen;
        protected override AudioCueId? CloseCue => AudioCueId.DocClose;
        protected override Vector2 PanelMin => new Vector2(0.1f, 0.04f);
        protected override Vector2 PanelMax => new Vector2(0.9f, 0.96f);
        protected override float HeaderHeight => 100f;
        protected override float FooterHeight => 96f;
        protected override int ContentPadding => 44;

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
            HeaderTitle("Informe final", "Revisión y cierre del caso");
            UiBuilder.Chip(Header, "Borrador", UiTheme.Accent, UiTheme.Ink);
            var snapshot = Services.Session.GetSnapshot();
            if (snapshot.Status == CaseStatus.Closing && snapshot.RemainingMinutes == 0)
            {
                var banner = UiBuilder.Surface(Content, "Tiempo", UiTheme.AlertTint);
                UiBuilder.Column(banner, 0f, 20);
                UiBuilder.Outline(banner, UiTheme.Alert);
                var row = UiBuilder.RowOf(banner, "Fila", 16f);
                UiBuilder.Icon(row, UiIcon.Clock, 34f, UiTheme.Alert);
                var text = UiBuilder.Text(row, "Se agotó la ventana de tiempo: revisa tu plan y presenta el informe",
                    UiTheme.Body - 1f, UiTheme.Ink, true);
                UiBuilder.Size(text, -1f, -1f, 1f);
            }
            var view = Services.Dossier.GetView(snapshot, Services.Definition);
            if (confirming)
            {
                UiBuilder.Spacer(Content, 60f);
                ConfirmDialog.Create(Content, "Una vez presentado no podrás modificar el informe", Submit, () =>
                {
                    confirming = false;
                    Refresh();
                }, Skin);
                return;
            }
            ReportDraftView.Render(Content, view, body =>
            {
                foreach (var item in view.Recommendations)
                {
                    var id = item.Id;
                    ToggleRow.Create(body, item.Label, view.Selection.RecommendationId == id,
                        selected => Execute(new SetRecommendationCommand(selected ? id : "")), Skin);
                }
            });
            FooterButton("Volver", Close, Skin.Secondary);
            FooterButton("Editar expediente", () =>
            {
                Close();
                dossier.Open();
            }, Skin.Secondary).interactable = dossier != null;
            FooterButton("Presentar informe", () =>
            {
                confirming = true;
                Refresh();
                Scroll.verticalNormalizedPosition = 1f;
            }, Skin.Primary).interactable = results != null;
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
