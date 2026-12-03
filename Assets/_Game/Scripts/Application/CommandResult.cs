using TrabajoSocial.Domain;
namespace TrabajoSocial.Application
{
    public sealed class CommandResult
    {
        public bool Success
        {
            get;
        }
        public string Error
        {
            get;
        }
        public CaseSnapshot Snapshot
        {
            get;
        }
        public string ActiveDialogueId=>Snapshot.ActiveDialogueId;
        internal CommandResult(bool success, string error, CaseSnapshot snapshot)
        {
            Success=success;
            Error=error;
            Snapshot=snapshot;
        }
    }
}

