using UnityEngine;

namespace TrabajoSocial.Presentation.Interaction
{
    using System.Collections.Generic;
    using System.Linq;
    using TrabajoSocial.Application;
    using TrabajoSocial.Presentation.Audio;

    public enum ToolKind
    {
        None = 0,
        Phone = 2
    }

    public sealed class ToolInteractable : ActionInteractable
    {
        [SerializeField] ToolKind toolKind = ToolKind.Phone;
        public ToolKind Kind => toolKind;
        protected override bool AlwaysRevealed => toolKind == ToolKind.Phone;
        protected override string NoActionsMessage => toolKind == ToolKind.Phone
            ? "Aún no tienes a quién llamar. Revisa la carpeta médica y habla con Elena."
            : base.NoActionsMessage;

        public override void Interact()
        {
            if (CanInteract && toolKind == ToolKind.Phone && GetEntries().Count > 0)
                Audio.PlayEffect(AudioCueId.PhoneRing);
            base.Interact();
        }

        protected override void Select(string id)
        {
            var previous = Services.Session.GetSnapshot().ActiveDialogueId;
            base.Select(id);
            var current = Services.Session.GetSnapshot().ActiveDialogueId;
            if (toolKind == ToolKind.Phone && !string.IsNullOrEmpty(current) && current != previous)
                Audio.PlayEffect(AudioCueId.PhonePickup);
        }

        protected override IReadOnlyList<ActionAvailability> GetEntries()
        {
            return base.GetEntries().Where(entry => string.IsNullOrEmpty(entry.UnavailableReason))
                .ToList().AsReadOnly();
        }
    }
}
