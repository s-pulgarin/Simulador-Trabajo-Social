using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class ResourceDef
    {
        public string id = string.Empty;
        public string name = string.Empty;
        public string initialStatus = string.Empty;
        public List<ConditionDef> requirements = new List<ConditionDef>();
    }
}
