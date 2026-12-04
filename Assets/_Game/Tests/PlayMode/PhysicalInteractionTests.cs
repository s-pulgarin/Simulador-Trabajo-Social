using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Interaction;
using TrabajoSocial.Presentation.Player;
using TrabajoSocial.Presentation.Scenes;
using TrabajoSocial.Presentation.Ui;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace TrabajoSocial.Tests.PlayMode
{
    public sealed class PhysicalInteractionTests
    {
        readonly List<string> errors = new List<string>();
        PlayModeDriver driver;
        Keyboard keyboard;
        float listenerVolume;
        const string VisitNotice = "Visita domiciliaria autorizada: sal por la puerta del hospital.";

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            errors.Clear();
            listenerVolume = AudioListener.volume;
            UnityEngine.Application.logMessageReceived += CaptureLog;
            foreach (var root in Object.FindObjectsByType<GameBootstrapper>()) Object.Destroy(root.gameObject);
            yield return null;
            foreach (var name in new[] { "MainMenu", "Hospital", "Home" })
                Assert.That(UnityEngine.Application.CanStreamedLevelBeLoaded(name), Is.True,
                    "BUG: falta escena real en Build Settings: " + name);
            keyboard = InputSystem.AddDevice<Keyboard>();
            yield return SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Single);
            driver = new PlayModeDriver();
            yield return driver.StartCase();
        }

        void CaptureLog(string condition, string trace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                errors.Add(condition + "\n" + trace);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            var active = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("Physical interaction cleanup"));
            if (active.IsValid() && active.isLoaded) yield return SceneManager.UnloadSceneAsync(active);
            foreach (var root in Object.FindObjectsByType<GameBootstrapper>()) Object.Destroy(root.gameObject);
            yield return null;
            AudioListener.volume = listenerVolume;
            UnityEngine.Application.logMessageReceived -= CaptureLog;
            Assert.That(errors, Is.Empty, "BUG: errores de consola inesperados:\n" + string.Join("\n", errors));
            LogAssert.NoUnexpectedReceived();
        }

        ActionInteractable Target(string actionId)
        {
            var matches = PlayModeDriver.InScene<ActionInteractable>()
                .Where(item => item.Prompt == driver.TargetLabel(actionId)).ToArray();
            Assert.That(matches.Length, Is.EqualTo(1), "BUG: anclaje ausente/duplicado para " + actionId);
            return matches[0];
        }

        IEnumerator Aim(ActionInteractable target, Collider collider, Vector3? position, bool revealed)
        {
            var player = driver.Presenter<PlayerController>();
            if (position.HasValue) player.Teleport(position.Value, Quaternion.identity);
            player.OrientView(collider.bounds.center - player.ViewCamera.transform.position);
            Physics.SyncTransforms();
            yield return null;
            yield return null;
            var interactor = driver.Presenter<Interactor>();
            if (revealed)
            {
                var cam = player.ViewCamera.transform;
                var probe = Physics.Raycast(cam.position, cam.forward, out var probeHit, 2.5f, ~0,
                    QueryTriggerInteraction.Ignore) ? probeHit.collider.name + "@" + probeHit.distance.ToString("0.00") : "nada";
                Assert.That(interactor.CurrentTarget, Is.SameAs(target),
                    "BUG: raycast real no detecta " + target.name + "/" + collider.name + " (ojo " + cam.position +
                    ", golpea " + probe + ", ubicación " + driver.State.CurrentLocationId + ", revelado " +
                    (target as IRevealable)?.IsRevealed + ", puedeInteractuar " + target.CanInteract + ", bloqueado " +
                    driver.Services.Modals.MovementBlocked + ", activo " + target.isActiveAndEnabled + ")");
                Assert.That(PlayModeDriver.Texts(driver.Presenter<HudPresenter>()), Does.Contain(target.Prompt),
                    "BUG: HUD no muestra " + target.Prompt);
            }
            else
            {
                // Otro objeto físico puede quedar en la línea de visión; lo que no puede aparecer es la acción desconocida.
                Assert.That(interactor.CurrentTarget, Is.Not.SameAs(target),
                    "BUG: raycast revela interacción desconocida " + target.Prompt);
                Assert.That(PlayModeDriver.Texts(driver.Presenter<HudPresenter>()), Does.Not.Contain(target.Prompt),
                    "BUG: HUD revela interacción desconocida " + target.Prompt);
            }
        }

        IEnumerator AimAction(string id, bool revealed = true)
        {
            var target = Target(id);
            var box = target.GetComponent<BoxCollider>();
            Assert.That(box, Is.Not.Null, "BUG: anclaje sin collider " + id);
            if (driver.State.CurrentLocationId == "home")
            {
                yield return driver.WalkHomeAction(id);
                yield return Aim(target, box, null, revealed);
                yield break;
            }
            Vector3 position;
            switch (id)
            {
                case "INV01": position = new Vector3(9.65f, 0.05f, 3.4f); break;
                case "INV02": position = new Vector3(15.2f, 0.05f, 3.1f); break;
                case "INV03": position = new Vector3(7.02f, 0.05f, -1.5f); break;
                case "INV05_MEET": position = new Vector3(9.3f, 0.05f, 3.0f); break;
                default: position = new Vector3(7.72f, 0.05f, 2.9f); break;
            }
            yield return Aim(target, box, position, revealed);
        }

        IEnumerator PressInteraction()
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;
        }

        IEnumerator DoPhysical(string id)
        {
            var action = driver.Definition.actions.Single(item => item.id == id);
            var minute = driver.State.ElapsedMinutes;
            yield return AimAction(id);
            yield return PressInteraction();
            yield return driver.WaitForModal<ActionMenuPresenter>();
            yield return driver.PressButton(action.title, driver.Presenter<ActionMenuPresenter>());
            yield return driver.Wait(() => driver.State.ElapsedMinutes == minute + action.costMinutes,
                "ejecutar físicamente " + id);
            if (!string.IsNullOrEmpty(action.dialogueId)) yield return driver.WaitForModal<DialoguePresenter>();
            Assert.That(driver.State.CompletedActions.ContainsKey(id), Is.True,
                "BUG: interacción física no registra " + id);
        }

        IEnumerator TalkPhysical(string id, params string[] choices)
        {
            yield return DoPhysical(id);
            foreach (var choice in choices)
            {
                yield return driver.PrepareTopic(id, choice);
                yield return driver.ChooseDialogue(choice);
            }
            if (!string.IsNullOrEmpty(driver.State.ActiveDialogueId))
                yield return driver.EndDialogue();
            Assert.That(driver.State.ActiveDialogueId, Is.Null.Or.Empty, "BUG: no termina diálogo físico " + id);
            yield return driver.DrainEvents();
        }

        IEnumerator CheckDossier(params string[] actions)
        {
            var dossier = driver.Presenter<DossierPresenter>();
            dossier.Open();
            yield return driver.WaitForModal<DossierPresenter>();
            yield return driver.PressButton("Acciones desbloqueadas", dossier);
            foreach (var id in actions)
            {
                var title = driver.Definition.actions.Single(item => item.id == id).title;
                Assert.That(PlayModeDriver.Texts(dossier).Any(text => text.StartsWith(title)), Is.True,
                    "BUG: expediente oculta acción desbloqueada remota " + id);
            }
            yield return driver.PressButton("Cerrar expediente", dossier, true);
        }

        [UnityTest]
        public IEnumerator KnowledgeControlsRaycastAndDossierWithoutPointingAtUnlocks()
        {
            yield return AimAction("INV04");
            yield return PressInteraction();
            Assert.That(driver.Presenter<ActionMenuPresenter>().IsOpen, Is.False,
                "BUG: teléfono ofrece llamadas al inicio, sin hechos de contacto");
            Assert.That(PlayModeDriver.Texts(driver.Presenter<NotificationPresenter>()),
                Does.Contain("Aún no tienes a quién llamar. Revisa la carpeta médica y habla con Elena."),
                "BUG: teléfono físico inicial sin mensaje claro");
            yield return DoPhysical("INV01");
            Assert.That(driver.State.ElapsedMinutes, Is.EqualTo(10), "BUG: preparación no queda a las 08:10");
            yield return CheckDossier("INV02", "INV03");
            yield return AimAction("INV05_MEET", false);
            yield return PressInteraction();
            Assert.That(driver.Presenter<ActionMenuPresenter>().IsOpen, Is.False,
                "BUG: reunión desconocida abre menú a las 08:10");
            yield return AimAction("INV02");
            yield return TalkPhysical("INV03", "D_ELENA_Q001", "D_ELENA_Q004");
            Assert.That(driver.State.Facts.ContainsKey("F_HOME"), Is.True, "BUG: Elena no desbloquea F_HOME");
            yield return CheckDossier("INV04", "INV05", "INV06", "INV07");
            yield return TalkPhysical("INV05", "D_DAUGHTER_CALL_Q001");
            yield return AimAction("INV05_MEET");
            var minute = driver.State.ElapsedMinutes;
            yield return PressInteraction();
            Assert.That(driver.Presenter<ActionMenuPresenter>().IsOpen, Is.False,
                "BUG: reunión conocida abre menú antes de hora");
            Assert.That(PlayModeDriver.Texts(driver.Presenter<NotificationPresenter>()),
                Does.Contain("Todavía no es posible: " + Target("INV05_MEET").Prompt + ". Más tarde."),
                "BUG: reunión conocida no explica espera");
            Assert.That(driver.State.ElapsedMinutes, Is.EqualTo(minute), "BUG: espera prematura consume tiempo");
        }

        [UnityTest]
        public IEnumerator CorridorExitAndPhysicalHomeReturn()
        {
            yield return VisitAndReturn(true);
        }

        [UnityTest]
        public IEnumerator OfficeExitAndPhysicalHomeReturn()
        {
            yield return VisitAndReturn(false);
        }

        IEnumerator AimExit(bool corridor, bool revealed)
        {
            var exit = Target("INV09");
            Collider box = exit.GetComponent<BoxCollider>();
            if (corridor)
            {
                var alternate = exit.transform.Find("Anchor_Alt");
                Assert.That(alternate, Is.Not.Null, "BUG: regenerar hospital; falta Anchor_Alt en salida");
                box = alternate.GetComponent<BoxCollider>();
                Assert.That(alternate.GetComponents<MonoBehaviour>().OfType<IInteractable>(), Is.Empty,
                    "BUG: salida alternativa duplica IInteractable");
            }
            Assert.That(box, Is.Not.Null, "BUG: salida sin collider físico");
            var position = corridor ? new Vector3(2f, 0.05f, 1f) : new Vector3(11f, 0.05f, 4.3f);
            yield return Aim(exit, box, position, revealed);
        }

        IEnumerator VisitAndReturn(bool corridor)
        {
            yield return AimExit(corridor, false);
            // Desde la oficina la mesa con documentos puede quedar en la línea de visión: solo se pulsa si no hay objetivo.
            if (driver.Presenter<Interactor>().CurrentTarget == null)
            {
                yield return PressInteraction();
                Assert.That(driver.Presenter<ActionMenuPresenter>().IsOpen, Is.False,
                    "BUG: salida desconocida permite interacción");
            }
            yield return TalkPhysical("INV03", "D_ELENA_Q001", "D_ELENA_Q004");
            yield return TalkPhysical("INV04", "D_JOAQUIN_Q001", "D_JOAQUIN_Q012");
            Assert.That(driver.State.Flags["visit_permission"], Is.EqualTo("yes"), "BUG: falta permiso de visita");
            // v3: los avisos de progreso salen al cerrar la conversación, escalonados (~1,4 s entre ellos).
            var waited = 0f;
            while (System.Array.IndexOf(PlayModeDriver.Texts(driver.Presenter<NotificationPresenter>()), VisitNotice) < 0 &&
                waited < 12f)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }

            Assert.That(PlayModeDriver.Texts(driver.Presenter<NotificationPresenter>()), Does.Contain(VisitNotice),
                "BUG: autorización no muestra aviso de salida");
            Assert.That(driver.Root.Flow.Presentation.HomeVisitNoticeShown, Is.True,
                "BUG: aviso no queda registrado por partida");
            var session = driver.Services.Session;
            var facts = driver.State.Facts.Keys.ToArray();
            var minute = driver.State.ElapsedMinutes;
            if (corridor) yield return driver.WalkTo("medical_station");
            yield return AimExit(corridor, true);
            if (corridor)
                Assert.That(driver.State.CurrentLocationId, Is.EqualTo("medical_station"),
                    "BUG: preparación no prueba anclaje desde ubicación vecina");
            yield return PressInteraction();
            yield return driver.WaitForModal<ActionMenuPresenter>();
            var visit = driver.Definition.actions.Single(item => item.id == "INV09");
            yield return driver.PressButton(visit.title, driver.Presenter<ActionMenuPresenter>());
            yield return driver.WaitForScene("Home");
            driver.AssertSpawn("home");
            Assert.That(driver.Services.Session, Is.SameAs(session), "BUG: viaje físico reinicia sesión");
            Assert.That(driver.State.ElapsedMinutes, Is.EqualTo(minute + 30), "BUG: coste de ida física");
            foreach (var fact in facts)
                Assert.That(driver.State.Facts.ContainsKey(fact), Is.True, "BUG: viaje pierde hecho " + fact);
            yield return AimAction("MOVE_RETURN");
            Assert.That(Target("MOVE_RETURN").name, Does.Contain("Door_MOVE_RETURN"),
                "BUG: regreso no usa anclaje Door_MOVE_RETURN");
            var returnMinute = driver.State.ElapsedMinutes;
            yield return PressInteraction();
            yield return driver.WaitForModal<ActionMenuPresenter>();
            yield return driver.PressButton("Regresar al hospital", driver.Presenter<ActionMenuPresenter>());
            yield return driver.WaitForScene("Hospital");
            driver.AssertSpawn("hospital_office");
            Assert.That(driver.Services.Session, Is.SameAs(session), "BUG: regreso físico reinicia sesión");
            Assert.That(driver.State.ElapsedMinutes, Is.EqualTo(returnMinute + 30), "BUG: coste de regreso físico");
            Assert.That(PlayModeDriver.Texts(driver.Presenter<NotificationPresenter>()), Does.Not.Contain(VisitNotice),
                "BUG: aviso de visita se repite al regresar");
            driver.Root.Flow.RestartCase();
            yield return driver.WaitForScene("Hospital");
            yield return driver.InitialContext();
            Assert.That(driver.Root.Flow.Presentation.HomeVisitNoticeShown, Is.False,
                "BUG: reinicio conserva aviso de la partida anterior");
            yield return AimExit(corridor, false);
        }
    }
}
