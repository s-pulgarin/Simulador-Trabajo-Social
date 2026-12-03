using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;
namespace TrabajoSocial.Application
{
    public sealed class ActionService
    {
        readonly IConditionEvaluator evaluator;
        public ActionService(IConditionEvaluator evaluator)
        {
            this.evaluator=evaluator??throw new ArgumentNullException(nameof(evaluator));
        }
        public bool IsUnlocked(ActionDef action, CaseSnapshot snapshot)=>snapshot.Status==CaseStatus.Active&&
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

