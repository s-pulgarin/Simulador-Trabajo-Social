using System;
using System.Collections.Generic;
using System.Linq;
namespace TrabajoSocial.Domain
{
    public sealed class CaseState
    {
        internal string CaseId;
        internal CaseStatus Status = CaseStatus.Active;
        internal int ElapsedMinutes = 0;
        internal string CurrentLocationId;
        internal string ActiveDialogueId = null;
        internal string ActiveNodeId;
        internal string ActiveDialogueActionId;
        internal ReportDraft ReportDraft = new ReportDraft();
        internal FinalReport FinalReport = null;
        internal Dictionary<string, int> TrustByCharacter=new Dictionary<string, int>();
        internal Dictionary<string, FactRecord> Facts=new Dictionary<string, FactRecord>();
        internal HashSet<string> PlayerFindings=new HashSet<string>();
        internal List<ReportRelation> Relations=new List<ReportRelation>();
        internal List<string> Priorities=new List<string>();
        internal Dictionary<string, string> Preferences=new Dictionary<string, string>();
        internal Dictionary<string, string> Flags=new Dictionary<string, string>();
        internal Dictionary<string, CommitmentState> Commitments=new Dictionary<string, CommitmentState>();
        internal Dictionary<string, ResourceState> Resources=new Dictionary<string, ResourceState>();
        internal Dictionary<string, int> CompletedActions=new Dictionary<string, int>();
        internal HashSet<string> AppliedOnceKeys=new HashSet<string>();
        internal HashSet<string> FiredEvents=new HashSet<string>();
        internal Dictionary<string, HashSet<string>> DialogueProgress=new Dictionary<string, HashSet<string>>();
        internal Dictionary<string, int> DialogueSessions = new Dictionary<string, int>();
        internal HashSet<string> SessionVisitedNodes = new HashSet<string>();
        internal HashSet<string> SessionTakenChoices = new HashSet<string>();
        internal Dictionary<string, string> TakenChoices = new Dictionary<string, string>();
        internal HashSet<string> TrustLossCharacters = new HashSet<string>();
        internal List<HistoryEntry> History=new List<HistoryEntry>();
        internal List<PendingEvent> PendingEvents=new List<PendingEvent>();
        internal CaseState(CaseDefinition d)
        {
            CaseId=d.id;
            CurrentLocationId=d.startLocationId;
            foreach(var c in d.characters) TrustByCharacter.Add(c.id, c.initialTrust);
            foreach(var c in d.commitments) Commitments.Add(c.id, new CommitmentState(c.id, c.initialStatus));
            foreach(var r in d.resources) Resources.Add(r.id, new ResourceState(r.id, r.initialStatus));
        }
        internal CaseState Clone()
        {
            var copy=(CaseState)MemberwiseClone();
            copy.ReportDraft = ReportDraft.Clone();
            copy.TrustByCharacter=new Dictionary<string, int>(TrustByCharacter);
            copy.Facts=new Dictionary<string, FactRecord>(Facts);
            copy.PlayerFindings=new HashSet<string>(PlayerFindings);
            copy.Relations=new List<ReportRelation>(Relations);
            copy.Priorities=new List<string>(Priorities);
            copy.Preferences=new Dictionary<string, string>(Preferences);
            copy.Flags=new Dictionary<string, string>(Flags);
            copy.Commitments=new Dictionary<string, CommitmentState>(Commitments);
            copy.Resources=new Dictionary<string, ResourceState>(Resources);
            copy.CompletedActions=new Dictionary<string, int>(CompletedActions);
            copy.AppliedOnceKeys=new HashSet<string>(AppliedOnceKeys);
            copy.FiredEvents=new HashSet<string>(FiredEvents);
            copy.DialogueProgress=DialogueProgress.ToDictionary(p=>p.Key, p=>new HashSet<string>(p.Value));
            copy.DialogueSessions = new Dictionary<string, int>(DialogueSessions);
            copy.SessionVisitedNodes = new HashSet<string>(SessionVisitedNodes);
            copy.SessionTakenChoices = new HashSet<string>(SessionTakenChoices);
            copy.TakenChoices = new Dictionary<string, string>(TakenChoices);
            copy.TrustLossCharacters = new HashSet<string>(TrustLossCharacters);
            copy.History=new List<HistoryEntry>(History);
            copy.PendingEvents=new List<PendingEvent>(PendingEvents);
            return copy;
        }
        internal void TransitionTo(CaseStatus next)
        {
            if((Status==CaseStatus.Active&&next==CaseStatus.Closing)||(Status==CaseStatus.Closing&&
                next==CaseStatus.Finished)) Status=next;
            else throw new InvalidOperationException("Invalid status transition.");
        }
    }
}

