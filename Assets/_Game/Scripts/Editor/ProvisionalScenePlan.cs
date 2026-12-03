using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Interaction;

namespace TrabajoSocial.Editor
{
    public enum ProvisionalInteractionKind
    {
        Character,
        Door,
        Document,
        Phone,
        Observation,
        Meeting,
        Desk
    }

    public sealed class ProvisionalInteraction
    {
        public ProvisionalInteractionKind Kind { get; }
        public string Label { get; }
        public string[] ActionIds { get; }
        public DocumentKind DocumentKind { get; }
        public string LayoutKey { get; }
        public string AnchorName => "Anchor_" + Kind + "_" +
            (ActionIds.Length > 0 ? ActionIds[0] : DocumentKind.ToString());

        public ProvisionalInteraction(ProvisionalInteractionKind kind, string label, IEnumerable<string> actions,
            DocumentKind documentKind = DocumentKind.MedicalFolder, string layoutKey = null)
        {
            Kind = kind;
            Label = label;
            ActionIds = actions.ToArray();
            DocumentKind = documentKind;
            LayoutKey = layoutKey ?? DefaultLayoutKey(kind, documentKind);
        }

        static string DefaultLayoutKey(ProvisionalInteractionKind kind, DocumentKind documentKind)
        {
            switch (kind)
            {
                case ProvisionalInteractionKind.Phone: return "Tool_Phone";
                case ProvisionalInteractionKind.Document:
                    return documentKind == DocumentKind.MedicalFolder ? "MedicalFolder" : "Doc_" + documentKind;
                case ProvisionalInteractionKind.Desk: return "Desk";
                case ProvisionalInteractionKind.Meeting: return "Meeting";
                case ProvisionalInteractionKind.Door: return "Door_Exit";
                default: return string.Empty;
            }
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
            var office = locationId == "hospital_office";
            var meetings = actions.Where(IsMeeting).ToList();
            foreach (var action in meetings)
                result.Add(new ProvisionalInteraction(ProvisionalInteractionKind.Meeting,
                    action.title, new[] { action.id }));
            var calls = actions.Where(action => !meetings.Contains(action) &&
                !string.IsNullOrEmpty(action.dialogueId) &&
                (action.id == "INV05_TAXI" || office || IsCall(action.title))).ToList();
            var conversations = actions.Where(action => !string.IsNullOrEmpty(action.dialogueId) &&
                string.IsNullOrEmpty(action.moveToLocationId) &&
                !meetings.Contains(action) && !calls.Contains(action));
            foreach (var group in conversations.GroupBy(action =>
                definition.dialogues.Single(dialogue => dialogue.id == action.dialogueId).characterId))
            {
                var character = definition.characters.Single(item => item.id == group.Key);
                var name = string.IsNullOrEmpty(character.name) ? character.id : character.name;
                result.Add(new ProvisionalInteraction(ProvisionalInteractionKind.Character,
                    "Hablar con " + name, group.Select(action => action.id), layoutKey: "Npc_" + group.Key));
            }
            foreach (var action in actions.Where(action => !string.IsNullOrEmpty(action.moveToLocationId)))
            {
                var destination = definition.locations.Single(item => item.id == action.moveToLocationId);
                var name = string.IsNullOrEmpty(destination.name) ? destination.id : destination.name;
                result.Add(new ProvisionalInteraction(ProvisionalInteractionKind.Door,
                    string.IsNullOrEmpty(action.title) ? "Salir: " + name : action.title, new[] { action.id },
                    layoutKey: locationId == "home" ? "Door_" + action.id : "Door_Exit"));
            }
            var tools = actions.Where(action => string.IsNullOrEmpty(action.dialogueId) &&
                string.IsNullOrEmpty(action.moveToLocationId) && !meetings.Contains(action)).ToList();
            foreach (var action in tools)
            {
                var observation = (action.title ?? string.Empty).StartsWith("Observar",
                    StringComparison.OrdinalIgnoreCase);
                var kind = action.id == "WAIT" ? ProvisionalInteractionKind.Desk :
                    observation ? ProvisionalInteractionKind.Observation : ProvisionalInteractionKind.Document;
                var label = action.id == "WAIT" ? "Escritorio / bandeja de tareas" : action.title;
                result.Add(new ProvisionalInteraction(kind, label, new[] { action.id },
                    layoutKey: locationId == "home" && observation ? "Observation_" + action.id : null));
            }
            if (calls.Count > 0)
                result.Add(new ProvisionalInteraction(ProvisionalInteractionKind.Phone,
                    "Teléfono", calls.Select(action => action.id)));
            if (office || locationId == definition.startLocationId)
            {
                result.Add(Document("Interconsulta", DocumentKind.Interconsulta));
                result.Add(Document("Expediente social", DocumentKind.SocialDossier));
                result.Add(Document("Informe final", DocumentKind.FinalReport));
            }
            return result.AsReadOnly();
        }

        public static IReadOnlyList<string> UnassignedActions(CaseDefinition definition)
        {
            var assigned = new HashSet<string>(definition.locations.SelectMany(location =>
                Interactions(definition, location.id)).SelectMany(item => item.ActionIds));
            return definition.actions.Where(action => !assigned.Contains(action.id))
                .Select(action => action.id).ToList().AsReadOnly();
        }

        static ProvisionalInteraction Document(string label, DocumentKind kind)
        {
            return new ProvisionalInteraction(ProvisionalInteractionKind.Document, label, Array.Empty<string>(), kind);
        }

        static bool IsMeeting(ActionDef action)
        {
            return action.id.EndsWith("_MEET", StringComparison.OrdinalIgnoreCase) ||
                (action.dialogueId ?? string.Empty).IndexOf("MEET", StringComparison.OrdinalIgnoreCase) >= 0 ||
                (action.title ?? string.Empty).IndexOf("Reunirse", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static bool IsCall(string title)
        {
            return (title ?? string.Empty).IndexOf("llam", StringComparison.OrdinalIgnoreCase) >= 0 ||
                (title ?? string.Empty).IndexOf("call", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
