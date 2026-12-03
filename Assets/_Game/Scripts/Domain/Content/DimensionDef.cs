using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class DimensionDef
    {
        public string dimensionId = string.Empty;
        public List<RuleDef> rules = new List<RuleDef>();
    }
}
