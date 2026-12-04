using TrabajoSocial.Domain;
namespace TrabajoSocial.Application
{
    public sealed class ActionAvailability
    {
        public string Id
        {
            get;
        }
        public string Title
        {
            get;
        }
        public string LocationId
        {
            get;
        }
        public int CostMinutes
        {
            get;
        }
        public string UnavailableReason
        {
            get;
        }
        internal ActionAvailability(ActionDef action, string reason)
        {
            Id=action.id;
            LocationId = action.locationId;
            Title=action.title;
            CostMinutes=action.costMinutes;
            UnavailableReason=reason;
        }

        public static ActionAvailability PresentationEntry(string id, string title)
        {
            return new ActionAvailability(new ActionDef { id = id, title = title }, null);
        }
    }
}

