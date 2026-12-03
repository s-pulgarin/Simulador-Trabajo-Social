using System;
using System.Collections.Generic;
using System.Linq;
namespace TrabajoSocial.Domain
{
    public sealed class ConditionEvaluator : IConditionEvaluator
    {
        readonly Dictionary<string, Func<ConditionDef, CaseSnapshot, bool>> handlers=new Dictionary<string,
            Func<ConditionDef, CaseSnapshot, bool>>(StringComparer.Ordinal);
        public ConditionEvaluator()
        {
            Register(ConditionOps.HasFact, (c, s)=>s.Facts.ContainsKey(c.targetId));
            Register(ConditionOps.HasFinding, (c, s)=>s.PlayerFindings.Contains(c.targetId));
            Register(ConditionOps.TrustAtLeast, (c, s)=>s.TrustByCharacter.TryGetValue(c.targetId, out var v)&&
                v>=c.valueInt);
            Register(ConditionOps.ActionDone, (c, s)=>s.CompletedActions.TryGetValue(c.targetId, out var v)&&v>0);
            Register(ConditionOps.CommitmentStatus, (c, s)=>s.Commitments.TryGetValue(c.targetId, out var v)&&
                v.Status==c.valueString);
            Register(ConditionOps.ResourceStatus, (c, s)=>s.Resources.TryGetValue(c.targetId, out var v)&&
                v.Status==c.valueString);
            Register(ConditionOps.PreferenceEquals, (c, s)=>s.Preferences.TryGetValue(c.targetId, out var v)&&
                v==c.valueString);
            Register(ConditionOps.FlagEquals, (c, s)=>s.Flags.TryGetValue(c.targetId, out var v)&&v==c.valueString);
            Register(ConditionOps.TimeAtLeast, (c, s)=>s.ElapsedMinutes>=c.valueInt);
            Register(ConditionOps.ReportContains, (c, s)=>s.FinalReport!=null&&s.FinalReport.Contains(c.targetId));
            Register(ConditionOps.ReportRelates, (c, s) => s.FinalReport != null &&
                s.FinalReport.Relations.Any(r =>
                    (r.FromId == c.targetId && r.ToId == c.valueString) ||
                    (r.FromId == c.valueString && r.ToId == c.targetId)));
            Register(ConditionOps.ReportPriorityAtMost, (c, s) => s.FinalReport != null &&
                s.FinalReport.Priorities.Take(c.valueInt).Contains(c.targetId));
            Register(ConditionOps.RecommendationEquals, (c, s)=>s.FinalReport!=null&&
                s.FinalReport.RecommendationId==c.valueString);
        }
        public void Register(string op, Func<ConditionDef, CaseSnapshot, bool> handler)=>handlers.Add(op,
            handler??throw new ArgumentNullException(nameof(handler)));
        public bool AreAllMet(IReadOnlyList<ConditionDef> conditions, CaseSnapshot snapshot)=>conditions.All(c=>
            IsMet(c, snapshot));
        public bool IsMet(ConditionDef c, CaseSnapshot s)
        {
            bool result;
            if(c.anyOf.Count>0)result=c.anyOf.Any(x=>IsMet(new ConditionDef
            {
                op = x.op, targetId = x.targetId, valueInt = x.valueInt,
                valueString = x.valueString, negate = x.negate
            }, s));
            else if(handlers.TryGetValue(c.op, out var h))result=h(c, s);
            else throw new InvalidOperationException("Unknown condition operation: "+c.op);
            return c.negate?!result:result;
        }
    }
}

