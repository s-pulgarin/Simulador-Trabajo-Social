using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;
namespace TrabajoSocial.Application
{
    public sealed class CaseSession : ICaseReadModel
    {
        readonly CaseDefinition definition;
        readonly IConditionEvaluator conditions;
        readonly EffectApplier effects;
        readonly CaseClock clock;
        readonly ActionService actions;
        readonly Dictionary<Type, Action<ICaseCommand, CommandContext>> handlers=new Dictionary<Type,
            Action<ICaseCommand, CommandContext>>();
        readonly Dictionary<Type, Action<ICaseCommand, CaseSnapshot>> validators = new Dictionary<Type,
            Action<ICaseCommand, CaseSnapshot>>();
        CaseState state;
        bool executing;
        public event Action<CaseSnapshot> StateChanged;
        public CaseSession(CaseDefinition definition, IConditionEvaluator conditions, EffectApplier effects,
            CaseClock clock)
        {
            this.definition=definition??throw new ArgumentNullException(nameof(definition));
            this.conditions=conditions??throw new ArgumentNullException(nameof(conditions));
            this.effects=effects??throw new ArgumentNullException(nameof(effects));
            this.clock=clock??throw new ArgumentNullException(nameof(clock));
            actions=new ActionService(conditions);
            state=new CaseState(definition);
            effects.ValidateConfirmations(state, definition);
            Register<PerformActionCommand>(PerformAction, ValidateAction);
            Register<SetLocationCommand>(SetLocationCommand.Apply);
            new DialogueCommands(conditions).Register(this);
            new DossierCommands(conditions).Register(this);
            Register<BeginClosingCommand>((command, context) =>
                context.Draft.TransitionTo(CaseStatus.Closing));
            Register<SubmitReportCommand>((command, context) =>
            {
                if (!string.IsNullOrEmpty(context.Before.ActiveDialogueId))
                    throw new InvalidOperationException("DialogueActive");
                context.Draft.FinalReport = context.Draft.ReportDraft.Freeze();
                if (context.Draft.Status == CaseStatus.Active)
                    context.Draft.TransitionTo(CaseStatus.Closing);
                context.Draft.TransitionTo(CaseStatus.Finished);
            });
        }
        public void Register<T>(Action<T, CommandContext> handler, Action<T,
            CaseSnapshot> validate = null) where T:ICaseCommand
        {
            if(handler==null)throw new ArgumentNullException(nameof(handler));
            handlers.Add(typeof(T), (command, context)=>handler((T)command, context));
            validators.Add(typeof(T), (command, snapshot) => validate?.Invoke((T)command, snapshot));
        }
        public CaseSnapshot GetSnapshot()=>new CaseSnapshot(state, definition);
        public void Restart()
        {
            if(executing)throw new InvalidOperationException("CommandInProgress");
            var fresh=new CaseState(definition);
            effects.ValidateConfirmations(fresh, definition);
            state=fresh;
            StateChanged?.Invoke(GetSnapshot());
        }
        void ValidateAction(PerformActionCommand command, CaseSnapshot snapshot)
        {
            if (!string.IsNullOrEmpty(snapshot.ActiveDialogueId)) throw new
                InvalidOperationException("DialogueActive");
            var action=definition.actions.SingleOrDefault(a=>
                a.id==command.ActionId)??throw new InvalidOperationException("UnknownAction: "+command.ActionId);
            if(!actions.IsUnlocked(action,
                snapshot, definition))throw new InvalidOperationException("ActionUnavailable: "+action.id);
            if(action.costMinutes<0)throw new InvalidOperationException("InvalidActionCost: "+action.id);
            if(action.costMinutes>snapshot.RemainingMinutes)throw new InvalidOperationException("InsufficientTime");
        }
        void PerformAction(PerformActionCommand command, CommandContext context)
        {
            var action = definition.actions.Single(a => a.id == command.ActionId);
            context.ActionId=action.id;
            context.CostMinutes=action.costMinutes;
            foreach(var effect in action.effects)context.Apply(effect);
            context.Apply(new EffectDef
            {
                op=EffectOps.MarkActionDone, targetId=action.id
            }
            );
            if(!string.IsNullOrEmpty(action.moveToLocationId))context.Draft.CurrentLocationId=action.moveToLocationId;
            if (!string.IsNullOrEmpty(action.dialogueId)) DialogueCommands.Start(context, action.dialogueId,
                action.id);
        }
        public CommandResult Execute(ICaseCommand command)
        {
            if(executing)return new CommandResult(false, "CommandInProgress", GetSnapshot());
            if (state.Status != CaseStatus.Active && !(state.Status == CaseStatus.Closing &&
                (command is IDossierCommand || command is SetLocationCommand || command is EndDialogueCommand ||
                command is SelectChoiceCommand || command is SubmitReportCommand)))
                return new CommandResult(false, "CaseNotActive", GetSnapshot());
            if(command==null||!handlers.TryGetValue(command.GetType(),
                out var handler))return new CommandResult(false, "UnknownCommand", GetSnapshot());
            executing=true;
            CaseSnapshot committed;
            try
            {
                var before=GetSnapshot();
                validators[command.GetType()](command, before);
                var draft=state.Clone();
                var context=new CommandContext(definition, before, draft, effects);
                handler(command, context);
                if(context.CostMinutes<0)throw new InvalidOperationException("InvalidCommandCost");
                if(context.CostMinutes>before.RemainingMinutes)throw new InvalidOperationException("InsufficientTime");
                draft.ElapsedMinutes=checked(draft.ElapsedMinutes+context.CostMinutes);
                foreach(var ev in clock.EventsCrossed(definition.events, before.ElapsedMinutes,
                    draft.ElapsedMinutes, draft.FiredEvents))
                {
                    if(!conditions.AreAllMet(ev.conditions, new CaseSnapshot(draft, definition)))continue;
                    foreach(var effect in ev.effects)context.Apply(effect);
                    draft.FiredEvents.Add(ev.id);
                    draft.PendingEvents.Add(new PendingEvent(ev.id, ev.text, ev.atElapsedMinute, ev.title));
                }
                effects.ValidateConfirmations(draft, definition, before);
                draft.History.Add(new HistoryEntry(context.ActionId, context.NodeId, context.ChoiceId,
                    draft.ElapsedMinutes, context.AppliedEffects));
                if(draft.Status == CaseStatus.Active &&
                    draft.ElapsedMinutes>=definition.durationMinutes) draft.TransitionTo(CaseStatus.Closing);
                state=draft;
                committed=GetSnapshot();
            }
            catch(Exception ex) when(ex is InvalidOperationException||ex is ArgumentException||ex is OverflowException)
            {
                executing=false;
                return new CommandResult(false, ex.Message, GetSnapshot());
            }
            catch
            {
                executing = false;
                throw;
            }
            try
            {
                StateChanged?.Invoke(committed);
            }
            finally
            {
                executing=false;
            }
            return new CommandResult(true, null, committed);
        }
    }
}

