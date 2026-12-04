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
        internal int ReopenedMinutes { get; private set; }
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

        internal IEnumerator Wait(Func<bool> ready, string step, float timeoutSeconds = 5f)
        {
            var deadline = Time.realtimeSinceStartup + timeoutSeconds;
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
                exact ? Label(button) == text : Label(button).Contains(text)), "botón «" + text + "»",
                scope is DialoguePresenter ? 60f : 5f);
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
                var count = 0;
                while (true)
                {
                    Assert.That(++count, Is.LessThan(1000), V3TestNavigation.Describe(State, id) + "; ciclo.");
                    var target = V3TestNavigation.VisibleTarget(Services.Session, Definition, id);
                    var step = target?.id ?? V3TestNavigation.Next(Services.Session, Definition, id);
                    var view = Services.Dialogue.GetView(State, Definition);
                    var option = view.Options.SingleOrDefault(value => value.ChoiceId == step);
                    Assert.That(option, Is.Not.Null, "BUG: opción no disponible " + step);
                    var index = view.Options.ToList().IndexOf(option);
                    var buttonText = (index < 9 ? (index + 1) + "\n" : "") + option.Text;
                    yield return PressButton(buttonText, Presenter<DialoguePresenter>(), true);
                    Assert.That(State.History.Any(entry => entry.ChoiceId == step), Is.True,
                        "BUG: opción no ejecutada " + step);
                    var nextView = Services.Dialogue.GetView(State, Definition);
                    if (nextView == null)
                    {
                        Assert.That(target, Is.Not.Null, V3TestNavigation.Describe(State, id));
                        break;
                    }
                    Assert.That(Texts(Presenter<DialoguePresenter>()), Does.Contain(nextView.Text),
                        "BUG: respuesta del interlocutor no queda visible tras " + step);
                    if (nextView.Options.Count > 0)
                    {
                        yield return Wait(() => HasButton(nextView.Options[0].Text,
                            Presenter<DialoguePresenter>()), "mostrar respuestas v3", 60f);
                        Assert.That(Texts(Presenter<DialoguePresenter>()), Does.Contain("Elige tu respuesta"),
                            "BUG: falta indicación de respuesta tras " + step);
                    }
                    var scroll = Presenter<DialoguePresenter>().GetComponentInChildren<ScrollRect>();
                    if (scroll.content.rect.height > scroll.viewport.rect.height + 1f)
                        Assert.That(scroll.verticalNormalizedPosition, Is.EqualTo(1f).Within(0.01f),
                            "BUG: conversación no vuelve al inicio tras " + step);
                    if (target != null) break;
                }
            }
        }

        internal IEnumerator Talk(string actionId, params string[] choices)
        {
            yield return Do(actionId);
            foreach (var choice in choices)
            {
                yield return PrepareTopic(actionId, choice);
                yield return ChooseDialogue(choice);
            }
            if (!string.IsNullOrEmpty(State.ActiveDialogueId))
            {
                yield return EndDialogue();
            }
            Assert.That(State.ActiveDialogueId, Is.Null.Or.Empty, "BUG: no terminó " + actionId);
            yield return DrainEvents();
        }

        // v3 no repite lo ya conocido: los temas sin ruta (informacion previa) se omiten sin reabrir la accion.
        internal IEnumerator TalkAvailable(string actionId, params string[] choices)
        {
            yield return Do(actionId);
            foreach (var choice in choices)
            {
                if (V3TestNavigation.Plan(Services.Session, Definition, choice) == null) continue;
                yield return ChooseDialogue(choice);
            }
            if (!string.IsNullOrEmpty(State.ActiveDialogueId))
            {
                yield return EndDialogue();
            }
            Assert.That(State.ActiveDialogueId, Is.Null.Or.Empty, "BUG: no terminó " + actionId);
            yield return DrainEvents();
        }

        internal IEnumerator PrepareTopic(string actionId, string id)
        {
            if (V3TestNavigation.Plan(Services.Session, Definition, id) != null) yield break;
            var farewell = V3TestNavigation.ReopenPath(Services.Session, Definition, actionId, id);
            Assert.That(farewell, Is.Not.Null, V3TestNavigation.Describe(State, id) +
                "; no alcanzable en esta entrevista ni reabriendo legalmente tras FIN.");
            foreach (var step in farewell) yield return ChooseDialogue(step);
            yield return EndDialogue();
            // v3 BYE requires another paid interview, including its ordinary UI and cost.
            yield return Do(actionId);
            ReopenedMinutes += Definition.actions.Single(a => a.id == actionId).costMinutes;
        }

        internal IEnumerator EndDialogue()
        {
            var view = Services.Dialogue.GetView(State, Definition);
            if (view == null) yield break;
            yield return PressButton(view.AutoClose ? "Continuar" : "Terminar entrevista",
                Presenter<DialoguePresenter>(), true);
            yield return Wait(() => string.IsNullOrEmpty(State.ActiveDialogueId), "cerrar entrevista v3");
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
