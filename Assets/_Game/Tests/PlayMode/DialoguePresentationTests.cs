using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using TrabajoSocial.Application;
using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Ui;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace TrabajoSocial.Tests.PlayMode
{
    public sealed class DialoguePresentationTests
    {
        readonly List<string> errors = new List<string>();
        PlayModeDriver driver;
        Keyboard keyboard;
        float listenerVolume;

        DialoguePresenter Presenter => driver.Presenter<DialoguePresenter>();
        DialogueViewModel View => driver.Services.Dialogue.GetView(driver.State, driver.Definition);

        TextMeshProUGUI Line
        {
            get
            {
                var field = typeof(DialoguePresenter).GetField("line", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.That(field, Is.Not.Null, "BUG: no se encuentra el TMP de la intervención");
                var line = field.GetValue(Presenter) as TextMeshProUGUI;
                Assert.That(line, Is.Not.Null, "BUG: intervención sin TMP");
                line.ForceMeshUpdate();
                return line;
            }
        }

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            errors.Clear();
            listenerVolume = AudioListener.volume;
            UnityEngine.Application.logMessageReceived += CaptureLog;
            foreach (var root in Object.FindObjectsByType<GameBootstrapper>())
            {
                Object.Destroy(root.gameObject);
            }
            yield return null;
            foreach (var name in new[] { "MainMenu", "Hospital" })
            {
                Assert.That(UnityEngine.Application.CanStreamedLevelBeLoaded(name), Is.True,
                    "BUG: falta escena real en Build Settings: " + name);
            }
            keyboard = InputSystem.AddDevice<Keyboard>();
            yield return SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Single);
            driver = new PlayModeDriver();
            yield return driver.StartCase();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (keyboard != null && keyboard.added)
            {
                InputSystem.RemoveDevice(keyboard);
            }
            var active = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("Dialogue presentation cleanup"));
            if (active.IsValid() && active.isLoaded)
            {
                yield return SceneManager.UnloadSceneAsync(active);
            }
            foreach (var root in Object.FindObjectsByType<GameBootstrapper>())
            {
                Object.Destroy(root.gameObject);
            }
            yield return null;
            AudioListener.volume = listenerVolume;
            UnityEngine.Application.logMessageReceived -= CaptureLog;
            Assert.That(errors, Is.Empty, "BUG: errores de consola inesperados:\n" + string.Join("\n", errors));
            LogAssert.NoUnexpectedReceived();
        }

        void CaptureLog(string condition, string trace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            {
                errors.Add(condition + "\n" + trace);
            }
        }

        IEnumerator SetKeys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            yield return null;
            yield return null;
        }

        IEnumerator Press(Key key)
        {
            yield return SetKeys(key);
            yield return SetKeys();
        }

        void AssertNode(string id)
        {
            Assert.That(Presenter.IsOpen, Is.True, "BUG: conversación cerrada en " + id);
            Assert.That(driver.State.ActiveNodeId, Is.EqualTo(id), "BUG: nodo activo inesperado");
            Assert.That(View.NodeId, Is.EqualTo(id), "BUG: ViewModel no refleja el nodo activo");
            Assert.That(PlayModeDriver.Texts(Presenter), Does.Contain(View.Text),
                "BUG: no se presenta la intervención de " + id);
        }

        void AssertWriting(string id)
        {
            AssertNode(id);
            var line = Line;
            Assert.That(line.gameObject.activeInHierarchy, Is.True, "BUG: intervención oculta");
            Assert.That(line.text, Is.EqualTo(View.Text), "BUG: TMP no corresponde al nodo");
            Assert.That(line.textInfo.characterCount, Is.GreaterThan(0), "BUG: TMP sin caracteres");
            Assert.That(line.maxVisibleCharacters, Is.GreaterThanOrEqualTo(0));
            Assert.That(line.maxVisibleCharacters, Is.LessThan(line.textInfo.characterCount),
                "BUG: la intervención ya aparece completa en " + id);
            Assert.That(PlayModeDriver.Buttons(Presenter), Is.Empty,
                "BUG: hay botones visibles e interactivos durante la escritura");
            foreach (var option in View.Options)
            {
                var buttons = Presenter.GetComponentsInChildren<Button>(true).Where(button =>
                    button.GetComponentsInChildren<TextMeshProUGUI>(true).Any(text => text.text == option.Text))
                    .ToArray();
                Assert.That(buttons.Length, Is.EqualTo(1), "BUG: falta o se duplica opción " + option.ChoiceId);
                Assert.That(buttons[0].gameObject.activeInHierarchy, Is.False,
                    "BUG: opción visible antes de completar " + option.ChoiceId);
            }
        }

        IEnumerator WaitForResponses()
        {
            var node = driver.State.ActiveNodeId;
            yield return driver.Wait(() =>
            {
                var line = Line;
                if (line.maxVisibleCharacters < line.textInfo.characterCount)
                {
                    Assert.That(PlayModeDriver.Buttons(Presenter), Is.Empty,
                        "BUG: aparecen respuestas antes de completar el texto");
                    return false;
                }
                return View.AutoClose ? driver.HasButton("Continuar", Presenter) :
                    View.Options.Count > 0 &&
                    View.Options.All(option => driver.HasButton(option.Text, Presenter));
            }, "completar texto y mostrar respuestas de " + node, 20f);
            AssertNode(node);
        }

        IEnumerator Choose(Key key, string choiceId, string nextNode)
        {
            yield return WaitForResponses();
            var index = (int)key - (int)Key.Digit1;
            Assert.That(View.Options[index].ChoiceId, Is.EqualTo(choiceId), "BUG: cambió el orden de respuestas");
            yield return Press(key);
            AssertNode(nextNode);
            Assert.That(driver.State.History.Any(entry => entry.ChoiceId == choiceId), Is.True,
                "BUG: el teclado no registró " + choiceId);
        }

        IEnumerator CloseBye(int expectedMinutes)
        {
            AssertNode("BYE");
            Assert.That(driver.Definition.dialogues.Single(dialogue => dialogue.id == "D_DOCTOR")
                .nodes.Single(node => node.id == "BYE").auto, Is.EqualTo("FIN"));
            Assert.That(View.AutoClose, Is.True, "BUG: BYE no es auto FIN");
            Assert.That(View.Options, Is.Empty, "BUG: BYE ofrece respuestas");
            yield return WaitForResponses();
            Assert.That(PlayModeDriver.Texts(Presenter), Does.Contain("Continuar"));
            Assert.That(driver.State.ActiveDialogueId, Is.EqualTo("D_DOCTOR"),
                "BUG: FIN se cierra sin una pulsación fresca");
            yield return Press(Key.Space);
            yield return driver.Wait(() => driver.State.ActiveDialogueId == null, "cerrar FIN con Espacio");
            Assert.That(Presenter.IsOpen, Is.False, "BUG: queda abierto el panel de diálogo");
            Assert.That(driver.State.ElapsedMinutes, Is.EqualTo(expectedMinutes),
                "BUG: leer, responder o cerrar sumó minutos adicionales");
        }

        [UnityTest]
        public IEnumerator DoctorConversationPresentsTypewriterOptionsAndClosesWithKeyboard()
        {
            yield return driver.Do("INV02");
            AssertWriting("MED_001");
            Assert.That(Line.text, Is.EqualTo("Buenos días, ¿en qué le puedo ayudar?"));
            yield return WaitForResponses();
            yield return Choose(Key.Digit1, "MED_001_R01", "MED_002");
            AssertWriting("MED_002");

            var historyCount = driver.State.History.Count;
            yield return Press(Key.Digit1);
            AssertWriting("MED_002");
            Assert.That(driver.State.History.Count, Is.EqualTo(historyCount),
                "BUG: 1 selecciona una respuesta mientras se escribe");
            yield return SetKeys(Key.Space);
            yield return WaitForResponses();
            AssertNode("MED_002");
            Assert.That(driver.State.History.Count, Is.EqualTo(historyCount),
                "BUG: Espacio completa y también elige una respuesta");
            yield return SetKeys(Key.Space, Key.Digit1);
            AssertNode("MED_002");
            Assert.That(driver.State.History.Count, Is.EqualTo(historyCount),
                "BUG: mantener Espacio permite encadenar respuestas");
            yield return SetKeys();
            yield return Choose(Key.Digit1, "MED_002_R01", "MED_003");
            AssertWriting("MED_003");
            yield return Press(Key.Space);
            AssertNode("MED_003");
            yield return Choose(Key.Digit3, "MED_003_R03", "BYE");
            yield return CloseBye(20);

            // La prueba de 1 visita MED_003; una sesión nueva cubre la despedida directa de MED_002.
            driver.Root.Flow.RestartCase();
            yield return driver.WaitForScene("Hospital");
            yield return driver.InitialContext();
            yield return SetKeys(Key.Space);
            yield return driver.Do("INV02");
            AssertWriting("MED_001");
            yield return SetKeys(Key.Space);
            AssertWriting("MED_001");
            Assert.That(keyboard.spaceKey.isPressed, Is.True);
            yield return SetKeys();
            AssertWriting("MED_001");
            yield return Press(Key.Space);
            yield return Choose(Key.Digit1, "MED_001_R01", "MED_002");
            AssertWriting("MED_002");
            yield return Press(Key.Space);
            AssertNode("MED_002");
            yield return Choose(Key.Digit3, "MED_002_R03", "BYE");
            yield return CloseBye(20);

            yield return driver.Do("INV02");
            AssertNode("MED_009");
            Assert.That(View.IsReentry, Is.True, "BUG: no se reconoce la reentrada del médico");
            Assert.That(View.Options.Any(option => option.Text == "Nada más, doctor. Gracias."), Is.True,
                "BUG: falta la despedida de reentrada");
            yield return WaitForResponses();
            Assert.That(driver.HasButton("Nada más, doctor. Gracias.", Presenter), Is.True,
                "BUG: no se presenta la despedida de reentrada");
        }
    }
}
