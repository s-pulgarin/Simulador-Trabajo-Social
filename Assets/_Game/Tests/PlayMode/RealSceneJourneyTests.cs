using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Interaction;
using TrabajoSocial.Presentation.Scenes;
using TrabajoSocial.Presentation.Ui;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace TrabajoSocial.Tests.PlayMode
{
    public sealed class RealSceneJourneyTests
    {
        readonly List<string> errors = new List<string>();
        PlayModeDriver driver;
        float originalVolume;
        float originalTextScale;
        float originalListenerVolume;
        bool hadVolume;
        bool hadTextScale;
        Scene cleanupScene;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            errors.Clear();
            UnityEngine.Application.logMessageReceived += CaptureLog;
            hadVolume = PlayerPrefs.HasKey("TrabajoSocial.Volume");
            hadTextScale = PlayerPrefs.HasKey("TrabajoSocial.TextScale");
            originalVolume = PlayerPrefs.GetFloat("TrabajoSocial.Volume", 1f);
            originalTextScale = PlayerPrefs.GetFloat("TrabajoSocial.TextScale", 1f);
            originalListenerVolume = AudioListener.volume;
            foreach (var root in Object.FindObjectsByType<GameBootstrapper>())
                Object.Destroy(root.gameObject);
            yield return null;
            foreach (var name in new[] { "MainMenu", "Hospital", "Home" })
                Assert.That(UnityEngine.Application.CanStreamedLevelBeLoaded(name), Is.True,
                    "BUG: falta escena real en Build Settings: " + name);
            yield return SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Single);
            driver = new PlayModeDriver();
            yield return driver.WaitForModal<MainMenuPresenter>();
        }

        void CaptureLog(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                errors.Add(type + ": " + condition + "\n" + stackTrace);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            var active = SceneManager.GetActiveScene();
            cleanupScene = SceneManager.CreateScene("PlayMode test cleanup");
            SceneManager.SetActiveScene(cleanupScene);
            if (active.IsValid() && active.isLoaded) yield return SceneManager.UnloadSceneAsync(active);
            foreach (var root in Object.FindObjectsByType<GameBootstrapper>())
                Object.Destroy(root.gameObject);
            yield return null;
            RestoreSetting("TrabajoSocial.Volume", hadVolume, originalVolume);
            RestoreSetting("TrabajoSocial.TextScale", hadTextScale, originalTextScale);
            AudioListener.volume = originalListenerVolume;
            PlayerPrefs.Save();
            UnityEngine.Application.logMessageReceived -= CaptureLog;
            Assert.That(errors, Is.Empty, "BUG: errores de consola inesperados:\n" + string.Join("\n", errors));
            LogAssert.NoUnexpectedReceived();
        }

        static void RestoreSetting(string key, bool existed, float value)
        {
            if (existed) PlayerPrefs.SetFloat(key, value);
            else PlayerPrefs.DeleteKey(key);
        }

        [UnityTest]
        public IEnumerator MenuDocumentsPhoneAndDynamicUnlocks()
        {
            yield return driver.StartCase();
            driver.Interact("Interconsulta");
            yield return driver.WaitForModal<InterconsultaPresenter>();
            yield return driver.PressButton("Comenzar intervención", driver.Presenter<InterconsultaPresenter>(), true);
            driver.Interact("Teléfono");
            yield return null;
            Assert.That(driver.Presenter<ActionMenuPresenter>().IsOpen, Is.False,
                "BUG: teléfono inicial ofrece acciones sin F_HOME");
            Assert.That(PlayModeDriver.Texts(driver.Presenter<NotificationPresenter>()),
                Does.Contain("Aún no tienes a quién llamar. Revisa la carpeta médica y habla con Elena."),
                "BUG: teléfono vacío sin mensaje claro");
            yield return driver.Do("INV01");
            Assert.That(driver.State.ElapsedMinutes, Is.EqualTo(10), "BUG: carpeta médica no cobra 10 minutos");
            Assert.That(driver.State.CompletedActions.ContainsKey("INV01"), Is.True, "BUG: INV01 no registrado");
            driver.Interact("Expediente social");
            yield return driver.WaitForModal<DossierPresenter>();
            yield return driver.PressButton("Cerrar expediente", driver.Presenter<DossierPresenter>(), true);
            yield return InterviewElena();
            Assert.That(driver.State.Facts.ContainsKey("F_HOME"), Is.True, "BUG: Elena no desbloquea F_HOME");
            yield return driver.OpenActions("INV04");
            foreach (var id in new[] { "INV04", "INV05", "INV06", "INV07" })
                Assert.That(driver.HasButton(Title(id), driver.Presenter<ActionMenuPresenter>()), Is.True,
                    "BUG: teléfono sin llamada desbloqueada " + id);
            yield return driver.PressButton("Cerrar", driver.Presenter<ActionMenuPresenter>(), true);
            driver.Interact("Expediente social");
            yield return driver.PressButton("Acciones desbloqueadas", driver.Presenter<DossierPresenter>());
            foreach (var id in new[] { "INV04", "INV05", "INV06", "INV07" })
                Assert.That(PlayModeDriver.Texts(driver.Presenter<DossierPresenter>())
                    .Any(text => text.StartsWith(Title(id))), Is.True, "BUG: expediente no lista " + id);
            yield return driver.PressButton("Cerrar expediente", driver.Presenter<DossierPresenter>(), true);
            var before = driver.State.ElapsedMinutes;
            var reopenedBefore = driver.ReopenedMinutes;
            yield return ConsultJoaquin();
            // v3 may require another paid call before Joaquín grants permission to visit.
            Assert.That(driver.State.ElapsedMinutes - before,
                Is.EqualTo(15 + driver.ReopenedMinutes - reopenedBefore), "BUG: coste llamada INV04");
            yield return driver.OpenActions("INV09");
            Assert.That(driver.HasButton(Title("INV09"), driver.Presenter<ActionMenuPresenter>()), Is.True,
                "BUG: permiso de visita no actualiza menú de puerta");
            yield return driver.PressButton("Cerrar", driver.Presenter<ActionMenuPresenter>(), true);
            driver.Interact("Informe final");
            yield return driver.WaitForModal<ReportPresenter>();
            yield return driver.PressButton("Volver", driver.Presenter<ReportPresenter>(), true);
        }

        [UnityTest]
        public IEnumerator HomeVisitPreservesSessionAndReturnsToOffice()
        {
            yield return driver.StartCase();
            yield return InterviewElena();
            yield return ConsultJoaquin();
            Assert.That(driver.State.Flags["visit_permission"], Is.EqualTo("yes"), "BUG: permiso de visita");
            var session = driver.Services.Session;
            var facts = driver.State.Facts.Keys.ToArray();
            var before = driver.State.ElapsedMinutes;
            yield return driver.Do("INV09");
            yield return driver.WaitForScene("Home");
            driver.AssertSpawn("home");
            Assert.That(driver.Services.Session, Is.SameAs(session), "BUG: viaje reinicia sesión");
            Assert.That(driver.State.ElapsedMinutes, Is.EqualTo(before + 30), "BUG: coste ida");
            foreach (var id in facts)
                Assert.That(driver.State.Facts.ContainsKey(id), Is.True, "BUG: viaje pierde hecho " + id);
            yield return driver.TalkAvailable("INV09_TALK", "D_JOAQUIN_HOME_Q001", "D_JOAQUIN_HOME_Q003",
                "D_JOAQUIN_HOME_Q004", "D_JOAQUIN_HOME_Q005", "D_JOAQUIN_HOME_Q006",
                "D_JOAQUIN_HOME_Q007", "D_JOAQUIN_HOME_Q008", "D_JOAQUIN_HOME_Q009");
            var objects = new HashSet<GameObject>();
            foreach (var id in new[] { "OBS_FRIDGE", "OBS_KITCHEN", "OBS_CANE", "OBS_BATH", "OBS_BED" })
            {
                var target = PlayModeDriver.InScene<ActionInteractable>()
                    .Single(item => item.Prompt == driver.TargetLabel(id));
                Assert.That(objects.Add(target.gameObject), Is.True,
                    "BUG: observaciones comparten objeto " + id);
                yield return driver.Do(id);
                Assert.That(driver.State.CompletedActions.ContainsKey(id), Is.True, "BUG: observación " + id);
            }
            yield return driver.Talk("INV08_HOME");
            var returnMinute = driver.State.ElapsedMinutes;
            yield return driver.Do("MOVE_RETURN");
            yield return driver.WaitForScene("Hospital");
            driver.AssertSpawn("hospital_office");
            Assert.That(driver.Services.Session, Is.SameAs(session), "BUG: regreso reinicia sesión");
            Assert.That(driver.State.ElapsedMinutes, Is.EqualTo(returnMinute + 30), "BUG: coste regreso");
            for (var frame = 0; frame < 10; frame++) yield return null;
            Assert.That(driver.Presenter<InterconsultaPresenter>().IsOpen, Is.False,
                "BUG: interconsulta se repite al regresar de Home");
        }

        [UnityTest]
        public IEnumerator DaughterMeetingTaxiDossierResultsAndRestart()
        {
            yield return driver.StartCase();
            yield return InterviewElena();
            yield return ConsultJoaquin();
            yield return driver.Talk("INV05", "D_DAUGHTER_CALL_Q001");
            Assert.That(driver.State.Flags["daughter_meeting"], Is.EqualTo("yes"), "BUG: acuerdo de reunión");
            Assert.That(driver.State.ElapsedMinutes, Is.LessThan(240), "BUG: preparación supera mediodía");
            driver.Interact(driver.TargetLabel("INV05_MEET"));
            yield return null;
            Assert.That(driver.Presenter<ActionMenuPresenter>().IsOpen, Is.False,
                "BUG: reunión disponible antes de las 12:00");
            Assert.That(PlayModeDriver.Texts(driver.Presenter<NotificationPresenter>()),
                Does.Contain("Todavía no es posible: " + driver.TargetLabel("INV05_MEET") + ". Más tarde."),
                "BUG: reunión prematura sin mensaje");
            var beforeWait = driver.State.ElapsedMinutes;
            yield return driver.Do("WAIT");
            yield return driver.Do("WAIT");
            Assert.That(driver.State.ElapsedMinutes, Is.EqualTo(beforeWait + 60),
                "BUG: escritorio no permite WAIT dos veces a 30 min");
            while (driver.State.ElapsedMinutes < 120)
            {
                yield return driver.Talk("INV02");
                Assert.That(driver.TaxiMessages, Is.EqualTo(driver.State.ElapsedMinutes >= 120 ? 1 : 0),
                    "BUG: mensaje taxi fuera del umbral de las 10:00");
            }
            // v3: las entrevistas completas consumen mas tiempo; basta con haber cruzado el minuto 120 del taxi.
            Assert.That(driver.State.ElapsedMinutes, Is.GreaterThanOrEqualTo(120), "BUG: ruta no cruza minuto 120 del taxi");
            Assert.That(driver.TaxiMessages, Is.EqualTo(1), "BUG: mensaje taxi ausente al cruzar el minuto 120");
            Assert.That(driver.State.FiredEvents.Count(id => id == "EV_TAXI_MEET"), Is.EqualTo(1),
                "BUG: evento taxi duplicado");
            yield return driver.Talk("INV05_TAXI", "D_TAXI_REPLY_Q002");
            Assert.That(driver.State.Flags["taxi_replied"], Is.EqualTo("yes"),
                "BUG: respuesta telefonica al taxi no aplicada");
            while (driver.State.ElapsedMinutes % 20 != 0) yield return driver.Talk("INV05");
            while (driver.State.ElapsedMinutes < 240) yield return driver.Talk("INV02");
            yield return driver.Talk("INV05_MEET");
            Assert.That(driver.State.CompletedActions.ContainsKey("INV05_MEET"), Is.True,
                "BUG: no se ejecuta reunión desde mediodía");
            Assert.That(driver.TaxiMessages, Is.EqualTo(1), "BUG: mensaje taxi mostrado más de una vez");
            yield return driver.Talk("INT03", "D_NEIGHBOR_SUPPORT_Q001");
            while (driver.State.ElapsedMinutes < 300) yield return driver.Talk("INV02");
            Assert.That(driver.DischargeMessages, Is.EqualTo(1), "BUG: aviso de alta ausente/duplicado");
            yield return driver.Do("WAIT");
            Assert.That(driver.DischargeMessages, Is.EqualTo(1), "BUG: aviso de alta se muestra otra vez");
            yield return EditDossier();
            driver.Interact("Informe final");
            yield return driver.WaitForModal<ReportPresenter>();
            var report = driver.Presenter<ReportPresenter>();
            foreach (var id in new[] { "REC_REVIEW", "REC_HOME", "REC_REVIEW" })
            {
                var recommendation = driver.Definition.recommendations.FirstOrDefault(item => item.id == id);
                Assert.That(recommendation, Is.Not.Null, "BUG: falta recomendación real " + id);
                yield return driver.PressButton(recommendation.label, report);
                Assert.That(driver.State.ReportDraft.RecommendationId, Is.EqualTo(id),
                    "BUG: recomendación no actualiza informe " + id);
            }
            yield return SubmitReport();
            var oldSession = driver.Services.Session;
            yield return driver.PressButton("Repetir caso", driver.Presenter<ResultsPresenter>(), true);
            yield return driver.WaitForScene("Hospital");
            Assert.That(driver.Services.Session, Is.Not.SameAs(oldSession), "BUG: repetir conserva sesión");
            yield return driver.InitialContext();
            yield return driver.Do("INV01");
            Assert.That(driver.State.ElapsedMinutes, Is.EqualTo(10), "BUG: no se puede jugar tras repetir");
            driver.Interact("Informe final");
            yield return driver.WaitForModal<ReportPresenter>();
            yield return SubmitReport();
            yield return driver.PressButton("Volver al menú", driver.Presenter<ResultsPresenter>(), true);
            yield return driver.WaitForScene("MainMenu");
            yield return driver.PressButton("Iniciar caso", driver.Presenter<MainMenuPresenter>(), true);
            yield return driver.WaitForScene("Hospital");
            yield return driver.InitialContext();
            yield return driver.Do("INV01");
        }

        [UnityTest]
        public IEnumerator PauseSettingsClosingAndConfirmedReturnToMenu()
        {
            yield return driver.StartCase();
            var pause = driver.Presenter<PausePresenter>();
            pause.Open();
            yield return driver.WaitForModal<PausePresenter>();
            Assert.That(driver.HasButton("Cerrar caso", pause), Is.False, "BUG: cerrar caso visible en Active");
            var minute = driver.State.ElapsedMinutes;
            yield return driver.PressButton("Configuración", pause, true);
            yield return driver.WaitForModal<SettingsPresenter>();
            var settings = driver.Presenter<SettingsPresenter>();
            var sliders = settings.GetComponentsInChildren<Slider>();
            Assert.That(sliders.Length, Is.EqualTo(2), "BUG: faltan ajustes de volumen/texto");
            sliders.Single(item => item.maxValue == 1f).value = 0.35f;
            sliders.Single(item => item.maxValue > 1f).value = 1.2f;
            yield return null;
            Assert.That(driver.Root.Settings.Volume, Is.EqualTo(0.35f).Within(0.001f), "BUG: volumen");
            Assert.That(AudioListener.volume, Is.EqualTo(0.35f).Within(0.001f), "BUG: audio no aplica volumen");
            Assert.That(driver.Root.Settings.TextScale, Is.EqualTo(1.2f).Within(0.001f), "BUG: tamaño de texto");
            yield return driver.PressButton("Volver", settings, true);
            yield return driver.WaitForModal<PausePresenter>();
            yield return driver.PressButton("Reanudar", pause, true);
            Assert.That(pause.IsOpen, Is.False, "BUG: pausa no cierra");
            Assert.That(driver.State.ElapsedMinutes, Is.EqualTo(minute), "BUG: pausa/ajustes consumen tiempo");
            while (driver.State.ElapsedMinutes < 480) yield return driver.Talk("INV02");
            Assert.That(driver.State.Status, Is.EqualTo(CaseStatus.Closing), "BUG: límite no abre Closing");
            yield return driver.WaitForModal<ReportPresenter>();
            yield return driver.PressButton("Volver", driver.Presenter<ReportPresenter>(), true);
            pause.Open();
            Assert.That(driver.HasButton("Cerrar caso", pause), Is.True, "BUG: cerrar caso ausente en Closing");
            yield return driver.PressButton("Cerrar caso", pause, true);
            yield return driver.WaitForModal<ReportPresenter>();
            yield return driver.PressButton("Volver", driver.Presenter<ReportPresenter>(), true);
            pause.Open();
            yield return driver.PressButton("Volver al menú", pause, true);
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Hospital"),
                "BUG: retorno sin esperar confirmación");
            yield return driver.PressButton("Volver", pause, true);
            Assert.That(pause.IsOpen, Is.True, "BUG: cancelar retorno cierra pausa");
            yield return driver.PressButton("Volver al menú", pause, true);
            yield return driver.PressButton("Confirmar", pause, true);
            yield return driver.WaitForScene("MainMenu");
        }

        IEnumerator InterviewElena()
        {
            yield return driver.Talk("INV03", "D_ELENA_Q001", "D_ELENA_Q004", "D_ELENA_Q005",
                "D_ELENA_Q006", "D_ELENA_Q007", "D_ELENA_Q022", "D_ELENA_Q_DISCLOSE_F",
                "D_ELENA_Q028", "D_ELENA_Q011");
        }

        IEnumerator ConsultJoaquin()
        {
            yield return driver.Talk("INV04", "D_JOAQUIN_Q001", "D_JOAQUIN_Q011", "D_JOAQUIN_Q006",
                "D_JOAQUIN_Q007", "D_JOAQUIN_Q008", "D_JOAQUIN_Q009", "D_JOAQUIN_Q010",
                "D_JOAQUIN_Q012");
        }

        IEnumerator EditDossier()
        {
            var dossier = driver.Presenter<DossierPresenter>();
            dossier.Open();
            yield return driver.WaitForModal<DossierPresenter>();
            yield return driver.PressButton("Hechos", dossier);
            var fact = driver.State.Facts["F_HOME"];
            yield return driver.PressButton(fact.Text, dossier);
            Assert.That(driver.State.ReportDraft.SelectedFactIds, Does.Contain("F_HOME"), "BUG: marcar hecho");
            yield return driver.PressButton("Riesgos", dossier);
            var risk = driver.Services.Dossier.GetView(driver.State, driver.Definition).Risks.First();
            yield return driver.PressButton("Riesgo: " + risk.Label, dossier);
            Assert.That(driver.State.ReportDraft.IdentifiedRiskIds, Does.Contain(risk.Id), "BUG: marcar riesgo");
            yield return driver.PressButton("Compromisos y recursos", dossier);
            var support = driver.Services.Dossier.GetView(driver.State, driver.Definition).Commitments
                .Single(item => item.Id == "C_N_FOOD");
            yield return driver.PressButton(support.Label, dossier);
            Assert.That(driver.State.ReportDraft.SelectedCommitmentIds, Does.Contain("C_N_FOOD"),
                "BUG: marcar compromiso");
            yield return driver.PressButton("Cerrar expediente", dossier, true);
        }

        IEnumerator SubmitReport()
        {
            var report = driver.Presenter<ReportPresenter>();
            yield return driver.PressButton("Presentar informe", report, true);
            Assert.That(driver.State.Status, Is.Not.EqualTo(CaseStatus.Finished),
                "BUG: informe presentado sin confirmación");
            Assert.That(PlayModeDriver.Texts(report),
                Does.Contain("Una vez presentado no podrás modificar el informe"), "BUG: falta confirmación");
            yield return driver.PressButton("Confirmar", report, true);
            yield return driver.WaitForModal<ResultsPresenter>();
            Assert.That(driver.State.Status, Is.EqualTo(CaseStatus.Finished), "BUG: no finaliza informe");
            var texts = PlayModeDriver.Texts(driver.Presenter<ResultsPresenter>());
            foreach (var dimension in new[] { "Seguridad", "Cuidados", "Autonomía", "Análisis", "Intervención" })
                Assert.That(texts.Count(text => text.StartsWith(dimension + ":")), Is.EqualTo(1),
                    "BUG: dimensión ausente/duplicada " + dimension);
            Assert.That(texts.Any(text => text.StartsWith("Desenlace: ")), Is.True, "BUG: falta desenlace");
            Assert.That(texts.Any(text => Regex.IsMatch(text, @"\d")), Is.False,
                "BUG: resultados muestran números");
        }

        string Title(string id) => driver.Definition.actions.Single(item => item.id == id).title;
    }
}
