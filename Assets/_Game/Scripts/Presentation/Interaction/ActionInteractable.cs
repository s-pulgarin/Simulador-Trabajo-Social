using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Application;
using TrabajoSocial.Presentation.Composition;
using UnityEngine;

namespace TrabajoSocial.Presentation.Interaction
{
    public class ActionInteractable : MonoBehaviour, IInteractable, IGameServicesConsumer
    {
        [SerializeField] string label;
        [SerializeField] string[] actionIds = Array.Empty<string>();
        [SerializeField] MonoBehaviour actionMenuPresenter;
        [SerializeField] MonoBehaviour notificationPresenter;
        protected GameServices Services { get; private set; }
        IActionMenuPresenter menu;
        INotificationPresenter notifications;
        IDisposable modal;
        public string Prompt => label;
        public bool CanInteract => Services != null && !Services.Modals.MovementBlocked && isActiveAndEnabled;
        public void Bind(GameServices services) => Services = services;

        public void Initialize(IActionMenuPresenter menu, INotificationPresenter notifications)
        {
            this.menu = menu;
            this.notifications = notifications;
        }

        protected virtual IReadOnlyList<ActionAvailability> GetEntries()
        {
            return Services.Actions.GetAvailableActions(Services.Session.GetSnapshot(), Services.Definition)
                .Where(action => actionIds.Contains(action.Id) && action.UnavailableReason == null)
                .ToList().AsReadOnly();
        }

        public void Interact()
        {
            if (!CanInteract) return;
            var entries = GetEntries();
            if (entries.Count == 0)
            {
                Notify("Nada que hacer aquí ahora");
                return;
            }
            var presenter = menu ?? actionMenuPresenter as IActionMenuPresenter;
            if (presenter == null)
            {
                Notify("Action menu presenter is not configured.");
                return;
            }
            modal = Services.Modals.Acquire();
            try
            {
                presenter.Open(label, entries, id =>
                {
                    if (modal == null) return;
                    CloseMenu();
                    if (entries.Any(entry => entry.Id == id)) Select(id);
                }, CloseMenu);
            }
            catch
            {
                CloseMenu();
                throw;
            }
        }

        protected virtual void Select(string id)
        {
            if (Services.Modals.MovementBlocked) return;
            var result = Services.Session.Execute(new PerformActionCommand(id));
            if (!result.Success) Notify(result.Error);
        }

        protected void Notify(string message)
        {
            var presenter = notifications ?? notificationPresenter as INotificationPresenter;
            if (presenter != null) presenter.Show(message);
            else Debug.Log(message, this);
        }

        void CloseMenu()
        {
            modal?.Dispose();
            modal = null;
        }

        protected virtual void OnDisable() => CloseMenu();
    }
}
