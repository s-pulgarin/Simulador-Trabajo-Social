using System.Collections.Generic;
using System.Linq;
namespace TrabajoSocial.Domain
{
    public sealed class HistoryEntry
    {
        public string ActionId
        {
            get;
        }
        public string NodeId
        {
            get;
        }
        public string ChoiceId
        {
            get;
        }
        public int ElapsedMinutes
        {
            get;
        }
        public IReadOnlyList<string> Effects
        {
            get;
        }
        public HistoryEntry(string actionId, string nodeId, string choiceId, int minute, IEnumerable<string> effects)
        {
            ActionId=actionId;
            NodeId=nodeId;
            ChoiceId=choiceId;
            ElapsedMinutes=minute;
            Effects=effects.ToList().AsReadOnly();
        }
    }
}

