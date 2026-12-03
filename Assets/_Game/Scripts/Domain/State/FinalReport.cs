using System.Collections.Generic;
using System.Linq;
namespace TrabajoSocial.Domain
{
    public sealed class FinalReport
    {
        public IReadOnlyList<string> SelectedFactIds
        {
            get;
        }
        public IReadOnlyList<string> IdentifiedRiskIds
        {
            get;
        }
        public IReadOnlyList<ReportRelation> Relations
        {
            get;
        }
        public IReadOnlyList<string> Priorities
        {
            get;
        }
        public string RecommendationId
        {
            get;
        }
        public IReadOnlyList<string> SelectedCommitmentIds
        {
            get;
        }
        public IReadOnlyList<string> SelectedResourceIds
        {
            get;
        }
        public IReadOnlyList<string> FollowUpIds
        {
            get;
        }
        public FinalReport(IEnumerable<string> selectedFactIds, IEnumerable<string> identifiedRiskIds,
            IEnumerable<ReportRelation> relations, IEnumerable<string> priorities, string recommendationId,
            IEnumerable<string> selectedCommitmentIds, IEnumerable<string> selectedResourceIds,
            IEnumerable<string> followUpIds)
        {
            SelectedFactIds=selectedFactIds.ToList().AsReadOnly();
            IdentifiedRiskIds=identifiedRiskIds.ToList().AsReadOnly();
            Relations=relations.ToList().AsReadOnly();
            Priorities=priorities.ToList().AsReadOnly();
            RecommendationId=recommendationId;
            SelectedCommitmentIds=selectedCommitmentIds.ToList().AsReadOnly();
            SelectedResourceIds=selectedResourceIds.ToList().AsReadOnly();
            FollowUpIds=followUpIds.ToList().AsReadOnly();
        }
        public bool Contains(string id)=>SelectedFactIds.Contains(id)||IdentifiedRiskIds.Contains(id)||
            SelectedCommitmentIds.Contains(id)||SelectedResourceIds.Contains(id)||FollowUpIds.Contains(id);
    }
}

