using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Editor
{
    public enum ProvisionalInteractionKind
    {
        Character,
        Door,
        Computer,
        Phone
    }

    public sealed class ProvisionalInteraction
    {
        public ProvisionalInteractionKind Kind { get; }
        public string Label { get; }
        public string[] ActionIds { get; }

        public ProvisionalInteraction(ProvisionalInteractionKind kind, string label, IEnumerable<string> actions)
        {
            Kind = kind;
            Label = label;
            ActionIds = actions.ToArray();
        }
    }

    public static class ProvisionalScenePlan
    {
        public static string[] ScenePaths(string folder)
        {
            return new[] { "MainMenu", "Hospital", "Home" }
                .Select(name => folder + "/" + name + ".unity").ToArray();
        }

        public static string SceneFor(string locationId)
        {
            var id = locationId ?? string.Empty;
            return new[] { "home", "vivienda", "casa" }.Any(word =>
                id.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) ? "Home" : "Hospital";
        }

        public static IReadOnlyList<ProvisionalInteraction> Interactions(CaseDefinition definition, string locationId)
        {
            var result = new List<ProvisionalInteraction>();
            var actions = definition.actions.Where(action => action.locationId == locationId).ToList();
            var conversations = actions.Where(action => !string.IsNullOrEmpty(action.dialogueId));
            foreach (var group in conversations.GroupBy(action =>
                definition.dialogues.Single(dialogue => dialogue.id == action.dialogueId).characterId))
            {
                var character = definition.characters.Single(item => item.id == group.Key);
                var name = string.IsNullOrEmpty(character.name) ? character.id : character.name;
                result.Add(new ProvisionalInteraction(ProvisionalInteractionKind.Character,
                    "Hablar con " + name, group.Select(action => action.id)));
            }
            foreach (var action in actions.Where(action => !string.IsNullOrEmpty(action.moveToLocationId)))
            {
                var destination = definition.locations.Single(item => item.id == action.moveToLocationId);
                var name = string.IsNullOrEmpty(destination.name) ? destination.id : destination.name;
                result.Add(new ProvisionalInteraction(ProvisionalInteractionKind.Door,
                    "Salir: " + name, new[] { action.id }));
            }
            var tools = actions.Where(action => string.IsNullOrEmpty(action.dialogueId) &&
                string.IsNullOrEmpty(action.moveToLocationId)).ToList();
            result.Add(new ProvisionalInteraction(ProvisionalInteractionKind.Computer,
                "Usar el computador", tools.Select(action => action.id)));
            if (locationId == definition.startLocationId && tools.Count == 0)
            {
                var calls = actions.Where(action => IsCall(action.title)).Select(action => action.id).ToArray();
                if (calls.Length > 0)
                    result.Add(new ProvisionalInteraction(ProvisionalInteractionKind.Phone,
                        "Usar el teléfono", calls));
            }
            return result.AsReadOnly();
        }

        static bool IsCall(string title)
        {
            return (title ?? string.Empty).IndexOf("llam", StringComparison.OrdinalIgnoreCase) >= 0 ||
                (title ?? string.Empty).IndexOf("call", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
