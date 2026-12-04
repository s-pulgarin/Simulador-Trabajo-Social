using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Application
{
    public sealed class OutcomeNotice
    {
        public string Category { get; }
        public string Text { get; }

        public OutcomeNotice(string category, string text)
        {
            Category = category;
            Text = text;
        }
    }

    public static class ConversationOutcome
    {
        const string DossierText = "Expediente actualizado";
        const string RisksText = "Nuevos riesgos registrados";
        const string ActionsText = "Nuevas acciones disponibles";
        const string CommitmentsText = "Compromisos registrados o actualizados";
        const string ResourcesText = "Recursos disponibles";
        const string MeetingsText = "Reunión acordada";
        public const string VisitText = "Visita domiciliaria autorizada";

        public static IReadOnlyList<OutcomeNotice> Compute(CaseSnapshot before, CaseSnapshot after,
            CaseDefinition def)
        {
            if (before == null) throw new ArgumentNullException(nameof(before));
            if (after == null) throw new ArgumentNullException(nameof(after));
            if (def == null) throw new ArgumentNullException(nameof(def));
            var notices = new List<OutcomeNotice>();
            if (after.Facts.Keys.Except(before.Facts.Keys).Any() ||
                after.PlayerFindings.Except(before.PlayerFindings).Any())
                notices.Add(new OutcomeNotice("dossier", DossierText));
            if (after.ReportDraft.IdentifiedRiskIds.Except(before.ReportDraft.IdentifiedRiskIds).Any())
                notices.Add(new OutcomeNotice("risks", RisksText));

            var actions = new ActionService(new ConditionEvaluator());
            var previousActions = new HashSet<string>(actions.GetUnlockedActions(before, def).Select(a => a.Id));
            if (actions.GetUnlockedActions(after, def).Any(a => !previousActions.Contains(a.Id)))
                notices.Add(new OutcomeNotice("actions", ActionsText));

            if (def.commitments.Any(c => after.Commitments.TryGetValue(c.id, out var current) &&
                current.Status != c.initialStatus && (!before.Commitments.TryGetValue(c.id, out var previous) ||
                previous.Status != current.Status)))
                notices.Add(new OutcomeNotice("commitments", CommitmentsText));
            if (def.resources.Any(r => after.Resources.TryGetValue(r.id, out var current) &&
                current.Status == Statuses.Confirmed && (!before.Resources.TryGetValue(r.id, out var previous) ||
                previous.Status != current.Status)))
                notices.Add(new OutcomeNotice("resources", ResourcesText));
            if (BecameYes(before, after, "daughter_meeting"))
                notices.Add(new OutcomeNotice("meetings", MeetingsText));
            var visit = def.actions.SingleOrDefault(a => a.id == "INV09");
            if (BecameYes(before, after, "visit_permission") || (visit != null &&
                actions.GetAccess(visit, before, def) != ActionAccess.Available &&
                actions.GetAccess(visit, after, def) == ActionAccess.Available))
                notices.Add(new OutcomeNotice("visit", VisitText));
            return notices.AsReadOnly();
        }

        static bool BecameYes(CaseSnapshot before, CaseSnapshot after, string flag)
        {
            return after.Flags.TryGetValue(flag, out var current) && current == "yes" &&
                (!before.Flags.TryGetValue(flag, out var previous) || previous != "yes");
        }
    }
}
