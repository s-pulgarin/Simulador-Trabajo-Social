using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class ChoiceDef
    {
        public string id = string.Empty;
        public string text = string.Empty;
        public List<ConditionDef> conditions = new List<ConditionDef>();
        public List<EffectDef> effects = new List<EffectDef>();
        public string nextNodeId = string.Empty;
        public bool endDialogue;
        public string onceKey = string.Empty;
    }
}
