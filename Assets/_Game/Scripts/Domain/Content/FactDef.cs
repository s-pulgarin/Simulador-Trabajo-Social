using System;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class FactDef
    {
        public string id = string.Empty;
        public string text = string.Empty;
        public string sourceId = string.Empty;
        public string kind = string.Empty;
    }
}
