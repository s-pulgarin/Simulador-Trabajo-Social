using System;
using System.Collections.Generic;
using System.Linq;
using TrabajoSocial.Domain;
namespace TrabajoSocial.Application
{
    internal sealed partial class ContentValidation
    {
        private readonly List<Diagnostic> diagnostics = new List<Diagnostic>();
        private HashSet<string> locations;
        private HashSet<string> characters;
        private HashSet<string> facts;
        private HashSet<string> actions;
        private HashSet<string> dialogues;
        private HashSet<string> commitments;
        private HashSet<string> resources;
        private HashSet<string> risks;
        private HashSet<string> recommendations;
        private HashSet<string> followUps;
        internal IReadOnlyList<Diagnostic> Validate(CaseDefinition definition)
        {
            if (definition == null)
            {
                Error("$", "Case definition is null.");
                return diagnostics.AsReadOnly();
            }
            if (definition.schemaVersion != 1) Error("schemaVersion", "Expected schemaVersion 1.");
            Required(definition.id, "id");
            locations = Catalog(definition.locations, x => x.id, "locations");
            characters = Catalog(definition.characters, x => x.id, "characters");
            facts = Catalog(definition.facts, x => x.id, "facts");
            actions = Catalog(definition.actions, x => x.id, "actions");
            dialogues = Catalog(definition.dialogues, x => x.id, "dialogues");
            commitments = Catalog(definition.commitments, x => x.id, "commitments");
            resources = Catalog(definition.resources, x => x.id, "resources");
            risks = Catalog(definition.risks, x => x.id, "risks");
            followUps = Catalog(definition.followUps, x => x.id, "followUps");
            Each(definition.followUps, "followUps", x => x.id, (x, p) => Conditions(x.unlockConditions,
                p + ".unlockConditions"));
            Each(definition.risks, "risks", x => x.id, (x, p) => Conditions(x.unlockConditions,
                p + ".unlockConditions"));
            recommendations = Catalog(definition.recommendations, x => x.id, "recommendations");
            Catalog(definition.events, x => x.id, "events");
            Catalog(definition.criticalRules, x => x.id, "criticalRules");
            Reference(definition.startLocationId, locations, "startLocationId");
            if (definition.startMinuteOfDay < 0 || definition.startMinuteOfDay >= 1440) Error("startMinuteOfDay",
                "Expected a minute of day from 0 to 1439.");
            if (definition.durationMinutes <= 0) Error("durationMinutes", "Duration must be positive.");
            Each(definition.characters, "characters", x => x.id, (x, p) =>
            {
                if (x.initialTrust < 0 || x.initialTrust > 100) Error(p + ".initialTrust",
                    "Trust must be between 0 and 100.");
            }
            );
            Each(definition.facts, "facts", x => x.id, (x, p) =>
            {
                if (x.kind != FactKinds.Testimony && x.kind != FactKinds.Observation &&
                    x.kind != FactKinds.Record) Error(p + ".kind", "Unknown fact kind.");
                if (!(x.kind == FactKinds.Record && (string.IsNullOrEmpty(x.sourceId) ||
                    x.sourceId == "record"))) Reference(x.sourceId, characters, p + ".sourceId");
            }
            );
            Each(definition.actions, "actions", x => x.id, (x, p) =>
            {
                Reference(x.locationId, locations, p + ".locationId");
                if (!string.IsNullOrEmpty(x.moveToLocationId)) Reference(x.moveToLocationId, locations,
                    p + ".moveToLocationId");
                if (x.channel != "" && x.channel != "call" && x.channel != "message" && x.channel != "meeting")
                    Error(p + ".channel", $"Invalid action channel '{x.channel}'.");
                if (x.costMinutes < 0) Error(p + ".costMinutes", "Cost cannot be negative.");
                if (!string.IsNullOrEmpty(x.dialogueId))
                {
                    Reference(x.dialogueId, dialogues, p + ".dialogueId");
                    if (x.effects != null &&
                        x.effects.Count > 0) diagnostics.Add(new Diagnostic(DiagnosticSeverity.Warning,
                        p + ".effects", "Action has both dialogue and direct effects."));
                }
                Conditions(x.conditions, p + ".conditions");
                Effects(x.effects, p + ".effects");
            }
            );
            Each(definition.commitments, "commitments", x => x.id, (x, p) =>
            {
                Reference(x.actorId, characters, p + ".actorId");
                Status(x.initialStatus, p + ".initialStatus");
                Conditions(x.requirements, p + ".requirements");
                if (x.beneficiaryIds == null) Error(p + ".beneficiaryIds", "List is null.");
                else for (var i = 0; i < x.beneficiaryIds.Count; i++) Reference(x.beneficiaryIds[i], characters,
                    p + $".beneficiaryIds[{i}]");
            }
            );
            Each(definition.resources, "resources", x => x.id, (x, p) =>
            {
                Status(x.initialStatus, p + ".initialStatus");
                Conditions(x.requirements, p + ".requirements");
            }
            );
            Each(definition.events, "events", x => x.id, (x, p) =>
            {
                if (x.atElapsedMinute < 0) Error(p + ".atElapsedMinute", "Event time cannot be negative.");
                Conditions(x.conditions, p + ".conditions");
                Effects(x.effects, p + ".effects");
            }
            );
            Each(definition.dialogues, "dialogues", x => x.id, Dialogue);
            Rubric(definition.rubric);
            Each(definition.criticalRules, "criticalRules", x => x.id, (x, p) => Conditions(x.conditions,
                p + ".conditions"));
            return diagnostics.AsReadOnly();
        }
        private void Error(string path, string message) => diagnostics.Add(new Diagnostic(DiagnosticSeverity.Error,
            path, message));
        private bool Required(string value, string path)
        {
            if (!string.IsNullOrWhiteSpace(value)) return true;
            Error(path, "Required non-empty value.");
            return false;
        }
        private void Reference(string id, HashSet<string> catalog, string path)
        {
            if (Required(id, path) && !catalog.Contains(id)) Error(path, $"Unknown reference '{id}'.");
        }
        private HashSet<string> Catalog<T>(List<T> items, Func<T, string> getId, string path) where T : class
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            if (items == null)
            {
                Error(path, "List is null.");
                return ids;
            }
            for (var i = 0; i < items.Count; i++)
            {
                var item = items[i];
                if (item == null)
                {
                    Error(path + $"[{i}]", "Entry is null.");
                    continue;
                }
                var id = getId(item);
                if (Required(id, path + $"[{i}].id") && !ids.Add(id)) Error(path + $"[{id}].id",
                    $"Duplicate ID '{id}'.");
            }
            return ids;
        }
        private void Each<T>(List<T> items, string path, Func<T, string> getId, Action<T,
            string> validate) where T : class
        {
            if (items == null) return;
            for (var i = 0; i < items.Count; i++) if (items[i] != null) validate(items[i],
                path + "[" + (string.IsNullOrWhiteSpace(getId(items[i])) ? i.ToString() : getId(items[i])) + "]");
        }
        private void Status(string value, string path)
        {
            if (value != Statuses.Pending && value != Statuses.Conditional && value != Statuses.Confirmed &&
                value != Statuses.Rejected) Error(path, $"Invalid status '{value}'.");
        }
        private void Rubric(List<DimensionDef> rubric)
        {
            var ids = Catalog(rubric, x => x.dimensionId, "rubric");
            var expected = new[]
            {
                Dimensions.Safety, Dimensions.Care, Dimensions.Autonomy, Dimensions.Analysis, Dimensions.Intervention
            }
            ;
            foreach (var id in expected) if (!ids.Contains(id)) Error("rubric", $"Missing dimension '{id}'.");
            Each(rubric, "rubric", x => x.dimensionId, (dimension, p) =>
            {
                if (!expected.Contains(dimension.dimensionId)) Error(p + ".dimensionId", "Unknown dimension.");
                var rules = dimension.rules;
                if (rules == null || rules.Count == 0)
                {
                    Error(p + ".rules", "Final fallback rule is required.");
                    return;
                }
                var last = rules[rules.Count - 1];
                if (last == null || last.conditions == null || last.conditions.Count != 0) Error(p + ".rules",
                    "Last rule must have an empty conditions list (fallback).");
                for (var i = 0; i < rules.Count; i++)
                {
                    var path = p + $".rules[{i}]";
                    if (rules[i] == null)
                    {
                        Error(path, "Rule is null.");
                        continue;
                    }
                    Conditions(rules[i].conditions, path + ".conditions");
                    var result = rules[i].result;
                    if (result != Results.Satisfactory && result != Results.Partial &&
                        result != Results.Insufficient) Error(path + ".result", "Invalid evaluation result.");
                }
            }
            );
        }
    }
}
