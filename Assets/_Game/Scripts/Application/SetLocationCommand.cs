using System;
using System.Linq;

namespace TrabajoSocial.Application
{
    public sealed class SetLocationCommand : ICaseCommand
    {
        public string LocationId { get; }

        public SetLocationCommand(string locationId)
        {
            LocationId = locationId;
        }

        internal static void Apply(SetLocationCommand command, CommandContext context)
        {
            if (!context.Definition.locations.Any(location => location.id == command.LocationId))
                throw new InvalidOperationException("UnknownLocation: " + command.LocationId);
            context.Draft.CurrentLocationId = command.LocationId;
        }
    }
}
