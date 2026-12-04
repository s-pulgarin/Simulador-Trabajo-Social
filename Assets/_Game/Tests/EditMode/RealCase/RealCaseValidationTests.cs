using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Infrastructure;
using UnityEngine;

namespace TrabajoSocial.Tests
{
    public sealed class RealCaseValidationTests
    {
        private const int ReportLineLimit = 200;

        [Test]
        public void RealCase_LoadsWithoutValidationErrors()
        {
            var validator = new ContentValidator();
            var repository = new JsonCaseRepository(new RealCaseTextSource(), validator);

            try
            {
                var definition = repository.Load("case01");
                var diagnostics = validator.Validate(definition);
                Assert.That(diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error), Is.False,
                    FormatDiagnostics(diagnostics));
            }
            catch (CaseContentException exception)
            {
                Assert.Fail(FormatDiagnostics(exception.Diagnostics));
            }
        }

        [Test]
        public void RealCase_DiagnosticsReport()
        {
            try
            {
                var definition = ParseRealCase();
                var diagnostics = new ContentValidator().Validate(definition);
                var errors = diagnostics.Count(d => d.Severity == DiagnosticSeverity.Error);
                var warnings = diagnostics.Count(d => d.Severity == DiagnosticSeverity.Warning);
                LogReport($"RealCase: Errors={errors}, Warnings={warnings}", diagnostics);
            }
            catch (CaseContentException exception)
            {
                var diagnostics = exception.Diagnostics;
                var errors = diagnostics.Count(d => d.Severity == DiagnosticSeverity.Error);
                var warnings = diagnostics.Count(d => d.Severity == DiagnosticSeverity.Warning);
                LogReport($"RealCase: Errors={errors}, Warnings={warnings}", diagnostics);
            }
            catch (Exception exception)
            {
                LogReport("RealCase: Errors=1, Warnings=0", new[]
                {
                    new Diagnostic(DiagnosticSeverity.Error, CasePath,
                        $"{exception.GetType().Name}: {exception.Message}")
                });
            }
        }

        [Test]
        public void RealCase_Counts()
        {
            var definition = ParseRealCase();
            var nodes = definition.dialogues.SelectMany(dialogue => dialogue.nodes).ToList();
            var choices = nodes.Sum(node => node.choices.Count);

            Assert.AreEqual(22, definition.dialogues.Count, "CONTENIDO: Dialogos v3");
            Assert.AreEqual(323, nodes.Count, "CONTENIDO: Nodos v3");
            Assert.AreEqual(905, choices, "CONTENIDO: Opciones v3");
            Assert.AreEqual(31, definition.actions.Count, "CONTENIDO: Acciones v2");
            Assert.AreEqual(41, definition.facts.Count, "CONTENIDO: Hechos v2");
            Assert.AreEqual(11, definition.commitments.Count, "CONTENIDO: Compromisos v2");
            Assert.AreEqual(6, definition.resources.Count, "CONTENIDO: Recursos v2");
            Assert.AreEqual(8, definition.risks.Count, "CONTENIDO: Riesgos v2");
            Assert.AreEqual(7, definition.criticalRules.Count, "CONTENIDO: Criticas v2");
            Assert.AreEqual(4, definition.locations.Count, "Ubicaciones");
        }

        private static string CasePath =>
            Path.Combine(UnityEngine.Application.dataPath, "_Game", "Content", "Case01", "case.json");

        private static CaseDefinition ParseRealCase()
        {
            var json = File.ReadAllText(CasePath).TrimStart('\uFEFF', ' ', '\t', '\r', '\n');
            return JsonUtility.FromJson<CaseDefinition>(json);
        }

        private static string FormatDiagnostics(IEnumerable<Diagnostic> diagnostics)
        {
            return string.Join(Environment.NewLine,
                diagnostics.Select(d => $"{d.Severity}: {d.Path}: {d.Message}"));
        }

        private static void LogReport(string summary, IEnumerable<Diagnostic> diagnostics)
        {
            var report = summary + Environment.NewLine + FormatDiagnostics(diagnostics);
            var lines = report.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
            if (lines.Length > ReportLineLimit)
            {
                var visibleLines = lines.Take(ReportLineLimit - 1);
                report = string.Join(Environment.NewLine, visibleLines) + Environment.NewLine
                    + $"Informe truncado: {lines.Length - ReportLineLimit + 1} líneas omitidas.";
            }

            UnityEngine.Debug.Log(report);
        }

        private sealed class RealCaseTextSource : ICaseTextSource
        {
            public string GetJson(string caseId)
            {
                return File.ReadAllText(CasePath);
            }
        }
    }
}
