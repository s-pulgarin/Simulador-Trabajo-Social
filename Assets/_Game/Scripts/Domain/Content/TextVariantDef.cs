using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class TextVariantDef
    {
        public List<ConditionDef> conditions = new List<ConditionDef>();
        public string text = string.Empty;
    }
}
