using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;
namespace TrabajoSocial.Application
{
    public sealed class SelectChoiceCommand : ICaseCommand
    {
        public string ChoiceId
        {
            get;
        }
        public SelectChoiceCommand(string choiceId)
        {
            ChoiceId = choiceId;
        }
    }
    public sealed class EndDialogueCommand : ICaseCommand
    {
    }
    internal sealed class DialogueCommands
    {
        readonly IConditionEvaluator evaluator;
        internal DialogueCommands(IConditionEvaluator evaluator)
        {
            this.evaluator = evaluator;
        }
        internal void Register(CaseSession session)
        {
            session.Register<SelectChoiceCommand>(Select);
            session.Register<EndDialogueCommand>((command, context) =>
            {
                RequireActive(context);
                context.ActionId = context.Before.ActiveDialogueActionId;
                context.NodeId = context.Before.ActiveNodeId;
                End(context.Draft);
            }
            );
        }
        internal static void Start(CommandContext context, string dialogueId, string actionId)
        {
            var dialogue = context.Definition.dialogues.Single(x => x.id == dialogueId);
            context.Draft.ActiveDialogueId = dialogue.id;
            context.Draft.ActiveDialogueActionId = actionId;
            context.Draft.ActiveNodeId = dialogue.entryNodeId;
            if (DialogueBranches.UsesBranches(dialogue))
            {
                context.Draft.DialogueSessions.TryGetValue(dialogue.id, out var sessions);
                if (sessions > 0 && !string.IsNullOrEmpty(dialogue.reentryNodeId))
                    context.Draft.ActiveNodeId = dialogue.reentryNodeId;
                context.Draft.DialogueSessions[dialogue.id] = checked(sessions + 1);
                context.Draft.SessionVisitedNodes.Clear();
                context.Draft.SessionTakenChoices.Clear();
                if (!dialogue.nodes.Any(x => x.id == context.Draft.ActiveNodeId))
                    throw new InvalidOperationException("UnknownDialogueNode: " + context.Draft.ActiveNodeId);
            }
            Visit(context.Draft);
        }
        static void Visit(CaseState state)
        {
            if (!state.DialogueProgress.TryGetValue(state.ActiveDialogueId, out var visited))
            {
                visited = new HashSet<string>();
                state.DialogueProgress.Add(state.ActiveDialogueId, visited);
            }
            visited.Add(state.ActiveNodeId);
            state.SessionVisitedNodes.Add(state.ActiveNodeId);
        }
        static void RequireActive(CommandContext context)
        {
            if (string.IsNullOrEmpty(context.Before.ActiveDialogueId)) throw new
                InvalidOperationException("NoActiveDialogue");
        }
        static void End(CaseState state)
        {
            state.ActiveDialogueId = null;
            state.ActiveNodeId = null;
            state.ActiveDialogueActionId = null;
            state.SessionVisitedNodes.Clear();
            state.SessionTakenChoices.Clear();
        }
        void Select(SelectChoiceCommand command, CommandContext context)
        {
            RequireActive(context);
            var dialogue = context.Definition.dialogues.Single(x => x.id == context.Before.ActiveDialogueId);
            var node = dialogue.nodes.Single(x => x.id == context.Before.ActiveNodeId);
            if (DialogueBranches.UsesBranches(dialogue))
            {
                SelectBranch(command, context, dialogue, node);
                return;
            }
            var activeNode = node;
            var navigation = new DialogueNavigation(dialogue);
            var choice = node.choices.SingleOrDefault(x => x.id == command.ChoiceId);
            if (choice == null)
            {
                var target = navigation.ReturnTarget(node);
                choice = target?.choices.SingleOrDefault(x => x.id == command.ChoiceId);
                if (choice != null)
                {
                    context.Draft.ActiveNodeId = target.id;
                    Visit(context.Draft);
                    node = target;
                }
            }
            if (choice == null || (!evaluator.AreAllMet(choice.conditions, context.Before) &&
                !(choice.endDialogue && navigation.VisibleChoices(activeNode, context.Before, evaluator)
                    .Contains(choice))))
                throw new InvalidOperationException("ChoiceUnavailable: " + command.ChoiceId);
            context.ActionId = context.Before.ActiveDialogueActionId;
            context.NodeId = node.id;
            context.ChoiceId = choice.id;
            if (string.IsNullOrEmpty(choice.onceKey) || !context.Draft.AppliedOnceKeys.Contains(choice.onceKey))
            {
                foreach (var effect in choice.effects) ApplyDialogueEffect(effect, context);
                if (!string.IsNullOrEmpty(choice.onceKey)) context.Draft.AppliedOnceKeys.Add(choice.onceKey);
            }
            if (choice.endDialogue) End(context.Draft);
            else
            {
                if (!dialogue.nodes.Any(x =>
                    x.id == choice.nextNodeId)) throw new InvalidOperationException("UnknownDialogueNode: " +
                        choice.nextNodeId);
                context.Draft.ActiveNodeId = choice.nextNodeId;
                Visit(context.Draft);
            }
        }

        void SelectBranch(SelectChoiceCommand command, CommandContext context, DialogueDef dialogue, NodeDef node)
        {
            var choice = node.choices.SingleOrDefault(x => x.id == command.ChoiceId);
            if (node.@auto == "FIN" || choice == null)
                throw new InvalidOperationException("ChoiceUnavailable: " + command.ChoiceId);
            var signature = DialogueBranches.Signature(choice, dialogue.id, context.Before, evaluator, out var first);
            if (!DialogueBranches.VisibleChoices(dialogue, node, context.Before, evaluator).Contains(choice))
                throw new InvalidOperationException("ChoiceUnavailable: " + command.ChoiceId);
            var branch = choice.branches[first];
            if (!dialogue.nodes.Any(x => x.id == branch.to))
                throw new InvalidOperationException("UnknownDialogueNode: " + branch.to);
            context.ActionId = context.Before.ActiveDialogueActionId;
            context.NodeId = node.id;
            context.ChoiceId = choice.id;
            if (branch.onceKeys.Count == 0 || !branch.onceKeys.All(context.Draft.AppliedOnceKeys.Contains))
            {
                foreach (var effect in branch.effects) ApplyDialogueEffect(effect, context);
                foreach (var key in branch.onceKeys) context.Draft.AppliedOnceKeys.Add(key);
            }
            var choiceKey = dialogue.id + "/" + choice.id;
            context.Draft.TakenChoices[choiceKey] = signature;
            context.Draft.SessionTakenChoices.Add(choiceKey);
            context.Draft.ActiveNodeId = branch.to;
            Visit(context.Draft);
        }

        static void ApplyDialogueEffect(EffectDef effect, CommandContext context)
        {
            var skipped = !string.IsNullOrEmpty(effect.onceKey) &&
                context.Draft.AppliedOnceKeys.Contains(effect.onceKey);
            context.Apply(effect);
            if (!skipped && effect.op == EffectOps.ChangeTrust && effect.valueInt < 0)
                context.Draft.TrustLossCharacters.Add(effect.targetId);
        }
    }
}
