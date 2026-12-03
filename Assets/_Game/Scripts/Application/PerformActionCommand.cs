using TrabajoSocial.Domain;
namespace TrabajoSocial.Application
{
    public sealed class PerformActionCommand : ICaseCommand
    {
        public string ActionId
        {
            get;
        }
        public PerformActionCommand(string actionId)
        {
            ActionId=actionId;
        }
    }
}

