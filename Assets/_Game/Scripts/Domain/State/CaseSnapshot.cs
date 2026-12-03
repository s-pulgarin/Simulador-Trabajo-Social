using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
namespace TrabajoSocial.Domain
{
    public sealed class CaseSnapshot
    {
        public string ActiveNodeId
        {
            get;
        }
        public string ActiveDialogueActionId
        {
            get;
        }
        public ReportDraft ReportDraft
        {
            get;
        }
        public string CaseId
        {
            get;
        }
        public CaseStatus Status
        {
            get;
        }
        public int ElapsedMinutes
        {
            get;
        }
        public string CurrentLocationId
        {
            get;
        }
        public string ActiveDialogueId
        {
            get;
        }
        public FinalReport FinalReport
        {
            get;
        }
        public int MinuteOfDay
        {
            get;
        }
        public int RemainingMinutes
        {
            get;
        }
        public bool CanOfferClosing=>Status!=CaseStatus.Finished;
        public IReadOnlyDictionary<string, int> TrustByCharacter
        {
            get;
        }
        public IReadOnlyDictionary<string, FactRecord> Facts
        {
            get;
        }
        public IReadOnlyList<string> PlayerFindings
        {
            get;
        }
        public IReadOnlyList<ReportRelation> Relations
        {
            get;
        }
        public IReadOnlyList<string> Priorities
        {
            get;
        }
        public IReadOnlyDictionary<string, string> Preferences
        {
            get;
        }
        public IReadOnlyDictionary<string, string> Flags
        {
            get;
        }
        public IReadOnlyDictionary<string, CommitmentState> Commitments
        {
            get;
        }
        public IReadOnlyDictionary<string, ResourceState> Resources
        {
            get;
        }
        public IReadOnlyDictionary<string, int> CompletedActions
        {
            get;
        }
        public IReadOnlyList<string> AppliedOnceKeys
        {
            get;
        }
        public IReadOnlyList<string> FiredEvents
        {
            get;
        }
        public IReadOnlyDictionary<string, IReadOnlyList<string>> DialogueProgress
        {
            get;
        }
        public IReadOnlyList<HistoryEntry> History
        {
            get;
        }
        public IReadOnlyList<PendingEvent> PendingEvents
        {
            get;
        }
        internal CaseSnapshot(CaseState s, CaseDefinition d)
        {
            CaseId=s.CaseId;
            ActiveNodeId = s.ActiveNodeId;
            ActiveDialogueActionId = s.ActiveDialogueActionId;
            ReportDraft = s.ReportDraft.Clone();
            Status=s.Status;
            ElapsedMinutes=s.ElapsedMinutes;
            CurrentLocationId=s.CurrentLocationId;
            ActiveDialogueId=s.ActiveDialogueId;
            FinalReport=s.FinalReport;
            MinuteOfDay=CaseClock.MinuteOfDay(d.startMinuteOfDay, s.ElapsedMinutes);
            RemainingMinutes=CaseClock.Remaining(d.durationMinutes, s.ElapsedMinutes);
            TrustByCharacter=new ReadOnlyDictionary<string, int>(new Dictionary<string, int>(s.TrustByCharacter));
            Facts=new ReadOnlyDictionary<string, FactRecord>(new Dictionary<string, FactRecord>(s.Facts));
            PlayerFindings=s.PlayerFindings.ToList().AsReadOnly();
            Relations=s.Relations.ToList().AsReadOnly();
            Priorities=s.Priorities.ToList().AsReadOnly();
            Preferences=new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(s.Preferences));
            Flags=new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(s.Flags));
            Commitments=new ReadOnlyDictionary<string, CommitmentState>(new Dictionary<string,
                CommitmentState>(s.Commitments));
            Resources=new ReadOnlyDictionary<string, ResourceState>(new Dictionary<string,
                ResourceState>(s.Resources));
            CompletedActions=new ReadOnlyDictionary<string, int>(new Dictionary<string, int>(s.CompletedActions));
            AppliedOnceKeys=s.AppliedOnceKeys.ToList().AsReadOnly();
            FiredEvents=s.FiredEvents.ToList().AsReadOnly();
            DialogueProgress=new ReadOnlyDictionary<string,
                IReadOnlyList<string>>(s.DialogueProgress.ToDictionary(p=>p.Key, p=>
                (IReadOnlyList<string>)p.Value.ToList().AsReadOnly()));
            History=s.History.ToList().AsReadOnly();
            PendingEvents=s.PendingEvents.ToList().AsReadOnly();
        }
    }
}

