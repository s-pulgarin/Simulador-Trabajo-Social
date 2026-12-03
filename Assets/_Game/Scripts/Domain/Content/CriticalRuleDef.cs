using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class CriticalRuleDef
    {
        public string id = string.Empty;
        public List<ConditionDef> conditions = new List<ConditionDef>();
        public string feedback = string.Empty;
    }
}
