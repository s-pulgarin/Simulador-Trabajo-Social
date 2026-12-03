using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using UnityEngine;

namespace TrabajoSocial.Infrastructure
{
    public sealed class JsonCaseRepository : ICaseRepository
    {
        private readonly ICaseTextSource source;
        private readonly ContentValidator validator;

        public JsonCaseRepository(ICaseTextSource source, ContentValidator validator)
        {
            this.source = source ?? throw new ArgumentNullException(nameof(source));
            this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        public CaseDefinition Load(string caseId)
        {
            if (string.IsNullOrWhiteSpace(caseId)) throw new ArgumentException("Case ID is required.", nameof(caseId));
            var json = source.GetJson(caseId);
            if (string.IsNullOrWhiteSpace(json)) throw Failure("$", "JSON content is empty.");
            json = TrimPreamble(json);
            CaseDefinition definition;
            try
            {
                var shapeDiagnostics = JsonContentShapeValidator.Validate(json);
                if (shapeDiagnostics.Any(d => d.Severity == DiagnosticSeverity.Error))
                    throw new CaseContentException(shapeDiagnostics);
                definition = JsonUtility.FromJson<CaseDefinition>(json);
            }
            catch (JsonException ex) { throw Failure("$", "Invalid JSON: " + ex.Message); }
            catch (ArgumentException ex) { throw Failure("$", "Invalid JSON: " + ex.Message); }
            if (definition == null) throw Failure("$", "Expected a case object.");
            ContentNormalizer.Normalize(definition);
            var diagnostics = new List<Diagnostic>(validator.Validate(definition));
            if (!string.Equals(definition.id, caseId, StringComparison.Ordinal))
                diagnostics.Add(new Diagnostic(DiagnosticSeverity.Error, "id", $"Expected case ID '{caseId}', received '{definition.id}'."));
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) throw new CaseContentException(diagnostics);
            return definition;
        }

        private static string TrimPreamble(string json)
        {
            var start = 0;
            while (start < json.Length && (char.IsWhiteSpace(json[start]) || json[start] == '\uFEFF')) start++;
            return json.Substring(start);
        }

        private static CaseContentException Failure(string path, string message) =>
            new CaseContentException(new[] { new Diagnostic(DiagnosticSeverity.Error, path, message) });
    }
}
