using System.Collections.Generic;
using System.Linq;
namespace TrabajoSocial.Domain
{
    public sealed class ReportDraft
    {
        internal List<string> FactIds = new List<string>();
        internal List<string> RiskIds = new List<string>();
        internal List<ReportRelation> RelationItems = new List<ReportRelation>();
        internal List<string> PriorityIds = new List<string>();
        internal string Recommendation;
        internal List<string> CommitmentIds = new List<string>();
        internal List<string> ResourceIds = new List<string>();
        internal List<string> FollowUps = new List<string>();
        public IReadOnlyList<string> SelectedFactIds => FactIds.AsReadOnly();
        public IReadOnlyList<string> IdentifiedRiskIds => RiskIds.AsReadOnly();
        public IReadOnlyList<ReportRelation> Relations => RelationItems.AsReadOnly();
        public IReadOnlyList<string> Priorities => PriorityIds.AsReadOnly();
        public string RecommendationId => Recommendation;
        public IReadOnlyList<string> SelectedCommitmentIds => CommitmentIds.AsReadOnly();
        public IReadOnlyList<string> SelectedResourceIds => ResourceIds.AsReadOnly();
        public IReadOnlyList<string> FollowUpIds => FollowUps.AsReadOnly();
        internal ReportDraft Clone()
        {
            return new ReportDraft
            {
                FactIds = FactIds.ToList(), RiskIds = RiskIds.ToList(), RelationItems = RelationItems.ToList(),
                    PriorityIds = PriorityIds.ToList(), Recommendation = Recommendation,
                    CommitmentIds = CommitmentIds.ToList(), ResourceIds = ResourceIds.ToList(),
                    FollowUps = FollowUps.ToList()
            }
            ;
        }
        public FinalReport Freeze()
        {
            return new FinalReport(FactIds, RiskIds, RelationItems, PriorityIds, Recommendation, CommitmentIds,
                ResourceIds, FollowUps);
        }
    }
}
