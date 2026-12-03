using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace TrabajoSocial.Domain
{
    public static class OperationRegistry
    {
        public static IReadOnlyList<OperationSpec> All { get; } = new ReadOnlyCollection<OperationSpec>(new[]
        {
            new OperationSpec(ConditionOps.HasFact, false, OperationTarget.Fact, OperationValue.None),
            new OperationSpec(ConditionOps.HasFinding, false, OperationTarget.Risk, OperationValue.None),
            new OperationSpec(ConditionOps.TrustAtLeast, false, OperationTarget.Character, OperationValue.TrustThreshold),
            new OperationSpec(ConditionOps.ActionDone, false, OperationTarget.Action, OperationValue.None),
            new OperationSpec(ConditionOps.CommitmentStatus, false, OperationTarget.Commitment, OperationValue.Status),
            new OperationSpec(ConditionOps.ResourceStatus, false, OperationTarget.Resource, OperationValue.Status),
            new OperationSpec(ConditionOps.PreferenceEquals, false, OperationTarget.Key, OperationValue.String),
            new OperationSpec(ConditionOps.FlagEquals, false, OperationTarget.Key, OperationValue.String),
            new OperationSpec(ConditionOps.TimeAtLeast, false, OperationTarget.None, OperationValue.ElapsedMinutes),
            new OperationSpec(ConditionOps.ReportContains, false, OperationTarget.ReportItem, OperationValue.None),
            new OperationSpec(ConditionOps.ReportRelates, false,
                OperationTarget.ReportRelationEndpoint, OperationValue.ReportEvidenceId),
            new OperationSpec(ConditionOps.ReportPriorityAtMost, false,
                OperationTarget.ReportRelationEndpoint, OperationValue.PriorityRank),
            new OperationSpec(ConditionOps.RecommendationEquals, false, OperationTarget.None, OperationValue.Recommendation),
            new OperationSpec(EffectOps.AddFact, true, OperationTarget.Fact, OperationValue.None),
            new OperationSpec(EffectOps.ChangeTrust, true, OperationTarget.Character, OperationValue.Integer),
            new OperationSpec(EffectOps.SetPreference, true, OperationTarget.Key, OperationValue.String),
            new OperationSpec(EffectOps.SetFlag, true, OperationTarget.Key, OperationValue.String),
            new OperationSpec(EffectOps.SetCommitmentStatus, true, OperationTarget.Commitment, OperationValue.Status),
            new OperationSpec(EffectOps.SetResourceStatus, true, OperationTarget.Resource, OperationValue.Status),
            new OperationSpec(EffectOps.MarkActionDone, true, OperationTarget.Action, OperationValue.None)
        });

        public static bool TryGet(string op, bool isEffect, out OperationSpec spec)
        {
            foreach (var candidate in All)
            {
                if (candidate.Op == op && candidate.IsEffect == isEffect)
                {
                    spec = candidate;
                    return true;
                }
            }
            spec = null;
            return false;
        }

        public static bool RequiresInteger(OperationSpec spec) =>
            spec.Value == OperationValue.Integer || spec.Value == OperationValue.TrustThreshold ||
            spec.Value == OperationValue.ElapsedMinutes || spec.Value == OperationValue.PriorityRank;
    }
}
