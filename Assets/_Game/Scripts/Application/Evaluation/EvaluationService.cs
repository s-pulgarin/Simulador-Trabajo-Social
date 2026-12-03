using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Application
{
    public sealed class EvaluationService
    {
        private readonly IConditionEvaluator evaluator;

        public EvaluationService(IConditionEvaluator evaluator)
        {
            this.evaluator = evaluator ?? throw new ArgumentNullException(nameof(evaluator));
        }

        public EvaluationResult Evaluate(CaseSnapshot finalSnapshot, CaseDefinition definition)
        {
            if (finalSnapshot == null) throw new ArgumentNullException(nameof(finalSnapshot));
            if (definition == null) throw new ArgumentNullException(nameof(definition));
            if (finalSnapshot.Status != CaseStatus.Finished || finalSnapshot.FinalReport == null)
                throw new InvalidOperationException("Evaluation requires a Finished snapshot with a final report.");
            var dimensions = new List<DimensionResult>();
            foreach (var dimension in definition.rubric)
            {
                var rule = dimension.rules.FirstOrDefault(r => evaluator.AreAllMet(r.conditions, finalSnapshot));
                if (rule == null) throw new InvalidOperationException("Missing fallback: " + dimension.dimensionId);
                dimensions.Add(new DimensionResult(dimension.dimensionId, rule.result, rule.feedback));
            }
            var critical = definition.criticalRules.Where(r => evaluator.AreAllMet(r.conditions, finalSnapshot))
                .Select(r => new TriggeredCriticalRule(r.id, r.feedback)).ToList();
            var outcome = critical.Count > 0 ? Outcome.Insufficient :
                dimensions.Count == 5 && dimensions.All(d => d.Result == Results.Satisfactory) ?
                Outcome.Favorable : Outcome.Partial;
            return new EvaluationResult(outcome, dimensions, critical);
        }
    }
}
