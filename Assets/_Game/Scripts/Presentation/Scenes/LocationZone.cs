using TrabajoSocial.Application;
using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Player;
using UnityEngine;

namespace TrabajoSocial.Presentation.Scenes
{
    [RequireComponent(typeof(Collider))]
    public sealed class LocationZone : MonoBehaviour, IGameServicesConsumer
    {
        [SerializeField] string locationId;
        [SerializeField] SceneComposer composer;
        GameServices services;
        public void Bind(GameServices services) => this.services = services;

        void OnTriggerEnter(Collider other)
        {
            if (services == null || services.Modals.MovementBlocked ||
                other.GetComponentInParent<PlayerController>() == null) return;
            if (composer == null || composer.Bootstrapper == null) return;
            if (services.Session.GetSnapshot().CurrentLocationId == locationId) return;
            if (!composer.Bootstrapper.IsLocalLocation(locationId))
            {
                Debug.LogError("LocationZone cannot travel between scenes: " + locationId, this);
                return;
            }
            var result = services.Session.Execute(new SetLocationCommand(locationId));
            if (!result.Success) Debug.LogWarning(result.Error, this);
        }
    }
}
