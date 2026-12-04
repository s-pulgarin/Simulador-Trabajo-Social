using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;
namespace TrabajoSocial.Application
{
    public interface IDossierCommand : ICaseCommand
    {
    }
    public enum SupportKind
    {
        Commitment, Resource
    }
    public sealed class SetFactSelectedCommand : IDossierCommand
    {
        public string FactId
        {
            get;
        }
        public bool Selected
        {
            get;
        }
        public SetFactSelectedCommand(string factId, bool selected)
        {
            FactId = factId;
            Selected = selected;
        }
    }
    public sealed class SetRiskIdentifiedCommand : IDossierCommand
    {
        public string RiskId
        {
            get;
        }
        public bool Identified
        {
            get;
        }
        public SetRiskIdentifiedCommand(string riskId, bool identified)
        {
            RiskId = riskId;
            Identified = identified;
        }
    }
    public sealed class SetRelationCommand : IDossierCommand
    {
        public string AId
        {
            get;
        }
        public string BId
        {
            get;
        }
        public bool Selected
        {
            get;
        }
        public SetRelationCommand(string aId, string bId, bool selected)
        {
            AId = aId;
            BId = bId;
            Selected = selected;
        }
    }
    public sealed class SetPrioritiesCommand : IDossierCommand
    {
        public IReadOnlyList<string> Ids
        {
            get;
        }
        public SetPrioritiesCommand(IEnumerable<string> ids)
        {
            Ids = ids?.ToList().AsReadOnly() ?? throw new ArgumentNullException(nameof(ids));
        }
    }
    public sealed class SetRecommendationCommand : IDossierCommand
    {
        public string Id
        {
            get;
        }
        public SetRecommendationCommand(string id)
        {
            Id = id;
        }
    }
    public sealed class SetSupportSelectedCommand : IDossierCommand
    {
        public SupportKind Kind
        {
            get;
        }
        public string Id
        {
            get;
        }
        public bool Selected
        {
            get;
        }
        public SetSupportSelectedCommand(SupportKind kind, string id, bool selected)
        {
            Kind = kind;
            Id = id;
            Selected = selected;
        }
    }
    public sealed class SetFollowUpCommand : IDossierCommand
    {
        public string Id
        {
            get;
        }
        public bool Selected
        {
            get;
        }
        public SetFollowUpCommand(string id, bool selected)
        {
            Id = id;
            Selected = selected;
        }
    }
    internal sealed class DossierCommands
    {
        readonly IConditionEvaluator evaluator;
        internal DossierCommands(IConditionEvaluator evaluator)
        {
            this.evaluator = evaluator;
        }
        static void Require(bool valid, string id)
        {
            if (!valid) throw new InvalidOperationException("DossierItemUnavailable: " + id);
        }
        static void Toggle(List<string> ids, string id, bool selected)
        {
            if (selected)
            {
                if (!ids.Contains(id)) ids.Add(id);
            }
            else ids.Remove(id);
        }
        internal void Register(CaseSession session)
        {
            session.Register<SetFactSelectedCommand>((c, x) =>
            {
                Require(x.Before.Facts.ContainsKey(c.FactId), c.FactId);
                Toggle(x.Draft.ReportDraft.FactIds, c.FactId, c.Selected);
            }
            );
            session.Register<SetRiskIdentifiedCommand>((c, x) =>
            {
                var risk = x.Definition.risks.SingleOrDefault(r => r.id == c.RiskId);
                Require(risk != null && evaluator.AreAllMet(risk.unlockConditions, x.Before), c.RiskId);
                Toggle(x.Draft.ReportDraft.RiskIds, c.RiskId, c.Identified);
                if (c.Identified) x.Draft.PlayerFindings.Add(c.RiskId);
                else x.Draft.PlayerFindings.Remove(c.RiskId);
            }
            );
            session.Register<SetRelationCommand>((c, x) =>
            {
                Require(c.AId != c.BId && IsKnown(c.AId, x) && IsKnown(c.BId, x), c.AId + "/" + c.BId);
                var list = x.Draft.ReportDraft.RelationItems;
                list.RemoveAll(r => (r.FromId == c.AId && r.ToId == c.BId) || (r.FromId == c.BId && r.ToId == c.AId));
                if (c.Selected) list.Add(new ReportRelation(c.AId, c.BId));
                x.Draft.Relations = list.ToList();
            }
            );
            session.Register<SetPrioritiesCommand>((c, x) =>
            {
                Require(c.Ids.Distinct().Count() == c.Ids.Count && c.Ids.All(id => IsKnown(id, x)), "priorities");
                x.Draft.ReportDraft.PriorityIds = c.Ids.ToList();
                x.Draft.Priorities = c.Ids.ToList();
            }
            );
            session.Register<SetRecommendationCommand>((c, x) =>
            {
                Require(string.IsNullOrEmpty(c.Id) || x.Definition.recommendations.Any(r => r.id == c.Id), c.Id);
                x.Draft.ReportDraft.Recommendation = c.Id;
            }
            );
            session.Register<SetSupportSelectedCommand>((c, x) =>
            {
                Require(c.Kind == SupportKind.Commitment || c.Kind == SupportKind.Resource, c.Id);
                // A commitment is known only after its status changes from its initial value.
                Require(c.Kind == SupportKind.Commitment ? x.Definition.commitments.Any(d =>
                    d.id == c.Id && x.Before.Commitments.ContainsKey(c.Id) &&
                    x.Before.Commitments[c.Id].Status != d.initialStatus) :
                    x.Before.Resources.ContainsKey(c.Id), c.Id);
                Toggle(c.Kind == SupportKind.Commitment ? x.Draft.ReportDraft.CommitmentIds :
                    x.Draft.ReportDraft.ResourceIds, c.Id, c.Selected);
            }
            );
            session.Register<SetFollowUpCommand>((c, x) =>
            {
                Require(x.Definition.followUps.Any(f => f.id == c.Id &&
                    evaluator.AreAllMet(f.unlockConditions, x.Before)), c.Id);
                Toggle(x.Draft.ReportDraft.FollowUps, c.Id, c.Selected);
            }
            );
        }
        static bool IsKnown(string id, CommandContext context)
        {
            return context.Before.Facts.ContainsKey(id) || context.Before.PlayerFindings.Contains(id);
        }
    }
}
