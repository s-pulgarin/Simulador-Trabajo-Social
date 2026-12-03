using UnityEngine;

namespace TrabajoSocial.Presentation.Interaction
{
    using System.Collections.Generic;
    using System.Linq;
    using TrabajoSocial.Application;

    public enum ToolKind
    {
        None = 0,
        Phone = 2
    }

    public sealed class ToolInteractable : ActionInteractable
    {
        [SerializeField] ToolKind toolKind = ToolKind.Phone;
        public ToolKind Kind => toolKind;

        protected override IReadOnlyList<ActionAvailability> GetEntries()
        {
            return base.GetEntries().Where(entry => string.IsNullOrEmpty(entry.UnavailableReason))
                .ToList().AsReadOnly();
        }
    }
}
