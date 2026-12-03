using System;
using System.Collections.Generic;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class CaseDefinition
    {
        public int schemaVersion = 1;
        public string id = string.Empty;
        public string title = string.Empty;
        public int startMinuteOfDay;
        public int durationMinutes;
        public string startLocationId = string.Empty;
        public List<LocationDef> locations = new List<LocationDef>();
        public List<CharacterDef> characters = new List<CharacterDef>();
        public List<FactDef> facts = new List<FactDef>();
        public List<ActionDef> actions = new List<ActionDef>();
        public List<DialogueDef> dialogues = new List<DialogueDef>();
        public List<CommitmentDef> commitments = new List<CommitmentDef>();
        public List<ResourceDef> resources = new List<ResourceDef>();
        public List<EventDef> events = new List<EventDef>();
        public List<RiskDef> risks = new List<RiskDef>();
        public List<FollowUpDef> followUps = new List<FollowUpDef>();
        public List<DimensionDef> rubric = new List<DimensionDef>();
        public List<CriticalRuleDef> criticalRules = new List<CriticalRuleDef>();
        public List<RecommendationDef> recommendations = new List<RecommendationDef>();
    }
}
