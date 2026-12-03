using TrabajoSocial.Application;
using TrabajoSocial.Presentation.Composition;
using UnityEngine;

namespace TrabajoSocial.Presentation.Interaction
{
    public sealed class SceneTransitionInteractable : MonoBehaviour, IInteractable, IGameServicesConsumer
    {
        [SerializeField] string label;
        [SerializeField] string actionId;
        GameServices services;
        INotificationPresenter notifications;
        public string Prompt => label;
        public bool CanInteract => services != null && !services.Modals.MovementBlocked && isActiveAndEnabled;
        public void Bind(GameServices services) => this.services = services;
        public void Initialize(INotificationPresenter notifications) => this.notifications = notifications;

        public void Interact()
        {
            if (!CanInteract) return;
            var result = services.Session.Execute(new PerformActionCommand(actionId));
            if (result.Success) return;
            if (notifications != null) notifications.Show(result.Error);
            else Debug.Log(result.Error, this);
        }
    }
}
