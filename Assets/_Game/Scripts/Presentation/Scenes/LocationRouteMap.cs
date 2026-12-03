using System;
using System.Collections.Generic;

namespace TrabajoSocial.Presentation.Scenes
{
    public sealed class LocationRouteMap
    {
        readonly Dictionary<string, LocationRoute> routes = new Dictionary<string, LocationRoute>();

        public LocationRouteMap(IEnumerable<LocationRoute> routes)
        {
            if (routes == null) throw new ArgumentNullException(nameof(routes));
            foreach (var route in routes)
            {
                if (route == null || string.IsNullOrWhiteSpace(route.locationId) ||
                    string.IsNullOrWhiteSpace(route.sceneName) || string.IsNullOrWhiteSpace(route.spawnPointId))
                    throw new ArgumentException("Location routes require location, scene and spawn IDs.");
                if (this.routes.ContainsKey(route.locationId))
                    throw new ArgumentException("Duplicate location route: " + route.locationId);
                this.routes.Add(route.locationId, new LocationRoute
                {
                    locationId = route.locationId,
                    sceneName = route.sceneName,
                    spawnPointId = route.spawnPointId
                });
            }
        }

        public LocationRoute Resolve(string locationId)
        {
            if (locationId == null || !routes.TryGetValue(locationId, out var route))
                throw new InvalidOperationException("Missing location route: " + locationId);
            return new LocationRoute
            {
                locationId = route.locationId,
                sceneName = route.sceneName,
                spawnPointId = route.spawnPointId
            };
        }
    }
}
