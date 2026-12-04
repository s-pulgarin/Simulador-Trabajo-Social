using System.Collections.Generic;
using TMPro;
using TrabajoSocial.Application;
using UnityEngine;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class ResultsPresenter : ScrollModalPresenter
    {
        EvaluationResult evaluation;
        public override int Priority => 200;
        protected override UiSkin Skin => UiSkin.Paper;
        protected override Vector2 PanelMin => new Vector2(0.1f, 0.04f);
        protected override Vector2 PanelMax => new Vector2(0.9f, 0.96f);
        protected override float HeaderHeight => 100f;
        protected override float FooterHeight => 96f;
        protected override int ContentPadding => 44;

        public void Show(EvaluationResult result)
        {
            evaluation = result;
            Open();
        }

        protected override void Render()
        {
            HeaderTitle("Resultados", "Valoración del plan presentado");
            if (evaluation == null) return;
            RenderOutcome(CaseUiStyle.OutcomeKey(evaluation.Outcome));
            Section("Dimensiones evaluadas");
            var columns = UiBuilder.RowOf(Content, "Dimensiones", 22f, TextAnchor.UpperLeft);
            var first = UiBuilder.ColumnOf(columns, "Izquierda", 22f);
            var second = UiBuilder.ColumnOf(columns, "Derecha", 22f);
            UiBuilder.Size(first, -1f, -1f, 1f);
            UiBuilder.Size(second, -1f, -1f, 1f);
            var index = 0;
            foreach (var dimension in evaluation.Dimensions)
                DimensionCard(index++ % 2 == 0 ? first : second, dimension);
            Section("Fortalezas");
            Bullets(evaluation.Strengths, UiIcon.Check, UiTheme.Secondary, "Sin fortalezas destacadas.");
            Section("Omisiones");
            Bullets(evaluation.Omissions, UiIcon.Dash, UiTheme.AccentDeep, "Sin omisiones relevantes.");
            Section("Errores críticos");
            var none = evaluation.TriggeredCriticalRules.Count == 0;
            var critical = UiBuilder.Surface(Content, "Críticos", none ? UiTheme.SecondaryTint : UiTheme.AlertTint);
            UiBuilder.Column(critical, 10f, 22);
            UiBuilder.Outline(critical, none ? UiTheme.Secondary : UiTheme.Alert);
            if (none) IconLine(critical, UiIcon.Check, UiTheme.Secondary, "Ninguno");
            foreach (var rule in evaluation.TriggeredCriticalRules)
                IconLine(critical, UiIcon.Exclaim, UiTheme.Alert, rule.Feedback);
            FooterButton("Volver al menú", () =>
            {
                Close();
                Bootstrapper.Flow.ReturnToMenu();
            }, Skin.Secondary);
            FooterButton("Repetir caso", () =>
            {
                Close();
                Bootstrapper.Flow.RestartCase();
            }, Skin.Primary);
        }

        void RenderOutcome(string key)
        {
            var color = CaseUiStyle.Level(key);
            var tint = key == "satisfactory" ? UiTheme.SecondaryTint : key == "partial" ? UiTheme.AccentTint :
                UiTheme.AlertTint;
            var banner = UiBuilder.Surface(Content, "Desenlace", tint);
            UiBuilder.Column(banner, 0f, 28);
            UiBuilder.Outline(banner, CaseUiStyle.LevelStrip(key), true);
            var row = UiBuilder.RowOf(banner, "Fila", 28f);
            var disc = UiBuilder.Surface(row, "Medalla", CaseUiStyle.LevelStrip(key), false);
            disc.GetComponent<Image>().sprite = UiSprites.Icon(UiIcon.Circle);
            var discLayout = UiBuilder.Size(disc, 112f, 112f);
            discLayout.minWidth = 112f;
            discLayout.minHeight = 112f;
            var glyph = UiBuilder.Icon(disc, CaseUiStyle.LevelIcon(key), 64f,
                key == "partial" ? UiTheme.Ink : UiTheme.Paper);
            var glyphRect = glyph.rectTransform;
            glyphRect.gameObject.GetComponent<LayoutElement>().ignoreLayout = true;
            glyphRect.anchorMin = glyphRect.anchorMax = new Vector2(0.5f, 0.5f);
            glyphRect.sizeDelta = new Vector2(64f, 64f);
            glyphRect.anchoredPosition = Vector2.zero;
            var column = UiBuilder.ColumnOf(row, "Texto", 6f);
            UiBuilder.Size(column, -1f, -1f, 1f);
            var title = UiBuilder.Text(column, "Desenlace: " + CaseUiLabels.OutcomeLabel(evaluation.Outcome),
                UiTheme.Title + 8f, color, true);
            title.textWrappingMode = TextWrappingModes.NoWrap;
            UiBuilder.Text(column, "Valoración del plan presentado según la rúbrica del caso.", UiTheme.Body,
                UiTheme.InkSoft);
        }

        void DimensionCard(Transform parent, DimensionResult dimension)
        {
            var color = CaseUiStyle.Level(dimension.Result);
            var card = UiBuilder.Surface(parent, "Dimensión", UiTheme.PaperCard);
            var layout = UiBuilder.Column(card, 10f);
            layout.padding = new RectOffset(30, 22, 20, 22);
            UiBuilder.Outline(card, UiTheme.PaperLine);
            ReportDraftView.Strip(card, CaseUiStyle.LevelStrip(dimension.Result));
            var row = UiBuilder.RowOf(card, "Título", 14f);
            UiBuilder.Icon(row, CaseUiStyle.LevelIcon(dimension.Result), 38f, color);
            var title = UiBuilder.Text(row, CaseUiLabels.Dimension(dimension.DimensionId) + ": " +
                CaseUiLabels.Result(dimension.Result), UiTheme.Subheading, color, true);
            UiBuilder.Size(title, -1f, -1f, 1f);
            UiBuilder.Text(card, dimension.Feedback, UiTheme.Body - 2f, UiTheme.Ink);
        }

        void Section(string title)
        {
            UiBuilder.Spacer(Content, 6f);
            Write(title, UiText.Subheading);
            UiBuilder.Divider(Content, UiTheme.PaperLine, 2f);
        }

        void Bullets(IEnumerable<string> items, UiIcon icon, Color color, string empty)
        {
            var any = false;
            foreach (var text in items)
            {
                any = true;
                IconLine(Content, icon, color, text);
            }
            if (!any) Write(empty, UiText.Small);
        }

        static void IconLine(Transform parent, UiIcon icon, Color color, string value)
        {
            var row = UiBuilder.RowOf(parent, "Línea", 14f, TextAnchor.UpperLeft);
            UiBuilder.Icon(row, icon, 28f, color);
            var text = UiBuilder.Text(row, value, UiTheme.Body - 2f, UiTheme.Ink);
            UiBuilder.Size(text, -1f, -1f, 1f);
        }

        protected override void Update() { }
    }
}
