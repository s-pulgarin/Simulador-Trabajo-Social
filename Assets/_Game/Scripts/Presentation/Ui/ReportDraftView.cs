using System.Linq;
using TrabajoSocial.Application;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    public static class ReportDraftView
    {
        public static void Render(Transform parent, DossierViewModel view)
        {
            var draft = view.Selection;
            UiBuilder.Text(parent, "Evidencias seleccionadas");
            foreach (var fact in view.Facts.Where(f => f.Selected))
            {
                UiBuilder.Text(parent, fact.Fact.Text + "\nFuente: " +
                    CaseUiLabels.FactSourceLabel(fact.Fact.Kind, fact.SourceName));
            }
            UiBuilder.Text(parent, "Riesgos identificados");
            foreach (var risk in view.Risks.Where(r => r.Identified)) UiBuilder.Text(parent, risk.Label);
            var labels = view.Facts.ToDictionary(f => f.Fact.Id, f => f.Fact.Text);
            foreach (var risk in view.Risks) labels[risk.Id] = risk.Label;
            UiBuilder.Text(parent, "Relaciones");
            foreach (var relation in draft.Relations)
                UiBuilder.Text(parent, Label(labels, relation.FromId) + " ↔ " + Label(labels, relation.ToId));
            UiBuilder.Text(parent, "Prioridades");
            for (var i = 0; i < draft.Priorities.Count; i++)
                UiBuilder.Text(parent, (i + 1) + ". " + Label(labels, draft.Priorities[i]));
            UiBuilder.Text(parent, "Apoyos incluidos");
            foreach (var item in view.Commitments.Concat(view.Resources).Where(s => s.Selected))
                UiBuilder.Text(parent, item.Label + " · " + CaseUiLabels.Status(item.Status) +
                    (item.CountsAsEffectiveSupport ? "" : " · No cuenta como apoyo"));
            var recommendation = view.Recommendations.FirstOrDefault(r => r.Id == draft.RecommendationId)?.Label;
            UiBuilder.Text(parent, "Recomendación: " + (recommendation ?? "Sin seleccionar"));
            UiBuilder.Text(parent, "Seguimientos");
            foreach (var item in view.FollowUps.Where(f => draft.FollowUpIds.Contains(f.Id)))
                UiBuilder.Text(parent, item.Label);
            if (draft.SelectedFactIds.Count == 0 || draft.IdentifiedRiskIds.Count == 0 ||
                draft.Priorities.Count == 0 || string.IsNullOrEmpty(draft.RecommendationId) ||
                draft.FollowUpIds.Count == 0)
                UiBuilder.Text(parent, "Hay apartados sin completar. Puedes presentar el informe incompleto.");
        }

        static string Label(System.Collections.Generic.Dictionary<string, string> labels, string id) =>
            labels.TryGetValue(id, out var label) ? label : id;
    }
}
