using System.Collections.Generic;
using System.Linq;
using TMPro;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Audio;
using TrabajoSocial.Presentation.Interaction;
using TrabajoSocial.Presentation.Player;
using TrabajoSocial.Presentation.Ui.Widgets;
using UnityEngine;
using UnityEngine.UI;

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

        protected override UiSkin Skin => UiSkin.Paper;
        protected override AudioCueId? OpenCue => AudioCueId.DocOpen;
        protected override AudioCueId? CloseCue => AudioCueId.DocClose;
        protected override Vector2 PanelMin => new Vector2(0.05f, 0.04f);
        protected override Vector2 PanelMax => new Vector2(0.95f, 0.96f);
        protected override float HeaderHeight => 100f;
        protected override float SubHeaderHeight => 76f;
        protected override int ContentPadding => 36;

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
            HeaderTitle("Expediente", "Documentación del caso");
            HeaderButton("Cerrar expediente", Close, UiButtonKind.PaperSecondary);
            TabStrip.Create(SubHeader, Tabs, tab, index =>
            {
                tab = index;
                relationStart = null;
                Refresh();
                Scroll.verticalNormalizedPosition = 1f;
            });
            switch (tab)
            {
                case 0:
                    Intro("Evidencias reunidas durante el caso. Marca las que consideres relevantes para tu informe.");
                    foreach (var item in view.Facts) FactCard(item);
                    if (!view.Facts.Any()) Write("Aún no has reunido hechos.", UiText.Small);
                    break;
                case 1:
                    Intro("Valoración del estudiante: riesgos identificados");
                    foreach (var item in view.Risks) RiskCard(item);
                    break;
                case 2:
                    RenderRelations(view);
                    break;
                case 3:
                    RenderSupports(view.Commitments, SupportKind.Commitment);
                    UiBuilder.Spacer(Content, 14f);
                    RenderSupports(view.Resources, SupportKind.Resource);
                    break;
                case 4:
                    Intro("Acciones que puedes realizar ahora.");
                    foreach (var action in view.UnlockedActions) ActionRow(action);
                    if (!view.UnlockedActions.Any()) Write("No hay acciones desbloqueadas por ahora.", UiText.Small);
                    break;
                case 5:
                    ReportDraftView.Render(Content, view);
                    UiBuilder.Spacer(Content, 8f);
                    Section("Seguimientos");
                    foreach (var item in view.FollowUps)
                    {
                        var id = item.Id;
                        ToggleRow.Create(Content, item.Label, view.Selection.FollowUpIds.Contains(id),
                            selected => Execute(new SetFollowUpCommand(id, selected)), Skin);
                    }
                    break;
            }
        }

        void Intro(string value)
        {
            UiBuilder.Size(Write(value, UiText.Small), -1f, -1f, 1f);
        }

        void Section(string title)
        {
            Write(title, UiText.Subheading);
            UiBuilder.Divider(Content, UiTheme.PaperLine, 2f);
        }

        void FactCard(DossierFactViewModel item)
        {
            var id = item.Fact.Id;
            var selected = item.Selected;
            var card = UiBuilder.CardButton(Content, UiButtonKind.Card,
                () => Execute(new SetFactSelectedCommand(id, !selected)));
            card.Toggled = selected;
            var cardRect = card.GetComponent<RectTransform>();
            ReportDraftView.Strip(cardRect, CaseUiStyle.FactKindStrip(item.Fact.Kind));
            var top = UiBuilder.RowOf(card.transform, "Etiqueta", 12f);
            var kind = UiBuilder.Chip(top, CaseUiLabels.FactKind(item.Fact.Kind),
                CaseUiStyle.FactKindTint(item.Fact.Kind), CaseUiStyle.FactKind(item.Fact.Kind));
            kind.fontStyle = FontStyles.UpperCase | FontStyles.Bold;
            card.RegisterLabel(kind);
            var source = UiBuilder.Label(card, top, "Fuente: " + CaseUiLabels.FactSourceLabel(item.Fact.Kind,
                item.SourceName), UiTheme.Small);
            source.color = UiTheme.InkSoft;
            UiBuilder.Size(source, -1f, -1f, 1f);
            var text = UiBuilder.Label(card, card.transform, item.Fact.Text, UiTheme.Body - 1f);
            UiBuilder.Size(text, -1f, -1f, 1f);
            Indicator(card, selected, selected ? "Relevante para el informe" : "Marcar como relevante",
                UiTheme.Accent);
        }

        void RiskCard(DossierRiskViewModel item)
        {
            var id = item.Id;
            var identified = item.Identified;
            var card = UiBuilder.CardButton(Content, UiButtonKind.Card,
                () => Execute(new SetRiskIdentifiedCommand(id, !identified)));
            card.Toggled = identified;
            ReportDraftView.Strip(card.GetComponent<RectTransform>(), UiTheme.Alert);
            var title = UiBuilder.Label(card, card.transform, "Riesgo: " + item.Label, UiTheme.Body, true);
            UiBuilder.Size(title, -1f, -1f, 1f);
            Indicator(card, identified, identified ? "Identificado" : "Marcar como identificado", UiTheme.Alert);
        }

        static void Indicator(UiButton card, bool selected, string caption, Color accent)
        {
            var row = UiBuilder.RowOf(card.transform, "Selección", 12f);
            ToggleRow.Checkbox(row, selected, UiSkin.Paper, 30f, accent);
            var text = UiBuilder.Label(card, row, caption, UiTheme.Small, selected);
            text.color = selected ? UiTheme.Ink : UiTheme.InkSoft;
            UiBuilder.Size(text, -1f, -1f, 1f);
        }

        void RenderSupports(IEnumerable<SupportViewModel> supports, SupportKind kind)
        {
            Section(kind == SupportKind.Commitment ? "Compromisos" : "Recursos");
            var any = false;
            foreach (var item in supports)
            {
                any = true;
                var id = item.Id;
                var selected = item.Selected;
                var card = UiBuilder.CardButton(Content, UiButtonKind.Card,
                    () => Execute(new SetSupportSelectedCommand(kind, id, !selected)));
                card.Toggled = selected;
                ReportDraftView.Strip(card.GetComponent<RectTransform>(), CaseUiStyle.Status(item.Status));
                var top = UiBuilder.RowOf(card.transform, "Estado", 12f);
                var chip = UiBuilder.Chip(top, CaseUiLabels.Status(item.Status),
                    CaseUiStyle.StatusTint(item.Status), CaseUiStyle.Status(item.Status),
                    CaseUiStyle.StatusIcon(item.Status));
                chip.fontStyle = FontStyles.UpperCase | FontStyles.Bold;
                card.RegisterLabel(chip);
                var caption = UiBuilder.Label(card, top, kind == SupportKind.Commitment ? "Compromiso" : "Recurso",
                    UiTheme.Small);
                caption.color = UiTheme.InkSoft;
                UiBuilder.Size(caption, -1f, -1f, 1f);
                var title = UiBuilder.Label(card, card.transform, item.Label, UiTheme.Body, true);
                UiBuilder.Size(title, -1f, -1f, 1f);
                if (!item.CountsAsEffectiveSupport)
                    UiBuilder.Label(card, card.transform, "No cuenta como apoyo", UiTheme.Small).color = UiTheme.Alert;
                if (item.OutstandingRequirements.Count > 0)
                    UiBuilder.Label(card, card.transform, "Requisitos pendientes: " +
                        string.Join(", ", item.OutstandingRequirements), UiTheme.Small).color = UiTheme.InkSoft;
                Indicator(card, selected, selected ? "Incluido en el informe" : "Incluir en el informe",
                    UiTheme.Accent);
            }
            if (!any) Write(kind == SupportKind.Commitment ? "Sin compromisos registrados." :
                "Sin recursos registrados.", UiText.Small);
        }

        void ActionRow(ActionAvailability action)
        {
            var card = UiBuilder.Surface(Content, "Acción", UiTheme.PaperCard);
            var group = UiBuilder.Column(card, 0f);
            group.padding = new RectOffset(26, 18, 14, 14);
            UiBuilder.Outline(card, UiTheme.PaperLine);
            ReportDraftView.Strip(card, UiTheme.Secondary);
            var row = UiBuilder.RowOf(card, "Fila", 14f);
            var title = UiBuilder.Text(row, action.Title, UiTheme.Body - 1f, UiTheme.Ink, true);
            UiBuilder.Size(title, -1f, -1f, 1f);
            UiBuilder.Chip(row, action.CostMinutes + " min", UiTheme.SecondaryTint, UiTheme.Secondary, UiIcon.Clock);
            if (!string.IsNullOrWhiteSpace(action.Description))
            {
                var description = UiBuilder.Text(card, action.Description, UiTheme.Small, UiTheme.InkSoft);
                UiBuilder.Size(description, -1f, -1f, 1f);
            }
        }

        void RenderRelations(DossierViewModel view)
        {
            var known = new List<KeyValuePair<string, string>>();
            var risks = new HashSet<string>();
            foreach (var fact in view.Facts) known.Add(new KeyValuePair<string, string>(fact.Fact.Id, fact.Fact.Text));
            foreach (var risk in view.Risks.Where(r => r.Identified))
            {
                known.Add(new KeyValuePair<string, string>(risk.Id, risk.Label));
                risks.Add(risk.Id);
            }
            var labels = known.ToDictionary(item => item.Key, item => item.Value);
            if (relationStart != null && !labels.ContainsKey(relationStart)) relationStart = null;
            var priorities = view.Selection.Priorities;

            var picking = relationStart != null;
            var guide = UiBuilder.Surface(Content, "Guía", picking ? UiTheme.AccentTint : UiTheme.SecondaryTint);
            UiBuilder.Column(guide, 6f, 20);
            UiBuilder.Outline(guide, picking ? UiTheme.Accent : UiTheme.Secondary, true);
            var guideRow = UiBuilder.RowOf(guide, "Fila", 16f);
            UiBuilder.Icon(guideRow, picking ? UiIcon.Half : UiIcon.Dot, 30f,
                picking ? UiTheme.AccentDeep : UiTheme.Secondary);
            var guideText = UiBuilder.Text(guideRow, picking ?
                "Primer elemento: " + labels[relationStart] + "\nElige el segundo elemento." :
                "Elige el primer elemento para relacionar.", UiTheme.Body - 1f, UiTheme.Ink, true);
            UiBuilder.Size(guideText, -1f, -1f, 1f);
            if (picking)
            {
                var cancel = UiBuilder.Button(guideRow, "Cancelar selección", () =>
                {
                    relationStart = null;
                    Refresh();
                }, UiButtonKind.PaperSecondary);
                UiBuilder.Size(cancel, 300f, 54f);
            }
            else
            {
                var help = UiBuilder.Text(guide, "Relaciona cada evidencia con el riesgo que respalda y ordena " +
                    "los elementos por prioridad.", UiTheme.Small, UiTheme.InkSoft);
                UiBuilder.Size(help, -1f, -1f, 1f);
            }

            var columns = UiBuilder.RowOf(Content, "Columnas", 28f, TextAnchor.UpperLeft);
            var left = UiBuilder.ColumnOf(columns, "Elementos", 10f);
            UiBuilder.Size(left, -1f, -1f, 3f);
            var right = UiBuilder.ColumnOf(columns, "Resumen", 10f);
            UiBuilder.Size(right, -1f, -1f, 2f);

            UiBuilder.Text(left, "Evidencias y riesgos", UiTheme.Subheading, UiTheme.Primary, true);
            UiBuilder.Divider(left, UiTheme.PaperLine, 2f);
            foreach (var item in known)
            {
                var key = item.Key;
                var relations = view.Selection.Relations.Count(r => r.FromId == key || r.ToId == key);
                var row = UiBuilder.RowOf(left, "Elemento", 10f, TextAnchor.UpperLeft);
                row.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;
                var card = UiBuilder.CardButton(row, UiButtonKind.Card, () => PickRelation(key));
                card.Toggled = relationStart == key;
                UiBuilder.Size(card, -1f, -1f, 1f);
                var isRisk = risks.Contains(key);
                ReportDraftView.Strip(card.GetComponent<RectTransform>(), isRisk ? UiTheme.Alert : UiTheme.Secondary);
                var tags = UiBuilder.RowOf(card.transform, "Etiquetas", 10f);
                var tag = UiBuilder.Chip(tags, isRisk ? "Riesgo" : "Evidencia",
                    isRisk ? UiTheme.AlertTint : UiTheme.SecondaryTint, isRisk ? UiTheme.Alert : UiTheme.Secondary);
                tag.fontStyle = FontStyles.UpperCase | FontStyles.Bold;
                if (relations > 0)
                {
                    var count = UiBuilder.Text(tags, relations == 1 ? "1 relación" : relations + " relaciones",
                        UiTheme.Small, UiTheme.InkSoft);
                    UiBuilder.Size(count, -1f, -1f, 1f);
                }
                var text = UiBuilder.Label(card, card.transform, item.Value, UiTheme.Body - 3f);
                UiBuilder.Size(text, -1f, -1f, 1f);
                var order = priorities.ToList().IndexOf(key);
                var priority = (UiButton)UiBuilder.Button(row, order >= 0 ? "Prioridad " + (order + 1) : "Priorizar",
                    () =>
                    {
                        var ids = priorities.ToList();
                        if (order < 0) ids.Add(key);
                        else ids.Remove(key);
                        Execute(new SetPrioritiesCommand(ids));
                    }, UiButtonKind.Card);
                priority.Toggled = order >= 0;
                UiBuilder.Size(priority, 190f);
            }
            if (known.Count == 0) UiBuilder.Text(left, "Aún no hay evidencias ni riesgos identificados.",
                UiTheme.Small, UiTheme.InkSoft);

            UiBuilder.Text(right, "Relaciones establecidas", UiTheme.Subheading, UiTheme.Primary, true);
            UiBuilder.Divider(right, UiTheme.PaperLine, 2f);
            if (view.Selection.Relations.Count == 0)
                UiBuilder.Text(right, "Aún no has establecido relaciones.", UiTheme.Small, UiTheme.InkSoft);
            foreach (var relation in view.Selection.Relations)
            {
                var from = relation.FromId;
                var to = relation.ToId;
                var card = UiBuilder.Surface(right, "Relación", UiTheme.PaperCard);
                var layout = UiBuilder.Column(card, 8f);
                layout.padding = new RectOffset(24, 14, 12, 12);
                UiBuilder.Outline(card, UiTheme.PaperLine);
                ReportDraftView.Strip(card, UiTheme.Secondary);
                UiBuilder.Text(card, Label(labels, from), UiTheme.Small, UiTheme.Ink);
                var link = UiBuilder.RowOf(card, "Vínculo", 8f);
                UiBuilder.Icon(link, UiIcon.Dash, 28f, UiTheme.Secondary);
                var remove = UiBuilder.Button(link, "Quitar relación", () => Execute(
                    new SetRelationCommand(from, to, false)), UiButtonKind.PaperSecondary);
                UiBuilder.Size(remove, 240f, 48f);
                UiBuilder.Text(card, Label(labels, to), UiTheme.Small, UiTheme.Ink);
            }

            UiBuilder.Spacer(right, 10f);
            UiBuilder.Text(right, "Orden de prioridades", UiTheme.Subheading, UiTheme.Primary, true);
            UiBuilder.Divider(right, UiTheme.PaperLine, 2f);
            if (priorities.Count == 0)
                UiBuilder.Text(right, "Pulsa «Priorizar» en los elementos más urgentes.", UiTheme.Small,
                    UiTheme.InkSoft);
            for (var i = 0; i < priorities.Count; i++)
            {
                var index = i;
                var card = UiBuilder.Surface(right, "Prioridad", UiTheme.PaperCard);
                var layout = UiBuilder.Column(card, 8f);
                layout.padding = new RectOffset(24, 14, 12, 12);
                UiBuilder.Outline(card, UiTheme.PaperLine);
                ReportDraftView.Strip(card, UiTheme.Accent);
                var top = UiBuilder.RowOf(card, "Fila", 12f);
                var number = UiBuilder.Surface(top, "Número", UiTheme.Primary);
                var numberLayout = UiBuilder.Size(number, 38f, 38f);
                numberLayout.minWidth = 38f;
                numberLayout.minHeight = 38f;
                var numberText = UiBuilder.Text(number, (i + 1).ToString(), UiTheme.Small, UiTheme.Paper, true);
                numberText.alignment = TextAlignmentOptions.Center;
                UiBuilder.Place(numberText.rectTransform, Vector2.zero, Vector2.one);
                var label = UiBuilder.Text(top, Label(labels, priorities[i]), UiTheme.Small, UiTheme.Ink);
                UiBuilder.Size(label, -1f, -1f, 1f);
                var moves = UiBuilder.RowOf(card, "Mover", 10f, TextAnchor.MiddleRight);
                var up = UiBuilder.Button(moves, "Subir", () => Execute(new SetPrioritiesCommand(
                    CaseUiLabels.MovePriority(priorities, index, -1))), UiButtonKind.PaperSecondary);
                up.interactable = i > 0;
                UiBuilder.Size(up, 150f, 48f);
                var down = UiBuilder.Button(moves, "Bajar", () => Execute(new SetPrioritiesCommand(
                    CaseUiLabels.MovePriority(priorities, index, 1))), UiButtonKind.PaperSecondary);
                down.interactable = i < priorities.Count - 1;
                UiBuilder.Size(down, 150f, 48f);
            }
        }

        void PickRelation(string key)
        {
            if (relationStart == null)
            {
                relationStart = key;
                Refresh();
            }
            else if (relationStart == key)
            {
                relationStart = null;
                Refresh();
            }
            else
            {
                var first = relationStart;
                relationStart = null;
                Execute(new SetRelationCommand(first, key, true));
            }
        }

        static string Label(Dictionary<string, string> known, string id) =>
            known.TryGetValue(id, out var label) ? label : id;
    }
}
