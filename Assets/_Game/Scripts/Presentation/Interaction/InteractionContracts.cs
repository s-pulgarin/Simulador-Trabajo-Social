using System;
using System.Collections.Generic;
using TrabajoSocial.Application;

namespace TrabajoSocial.Presentation.Interaction
{
    public interface IRevealable
    {
        bool IsRevealed { get; }
    }

    public interface IInteractable
    {
        string Prompt { get; }
        bool CanInteract { get; }
        void Interact();
    }

    public interface IActionMenuPresenter
    {
        void Open(string title, IReadOnlyList<ActionAvailability> actions, Action<string> onSelected, Action onClose);
    }

    public interface INotificationPresenter
    {
        void Show(string message);
        void ShowQueued(IReadOnlyList<string> messages);
    }

    public interface IDossierPresenter
    {
        void Open();
    }

    public interface IClosingFlow
    {
        void Open();
    }
}
