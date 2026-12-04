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
            var node = Definition.dialogues.Single(d => d.id == State.ActiveDialogueId)
                .nodes.Single(n => n.id == State.ActiveNodeId);
            // Explicit return commands remain valid even when the view offers an implicit return.
            Assert.That(node.choices.Any(c => c.id == choiceId) ||
                Services.Dialogue.GetView(State, Definition).Options.Any(o => o.ChoiceId == choiceId),
                Is.True, "CONTENIDO: opcion no disponible " + choiceId + " en " + State.ActiveNodeId);
            Require(Session.Execute(new SelectChoiceCommand(choiceId)), "Opcion " + choiceId);
        }

        internal void Relate(string first, string second, bool selected = true)
        {
            Require(Session.Execute(new SetRelationCommand(first, second, selected)), "Relacion " + first);
        }

        internal void Prioritize(params string[] ids)
        {
            Require(Session.Execute(new SetPrioritiesCommand(ids)), "Prioridades");
        }

        // Solo navega por enlaces sin efectos; las decisiones se escriben explicitamente en cada ruta.
        internal void Topic(string choiceId)
        {
            var dialogue = Definition.dialogues.Single(d => d.id == State.ActiveDialogueId);
            var target = dialogue.nodes.Single(n => n.choices.Any(c => c.id == choiceId));
            var queue = new Queue<Tuple<string, List<string>>>();
            var visited = new HashSet<string>();
            queue.Enqueue(Tuple.Create(State.ActiveNodeId, new List<string>()));
            while (queue.Count > 0)
            {
                var item = queue.Dequeue();
                if (!visited.Add(item.Item1))
                {
                    continue;
                }

                if (item.Item1 == target.id)
                {
                    foreach (var step in item.Item2)
                    {
                        Choose(step);
                    }

                    Choose(choiceId);
                    return;
                }

                var node = dialogue.nodes.Single(n => n.id == item.Item1);
                foreach (var choice in node.choices.Where(c => !c.endDialogue && c.effects.Count == 0 &&
                    new ConditionEvaluator().AreAllMet(c.conditions, State)))
                {
                    var path = new List<string>(item.Item2) { choice.id };
                    queue.Enqueue(Tuple.Create(choice.nextNodeId, path));
                }
            }

            Assert.Fail("CONTENIDO: no hay navegacion sin efectos hasta " + choiceId);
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
                Topic(choice);
            }

            if (!string.IsNullOrEmpty(State.ActiveDialogueId))
            {
                End();
            }
        }

        internal void AdvanceWithDoctorTo(int minute)
        {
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
