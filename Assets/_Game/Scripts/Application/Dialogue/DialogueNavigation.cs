using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Application
{
    internal sealed class DialogueNavigation
    {
        readonly DialogueDef dialogue;
        readonly Dictionary<string, NodeDef> nodes;
        readonly Dictionary<string, int> depths = new Dictionary<string, int>();

        internal DialogueNavigation(DialogueDef dialogue)
        {
            this.dialogue = dialogue;
            nodes = dialogue.nodes.ToDictionary(n => n.id);
            var queue = new Queue<string>();
            depths.Add(dialogue.entryNodeId, 0);
            queue.Enqueue(dialogue.entryNodeId);
            while (queue.Count > 0)
            {
                var id = queue.Dequeue();
                foreach (var choice in nodes[id].choices.Where(c => !c.endDialogue))
                {
                    if (!nodes.ContainsKey(choice.nextNodeId) || depths.ContainsKey(choice.nextNodeId)) continue;
                    depths.Add(choice.nextNodeId, depths[id] + 1);
                    queue.Enqueue(choice.nextNodeId);
                }
            }
        }

        static bool IsPureLink(ChoiceDef choice)
        {
            return !choice.endDialogue && !string.IsNullOrEmpty(choice.nextNodeId) &&
                choice.effects.Count == 0 && choice.conditions.Count == 0 && string.IsNullOrEmpty(choice.onceKey);
        }

        internal NodeDef ReturnTarget(NodeDef node)
        {
            if (node.id == dialogue.entryNodeId || node.choices.Count == 0 ||
                node.choices.Any(c => !c.endDialogue && !IsPureLink(c))) return null;
            var targets = node.choices.Where(IsPureLink).Select(c => c.nextNodeId).Distinct().ToList();
            if (targets.Count != 1 || targets[0] == node.id || !nodes.TryGetValue(targets[0], out var target))
                return null;
            return depths.TryGetValue(node.id, out var from) && depths.TryGetValue(target.id, out var to) &&
                to <= from ? target : null;
        }

        bool IsReturn(NodeDef source, ChoiceDef choice)
        {
            if (!IsPureLink(choice)) return false;
            if (ReturnTarget(source)?.id == choice.nextNodeId) return true;
            return depths.TryGetValue(source.id, out var from) &&
                depths.TryGetValue(choice.nextNodeId, out var to) && to < from;
        }

        static bool IsManagement(ChoiceDef choice)
        {
            return choice.effects.Any(e => e.op == EffectOps.SetCommitmentStatus ||
                e.op == EffectOps.SetResourceStatus || e.op == EffectOps.SetPreference);
        }

        internal IReadOnlyList<ChoiceDef> VisibleChoices(NodeDef node, CaseSnapshot snapshot,
            IConditionEvaluator evaluator)
        {
            var target = ReturnTarget(node);
            var menu = target ?? node;
            var options = menu.choices.Where(c => evaluator.AreAllMet(c.conditions, snapshot) &&
                !IsCompleted(menu, c, snapshot, evaluator)).ToList();
            if (target != null && !options.Any(c => c.endDialogue))
                options.AddRange(node.choices.Where(c => c.endDialogue &&
                    evaluator.AreAllMet(c.conditions, snapshot)));
            // Even malformed conditional exits must leave an explicit way to end the conversation.
            if (options.Count == 0)
                options.AddRange(menu.choices.Concat(target == null ? Enumerable.Empty<ChoiceDef>() : node.choices)
                    .Where(c => c.endDialogue));
            return options.AsReadOnly();
        }

        internal bool IsCompleted(NodeDef source, ChoiceDef choice, CaseSnapshot snapshot,
            IConditionEvaluator evaluator)
        {
            if (choice.endDialogue || IsReturn(source, choice) ||
                choice.nextNodeId == dialogue.entryNodeId || IsManagement(choice)) return false;
            // Protect management in the entire branch, including choices that may unlock later.
            var reachable = Reachable(choice.nextNodeId, null, null);
            if (reachable.Any(n => n.id == dialogue.entryNodeId || n.choices.Any(IsManagement))) return false;
            if (!snapshot.DialogueProgress.TryGetValue(dialogue.id, out var visited)) return false;
            return Reachable(choice.nextNodeId, snapshot, evaluator).All(n => visited.Contains(n.id));
        }

        IEnumerable<NodeDef> Reachable(string startId, CaseSnapshot snapshot, IConditionEvaluator evaluator)
        {
            var visited = new HashSet<string>();
            var stack = new Stack<string>();
            stack.Push(startId);
            while (stack.Count > 0)
            {
                var id = stack.Pop();
                if (!visited.Add(id) || !nodes.TryGetValue(id, out var node)) continue;
                yield return node;
                foreach (var choice in node.choices)
                {
                    if (choice.endDialogue || IsReturn(node, choice)) continue;
                    if (evaluator != null && !evaluator.AreAllMet(choice.conditions, snapshot)) continue;
                    stack.Push(choice.nextNodeId);
                }
            }
        }
    }
}
