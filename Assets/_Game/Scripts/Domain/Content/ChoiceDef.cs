using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class ChoiceDef
    {
        public string id = string.Empty;
        public string text = string.Empty;
        public string repeat = string.Empty;
        public List<TextVariantDef> textVariants = new List<TextVariantDef>();
        public List<BranchDef> branches = new List<BranchDef>();
        public List<string> sourceChoices = new List<string>();
        public List<ConditionDef> conditions = new List<ConditionDef>();
        public List<EffectDef> effects = new List<EffectDef>();
        public string nextNodeId = string.Empty;
        public bool endDialogue;
        public string onceKey = string.Empty;
    }
}
