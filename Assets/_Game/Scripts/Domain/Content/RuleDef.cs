using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class RuleDef
    {
        public List<ConditionDef> conditions = new List<ConditionDef>();
        public string result = string.Empty;
        public string feedback = string.Empty;
    }
}
