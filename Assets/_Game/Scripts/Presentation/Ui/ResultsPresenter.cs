using TrabajoSocial.Application;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class ResultsPresenter : ScrollModalPresenter
    {
        EvaluationResult evaluation;
        public override int Priority => 200;

        public void Show(EvaluationResult result)
        {
            evaluation = result;
            Open();
        }

        protected override void Render()
        {
            UiBuilder.Text(Content, "Resultados", 36f);
            if (evaluation == null) return;
            UiBuilder.Text(Content, "Desenlace: " + CaseUiLabels.OutcomeLabel(evaluation.Outcome), 32f);
            UiBuilder.Text(Content, "Valoración del plan presentado según la rúbrica del caso.");
            foreach (var dimension in evaluation.Dimensions)
                UiBuilder.Text(Content, CaseUiLabels.Dimension(dimension.DimensionId) + ": " +
                    CaseUiLabels.Result(dimension.Result) + "\n" + dimension.Feedback);
            UiBuilder.Text(Content, "Fortalezas", 30f);
            foreach (var text in evaluation.Strengths) UiBuilder.Text(Content, "- " + text);
            UiBuilder.Text(Content, "Omisiones", 30f);
            foreach (var text in evaluation.Omissions) UiBuilder.Text(Content, "- " + text);
            UiBuilder.Text(Content, "Reglas críticas activadas", 30f);
            if (evaluation.TriggeredCriticalRules.Count == 0) UiBuilder.Text(Content, "Ninguna");
            foreach (var rule in evaluation.TriggeredCriticalRules)
                UiBuilder.Text(Content, rule.Id + ": " + rule.Feedback);
            UiBuilder.Button(Content, "Repetir caso", () =>
            {
                Close();
                Bootstrapper.Flow.RestartCase();
            });
            UiBuilder.Button(Content, "Volver al menú", () =>
            {
                Close();
                Bootstrapper.Flow.ReturnToMenu();
            });
        }

        protected override void Update() { }
    }
}
