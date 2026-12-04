using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class ActionDef
    {
        public string id = string.Empty;
        public string title = string.Empty;
        public string description = string.Empty;
        public string channel = string.Empty;
        public string locationId = string.Empty;
        public int costMinutes;
        public bool repeatable;
        public List<ConditionDef> conditions = new List<ConditionDef>();
        public string dialogueId = string.Empty;
        public List<EffectDef> effects = new List<EffectDef>();
        public string moveToLocationId = string.Empty;
    }
}
