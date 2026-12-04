using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;
namespace TrabajoSocial.Application
{
    public enum ActionAccess
    {
        Unknown,
        Waiting,
        Completed,
        Available
    }
    public sealed class ActionService
    {
        readonly IConditionEvaluator evaluator;
        public ActionService(IConditionEvaluator evaluator)
        {
            this.evaluator=evaluator??throw new ArgumentNullException(nameof(evaluator));
        }
        public ActionAccess GetAccess(ActionDef action, CaseSnapshot snapshot, CaseDefinition definition = null)
        {
            if (snapshot.Status != CaseStatus.Active) return ActionAccess.Unknown;
            var waiting = false;
            foreach (var condition in action.conditions)
            {
                if (evaluator.IsMet(condition, snapshot)) continue;
                if (condition.op != ConditionOps.TimeAtLeast || condition.negate || condition.anyOf.Count > 0)
                    return ActionAccess.Unknown;
                waiting = true;
            }
            if (!action.repeatable && snapshot.CompletedActions.TryGetValue(action.id, out var count) && count > 0)
                return ActionAccess.Completed;
            if (waiting || action.costMinutes > snapshot.RemainingMinutes) return ActionAccess.Waiting;
            return HasPendingCall(action, snapshot, definition) ? ActionAccess.Available : ActionAccess.Completed;
        }
        bool HasPendingCall(ActionDef action, CaseSnapshot snapshot, CaseDefinition definition)
        {
            if (definition == null || action.channel != "call" || string.IsNullOrEmpty(action.dialogueId))
                return true;
            var dialogue = definition.dialogues.Single(d => d.id == action.dialogueId);
            return DialogueBranches.HasPendingMatters(dialogue, snapshot, evaluator);
        }
        public IReadOnlyList<ActionAvailability> GetUnlockedActions(CaseSnapshot snapshot,
            CaseDefinition definition)
        {
            // Independiente de la ubicacion: el anclaje fisico decide el lugar (LocalActionExecution).
            // El expediente aplica IsMovementVisible por separado.
            return definition.actions.Where(a => GetAccess(a, snapshot, definition) == ActionAccess.Available)
                .Select(a => new ActionAvailability(a, null))
                .ToList().AsReadOnly();
        }
        public bool IsMovementVisible(ActionDef action, CaseSnapshot snapshot)
        {
            return string.IsNullOrEmpty(action.moveToLocationId) ||
                snapshot.CurrentLocationId == action.locationId;
        }
        public bool IsUnlocked(ActionDef action, CaseSnapshot snapshot, CaseDefinition definition = null) =>
            snapshot.Status == CaseStatus.Active &&
            IsMovementVisible(action, snapshot) &&
            string.IsNullOrEmpty(snapshot.ActiveDialogueId)&& (string.IsNullOrEmpty(action.locationId)||
            action.locationId==snapshot.CurrentLocationId)&& (action.repeatable||
            !snapshot.CompletedActions.TryGetValue(action.id, out var count)||count==0)&&
            evaluator.AreAllMet(action.conditions, snapshot) && HasPendingCall(action, snapshot, definition);
        public IReadOnlyList<ActionAvailability> GetAvailableActions(CaseSnapshot snapshot,
            CaseDefinition definition)=> definition.actions.Where(a=>IsUnlocked(a, snapshot, definition)).Select(a=>
            new ActionAvailability(a,
            a.costMinutes>snapshot.RemainingMinutes?"InsufficientTime":null)).ToList().AsReadOnly();
    }
}

