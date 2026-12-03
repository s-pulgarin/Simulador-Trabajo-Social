using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Application;
using UnityEngine;

namespace TrabajoSocial.Presentation.Interaction
{
    public enum ToolKind
    {
        None,
        Computer,
        Phone
    }

    public sealed class ToolInteractable : ActionInteractable
    {
        const string DossierId = "ui:dossier";
        const string ClosingId = "ui:closing";
        [SerializeField] ToolKind toolKind;
        [SerializeField] MonoBehaviour dossierPresenter;
        [SerializeField] MonoBehaviour closingFlow;
        IDossierPresenter dossier;
        IClosingFlow closing;

        public void InitializeTools(IDossierPresenter dossier, IClosingFlow closing)
        {
            this.dossier = dossier;
            this.closing = closing;
        }

        protected override IReadOnlyList<ActionAvailability> GetEntries()
        {
            var entries = base.GetEntries().ToList();
            if (toolKind != ToolKind.Computer) return entries.AsReadOnly();
            entries.Add(ActionAvailability.PresentationEntry(DossierId, "Expediente"));
            entries.Add(ActionAvailability.PresentationEntry(ClosingId, "Presentar informe/cerrar caso"));
            return entries.AsReadOnly();
        }

        protected override void Select(string id)
        {
            if (Services.Modals.MovementBlocked) return;
            if (id == DossierId) (dossier ?? dossierPresenter as IDossierPresenter)?.Open();
            else if (id == ClosingId) (closing ?? closingFlow as IClosingFlow)?.Open();
            else base.Select(id);
        }
    }
}
