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
        public ActionAccess GetAccess(ActionDef action, CaseSnapshot snapshot)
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
            return waiting || action.costMinutes > snapshot.RemainingMinutes
                ? ActionAccess.Waiting : ActionAccess.Available;
        }
        public IReadOnlyList<ActionAvailability> GetUnlockedActions(CaseSnapshot snapshot,
            CaseDefinition definition)
        {
            // Independiente de la ubicacion: el anclaje fisico decide el lugar (LocalActionExecution).
            // El expediente aplica IsMovementVisible por separado.
            return definition.actions.Where(a => GetAccess(a, snapshot) == ActionAccess.Available)
                .Select(a => new ActionAvailability(a, null))
                .ToList().AsReadOnly();
        }
        public bool IsMovementVisible(ActionDef action, CaseSnapshot snapshot)
        {
            return string.IsNullOrEmpty(action.moveToLocationId) ||
                snapshot.CurrentLocationId == action.locationId;
        }
        public bool IsUnlocked(ActionDef action, CaseSnapshot snapshot)=>snapshot.Status==CaseStatus.Active&&
            IsMovementVisible(action, snapshot) &&
            string.IsNullOrEmpty(snapshot.ActiveDialogueId)&& (string.IsNullOrEmpty(action.locationId)||
            action.locationId==snapshot.CurrentLocationId)&& (action.repeatable||
            !snapshot.CompletedActions.TryGetValue(action.id, out var count)||count==0)&&
            evaluator.AreAllMet(action.conditions, snapshot);
        public IReadOnlyList<ActionAvailability> GetAvailableActions(CaseSnapshot snapshot,
            CaseDefinition definition)=> definition.actions.Where(a=>IsUnlocked(a, snapshot)).Select(a=>
            new ActionAvailability(a,
            a.costMinutes>snapshot.RemainingMinutes?"InsufficientTime":null)).ToList().AsReadOnly();
    }
}

