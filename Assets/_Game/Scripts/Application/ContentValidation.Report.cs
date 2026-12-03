using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Application
{
    internal sealed partial class ContentValidation
    {
        internal IReadOnlyList<Diagnostic> ValidateReport(CaseDefinition definition, FinalReport report)
        {
            Validate(definition);
            if (definition == null) return diagnostics.AsReadOnly();
            if (report == null)
            {
                Error("finalReport", "Report is null.");
                return diagnostics.AsReadOnly();
            }
            ReportIds(report.SelectedFactIds, facts, "selectedFactIds");
            ReportIds(report.IdentifiedRiskIds, risks, "identifiedRiskIds");
            ReportIds(report.SelectedCommitmentIds, commitments, "selectedCommitmentIds");
            ReportIds(report.SelectedResourceIds, resources, "selectedResourceIds");
            ReportIds(report.FollowUpIds, followUps, "followUpIds");
            if (!string.IsNullOrEmpty(report.RecommendationId))
                Reference(report.RecommendationId, recommendations, "finalReport.recommendationId");
            var findings = new HashSet<string>(facts.Concat(risks));
            ReportIds(report.Priorities, findings, "priorities");
            for (var i = 0; i < report.Relations.Count; i++)
            {
                var relation = report.Relations[i];
                if (relation == null)
                {
                    Error("finalReport.relations[" + i + "]", "Relation is null.");
                    continue;
                }
                Reference(relation.FromId, findings, "finalReport.relations[" + i + "].aId");
                Reference(relation.ToId, findings, "finalReport.relations[" + i + "].bId");
            }
            return diagnostics.AsReadOnly();
        }

        private void ReportIds(IReadOnlyList<string> ids, HashSet<string> catalog, string field)
        {
            for (var i = 0; i < ids.Count; i++)
                Reference(ids[i], catalog, "finalReport." + field + "[" + i + "]");
        }
    }
}
