using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class NodeDef
    {
        public string id = string.Empty;
        public string text = string.Empty;
        public List<ChoiceDef> choices = new List<ChoiceDef>();
    }
}
