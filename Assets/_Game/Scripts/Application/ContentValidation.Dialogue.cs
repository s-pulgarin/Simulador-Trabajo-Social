using System;
using System.Collections.Generic;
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
            var byId = new Dictionary<string, NodeDef>(StringComparer.Ordinal);
            var choiceIds = new HashSet<string>(StringComparer.Ordinal);
            Each(dialogue.nodes, path + ".nodes", x => x.id, (node, p) =>
            {
                if (!string.IsNullOrWhiteSpace(node.id) && !byId.ContainsKey(node.id)) byId.Add(node.id, node);
                if (node.choices == null || node.choices.Count == 0)
                {
                    Error(p + ".choices", "Node has no choices (no exit).");
                    return;
                }
                for (var i = 0; i < node.choices.Count; i++)
                {
                    var choice = node.choices[i];
                    var cp = p + $".choices[{i}]";
                    if (choice == null) { Error(cp, "Choice is null."); continue; }
                    if (Required(choice.id, cp + ".id") && !choiceIds.Add(choice.id)) Error(cp + ".id",
                        "Duplicate choice ID in dialogue.");
                    var hasNext = !string.IsNullOrEmpty(choice.nextNodeId);
                    if (hasNext == choice.endDialogue) Error(cp + ".nextNodeId",
                        "Exactly one of nextNodeId and endDialogue is required.");
                    if (hasNext) Reference(choice.nextNodeId, nodes, cp + ".nextNodeId");
                    Conditions(choice.conditions, cp + ".conditions");
                    Effects(choice.effects, cp + ".effects");
                }
            });
            if (!HasUnconditionalExit(dialogue.entryNodeId, byId))
                Error(path + ".entryNodeId",
                    "No endDialogue is reachable from entry through choices with empty conditions.");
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
