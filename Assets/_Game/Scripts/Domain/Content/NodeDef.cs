using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class NodeDef
    {
        public string id = string.Empty;
        public string text = string.Empty;
        public string @auto = string.Empty;
        public List<TextVariantDef> textVariants = new List<TextVariantDef>();
        public List<ChoiceDef> choices = new List<ChoiceDef>();
    }
}
