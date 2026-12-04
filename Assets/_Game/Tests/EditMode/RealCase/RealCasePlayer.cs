using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Infrastructure;

namespace TrabajoSocial.Tests
{
    internal sealed class RealCasePlayer
    {
        internal GameServices Services { get; }
        internal CaseDefinition Definition => Services.Definition;
        internal CaseSession Session => Services.Session;
        internal CaseSnapshot State => Session.GetSnapshot();
        internal int ReopenedMinutes { get; private set; }

        internal RealCasePlayer()
        {
            var repository = new JsonCaseRepository(new RealTextSource(), new ContentValidator());
            Services = GameServicesFactory.Create(repository.Load("case01"));
        }

        internal void At(string locationId)
        {
            if (State.CurrentLocationId == locationId)
            {
                return;
            }

            Assert.That(State.CurrentLocationId != "home" && locationId != "home", Is.True,
                "Use INV09/MOVE_RETURN para viajar entre hospital y vivienda.");
            Require(Session.Execute(new SetLocationCommand(locationId)), "Ubicacion " + locationId);
        }

        internal void Do(string actionId)
        {
            var action = Definition.actions.Single(a => a.id == actionId);
            At(action.locationId);
            Require(Session.Execute(new PerformActionCommand(actionId)), "Accion " + actionId);
        }

        internal void Choose(string choiceId)
        {
            V3TestNavigation.Select(Session, Definition, choiceId);
        }

        internal void Relate(string first, string second, bool selected = true)
        {
            Require(Session.Execute(new SetRelationCommand(first, second, selected)), "Relacion " + first);
        }

        internal void Prioritize(params string[] ids)
        {
            Require(Session.Execute(new SetPrioritiesCommand(ids)), "Prioridades");
        }

        internal void Topic(string choiceId)
        {
            Choose(choiceId);
        }

        internal void End()
        {
            Require(Session.Execute(new EndDialogueCommand()), "EndDialogue");
        }

        internal void SelectFact(string id, bool selected = true)
        {
            Require(Session.Execute(new SetFactSelectedCommand(id, selected)), "Hecho " + id);
        }

        internal void SelectRisk(string id, bool selected = true)
        {
            Require(Session.Execute(new SetRiskIdentifiedCommand(id, selected)), "Riesgo " + id);
        }

        internal void SelectSupport(SupportKind kind, string id, bool selected = true)
        {
            Require(Session.Execute(new SetSupportSelectedCommand(kind, id, selected)), "Apoyo " + id);
        }

        internal void SelectFollowUp(string id, bool selected = true)
        {
            Require(Session.Execute(new SetFollowUpCommand(id, selected)), "Seguimiento " + id);
        }

        internal void SelectRecommendation(string id)
        {
            Require(Session.Execute(new SetRecommendationCommand(id)), "Recomendacion " + id);
        }

        internal void BeginClosing()
        {
            Require(Session.Execute(new BeginClosingCommand()), "BeginClosing");
        }

        internal void Submit()
        {
            Require(Session.Execute(new SubmitReportCommand()), "SubmitReport");
        }

        internal EvaluationResult Evaluate()
        {
            return Services.Evaluation.Evaluate(State, Definition);
        }

        internal void Talk(string actionId, params string[] choices)
        {
            Do(actionId);
            foreach (var choice in choices)
            {
                ContinueTopic(choice);
            }

            if (!string.IsNullOrEmpty(State.ActiveDialogueId))
            {
                End();
            }
        }

        // v3 no repite preguntas cuya informacion ya se conoce (p. ej. por la llamada previa): los temas sin
        // ruta se omiten y quedan registrados; las aserciones de hechos posteriores siguen protegiendo la ruta.
        internal readonly List<string> SkippedTopics = new List<string>();

        internal void TalkAvailable(string actionId, params string[] choices)
        {
            Do(actionId);
            foreach (var choice in choices)
            {
                if (V3TestNavigation.Plan(Session, Definition, choice) == null)
                {
                    SkippedTopics.Add(choice);
                    continue;
                }

                Topic(choice);
            }

            if (!string.IsNullOrEmpty(State.ActiveDialogueId))
            {
                End();
            }
        }

        internal void ContinueTopic(string choice)
        {
            var actionId = State.ActiveDialogueActionId;
            if (V3TestNavigation.Plan(Session, Definition, choice) == null)
            {
                var farewell = V3TestNavigation.ReopenPath(Session, Definition, actionId, choice);
                Assert.That(farewell, Is.Not.Null, V3TestNavigation.Describe(State, choice) +
                    "; no alcanzable en esta entrevista ni reabriendo legalmente tras FIN.");
                foreach (var step in farewell) Choose(step);
                End();
                // v3 BYE requires another paid interview; never bypass the action cost.
                Do(actionId);
                ReopenedMinutes += Definition.actions.Single(a => a.id == actionId).costMinutes;
            }
            Topic(choice);
        }

        internal void AdvanceWithDoctorTo(int minute)
        {
            Assert.That(minute, Is.GreaterThanOrEqualTo(State.ElapsedMinutes),
                "CONTENIDO: la ruta ya supero el minuto objetivo " + minute);
            // Additional v3 calls cost 15 minutes; use real actions to align exact boundary tests.
            if (ReopenedMinutes > 0 && (minute - State.ElapsedMinutes) % 20 != 0)
            {
                AdvanceTo(minute);
                return;
            }
            Assert.That((minute - State.ElapsedMinutes) % 20, Is.Zero);
            while (State.ElapsedMinutes < minute)
            {
                Talk("INV02");
            }
        }

        internal void AdvanceTo(int minute)
        {
            var remaining = minute - State.ElapsedMinutes;
            var paths = new Dictionary<int, List<string>> { { 0, new List<string>() } };
            for (var cost = 0; cost <= remaining; cost++)
            {
                if (!paths.ContainsKey(cost))
                {
                    continue;
                }

                foreach (var id in new[] { "WAIT", "INV02", "INV05" })
                {
                    var action = Definition.actions.Single(a => a.id == id);
                    if (!new ConditionEvaluator().AreAllMet(action.conditions, State))
                    {
                        continue;
                    }

                    var next = cost + action.costMinutes;
                    if (next <= remaining && !paths.ContainsKey(next))
                    {
                        paths[next] = new List<string>(paths[cost]) { id };
                    }
                }
            }

            Assert.That(paths.ContainsKey(remaining), Is.True, "CONTENIDO: no hay ruta temporal hasta " + minute);
            foreach (var id in paths[remaining])
            {
                if (id == "WAIT")
                {
                    Do(id);
                }
                else
                {
                    Talk(id);
                }
            }
        }

        private static void Require(CommandResult result, string operation)
        {
            Assert.That(result.Success, Is.True, "CONTENIDO: " + operation + ": " + result.Error);
        }

        private sealed class RealTextSource : ICaseTextSource
        {
            public string GetJson(string caseId)
            {
                return File.ReadAllText(Path.Combine(UnityEngine.Application.dataPath,
                    "_Game", "Content", "Case01", "case.json"));
            }
        }
    }
}
