using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class DialogueDef
    {
        public string id = string.Empty;
        public string characterId = string.Empty;
        public string entryNodeId = string.Empty;
        public string reentryNodeId = string.Empty;
        public List<NodeDef> nodes = new List<NodeDef>();
    }
}
