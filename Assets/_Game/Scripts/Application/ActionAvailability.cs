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
            Title=action.title;
            CostMinutes=action.costMinutes;
            UnavailableReason=reason;
        }
    }
}

