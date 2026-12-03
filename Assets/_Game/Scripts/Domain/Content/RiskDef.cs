using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class RiskDef
    {
        public string id = string.Empty;
        public string label = string.Empty;
        public List<ConditionDef> unlockConditions = new List<ConditionDef>();
    }
}
