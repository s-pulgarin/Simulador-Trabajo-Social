using System;
using System.Collections;
using TrabajoSocial.Application;
using TrabajoSocial.Presentation.Audio;
using TrabajoSocial.Presentation.Composition;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Scenes
{
    public sealed class SceneFlowController : MonoBehaviour, IAudioConsumer
    {
        GameServices services;
        IAudioService audioService = new NullAudioService();
        string hospitalScene = "Hospital";
        string homeScene = "Home";
        public void BindAudio(IAudioService value) => audioService = value ?? new NullAudioService();

        public void ConfigureAudioScenes(string hospital, string home)
        {
            hospitalScene = hospital;
            homeScene = home;
        }
        CanvasGroup curtain;
        IDisposable transitionLock;
        public bool IsTransitioning { get; private set; }
        public string TransitionError { get; private set; }

        public void Initialize(GameServices services, LocationRouteMap routes)
        {
            this.services = services;
            var overlay = new GameObject("Transition curtain", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasGroup), typeof(GraphicRaycaster));
            overlay.transform.SetParent(transform, false);
            var canvas = overlay.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            curtain = overlay.GetComponent<CanvasGroup>();
            curtain.alpha = 0f;
            curtain.blocksRaycasts = false;
            var panel = new GameObject("Black", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(overlay.transform, false);
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = Color.black;
        }

        public void Travel(LocationRoute route) => Begin(route.sceneName, route.spawnPointId);
        public void LoadScene(string sceneName) => Begin(sceneName, null);

        void Begin(string sceneName, string spawnId)
        {
            if (IsTransitioning) return;
            if (SceneManager.GetActiveScene().name != sceneName &&
                !UnityEngine.Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Fail("Scene unavailable in Build Settings: " + sceneName);
                return;
            }
            IsTransitioning = true;
            var currentScene = SceneManager.GetActiveScene().name;
            if ((currentScene == hospitalScene && sceneName == homeScene) ||
                (currentScene == homeScene && sceneName == hospitalScene))
                audioService.PlayEffect(AudioCueId.Transition);
            transitionLock = services.Modals.Acquire(true, false);
            StartCoroutine(Transition(sceneName, spawnId));
        }

        IEnumerator Transition(string sceneName, string spawnId)
        {
            TransitionError = null;
            curtain.blocksRaycasts = true;
            try
            {
                yield return Fade(1f);
                if (SceneManager.GetActiveScene().name != sceneName)
                {
                    AsyncOperation operation = null;
                    try
                    {
                        operation = SceneManager.LoadSceneAsync(sceneName);
                    }
                    catch (Exception exception)
                    {
                        Fail(exception.Message);
                    }
                    if (operation == null) yield break;
                    yield return operation;
                }
                yield return null;
                if (!string.IsNullOrEmpty(spawnId)) PlacePlayer(spawnId);
                yield return Fade(0f);
            }
            finally
            {
                curtain.alpha = 0f;
                curtain.blocksRaycasts = false;
                transitionLock?.Dispose();
                transitionLock = null;
                IsTransitioning = false;
            }
        }

        void PlacePlayer(string spawnId)
        {
            SceneComposer composer = null;
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                var candidate = root.GetComponentInChildren<SceneComposer>(true);
                if (candidate == null) continue;
                if (composer != null)
                {
                    Fail("Multiple SceneComposers.");
                    return;
                }
                composer = candidate;
            }
            if (composer == null || composer.Player == null)
            {
                Fail("Destination requires SceneComposer and player reference.");
                return;
            }
            SpawnPoint destination = null;
            foreach (var spawn in composer.SpawnPoints)
            {
                if (spawn == null || spawn.Id != spawnId) continue;
                if (destination != null)
                {
                    Fail("Duplicate spawn: " + spawnId);
                    return;
                }
                destination = spawn;
            }
            if (destination == null)
            {
                Fail("Missing spawn: " + spawnId);
                return;
            }
            composer.Player.Teleport(destination.transform.position, destination.transform.rotation);
        }

        IEnumerator Fade(float target)
        {
            while (!Mathf.Approximately(curtain.alpha, target))
            {
                curtain.alpha = Mathf.MoveTowards(curtain.alpha, target, Time.unscaledDeltaTime * 5f);
                yield return null;
            }
        }

        void Fail(string message)
        {
            TransitionError = message;
            Debug.LogError(message, this);
        }

        void OnDisable()
        {
            StopAllCoroutines();
            transitionLock?.Dispose();
            transitionLock = null;
            IsTransitioning = false;
            if (curtain == null) return;
            curtain.alpha = 0f;
            curtain.blocksRaycasts = false;
        }
    }
}
