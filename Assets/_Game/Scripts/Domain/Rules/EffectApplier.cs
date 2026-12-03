using System;
using System.Collections.Generic;
using System.Linq;
namespace TrabajoSocial.Domain
{
    public sealed class EffectApplier
    {
        readonly IConditionEvaluator evaluator;
        readonly Dictionary<string, Action<EffectDef, CaseState, CaseDefinition>> handlers=new Dictionary<string,
            Action<EffectDef, CaseState, CaseDefinition>>(StringComparer.Ordinal);
        public EffectApplier(IConditionEvaluator evaluator)
        {
            this.evaluator=evaluator??throw new ArgumentNullException(nameof(evaluator));
            Register(EffectOps.AddFact, (e, s, d)=>
            {
                var f=d.facts.SingleOrDefault(x=>
                    x.id==e.targetId)??throw new InvalidOperationException("Unknown fact: "+e.targetId);
                if(!s.Facts.ContainsKey(f.id))s.Facts.Add(f.id, new FactRecord(f, s.ElapsedMinutes));
            }
            );
            Register(EffectOps.ChangeTrust, (e, s, d)=>
            {
                if(!s.TrustByCharacter.TryGetValue(e.targetId,
                    out var v))throw new InvalidOperationException("Unknown character: "+e.targetId);
                s.TrustByCharacter[e.targetId]=(int)Math.Max(0L, Math.Min(100L, (long)v+e.valueInt));
            }
            );
            Register(EffectOps.SetPreference, (e, s, d)=>s.Preferences[e.targetId]=e.valueString);
            Register(EffectOps.SetFlag, (e, s, d)=>s.Flags[e.targetId]=e.valueString);
            Register(EffectOps.SetCommitmentStatus, (e, s, d)=>
            {
                CheckStatus(e.valueString);
                if(!s.Commitments.ContainsKey(e.targetId))throw new
                    InvalidOperationException("Unknown commitment: "+e.targetId);
                s.Commitments[e.targetId]=new CommitmentState(e.targetId, e.valueString);
            }
            );
            Register(EffectOps.SetResourceStatus, (e, s, d)=>
            {
                CheckStatus(e.valueString);
                if(!s.Resources.ContainsKey(e.targetId))throw new
                    InvalidOperationException("Unknown resource: "+e.targetId);
                s.Resources[e.targetId]=new ResourceState(e.targetId, e.valueString);
            }
            );
            Register(EffectOps.MarkActionDone, (e, s, d)=>
            {
                if(!d.actions.Any(a=>
                    a.id==e.targetId))throw new InvalidOperationException("Unknown action: "+e.targetId);
                s.CompletedActions.TryGetValue(e.targetId, out var count);
                s.CompletedActions[e.targetId]=checked(count+1);
            }
            );
        }
        static void CheckStatus(string status)
        {
            if(status!=Statuses.Pending&&status!=Statuses.Conditional&&status!=Statuses.Confirmed&&
                status!=Statuses.Rejected)throw new InvalidOperationException("Unknown status: "+status);
        }
        public void Register(string op, Action<EffectDef, CaseState, CaseDefinition> handler)=>handlers.Add(op,
            handler??throw new ArgumentNullException(nameof(handler)));
        public bool Apply(EffectDef effect, CaseState draft, CaseDefinition definition)
        {
            if(!handlers.TryGetValue(effect.op,
                out var handler))throw new InvalidOperationException("Unknown effect operation: "+effect.op);
            if(!string.IsNullOrEmpty(effect.onceKey)&&draft.AppliedOnceKeys.Contains(effect.onceKey))return false;
            handler(effect, draft, definition);
            if(!string.IsNullOrEmpty(effect.onceKey))draft.AppliedOnceKeys.Add(effect.onceKey);
            return true;
        }
        // Call after the complete effect set and crossed events, before committing the draft.
        public void ValidateConfirmations(CaseState draft, CaseDefinition definition, CaseSnapshot before = null)
        {
            var snapshot = new CaseSnapshot(draft, definition);
            foreach (var c in definition.commitments)
            {
                var status = draft.Commitments[c.id].Status;
                CheckStatus(status);
                if (status == Statuses.Confirmed &&
                    (before == null || before.Commitments[c.id].Status != Statuses.Confirmed) &&
                    !evaluator.AreAllMet(c.requirements, snapshot))
                    throw new InvalidOperationException("Commitment requirements not met: " + c.id);
            }
            foreach (var r in definition.resources)
            {
                var status = draft.Resources[r.id].Status;
                CheckStatus(status);
                if (status == Statuses.Confirmed &&
                    (before == null || before.Resources[r.id].Status != Statuses.Confirmed) &&
                    !evaluator.AreAllMet(r.requirements, snapshot))
                    throw new InvalidOperationException("Resource requirements not met: " + r.id);
            }
        }
    }
}

