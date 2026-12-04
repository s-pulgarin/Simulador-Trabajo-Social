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
    public class ActionInteractable : MonoBehaviour, IInteractable, IGameServicesConsumer, IAudioConsumer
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
        public string Prompt => label;
        protected virtual string NoActionsMessage => "Nada que hacer aquí ahora";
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
                .Where(action => actionIds.Contains(action.Id))
                .ToList().AsReadOnly();
        }

        public virtual void Interact()
        {
            if (!CanInteract) return;
            var entries = GetEntries();
            if (entries.Count == 0)
            {
                Notify(NoActionsMessage);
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
