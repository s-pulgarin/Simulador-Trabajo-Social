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
            IConditionEvaluator evaluator, out int first)
        {
            first = -1;
            var bits = new char[choice.branches.Count];
            for (var i = 0; i < choice.branches.Count; i++)
            {
                var branch = choice.branches[i];
                var guardMet = DialogueGuards.IsMet(branch.guard, dialogueId, branch.to, snapshot);
                var eligible = evaluator.AreAllMet(branch.conditions, snapshot) && guardMet;
                bits[i] = eligible ? '1' : '0';
                if (eligible && first < 0) first = i;
            }
            return first + ":" + new string(bits);
        }

        internal static bool IsVisible(ChoiceDef choice, string dialogueId, CaseSnapshot snapshot,
            string signature, int first)
        {
            if (first < 0) return false;
            if (choice.repeat == "always") return true;
            var key = dialogueId + "/" + choice.id;
            if (choice.repeat == "onceSession" && snapshot.SessionTakenChoices.Contains(key)) return false;
            return !snapshot.TakenChoices.TryGetValue(key, out var previous) || previous != signature;
        }

        internal static IReadOnlyList<ChoiceDef> VisibleChoices(DialogueDef dialogue, NodeDef node,
            CaseSnapshot snapshot, IConditionEvaluator evaluator)
        {
            var choices = new List<ChoiceDef>();
            if (node.@auto == "FIN") return choices.AsReadOnly();
            foreach (var choice in node.choices)
            {
                var signature = Signature(choice, dialogue.id, snapshot, evaluator, out var first);
                if (IsVisible(choice, dialogue.id, snapshot, signature, first)) choices.Add(choice);
            }
            return choices.AsReadOnly();
        }

        internal static string ResolveText(string fallback, List<TextVariantDef> variants,
            CaseSnapshot snapshot, IConditionEvaluator evaluator)
        {
            return variants?.FirstOrDefault(v => evaluator.AreAllMet(v.conditions, snapshot))?.text ?? fallback;
        }
    }
}
