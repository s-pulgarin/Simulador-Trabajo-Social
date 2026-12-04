using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;
namespace TrabajoSocial.Application
{
    public sealed class DossierFactViewModel
    {
        public FactRecord Fact
        {
            get;
        }
        public string SourceName
        {
            get;
        }
        public bool Selected
        {
            get;
        }
        internal DossierFactViewModel(FactRecord fact, string sourceName, bool selected)
        {
            Fact = fact;
            SourceName = sourceName;
            Selected = selected;
        }
    }
    public sealed class DossierRiskViewModel
    {
        public string Id
        {
            get;
        }
        public string Label
        {
            get;
        }
        public bool Identified
        {
            get;
        }
        internal DossierRiskViewModel(RiskDef risk, bool identified)
        {
            Id = risk.id;
            Label = risk.label;
            Identified = identified;
        }
    }
    public sealed class SupportViewModel
    {
        public string Id
        {
            get;
        }
        public string Label
        {
            get;
        }
        public string Status
        {
            get;
        }
        public bool Selected
        {
            get;
        }
        public bool CountsAsEffectiveSupport => Status == Statuses.Confirmed;
        public IReadOnlyList<string> OutstandingRequirements
        {
            get;
        }
        internal SupportViewModel(string id, string label, string status, bool selected,
            IEnumerable<string> requirements)
        {
            Id = id;
            Label = label;
            Status = status;
            Selected = selected;
            OutstandingRequirements = requirements.ToList().AsReadOnly();
        }
    }
    public sealed class DossierCatalogItem
    {
        public string Id
        {
            get;
        }
        public string Label
        {
            get;
        }
        internal DossierCatalogItem(string id, string label)
        {
            Id = id;
            Label = label;
        }
    }
    public sealed class DossierViewModel
    {
        public IReadOnlyList<DossierFactViewModel> Facts
        {
            get;
        }
        public IReadOnlyList<DossierRiskViewModel> Risks
        {
            get;
        }
        public IReadOnlyList<SupportViewModel> Commitments
        {
            get;
        }
        public IReadOnlyList<SupportViewModel> Resources
        {
            get;
        }
        public ReportDraft Selection
        {
            get;
        }
        public IReadOnlyList<ActionAvailability> UnlockedActions
        {
            get;
        }
        public IReadOnlyList<DossierCatalogItem> Recommendations
        {
            get;
        }
        public IReadOnlyList<DossierCatalogItem> FollowUps
        {
            get;
        }
        internal DossierViewModel(IEnumerable<DossierFactViewModel> facts, IEnumerable<DossierRiskViewModel> risks,
            IEnumerable<SupportViewModel> commitments, IEnumerable<SupportViewModel> resources,
            ReportDraft selection, IReadOnlyList<ActionAvailability> actions,
            IEnumerable<DossierCatalogItem> recommendations, IEnumerable<DossierCatalogItem> followUps)
        {
            Facts = facts.ToList().AsReadOnly();
            Risks = risks.ToList().AsReadOnly();
            Commitments = commitments.ToList().AsReadOnly();
            Resources = resources.ToList().AsReadOnly();
            Selection = selection;
            UnlockedActions = actions;
            Recommendations = recommendations.ToList().AsReadOnly();
            FollowUps = followUps.ToList().AsReadOnly();
        }
    }
    public sealed class DossierService
    {
        readonly IConditionEvaluator evaluator;
        readonly ActionService actions;
        public DossierService(IConditionEvaluator evaluator)
        {
            this.evaluator = evaluator ?? throw new ArgumentNullException(nameof(evaluator));
            actions = new ActionService(evaluator);
        }
        public DossierViewModel GetView(CaseSnapshot snapshot, CaseDefinition definition)
        {
            var draft = snapshot.ReportDraft;
            return new DossierViewModel( snapshot.Facts.Values.OrderBy(f => f.DiscoveredAt).Select(f =>
                new DossierFactViewModel(f, definition.characters.SingleOrDefault(c =>
                c.id == f.SourceId)?.name ?? f.SourceId, draft.SelectedFactIds.Contains(f.Id))),
                definition.risks.Where(r => evaluator.AreAllMet(r.unlockConditions, snapshot)) .Select(r =>
                new DossierRiskViewModel(r, draft.IdentifiedRiskIds.Contains(r.id))),
                definition.commitments.Where(c => snapshot.Commitments.ContainsKey(c.id) &&
                    snapshot.Commitments[c.id].Status != c.initialStatus).Select(c =>
                new SupportViewModel(c.id, c.task, snapshot.Commitments[c.id].Status,
                draft.SelectedCommitmentIds.Contains(c.id),
                snapshot.Commitments[c.id].Status == Statuses.Conditional ? c.requirements.Where(r =>
                !evaluator.IsMet(r, snapshot)).Select(Describe) : Enumerable.Empty<string>())),
                definition.resources.Where(r => snapshot.Resources.ContainsKey(r.id)).Select(r =>
                new SupportViewModel(r.id, r.name, snapshot.Resources[r.id].Status,
                draft.SelectedResourceIds.Contains(r.id),
                snapshot.Resources[r.id].Status == Statuses.Conditional ? r.requirements.Where(c =>
                !evaluator.IsMet(c, snapshot)).Select(Describe) : Enumerable.Empty<string>())), draft,
                GetDossierActions(snapshot, definition), definition.recommendations.Select(r =>
                new DossierCatalogItem(r.id, r.label)), definition.followUps.Where(f =>
                evaluator.AreAllMet(f.unlockConditions, snapshot)).Select(f =>
                new DossierCatalogItem(f.id, f.label)));
        }
        IReadOnlyList<ActionAvailability> GetDossierActions(CaseSnapshot snapshot, CaseDefinition definition)
        {
            var unlocked = actions.GetUnlockedActions(snapshot, definition)
                .Where(a => actions.IsMovementVisible(definition.actions.Single(d => d.id == a.Id), snapshot));
            var timeBlocked = definition.actions.Where(a =>
                actions.IsMovementVisible(a, snapshot) &&
                actions.GetAccess(a, snapshot, definition) == ActionAccess.Waiting &&
                a.costMinutes > snapshot.RemainingMinutes && evaluator.AreAllMet(a.conditions, snapshot))
                .Select(a => new ActionAvailability(a, "InsufficientTime"));
            return unlocked.Concat(timeBlocked).ToList().AsReadOnly();
        }
        static string Describe(ConditionDef condition)
        {
            if (condition.anyOf.Count > 0) return (condition.negate ? "NOT " : "") + "(" + string.Join(" OR ",
                condition.anyOf.Select(x => (x.negate ? "NOT " : "") +
                    (string.IsNullOrEmpty(x.targetId) ? x.op : x.targetId))) + ")";
            return string.IsNullOrEmpty(condition.targetId) ? condition.op : condition.targetId;
        }
    }
}
