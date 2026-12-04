using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using TrabajoSocial.Application;
using UnityEngine;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    // Documento del informe: secciones numeradas con estado de completitud. Se usa en el expediente y en el informe final.
    public static class ReportDraftView
    {
        public static void Render(Transform parent, DossierViewModel view,
            Action<RectTransform> recommendationBody = null)
        {
            var draft = view.Selection;
            var labels = view.Facts.ToDictionary(f => f.Fact.Id, f => f.Fact.Text);
            foreach (var risk in view.Risks) labels[risk.Id] = risk.Label;

            var facts = view.Facts.Where(f => f.Selected).ToList();
            var body = Section(parent, 1, "Evidencias seleccionadas", facts.Count > 0);
            if (facts.Count == 0) Empty(body);
            foreach (var fact in facts)
            {
                var card = Card(body, CaseUiStyle.FactKindStrip(fact.Fact.Kind));
                var top = UiBuilder.RowOf(card, "Etiqueta", 12f);
                var kind = UiBuilder.Chip(top, CaseUiLabels.FactKind(fact.Fact.Kind),
                    CaseUiStyle.FactKindTint(fact.Fact.Kind), CaseUiStyle.FactKind(fact.Fact.Kind));
                kind.fontStyle = FontStyles.UpperCase | FontStyles.Bold;
                var source = UiBuilder.Text(top, "Fuente: " + CaseUiLabels.FactSourceLabel(fact.Fact.Kind,
                    fact.SourceName), UiTheme.Small, UiTheme.InkSoft);
                UiBuilder.Size(source, -1f, -1f, 1f);
                UiBuilder.Text(card, fact.Fact.Text, UiTheme.Body - 1f, UiTheme.Ink);
            }

            var risks = view.Risks.Where(r => r.Identified).ToList();
            body = Section(parent, 2, "Riesgos identificados", risks.Count > 0);
            if (risks.Count == 0) Empty(body);
            foreach (var risk in risks)
            {
                var card = Card(body, UiTheme.Alert);
                var row = UiBuilder.RowOf(card, "Riesgo", 14f);
                UiBuilder.Icon(row, UiIcon.Exclaim, 30f, UiTheme.Alert);
                var text = UiBuilder.Text(row, risk.Label, UiTheme.Body - 1f, UiTheme.Ink, true);
                UiBuilder.Size(text, -1f, -1f, 1f);
            }

            body = Section(parent, 3, "Relaciones", draft.Relations.Count > 0);
            if (draft.Relations.Count == 0) Empty(body);
            foreach (var relation in draft.Relations)
            {
                var card = Card(body, UiTheme.Secondary);
                var row = UiBuilder.RowOf(card, "Relación", 14f);
                var from = UiBuilder.Text(row, Label(labels, relation.FromId), UiTheme.Small + 1f, UiTheme.Ink);
                UiBuilder.Size(from, -1f, -1f, 1f);
                UiBuilder.Icon(row, UiIcon.Dash, 30f, UiTheme.Secondary);
                var to = UiBuilder.Text(row, Label(labels, relation.ToId), UiTheme.Small + 1f, UiTheme.Ink);
                UiBuilder.Size(to, -1f, -1f, 1f);
            }

            body = Section(parent, 4, "Prioridades", draft.Priorities.Count > 0);
            if (draft.Priorities.Count == 0) Empty(body);
            for (var i = 0; i < draft.Priorities.Count; i++)
            {
                var card = Card(body, UiTheme.Accent);
                var row = UiBuilder.RowOf(card, "Prioridad", 16f);
                Badge(row, (i + 1).ToString());
                var text = UiBuilder.Text(row, Label(labels, draft.Priorities[i]), UiTheme.Body - 1f, UiTheme.Ink);
                UiBuilder.Size(text, -1f, -1f, 1f);
            }

            var supports = view.Commitments.Concat(view.Resources).Where(s => s.Selected).ToList();
            body = Section(parent, 5, "Apoyos incluidos", supports.Count > 0);
            if (supports.Count == 0) Empty(body);
            foreach (var item in supports)
            {
                var card = Card(body, CaseUiStyle.Status(item.Status));
                var row = UiBuilder.RowOf(card, "Apoyo", 14f);
                var text = UiBuilder.Text(row, item.Label, UiTheme.Body - 1f, UiTheme.Ink);
                UiBuilder.Size(text, -1f, -1f, 1f);
                UiBuilder.Chip(row, CaseUiLabels.Status(item.Status), CaseUiStyle.StatusTint(item.Status),
                    CaseUiStyle.Status(item.Status), CaseUiStyle.StatusIcon(item.Status)).fontStyle =
                    FontStyles.UpperCase | FontStyles.Bold;
                if (!item.CountsAsEffectiveSupport)
                    UiBuilder.Text(card, "No cuenta como apoyo", UiTheme.Small, UiTheme.Alert);
            }

            var recommendation = view.Recommendations.FirstOrDefault(r => r.Id == draft.RecommendationId)?.Label;
            body = Section(parent, 6, "Recomendación", !string.IsNullOrEmpty(recommendation));
            if (recommendationBody != null) recommendationBody(body);
            else if (recommendation == null) Empty(body);
            else UiBuilder.Text(Card(body, UiTheme.Primary), "Recomendación: " + recommendation,
                UiTheme.Body - 1f, UiTheme.Ink, true);

            var followUps = view.FollowUps.Where(f => draft.FollowUpIds.Contains(f.Id)).ToList();
            body = Section(parent, 7, "Seguimientos", followUps.Count > 0);
            if (followUps.Count == 0) Empty(body);
            foreach (var item in followUps)
                UiBuilder.Text(Card(body, UiTheme.Secondary), item.Label, UiTheme.Body - 1f, UiTheme.Ink);

            if (draft.SelectedFactIds.Count == 0 || draft.IdentifiedRiskIds.Count == 0 ||
                draft.Priorities.Count == 0 || string.IsNullOrEmpty(draft.RecommendationId) ||
                draft.FollowUpIds.Count == 0)
            {
                var note = UiBuilder.Surface(parent, "Aviso", UiTheme.AccentTint);
                UiBuilder.Column(note, 0f, 20);
                UiBuilder.Outline(note, UiTheme.Accent);
                var row = UiBuilder.RowOf(note, "Aviso", 16f);
                UiBuilder.Icon(row, UiIcon.Exclaim, 34f, UiTheme.AccentDeep);
                var text = UiBuilder.Text(row, "Hay apartados sin completar. Puedes presentar el informe incompleto.",
                    UiTheme.Body - 1f, UiTheme.Ink);
                UiBuilder.Size(text, -1f, -1f, 1f);
            }
        }

        static RectTransform Section(Transform parent, int number, string title, bool complete)
        {
            UiBuilder.Spacer(parent, 8f);
            var header = UiBuilder.RowOf(parent, "Sección " + title, 14f);
            Badge(header, number.ToString());
            var text = UiBuilder.Text(header, title, UiTheme.Subheading, UiTheme.Primary, true);
            UiBuilder.Size(text, -1f, -1f, 1f);
            if (complete) UiBuilder.Icon(header, UiIcon.Check, 30f, UiTheme.Secondary);
            else UiBuilder.Icon(header, UiIcon.Dash, 30f, UiTheme.InkSoft);
            UiBuilder.Divider(parent, UiTheme.PaperLine, 2f);
            return UiBuilder.ColumnOf(parent, "Cuerpo " + title, 8f);
        }

        static void Badge(Transform parent, string number)
        {
            var badge = UiBuilder.Surface(parent, "Número", UiTheme.Primary);
            UiBuilder.Size(badge, 40f, 40f).minWidth = 40f;
            badge.GetComponent<LayoutElement>().minHeight = 40f;
            var text = UiBuilder.Text(badge, number, UiTheme.Small, UiTheme.Paper, true);
            text.alignment = TextAlignmentOptions.Center;
            UiBuilder.Place(text.rectTransform, Vector2.zero, Vector2.one);
        }

        static void Empty(Transform parent)
        {
            var row = UiBuilder.RowOf(parent, "Vacío", 10f);
            row.GetComponent<HorizontalLayoutGroup>().padding = new RectOffset(8, 0, 4, 4);
            UiBuilder.Text(row, "Sin completar", UiTheme.Small + 1f, UiTheme.Alert);
        }

        static RectTransform Card(Transform parent, Color strip)
        {
            var card = UiBuilder.Surface(parent, "Tarjeta", UiTheme.PaperCard);
            var column = UiBuilder.Column(card, 8f);
            column.padding = new RectOffset(26, 18, 14, 14);
            UiBuilder.Outline(card, UiTheme.PaperLine);
            Strip(card, strip);
            return card;
        }

        public static void Strip(RectTransform card, Color color)
        {
            var strip = UiBuilder.Surface(card, "Franja", color, false);
            strip.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            strip.anchorMin = Vector2.zero;
            strip.anchorMax = new Vector2(0f, 1f);
            strip.pivot = new Vector2(0f, 0.5f);
            strip.sizeDelta = new Vector2(7f, 0f);
            strip.GetComponent<Image>().raycastTarget = false;
        }

        static string Label(Dictionary<string, string> labels, string id) =>
            labels.TryGetValue(id, out var label) ? label : id;
    }
}
