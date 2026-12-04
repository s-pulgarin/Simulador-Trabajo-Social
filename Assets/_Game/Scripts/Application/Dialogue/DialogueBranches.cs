using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Application
{
    internal static class DialogueBranches
    {
        internal static bool UsesBranches(DialogueDef dialogue)
        {
            return dialogue.nodes != null && dialogue.nodes.Where(n => n != null && n.choices != null)
                .SelectMany(n => n.choices).Any(c => c != null && c.branches != null && c.branches.Count > 0);
        }

        internal static string Signature(ChoiceDef choice, string dialogueId, CaseSnapshot snapshot,
            IConditionEvaluator evaluator, out int first, bool freshInterview = false)
        {
            first = -1;
            var bits = new char[choice.branches.Count];
            for (var i = 0; i < choice.branches.Count; i++)
            {
                var branch = choice.branches[i];
                var guardMet = DialogueGuards.IsMet(branch.guard, dialogueId, branch.to, snapshot, freshInterview);
                var eligible = evaluator.AreAllMet(branch.conditions, snapshot) && guardMet;
                bits[i] = eligible ? '1' : '0';
                if (eligible && first < 0) first = i;
            }
            return first + ":" + new string(bits);
        }

        static bool IsVisible(ChoiceDef choice, DialogueDef dialogue, CaseSnapshot snapshot,
            IConditionEvaluator evaluator, bool freshInterview, HashSet<string> seen)
        {
            var signature = Signature(choice, dialogue.id, snapshot, evaluator, out var first, freshInterview);
            if (first < 0) return false;
            if (choice.repeat == "always") return true;
            var key = dialogue.id + "/" + choice.id;
            if (!freshInterview && choice.repeat == "onceSession" && snapshot.SessionTakenChoices.Contains(key))
                return false;
            if (!snapshot.TakenChoices.TryGetValue(key, out var previous) || previous != signature) return true;
            if (!freshInterview && snapshot.SessionTakenChoices.Contains(key)) return false;
            var branch = choice.branches[first];
            if (branch.effects.Count > 0) return false;
            var destination = dialogue.nodes.SingleOrDefault(n => n.id == branch.to);
            return destination != null && HasContent(dialogue, destination, snapshot, evaluator, freshInterview, seen);
        }

        static bool HasContent(DialogueDef dialogue, NodeDef node, CaseSnapshot snapshot,
            IConditionEvaluator evaluator, bool freshInterview, HashSet<string> seen)
        {
            if (node.@auto == "FIN" || !seen.Add(node.id)) return false;
            try
            {
                return node.choices.Any(c => c.repeat != "always" &&
                    IsVisible(c, dialogue, snapshot, evaluator, freshInterview, seen));
            }
            finally
            {
                seen.Remove(node.id);
            }
        }

        internal static IReadOnlyList<ChoiceDef> VisibleChoices(DialogueDef dialogue, NodeDef node,
            CaseSnapshot snapshot, IConditionEvaluator evaluator, bool freshInterview = false)
        {
            var choices = new List<ChoiceDef>();
            if (node.@auto == "FIN") return choices.AsReadOnly();
            var seen = new HashSet<string> { node.id };
            foreach (var choice in node.choices)
            {
                if (IsVisible(choice, dialogue, snapshot, evaluator, freshInterview, seen)) choices.Add(choice);
            }
            return choices.AsReadOnly();
        }

        internal static bool HasPendingMatters(DialogueDef dialogue, CaseSnapshot snapshot,
            IConditionEvaluator evaluator)
        {
            if (!snapshot.DialogueSessions.TryGetValue(dialogue.id, out var sessions) || sessions == 0) return true;
            var entryId = string.IsNullOrEmpty(dialogue.reentryNodeId) ? dialogue.entryNodeId : dialogue.reentryNodeId;
            var node = dialogue.nodes.Single(n => n.id == entryId);
            return HasContent(dialogue, node, snapshot, evaluator, true, new HashSet<string>());
        }

        internal static string ResolveText(string fallback, List<TextVariantDef> variants,
            CaseSnapshot snapshot, IConditionEvaluator evaluator)
        {
            return variants?.FirstOrDefault(v => evaluator.AreAllMet(v.conditions, snapshot))?.text ?? fallback;
        }
    }
}
