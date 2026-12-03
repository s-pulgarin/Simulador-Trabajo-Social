using System.Collections.Generic;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Application
{
    internal sealed partial class ContentValidation
    {
        private void Conditions(List<ConditionDef> conditions, string path)
        {
            if (conditions == null) { Error(path, "List is null."); return; }
            for (var i = 0; i < conditions.Count; i++)
            {
                var condition = conditions[i];
                var p = path + $"[{i}]";
                if (condition == null) { Error(p, "Condition is null."); continue; }
                if (condition.anyOf == null) { Error(p + ".anyOf", "List is null."); continue; }
                if (condition.anyOf.Count > 0)
                {
                    if (!string.IsNullOrEmpty(condition.op)) Error(p + ".op", "OR group must have empty op.");
                    for (var j = 0; j < condition.anyOf.Count; j++)
                    {
                        var item = condition.anyOf[j];
                        var itemPath = p + $".anyOf[{j}]";
                        if (item == null) Error(itemPath, "Condition is null.");
                        else Operation(item.op, false, item.targetId, item.valueInt, item.valueString, itemPath);
                    }
                }
                else Operation(condition.op, false, condition.targetId, condition.valueInt, condition.valueString, p);
            }
        }

        private void Effects(List<EffectDef> effects, string path)
        {
            if (effects == null) { Error(path, "List is null."); return; }
            for (var i = 0; i < effects.Count; i++)
            {
                var effect = effects[i];
                if (effect == null) { Error(path + $"[{i}]", "Effect is null."); continue; }
                Operation(effect.op, true, effect.targetId, effect.valueInt, effect.valueString, path + $"[{i}]");
            }
        }

        private void Operation(string op, bool isEffect, string target, int number, string value, string path)
        {
            if (!OperationRegistry.TryGet(op, isEffect, out var spec))
            {
                Error(path + ".op", $"Unknown {(isEffect ? "effect" : "condition")} operation '{op}'.");
                return;
            }
            switch (spec.Target)
            {
                case OperationTarget.Fact: Reference(target, facts, path + ".targetId"); break;
                case OperationTarget.Risk: Reference(target, risks, path + ".targetId"); break;
                case OperationTarget.Character: Reference(target, characters, path + ".targetId"); break;
                case OperationTarget.Action: Reference(target, actions, path + ".targetId"); break;
                case OperationTarget.Commitment: Reference(target, commitments, path + ".targetId"); break;
                case OperationTarget.Resource: Reference(target, resources, path + ".targetId"); break;
                case OperationTarget.Key: Required(target, path + ".targetId"); break;
                case OperationTarget.ReportRelationEndpoint:
                    ReportEvidenceReference(target, path + ".targetId");
                    break;
                case OperationTarget.ReportItem:
                    if (Required(target, path + ".targetId") && !facts.Contains(target) && !risks.Contains(target) &&
                        !commitments.Contains(target) && !resources.Contains(target) && !followUps.Contains(target))
                        Error(path + ".targetId", $"Unknown report item '{target}'.");
                    break;
            }
            switch (spec.Value)
            {
                case OperationValue.TrustThreshold:
                    if (number < 0 || number > 100) Error(path + ".valueInt",
                        "Trust threshold must be between 0 and 100.");
                    break;
                case OperationValue.ElapsedMinutes:
                    if (number < 0) Error(path + ".valueInt", "Elapsed time cannot be negative.");
                    break;
                case OperationValue.String: Required(value, path + ".valueString"); break;
                case OperationValue.Status: Status(value, path + ".valueString"); break;
                case OperationValue.Recommendation: Reference(value, recommendations, path + ".valueString"); break;
                case OperationValue.ReportEvidenceId:
                    ReportEvidenceReference(value, path + ".valueString");
                    if (target == value) Error(path + ".valueString", "Relation endpoints must be different.");
                    break;
                case OperationValue.PriorityRank:
                    if (number < 1) Error(path + ".valueInt", "Priority rank must be at least 1.");
                    break;
            }
        }

        private void ReportEvidenceReference(string id, string path)
        {
            if (Required(id, path) && !facts.Contains(id) && !risks.Contains(id))
                Error(path, $"Unknown fact or risk '{id}'.");
        }
    }
}
