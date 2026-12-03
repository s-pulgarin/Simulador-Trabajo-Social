using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TrabajoSocial.Domain;

namespace TrabajoSocial.Infrastructure
{
    internal static class JsonContentShapeValidator
    {
        internal static IReadOnlyList<Diagnostic> Validate(string json)
        {
            var diagnostics = new List<Diagnostic>();
            using (var reader = new JsonTextReader(new StringReader(json)))
            {
                reader.MaxDepth = 128;
                reader.DateParseHandling = DateParseHandling.None;
                var token = JToken.Load(reader, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
                while (reader.Read())
                    if (reader.TokenType != JsonToken.Comment) throw new JsonReaderException("Unexpected content after JSON root.");
                Check(token, typeof(CaseDefinition), "$", diagnostics);
            }
            return diagnostics.AsReadOnly();
        }

        private static void Check(JToken token, Type type, string path, List<Diagnostic> diagnostics)
        {
            if (type == typeof(string))
            {
                if (token.Type != JTokenType.Null && token.Type != JTokenType.String) Error(path, "Expected string.", diagnostics);
                return;
            }
            if (type == typeof(int))
            {
                if (token.Type != JTokenType.Integer || !int.TryParse(token.ToString(), out _)) Error(path, "Expected a 32-bit integer.", diagnostics);
                return;
            }
            if (type == typeof(bool))
            {
                if (token.Type != JTokenType.Boolean) Error(path, "Expected boolean.", diagnostics);
                return;
            }
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                if (token.Type == JTokenType.Null) return;
                if (!(token is JArray array)) { Error(path, "Expected array.", diagnostics); return; }
                for (var i = 0; i < array.Count; i++) Check(array[i], type.GetGenericArguments()[0], path + $"[{i}]", diagnostics);
                return;
            }
            if (!(token is JObject obj)) { Error(path, "Expected object.", diagnostics); return; }
            foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.Public))
            {
                if (obj.TryGetValue(field.Name, StringComparison.Ordinal, out var value))
                    Check(value, field.FieldType, path == "$" ? field.Name : path + "." + field.Name, diagnostics);
            }
            if (type == typeof(AnyOfItemDef) && obj["anyOf"] != null)
                Error(path + ".anyOf", "Nested OR groups are not supported; use setFlag.", diagnostics);
            if (type == typeof(ConditionDef) || type == typeof(AnyOfItemDef) || type == typeof(EffectDef))
            {
                var opToken = obj["op"];
                var op = opToken?.Type == JTokenType.String ? (string)opToken : null;
                if (OperationRegistry.TryGet(op, type == typeof(EffectDef), out var spec) &&
                    OperationRegistry.RequiresInteger(spec) && obj["valueInt"] == null)
                    Error(path + ".valueInt", "Required integer is missing.", diagnostics);
            }
        }

        private static void Error(string path, string message, List<Diagnostic> diagnostics) =>
            diagnostics.Add(new Diagnostic(DiagnosticSeverity.Error, path, message));
    }
}
