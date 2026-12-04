using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Interaction;
using TrabajoSocial.Presentation.Player;
using TrabajoSocial.Presentation.Scenes;
using TrabajoSocial.Presentation.Ui;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace TrabajoSocial.Tests.PlayMode
{
    internal sealed class PlayModeDriver
    {
        internal GameBootstrapper Root => Object.FindObjectsByType<GameBootstrapper>()
            .Single();
        internal GameServices Services => Root.Services;
        internal CaseSnapshot State => Services.Session.GetSnapshot();
        internal CaseDefinition Definition => Services.Definition;
        internal int TaxiMessages { get; private set; }
        internal int DischargeMessages { get; private set; }
        Vector3[] previousHomeRoute;

        internal T Presenter<T>() where T : Component
        {
            var matches = InScene<T>();
            Assert.That(matches.Length, Is.EqualTo(1), "BUG: falta o se duplica " + typeof(T).Name);
            return matches[0];
        }

        internal static T[] InScene<T>() where T : Component
        {
            return Object.FindObjectsByType<T>()
                .Where(item => item.gameObject.scene == SceneManager.GetActiveScene()).ToArray();
        }

        internal static string[] Texts(Component scope)
        {
            return scope.GetComponentsInChildren<TextMeshProUGUI>()
                .Where(text => text.gameObject.activeInHierarchy).Select(text => text.text).ToArray();
        }

        internal static Button[] Buttons(Component scope)
        {
            return scope.GetComponentsInChildren<Button>()
                .Where(button => button.gameObject.activeInHierarchy && button.interactable).ToArray();
        }

        internal static string Label(Button button)
        {
            return string.Join("\n", Texts(button));
        }

        internal bool HasButton(string text, Component scope)
        {
            return Buttons(scope).Any(button => Label(button).Contains(text));
        }

        internal IEnumerator Wait(Func<bool> ready, string step)
        {
            var deadline = Time.realtimeSinceStartup + 5f;
            while (!ready())
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "BUG: timeout en " + step);
                yield return null;
            }
        }

        internal IEnumerator WaitForScene(string name)
        {
            yield return Wait(() => SceneManager.GetActiveScene().name == name, "cargar escena " + name);
            yield return null;
            yield return Wait(() => !Root.GetComponent<SceneFlowController>().IsTransitioning,
                "terminar transición a " + name);
            Assert.That(Root.GetComponent<SceneFlowController>().TransitionError, Is.Null,
                "BUG: transición a " + name);
            yield return null;
        }

        internal IEnumerator WaitForModal<T>() where T : ModalPresenterBase
        {
            yield return Wait(() => Presenter<T>().IsOpen, "abrir " + typeof(T).Name);
        }

        internal IEnumerator PressButton(string text, Component scope, bool exact = false)
        {
            yield return Wait(() => Buttons(scope).Any(button =>
                exact ? Label(button) == text : Label(button).Contains(text)), "botón «" + text + "»");
            var matches = Buttons(scope).Where(button =>
                exact ? Label(button) == text : Label(button).Contains(text)).ToArray();
            Assert.That(matches.Length, Is.EqualTo(1), "BUG: botón ambiguo «" + text + "»");
            matches[0].onClick.Invoke();
            yield return null;
        }

        internal void Interact(string label)
        {
            var matches = InScene<MonoBehaviour>().OfType<IInteractable>()
                .Where(target => target.Prompt == label).ToArray();
            Assert.That(matches.Length, Is.EqualTo(1), "BUG: interactuable ausente/duplicado «" + label + "»");
            Assert.That(matches[0].CanInteract, Is.True, "BUG: interacción bloqueada «" + label + "»");
            matches[0].Interact();
        }

        internal IEnumerator StartCase()
        {
            yield return WaitForModal<MainMenuPresenter>();
            yield return PressButton("Iniciar caso", Presenter<MainMenuPresenter>(), true);
            yield return WaitForModal<ContentWarningPresenter>();
            yield return PressButton("Continuar", Presenter<ContentWarningPresenter>(), true);
            yield return WaitForScene("Hospital");
            yield return InitialContext();
        }

        internal IEnumerator InitialContext()
        {
            yield return WaitForModal<InterconsultaPresenter>();
            var source = Resources.FindObjectsOfTypeAll<TextAsset>().Single(asset => asset.name == "interconsulta");
            Assert.That(Texts(Presenter<InterconsultaPresenter>()), Does.Contain(source.text),
                "BUG: interconsulta inicial no muestra interconsulta.txt");
            Assert.That(State.RemainingMinutes, Is.EqualTo(480), "BUG: reloj inicial");
            Assert.That(State.Facts, Is.Empty, "BUG: hechos residuales al iniciar");
            Assert.That(State.CompletedActions, Is.Empty, "BUG: acciones residuales al iniciar");
            Assert.That(State.Flags, Is.Empty, "BUG: flags residuales al iniciar");
            Assert.That(State.FiredEvents, Is.Empty, "BUG: eventos residuales al iniciar");
            Assert.That(State.ReportDraft.SelectedFactIds, Is.Empty, "BUG: informe residual al iniciar");
            Assert.That(State.CurrentLocationId, Is.EqualTo("hospital_office"), "BUG: ubicación inicial");
            yield return PressButton("Comenzar intervención", Presenter<InterconsultaPresenter>(), true);
            Assert.That(Texts(Presenter<HudPresenter>()), Does.Contain("08:00"), "BUG: HUD inicial");
        }

        internal IEnumerator WalkTo(string location)
        {
            if (State.CurrentLocationId == location)
            {
                yield break;
            }
            Assert.That(location != "home" && State.CurrentLocationId != "home", Is.True,
                "BUG: viaje entre escenas debe usar la puerta");
            var player = Presenter<PlayerController>();
            var current = Spawn(State.CurrentLocationId).transform.position;
            var target = Spawn(location).transform.position;
            var scene = SceneManager.GetActiveScene();
            var artHospital = scene.name == "Hospital" && scene.GetRootGameObjects().Any(root =>
                root.name == "[ART] Persistent" && root.transform.Find("_ArtMode") != null);
            if (artHospital)
            {
                // El hospital artístico conecta las salas por sus vanos al pasillo central en z=1.
                var position = player.transform.position;
                var y = position.y;
                var inCorridor = position.x >= 0f && position.x <= 18f &&
                    position.z >= 0f && position.z <= 2f;
                if (!inCorridor)
                {
                    var insideZ = State.CurrentLocationId == "hospital_room" ? -0.5f : 2.5f;
                    yield return Walk(player, new Vector3(current.x, y, insideZ));
                    yield return Walk(player, new Vector3(current.x, y, 1f));
                }
                else
                {
                    yield return Walk(player, new Vector3(position.x, y, 1f));
                }
                yield return Walk(player, new Vector3(target.x, y, 1f));
                var targetInsideZ = location == "hospital_room" ? -0.5f : 2.5f;
                yield return Walk(player, new Vector3(target.x, y, targetInsideZ));
            }
            else
            {
                yield return Walk(player, new Vector3(current.x, player.transform.position.y, -7f));
                yield return Walk(player, new Vector3(target.x, player.transform.position.y, -7f));
            }
            yield return Walk(player, target);
            yield return Wait(() => State.CurrentLocationId == location, "entrar en zona " + location);
        }

        IEnumerator Walk(PlayerController player, Vector3 destination)
        {
            var controller = player.GetComponent<CharacterController>();
            var deadline = Time.realtimeSinceStartup + 5f;
            while (true)
            {
                var delta = destination - player.transform.position;
                delta.y = 0f;
                if (delta.magnitude < 0.15f) yield break;
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline),
                    "BUG: recorrido físico bloqueado hacia " + destination);
                controller.Move(Vector3.ClampMagnitude(delta, 0.4f));
                yield return null;
            }
        }

        internal SpawnPoint Spawn(string location)
        {
            var matches = InScene<SpawnPoint>().Where(point => point.Id == "spawn:" + location).ToArray();
            Assert.That(matches.Length, Is.EqualTo(1), "BUG: spawn ausente/duplicado en " + location);
            return matches[0];
        }

        internal void AssertSpawn(string location)
        {
            var player = Presenter<PlayerController>();
            var delta = player.transform.position - Spawn(location).transform.position;
            delta.y = 0f;
            Assert.That(delta.magnitude, Is.LessThan(0.3f), "BUG: spawn incorrecto en " + location);
            var zone = InScene<LocationZone>().Single(item => item.name == "LocationZone " + location);
            Assert.That(zone.GetComponent<Collider>().bounds.Contains(
                player.GetComponent<CharacterController>().bounds.center), Is.True,
                "BUG: jugador fuera de zona " + location);
            Assert.That(State.CurrentLocationId, Is.EqualTo(location), "BUG: ubicación tras viajar");
        }

        internal string TargetLabel(string actionId)
        {
            if (actionId == "WAIT") return "Escritorio / bandeja de tareas";
            var action = Definition.actions.Single(item => item.id == actionId);
            if (action.locationId == "hospital_office" && !string.IsNullOrEmpty(action.dialogueId) &&
                actionId != "INV05_MEET") return "Teléfono";
            if (string.IsNullOrEmpty(action.dialogueId) || actionId == "INV05_MEET") return action.title;
            var dialogue = Definition.dialogues.Single(item => item.id == action.dialogueId);
            return "Hablar con " + Definition.characters.Single(item => item.id == dialogue.characterId).name;
        }

        internal IEnumerator OpenActions(string actionId)
        {
            var action = Definition.actions.Single(item => item.id == actionId);
            yield return WalkTo(action.locationId);
            if (action.locationId == "home") yield return WalkHomeAction(actionId);
            Interact(TargetLabel(actionId));
            yield return WaitForModal<ActionMenuPresenter>();
        }

        internal IEnumerator WalkHomeAction(string actionId)
        {
            var scene = SceneManager.GetActiveScene();
            var artMode = scene.name == "Home" && scene.GetRootGameObjects().Any(root =>
                root.name == "[ART] Persistent" && root.transform.Find("_ArtMode") != null);
            if (!artMode)
            {
                previousHomeRoute = null;
                yield break;
            }
            var target = InScene<MonoBehaviour>().Single(item => item is IInteractable interactable &&
                interactable.Prompt == TargetLabel(actionId));
            var functional = scene.GetRootGameObjects().Single(root => root.name == "[GENERATED] Functional");
            var routes = functional.GetComponentsInChildren<Transform>(true)
                .SingleOrDefault(item => item.name == "HomeRoutes");
            Assert.That(routes, Is.Not.Null, "BUG: Home artistica requiere regenerar anclajes y rutas L1");
            var route = routes.Find(target.name);
            Assert.That(route, Is.Not.Null, "BUG: falta ruta Home para " + actionId);
            var points = Enumerable.Range(0, route.childCount)
                .Select(index => route.GetChild(index).position).ToArray();
            Assert.That(points.Length, Is.GreaterThanOrEqualTo(2), "BUG: ruta Home incompleta " + actionId);
            var player = Presenter<PlayerController>();
            if (previousHomeRoute != null)
            {
                foreach (var point in previousHomeRoute.Reverse().Skip(1)) yield return Walk(player, point);
            }
            foreach (var point in points) yield return Walk(player, point);
            previousHomeRoute = points;
            yield return null;
            var box = target.GetComponent<BoxCollider>();
            var eye = player.transform.position + Vector3.up * 1.6f;
            Assert.That(Vector3.Distance(eye, box.bounds.ClosestPoint(eye)), Is.LessThanOrEqualTo(2f),
                "BUG: Home fuera de alcance " + actionId);
            var direction = box.bounds.center - eye;
            Assert.That(Physics.Raycast(eye, direction.normalized, out var hit, 2.5f, ~0,
                QueryTriggerInteraction.Ignore), Is.True, "BUG: Home sin linea de vision " + actionId);
            Assert.That(hit.collider, Is.EqualTo(box), "BUG: Home obstruccion ante " + actionId);
        }

        internal IEnumerator Do(string actionId)
        {
            var action = Definition.actions.Single(item => item.id == actionId);
            var before = State.ElapsedMinutes;
            yield return OpenActions(actionId);
            yield return PressButton(action.title, Presenter<ActionMenuPresenter>());
            yield return Wait(() => State.ElapsedMinutes == before + action.costMinutes,
                "ejecutar " + actionId + " y cobrar " + action.costMinutes + " min");
            if (!string.IsNullOrEmpty(action.dialogueId))
            {
                yield return WaitForModal<DialoguePresenter>();
                Assert.That(State.ActiveDialogueId, Is.EqualTo(action.dialogueId), "BUG: diálogo " + actionId);
            }

            if (actionId == "WAIT")
            {
                yield return DrainEvents();
            }
        }

        internal IEnumerator ChooseDialogue(params string[] ids)
        {
            foreach (var id in ids)
            {
                var dialogue = Definition.dialogues.Single(item => item.id == State.ActiveDialogueId);
                var target = dialogue.nodes.Single(node => node.choices.Any(choice => choice.id == id));
                var queue = new Queue<Tuple<string, List<string>>>();
                var visited = new HashSet<string>();
                queue.Enqueue(Tuple.Create(State.ActiveNodeId, new List<string>()));
                var initialView = Services.Dialogue.GetView(State, Definition);
                List<string> route = initialView.Options.Any(option => option.ChoiceId == id)
                    ? new List<string>() : null;
                foreach (var option in initialView.Options)
                {
                    var choice = dialogue.nodes.SelectMany(node => node.choices)
                        .Single(value => value.id == option.ChoiceId);
                    if (choice.endDialogue || choice.effects.Count != 0) continue;
                    queue.Enqueue(Tuple.Create(choice.nextNodeId, new List<string> { choice.id }));
                }
                while (route == null && queue.Count > 0)
                {
                    var item = queue.Dequeue();
                    if (!visited.Add(item.Item1)) continue;
                    if (item.Item1 == target.id)
                    {
                        route = item.Item2;
                        break;
                    }
                    if (item.Item2.Count == 0) continue;
                    var node = dialogue.nodes.Single(value => value.id == item.Item1);
                    foreach (var choice in node.choices.Where(value => !value.endDialogue &&
                        value.effects.Count == 0 && new ConditionEvaluator().AreAllMet(value.conditions, State)))
                    {
                        var path = new List<string>(item.Item2) { choice.id };
                        queue.Enqueue(Tuple.Create(choice.nextNodeId, path));
                    }
                }
                Assert.That(route, Is.Not.Null, "BUG: no hay navegación de diálogo hasta " + id);
                route.Add(id);
                foreach (var step in route)
                {
                    var view = Services.Dialogue.GetView(State, Definition);
                    var option = view.Options.SingleOrDefault(value => value.ChoiceId == step);
                    Assert.That(option, Is.Not.Null, "BUG: opción no disponible " + step);
                    var index = view.Options.ToList().IndexOf(option);
                    var buttonText = (index < 9 ? (index + 1) + "\n" : "") + option.Text;
                    yield return PressButton(buttonText, Presenter<DialoguePresenter>(), true);
                    Assert.That(State.History.Any(entry => entry.ChoiceId == step), Is.True,
                        "BUG: opción no ejecutada " + step);
                    var nextView = Services.Dialogue.GetView(State, Definition);
                    if (nextView == null) continue;
                    Assert.That(Texts(Presenter<DialoguePresenter>()), Does.Contain(nextView.Text),
                        "BUG: respuesta del interlocutor no queda visible tras " + step);
                    if (nextView.Options.Count > 0)
                        Assert.That(Texts(Presenter<DialoguePresenter>()), Does.Contain("Elige tu respuesta"),
                            "BUG: falta indicación de respuesta tras " + step);
                    var scroll = Presenter<DialoguePresenter>().GetComponentInChildren<ScrollRect>();
                    if (scroll.content.rect.height > scroll.viewport.rect.height + 1f)
                        Assert.That(scroll.verticalNormalizedPosition, Is.EqualTo(1f).Within(0.01f),
                            "BUG: conversación no vuelve al inicio tras " + step);
                }
            }
        }

        internal IEnumerator Talk(string actionId, params string[] choices)
        {
            yield return Do(actionId);
            yield return ChooseDialogue(choices);
            if (!string.IsNullOrEmpty(State.ActiveDialogueId))
            {
                yield return PressButton("Terminar entrevista", Presenter<DialoguePresenter>(), true);
            }
            Assert.That(State.ActiveDialogueId, Is.Null.Or.Empty, "BUG: no terminó " + actionId);
            yield return DrainEvents();
        }

        internal IEnumerator DrainEvents()
        {
            yield return null;
            yield return null;
            var eventPresenter = Presenter<EventMessagePresenter>();
            var guard = 0;
            while (eventPresenter.IsOpen)
            {
                Assert.That(++guard, Is.LessThan(10), "BUG: mensajes de evento repetidos");
                if (Texts(eventPresenter).Any(text => text.Contains("taxi"))) TaxiMessages++;
                var discharge = Definition.events.Single(item => item.id == "EV_DISCHARGE");
                if (Texts(eventPresenter).Contains(discharge.text)) DischargeMessages++;
                yield return PressButton("Cerrar", eventPresenter, true);
                yield return null;
                yield return null;
            }
        }
    }
}
