using System;
using System.Linq;
using TrabajoSocial.Application;
using TrabajoSocial.Presentation.Composition;

namespace TrabajoSocial.Presentation.Interaction
{
    internal static class LocalActionExecution
    {
        internal static void Execute(GameServices services, GameBootstrapper bootstrapper,
            string id, Action<string> notify)
        {
            var action = services.Definition.actions.SingleOrDefault(item => item.id == id);
            if (action != null && !string.IsNullOrEmpty(action.locationId) && bootstrapper != null &&
                services.Session.GetSnapshot().CurrentLocationId != action.locationId &&
                bootstrapper.IsLocalLocation(action.locationId))
            {
                var move = services.Session.Execute(new SetLocationCommand(action.locationId));
                if (!move.Success)
                {
                    notify(move.Error);
                    return;
                }
            }
            var result = services.Session.Execute(new PerformActionCommand(id));
            if (!result.Success) notify(result.Error);
        }
    }
}
