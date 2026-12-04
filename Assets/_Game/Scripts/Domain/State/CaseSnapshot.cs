using System;
using System.Collections;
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
        public IReadOnlyDictionary<string, int> DialogueSessions
        {
            get;
        }
        public ISet<string> SessionVisitedNodes
        {
            get;
        }
        public ISet<string> SessionTakenChoices
        {
            get;
        }
        public IReadOnlyDictionary<string, string> TakenChoices
        {
            get;
        }
        public ISet<string> TrustLossCharacters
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
        sealed class SnapshotSet : ISet<string>
        {
            readonly HashSet<string> values;
            internal SnapshotSet(IEnumerable<string> values)
            {
                this.values = new HashSet<string>(values);
            }
            public int Count => values.Count;
            public bool IsReadOnly => true;
            public bool Contains(string item) => values.Contains(item);
            public void CopyTo(string[] array, int arrayIndex) => values.CopyTo(array, arrayIndex);
            public IEnumerator<string> GetEnumerator() => values.GetEnumerator();
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
            public bool IsSubsetOf(IEnumerable<string> other) => values.IsSubsetOf(other);
            public bool IsSupersetOf(IEnumerable<string> other) => values.IsSupersetOf(other);
            public bool IsProperSubsetOf(IEnumerable<string> other) => values.IsProperSubsetOf(other);
            public bool IsProperSupersetOf(IEnumerable<string> other) => values.IsProperSupersetOf(other);
            public bool Overlaps(IEnumerable<string> other) => values.Overlaps(other);
            public bool SetEquals(IEnumerable<string> other) => values.SetEquals(other);
            public bool Add(string item) => throw new NotSupportedException("Snapshot is read-only.");
            void ICollection<string>.Add(string item) => throw new NotSupportedException("Snapshot is read-only.");
            public bool Remove(string item) => throw new NotSupportedException("Snapshot is read-only.");
            public void Clear() => throw new NotSupportedException("Snapshot is read-only.");
            public void UnionWith(IEnumerable<string> other) =>
                throw new NotSupportedException("Snapshot is read-only.");
            public void IntersectWith(IEnumerable<string> other) =>
                throw new NotSupportedException("Snapshot is read-only.");
            public void ExceptWith(IEnumerable<string> other) =>
                throw new NotSupportedException("Snapshot is read-only.");
            public void SymmetricExceptWith(IEnumerable<string> other) =>
                throw new NotSupportedException("Snapshot is read-only.");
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
            DialogueSessions = new ReadOnlyDictionary<string, int>(new Dictionary<string, int>(s.DialogueSessions));
            SessionVisitedNodes = new SnapshotSet(s.SessionVisitedNodes);
            SessionTakenChoices = new SnapshotSet(s.SessionTakenChoices);
            TakenChoices = new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(s.TakenChoices));
            TrustLossCharacters = new SnapshotSet(s.TrustLossCharacters);
            History=s.History.ToList().AsReadOnly();
            PendingEvents=s.PendingEvents.ToList().AsReadOnly();
        }
    }
}

