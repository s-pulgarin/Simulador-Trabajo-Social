using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class EventDef
    {
        public string id = string.Empty;
        public int atElapsedMinute;
        public List<ConditionDef> conditions = new List<ConditionDef>();
        public List<EffectDef> effects = new List<EffectDef>();
        public string title = string.Empty;
        public string text = string.Empty;
    }
}
