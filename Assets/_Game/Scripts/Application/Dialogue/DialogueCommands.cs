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
        }
        void Select(SelectChoiceCommand command, CommandContext context)
        {
            RequireActive(context);
            var dialogue = context.Definition.dialogues.Single(x => x.id == context.Before.ActiveDialogueId);
            var node = dialogue.nodes.Single(x => x.id == context.Before.ActiveNodeId);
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
                foreach (var effect in choice.effects) context.Apply(effect);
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
    }
}
