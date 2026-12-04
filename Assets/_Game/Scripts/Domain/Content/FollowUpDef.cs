using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class FollowUpDef
    {
        public string id = string.Empty;
        public string label = string.Empty;
        public List<ConditionDef> unlockConditions = new List<ConditionDef>();
    }
}
