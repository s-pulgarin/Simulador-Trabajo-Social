using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;
using TrabajoSocial.Application;
using TrabajoSocial.Presentation.Interaction;
using TrabajoSocial.Presentation.Player;
using TrabajoSocial.Presentation.Ui.Widgets;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class DossierPresenter : ScrollModalPresenter, IDossierPresenter
    {
        [SerializeField] PlayerInputReader input;
        int tab;
        string relationStart;
        static readonly string[] Tabs =
        {
            "Hechos", "Riesgos", "Relaciones y prioridades", "Compromisos y recursos",
            "Acciones desbloqueadas", "Informe en preparación"
        };

        protected override void OnEnable()
        {
            base.OnEnable();
            if (input != null) input.DossierRequested += Toggle;
        }

        protected override void OnDisable()
        {
            if (input != null) input.DossierRequested -= Toggle;
            base.OnDisable();
        }

        void Toggle()
        {
            if (IsOpen) Close();
            else if (Services != null && !Services.Modals.MovementBlocked) Open();
        }

        public override void Open()
        {
            if (Services == null || Services.Session.GetSnapshot().Status == CaseStatus.Finished) return;
            base.Open();
        }

        protected override void Render()
        {
            var view = Services.Dossier.GetView(Services.Session.GetSnapshot(), Services.Definition);
            UiBuilder.Text(Content, "Expediente", 36f);
            UiBuilder.Button(Content, "Cerrar expediente", Close);
            TabStrip.Create(Content, Tabs, tab, index =>
            {
                tab = index;
                relationStart = null;
                Refresh();
            });
            UiBuilder.Text(Content, Tabs[tab], 32f);
            switch (tab)
            {
                case 0:
                    foreach (var item in view.Facts)
                        ToggleRow.Create(Content, item.Fact.Text + "\nFuente: " +
                            CaseUiLabels.FactSourceLabel(item.Fact.Kind, item.SourceName) +
                            " · " + CaseUiLabels.FactKind(item.Fact.Kind) + "\nRelevante", item.Selected,
                            selected => Execute(new SetFactSelectedCommand(item.Fact.Id, selected)));
                    break;
                case 1:
                    UiBuilder.Text(Content, "Valoración del estudiante: riesgos identificados");
                    foreach (var item in view.Risks)
                        ToggleRow.Create(Content, "Riesgo: " + item.Label, item.Identified,
                            selected => Execute(new SetRiskIdentifiedCommand(item.Id, selected)));
                    break;
                case 2:
                    RenderRelations(view);
                    break;
                case 3:
                    RenderSupports(view.Commitments, SupportKind.Commitment);
                    RenderSupports(view.Resources, SupportKind.Resource);
                    break;
                case 4:
                    foreach (var action in view.UnlockedActions)
                        UiBuilder.Text(Content, action.Title + " · " + action.CostMinutes + " minutos");
                    break;
                case 5:
                    ReportDraftView.Render(Content, view);
                    UiBuilder.Text(Content, "Seguimientos");
                    foreach (var item in view.FollowUps)
                        ToggleRow.Create(Content, item.Label, view.Selection.FollowUpIds.Contains(item.Id),
                            selected => Execute(new SetFollowUpCommand(item.Id, selected)));
                    break;
            }
        }

        void RenderSupports(IEnumerable<SupportViewModel> supports, SupportKind kind)
        {
            UiBuilder.Text(Content, kind == SupportKind.Commitment ? "Compromisos" : "Recursos", 30f);
            foreach (var item in supports)
            {
                var label = item.Label + " · " + CaseUiLabels.Status(item.Status);
                if (!item.CountsAsEffectiveSupport) label += "\nNo cuenta como apoyo";
                if (item.OutstandingRequirements.Count > 0)
                    label += "\nRequisitos pendientes: " + string.Join(", ", item.OutstandingRequirements);
                ToggleRow.Create(Content, label + "\nIncluir en el informe", item.Selected,
                    selected => Execute(new SetSupportSelectedCommand(kind, item.Id, selected)));
            }
        }

        void RenderRelations(DossierViewModel view)
        {
            var known = view.Facts.ToDictionary(f => f.Fact.Id, f => f.Fact.Text);
            foreach (var risk in view.Risks.Where(r => r.Identified)) known[risk.Id] = risk.Label;
            if (relationStart != null && !known.ContainsKey(relationStart)) relationStart = null;
            UiBuilder.Text(Content, relationStart == null ? "Elige el primer elemento para relacionar." :
                "Primer elemento: " + known[relationStart] + "\nElige el segundo elemento.");
            foreach (var item in known)
            {
                UiBuilder.Button(Content, item.Value, () =>
                {
                    if (relationStart == null)
                    {
                        relationStart = item.Key;
                        Refresh();
                    }
                    else if (relationStart != item.Key)
                    {
                        var first = relationStart;
                        relationStart = null;
                        Execute(new SetRelationCommand(first, item.Key, true));
                    }
                });
                ToggleRow.Create(Content, "Prioridad: " + item.Value,
                    view.Selection.Priorities.Contains(item.Key), value =>
                {
                    var ids = view.Selection.Priorities.ToList();
                    if (value) ids.Add(item.Key);
                    else ids.Remove(item.Key);
                    Execute(new SetPrioritiesCommand(ids));
                });
            }
            foreach (var relation in view.Selection.Relations)
                UiBuilder.Button(Content, "Quitar relación: " + Label(known, relation.FromId) + " ↔ " +
                    Label(known, relation.ToId), () => Execute(
                        new SetRelationCommand(relation.FromId, relation.ToId, false)));
            UiBuilder.Text(Content, "Orden de prioridades", 30f);
            for (var i = 0; i < view.Selection.Priorities.Count; i++)
            {
                var index = i;
                UiBuilder.Text(Content, (i + 1) + ". " + Label(known, view.Selection.Priorities[i]));
                UiBuilder.Button(Content, "Subir", () => Execute(new SetPrioritiesCommand(
                    CaseUiLabels.MovePriority(view.Selection.Priorities, index, -1)))).interactable = i > 0;
                UiBuilder.Button(Content, "Bajar", () => Execute(new SetPrioritiesCommand(
                    CaseUiLabels.MovePriority(view.Selection.Priorities, index, 1)))).interactable =
                    i < view.Selection.Priorities.Count - 1;
            }
        }

        static string Label(Dictionary<string, string> known, string id) =>
            known.TryGetValue(id, out var label) ? label : id;
    }
}
