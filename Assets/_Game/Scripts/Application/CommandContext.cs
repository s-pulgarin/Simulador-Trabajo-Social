using System.Collections.Generic;
using TrabajoSocial.Domain;
namespace TrabajoSocial.Application
{
    public sealed class CommandContext
    {
        public CaseDefinition Definition
        {
            get;
        }
        public CaseSnapshot Before
        {
            get;
        }
        public CaseState Draft
        {
            get;
        }
        public int CostMinutes
        {
            get;
            set;
        }
        public string ActionId
        {
            get;
            set;
        }
        public string NodeId
        {
            get;
            set;
        }
        public string ChoiceId
        {
            get;
            set;
        }
        readonly EffectApplier effects;
        readonly List<string> applied=new List<string>();
        internal IReadOnlyList<string> AppliedEffects=>applied;
        internal CommandContext(CaseDefinition definition, CaseSnapshot before, CaseState draft, EffectApplier effects)
        {
            Definition=definition;
            Before=before;
            Draft=draft;
            this.effects=effects;
        }
        public void Apply(EffectDef effect)
        {
            if(effects.Apply(effect, Draft,
                Definition))applied.Add(effect.op+":"+effect.targetId+":"+effect.valueInt+":"+effect.valueString);
        }
    }
}

