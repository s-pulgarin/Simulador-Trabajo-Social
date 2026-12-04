using TrabajoSocial.Presentation.Ui;
using UnityEngine;

namespace TrabajoSocial.Presentation.Interaction
{
    public enum DocumentKind
    {
        Interconsulta,
        MedicalFolder,
        SocialDossier,
        FinalReport
    }

    public sealed class DocumentInteractable : ActionInteractable
    {
        protected override bool AlwaysRevealed => true;
        [SerializeField] DocumentKind documentKind;
        [SerializeField] InterconsultaPresenter interconsultaPresenter;
        [SerializeField] MonoBehaviour dossierPresenter;
        [SerializeField] MonoBehaviour closingFlow;

        public override void Interact()
        {
            if (!CanInteract) return;
            switch (documentKind)
            {
                case DocumentKind.Interconsulta:
                    interconsultaPresenter?.Open();
                    break;
                case DocumentKind.MedicalFolder:
                    base.Interact();
                    break;
                case DocumentKind.SocialDossier:
                    (dossierPresenter as IDossierPresenter)?.Open();
                    break;
                case DocumentKind.FinalReport:
                    (closingFlow as IClosingFlow)?.Open();
                    break;
            }
        }
    }
}
