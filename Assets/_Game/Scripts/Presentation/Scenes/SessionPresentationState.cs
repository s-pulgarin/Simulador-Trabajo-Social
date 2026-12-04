using System.Collections.Generic;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Presentation.Scenes
{
    public sealed class SessionPresentationState
    {
        readonly HashSet<string> shownEvents = new HashSet<string>();
        public bool HomeVisitNoticeShown { get; private set; }

        public void MarkHomeVisitNoticeShown() => HomeVisitNoticeShown = true;

        public bool InterconsultaShown { get; private set; }

        public void MarkInterconsultaShown() => InterconsultaShown = true;

        public bool WasEventShown(string id) => shownEvents.Contains(id);

        public void MarkEventShown(string id) => shownEvents.Add(id);

        public PendingEvent NextEvent(CaseSnapshot snapshot)
        {
            foreach (var item in snapshot.PendingEvents)
            {
                if (!WasEventShown(item.Id)) return item;
            }
            return null;
        }
    }
}
