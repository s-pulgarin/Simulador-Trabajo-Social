using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Application
{
    internal sealed partial class ContentValidation
    {
        private void Dialogue(DialogueDef dialogue, string path)
        {
            Reference(dialogue.characterId, characters, path + ".characterId");
            var nodes = Catalog(dialogue.nodes, x => x.id, path + ".nodes");
            Reference(dialogue.entryNodeId, nodes, path + ".entryNodeId");
            if (!string.IsNullOrEmpty(dialogue.reentryNodeId))
                Reference(dialogue.reentryNodeId, nodes, path + ".reentryNodeId");
            var usesBranches = DialogueBranches.UsesBranches(dialogue);
            var byId = new Dictionary<string, NodeDef>(StringComparer.Ordinal);
            var choiceIds = new HashSet<string>(StringComparer.Ordinal);
            Each(dialogue.nodes, path + ".nodes", x => x.id, (node, p) =>
            {
                if (!string.IsNullOrWhiteSpace(node.id) && !byId.ContainsKey(node.id)) byId.Add(node.id, node);
                if (!string.IsNullOrEmpty(node.@auto) && node.@auto != "FIN")
                    Error(p + ".auto", "Expected empty auto or FIN.");
                Variants(node.textVariants, p + ".textVariants");
                if (node.choices == null || node.choices.Count == 0)
                {
                    if (node.choices == null) Error(p + ".choices", "List is null.");
                    else if (usesBranches && node.@auto != "FIN")
                        Warning(p + ".choices", "Node has no choices; runtime will offer automatic closing.");
                    else if (!usesBranches) Error(p + ".choices", "Node has no choices (no exit).");
                    return;
                }
                for (var i = 0; i < node.choices.Count; i++)
                {
                    var choice = node.choices[i];
                    var cp = p + $".choices[{i}]";
                    if (choice == null) { Error(cp, "Choice is null."); continue; }
                    if (Required(choice.id, cp + ".id") && !choiceIds.Add(choice.id)) Error(cp + ".id",
                        "Duplicate choice ID in dialogue.");
                    Variants(choice.textVariants, cp + ".textVariants");
                    if (usesBranches)
                    {
                        Branches(choice, nodes, cp);
                        continue;
                    }
                    var hasNext = !string.IsNullOrEmpty(choice.nextNodeId);
                    if (hasNext == choice.endDialogue) Error(cp + ".nextNodeId",
                        "Exactly one of nextNodeId and endDialogue is required.");
                    if (hasNext) Reference(choice.nextNodeId, nodes, cp + ".nextNodeId");
                    Conditions(choice.conditions, cp + ".conditions");
                    Effects(choice.effects, cp + ".effects");
                }
            });
            if (usesBranches) DialogueReachability(dialogue, byId, path);
            else if (!HasUnconditionalExit(dialogue.entryNodeId, byId))
                Error(path + ".entryNodeId",
                    "No endDialogue is reachable from entry through choices with empty conditions.");
        }

        private void Warning(string path, string message)
        {
            diagnostics.Add(new Diagnostic(DiagnosticSeverity.Warning, path, message));
        }

        private void Variants(List<TextVariantDef> variants, string path)
        {
            if (variants == null) { Error(path, "List is null."); return; }
            for (var i = 0; i < variants.Count; i++)
            {
                if (variants[i] == null) Error(path + $"[{i}]", "Text variant is null.");
                else Conditions(variants[i].conditions, path + $"[{i}].conditions");
            }
        }

        private void Branches(ChoiceDef choice, HashSet<string> nodes, string path)
        {
            if (choice.repeat != "onceSession" && choice.repeat != "always" && choice.repeat != "stateChange")
                Error(path + ".repeat", "Expected onceSession, always or stateChange.");
            if (choice.branches == null) { Error(path + ".branches", "List is null."); return; }
            if (choice.branches.Count == 0)
                Warning(path + ".branches", "Choice has no branches and will never be visible.");
            for (var i = 0; i < choice.branches.Count; i++)
            {
                var branch = choice.branches[i];
                var bp = path + $".branches[{i}]";
                if (branch == null) { Error(bp, "Branch is null."); continue; }
                Reference(branch.to, nodes, bp + ".to");
                Conditions(branch.conditions, bp + ".conditions");
                Effects(branch.effects, bp + ".effects");
                if (!DialogueGuards.IsKnown(branch.guard)) Error(bp + ".guard", "UnknownGuard: " + branch.guard);
                if (branch.onceKeys == null) Error(bp + ".onceKeys", "List is null.");
                else for (var j = 0; j < branch.onceKeys.Count; j++)
                    Required(branch.onceKeys[j], bp + $".onceKeys[{j}]");
            }
        }

        private void DialogueReachability(DialogueDef dialogue, Dictionary<string, NodeDef> nodes, string path)
        {
            var pending = new Queue<string>();
            var visited = new HashSet<string>(StringComparer.Ordinal);
            if (!string.IsNullOrEmpty(dialogue.entryNodeId)) pending.Enqueue(dialogue.entryNodeId);
            if (!string.IsNullOrEmpty(dialogue.reentryNodeId)) pending.Enqueue(dialogue.reentryNodeId);
            while (pending.Count > 0)
            {
                var id = pending.Dequeue();
                if (!visited.Add(id) || !nodes.TryGetValue(id, out var node) || node.choices == null) continue;
                foreach (var choice in node.choices.Where(c => c != null && c.branches != null))
                    foreach (var branch in choice.branches)
                        if (branch != null && !string.IsNullOrEmpty(branch.to)) pending.Enqueue(branch.to);
            }
            foreach (var node in nodes.Values)
            {
                if (!visited.Contains(node.id)) Warning(path + ".nodes[" + node.id + "]",
                    "Node is unreachable from entry/reentry when ignoring conditions.");
                if (node.@auto != "FIN" && node.choices != null && node.choices.Count > 0 &&
                    !node.choices.Any(c => c != null && c.branches != null && c.branches.Count > 0))
                    Warning(path + ".nodes[" + node.id + "]", "Node has no outgoing branches.");
            }
        }

        private static bool HasUnconditionalExit(string entry, Dictionary<string, NodeDef> nodes)
        {
            var pending = new Queue<string>();
            var visited = new HashSet<string>(StringComparer.Ordinal);
            if (entry == null) return false;
            pending.Enqueue(entry);
            while (pending.Count > 0)
            {
                var id = pending.Dequeue();
                if (!visited.Add(id) || !nodes.TryGetValue(id, out var node) || node.choices == null) continue;
                foreach (var choice in node.choices)
                {
                    if (choice == null || choice.conditions == null || choice.conditions.Count != 0) continue;
                    if (choice.endDialogue && string.IsNullOrEmpty(choice.nextNodeId)) return true;
                    if (!choice.endDialogue && !string.IsNullOrEmpty(choice.nextNodeId))
                        pending.Enqueue(choice.nextNodeId);
                }
            }
            return false;
        }
    }
}
