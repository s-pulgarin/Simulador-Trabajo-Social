using System;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Application
{
    public sealed class GameServices
    {
        readonly Func<CaseSession> createSession;
        public CaseDefinition Definition { get; }
        public CaseSession Session { get; private set; }
        public ActionService Actions { get; }
        public DialogueService Dialogue { get; }
        public DossierService Dossier { get; }
        public EvaluationService Evaluation { get; }
        public ModalState Modals { get; } = new ModalState();
        public event Action SessionChanged;

        public GameServices(CaseDefinition definition, Func<CaseSession> createSession, ActionService actions,
            DialogueService dialogue, DossierService dossier, EvaluationService evaluation)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            this.createSession = createSession ?? throw new ArgumentNullException(nameof(createSession));
            Actions = actions ?? throw new ArgumentNullException(nameof(actions));
            Dialogue = dialogue ?? throw new ArgumentNullException(nameof(dialogue));
            Dossier = dossier ?? throw new ArgumentNullException(nameof(dossier));
            Evaluation = evaluation ?? throw new ArgumentNullException(nameof(evaluation));
            Session = createSession();
        }

        public void Restart()
        {
            Session = createSession();
            SessionChanged?.Invoke();
        }
    }
}
