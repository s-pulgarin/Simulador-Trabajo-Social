using System.Collections.Generic;
using System.Linq;

namespace TrabajoSocial.Application
{
    public enum Outcome
    {
        Favorable,
        Partial,
        Insufficient
    }

    public sealed class DimensionResult
    {
        public string DimensionId { get; }
        public string Result { get; }
        public string Feedback { get; }

        public DimensionResult(string dimensionId, string result, string feedback)
        {
            DimensionId = dimensionId;
            Result = result;
            Feedback = feedback;
        }
    }

    public sealed class TriggeredCriticalRule
    {
        public string Id { get; }
        public string Feedback { get; }

        public TriggeredCriticalRule(string id, string feedback)
        {
            Id = id;
            Feedback = feedback;
        }
    }

    public sealed class EvaluationResult
    {
        public Outcome Outcome { get; }
        public IReadOnlyList<DimensionResult> Dimensions { get; }
        public IReadOnlyList<TriggeredCriticalRule> TriggeredCriticalRules { get; }
        public IReadOnlyList<string> Strengths { get; }
        public IReadOnlyList<string> Omissions { get; }

        internal EvaluationResult(Outcome outcome, IEnumerable<DimensionResult> dimensions,
            IEnumerable<TriggeredCriticalRule> criticalRules)
        {
            Outcome = outcome;
            Dimensions = dimensions.ToList().AsReadOnly();
            TriggeredCriticalRules = criticalRules.ToList().AsReadOnly();
            Strengths = Dimensions.Where(d => d.Result == Domain.Results.Satisfactory)
                .Select(d => d.Feedback).ToList().AsReadOnly();
            Omissions = Dimensions.Where(d => d.Result != Domain.Results.Satisfactory)
                .Select(d => d.Feedback).Concat(TriggeredCriticalRules.Select(c => c.Feedback))
                .ToList().AsReadOnly();
        }
    }
}
