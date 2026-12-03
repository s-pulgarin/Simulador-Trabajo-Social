using System;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class AnyOfItemDef
    {
        public string op = string.Empty;
        public string targetId = string.Empty;
        public int valueInt;
        public string valueString = string.Empty;
        public bool negate;
    }
}
