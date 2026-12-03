using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class CommitmentDef
    {
        public string id = string.Empty;
        public string actorId = string.Empty;
        public string task = string.Empty;
        public string initialStatus = string.Empty;
        public List<ConditionDef> requirements = new List<ConditionDef>();
        public List<string> beneficiaryIds = new List<string>();
    }
}
