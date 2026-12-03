using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class ConditionDef
    {
        public string op = string.Empty;
        public string targetId = string.Empty;
        public int valueInt;
        public string valueString = string.Empty;
        public bool negate;
        public List<AnyOfItemDef> anyOf = new List<AnyOfItemDef>();
    }
}
