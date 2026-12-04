using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Application;
using TrabajoSocial.Presentation.Audio;
using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Ui;
using UnityEngine;

namespace TrabajoSocial.Presentation.Interaction
{
    public class ActionInteractable : MonoBehaviour, IInteractable, IRevealable,
        IGameServicesConsumer, IGameContextConsumer, IAudioConsumer
    {
        [SerializeField] string label;
        [SerializeField] string[] actionIds = Array.Empty<string>();
        [SerializeField] MonoBehaviour actionMenuPresenter;
        [SerializeField] MonoBehaviour notificationPresenter;
        protected GameServices Services { get; private set; }
        protected IAudioService Audio { get; private set; } = new NullAudioService();
        public void BindAudio(IAudioService audio) => Audio = audio ?? new NullAudioService();
        IActionMenuPresenter menu;
        INotificationPresenter notifications;
        IDisposable modal;
        GameBootstrapper bootstrapper;
        public string Prompt => label;
        protected virtual bool AlwaysRevealed => false;
        public bool IsRevealed => Services != null && (AlwaysRevealed || Access != ActionAccess.Unknown);
        ActionAccess Access
        {
            get
            {
                var snapshot = Services.Session.GetSnapshot();
                return Services.Definition.actions.Where(action => actionIds.Contains(action.id))
                    .Select(action => Services.Actions.GetAccess(action, snapshot))
                    .DefaultIfEmpty(ActionAccess.Unknown).Max();
            }
        }
        protected virtual string NoActionsMessage => "Nada que hacer aquí ahora";
        public bool CanInteract => Services != null && !Services.Modals.MovementBlocked && isActiveAndEnabled;
        public void Bind(GameServices services) => Services = services;
        public void BindContext(GameBootstrapper value) => bootstrapper = value;

        public void Initialize(IActionMenuPresenter menu, INotificationPresenter notifications)
        {
            this.menu = menu;
            this.notifications = notifications;
        }

        protected virtual IReadOnlyList<ActionAvailability> GetEntries()
        {
            var snapshot = Services.Session.GetSnapshot();
            var availableIds = Services.Definition.actions.Where(action => actionIds.Contains(action.id) &&
                Services.Actions.GetAccess(action, snapshot) == ActionAccess.Available)
                .Select(action => action.id).ToArray();
            return Services.Actions.GetUnlockedActions(snapshot, Services.Definition)
                .Where(action => availableIds.Contains(action.Id))
                .ToList().AsReadOnly();
        }

        public virtual void Interact()
        {
            if (!CanInteract || !IsRevealed) return;
            var entries = GetEntries();
            if (entries.Count == 0)
            {
                Notify(Access == ActionAccess.Waiting
                    ? "Todavía no es posible: " + label + ". Más tarde."
                    : NoActionsMessage);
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
            LocalActionExecution.Execute(Services, bootstrapper, id, Notify);
        }

        protected void Notify(string message)
        {
            var presenter = notifications ?? notificationPresenter as INotificationPresenter;
            if (presenter == null)
            {
                var fallback = gameObject.AddComponent<NotificationPresenter>();
                fallback.BindAudio(Audio);
                fallback.Bind(Services);
                notifications = fallback;
                presenter = fallback;
            }
            presenter.Show(message);
        }

        void CloseMenu()
        {
            modal?.Dispose();
            modal = null;
        }

        protected virtual void OnDisable() => CloseMenu();
    }
}
