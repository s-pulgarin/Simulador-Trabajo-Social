using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class BranchDef
    {
        public string to = string.Empty;
        public List<ConditionDef> conditions = new List<ConditionDef>();
        public List<EffectDef> effects = new List<EffectDef>();
        public List<string> onceKeys = new List<string>();
        public string guard = string.Empty;
    }
}
