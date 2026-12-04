using TrabajoSocial.Application;
using TrabajoSocial.Presentation.Composition;
using UnityEngine;

namespace TrabajoSocial.Presentation.Interaction
{
    public sealed class SceneTransitionInteractable : MonoBehaviour, IInteractable, IRevealable,
        IGameServicesConsumer, IGameContextConsumer
    {
        [SerializeField] string label;
        [SerializeField] string actionId;
        GameServices services;
        GameBootstrapper bootstrapper;
        INotificationPresenter notifications;
        public string Prompt => label;
        public bool IsRevealed => services != null && Access != ActionAccess.Unknown;
        ActionAccess Access
        {
            get
            {
                foreach (var action in services.Definition.actions)
                {
                    if (action.id == actionId)
                        return services.Actions.GetAccess(action, services.Session.GetSnapshot());
                }
                return ActionAccess.Unknown;
            }
        }
        public bool CanInteract => services != null && !services.Modals.MovementBlocked && isActiveAndEnabled;
        public void Bind(GameServices services) => this.services = services;
        public void BindContext(GameBootstrapper value) => bootstrapper = value;
        public void Initialize(INotificationPresenter notifications) => this.notifications = notifications;

        public void Interact()
        {
            if (!CanInteract || !IsRevealed) return;
            if (Access == ActionAccess.Waiting)
            {
                Notify("Todavía no es posible: " + label + ". Más tarde.");
                return;
            }
            LocalActionExecution.Execute(services, bootstrapper, actionId, Notify);
        }

        void Notify(string message)
        {
            if (notifications != null) notifications.Show(message);
            else Debug.Log(message, this);
        }
    }
}
