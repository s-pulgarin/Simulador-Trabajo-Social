using System;
using System.Collections.Generic;
using TrabajoSocial.Application;
using TrabajoSocial.Infrastructure;
using TrabajoSocial.Presentation.Audio;
using TrabajoSocial.Presentation.Player;
using TrabajoSocial.Presentation.Scenes;
using UnityEngine;

namespace TrabajoSocial.Presentation.Composition
{
    public sealed class GameBootstrapper : MonoBehaviour
    {
        static GameBootstrapper instance;
        [SerializeField] CaseCatalog catalog;
        [SerializeField] string caseId = "case01";
        [SerializeField] string menuScene = "MainMenu";
        [SerializeField] string hospitalScene = "Hospital";
        [SerializeField] string homeScene = "Home";
        [SerializeField] GameSettings settings = new GameSettings();
        [SerializeField] List<LocationRoute> locationRoutes = new List<LocationRoute>();
        InputLock inputLock;
        public IAudioService Audio { get; private set; } = new NullAudioService();
        LocationRouteMap routeMap;
        public static GameBootstrapper Active => instance;
        public bool IsDuplicate { get; private set; }
        public GameServices Services { get; private set; }
        public GameFlow Flow { get; private set; }
        public GameSettings Settings => settings;
        public string LoadError { get; private set; }

        void Awake()
        {
            if (instance != null && instance != this)
            {
                IsDuplicate = true;
                enabled = false;
                Destroy(gameObject);
                return;
            }
            instance = this;
            transform.SetParent(null, true);
            DontDestroyOnLoad(gameObject);
            settings.Load(new PlayerPrefsSettingsStore());
            AudioListener.volume = settings.Volume;
            var audioService = gameObject.AddComponent<AudioService>();
            audioService.Initialize(path => Resources.Load<AudioClip>(path));
            Audio = audioService;
            if (catalog != null) Initialize(catalog, caseId, locationRoutes);
            else LoadError = "No se ha asignado el catálogo del caso.";
        }

        void OnEnable()
        {
            if (IsDuplicate || instance != this) return;
            GameContext.BindingRequested -= BindComposer;
            GameContext.BindingRequested += BindComposer;
            TrabajoSocial.Presentation.Ui.UiButton.Activated += PlayButton;
            UnityEngine.SceneManagement.SceneManager.activeSceneChanged += SceneChanged;
            UpdateAmbience(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }

        void OnDisable()
        {
            GameContext.BindingRequested -= BindComposer;
            TrabajoSocial.Presentation.Ui.UiButton.Activated -= PlayButton;
            UnityEngine.SceneManagement.SceneManager.activeSceneChanged -= SceneChanged;
        }

        void PlayButton(AudioCueId cue) => Audio.PlayEffect(cue);

        void SceneChanged(UnityEngine.SceneManagement.Scene previous, UnityEngine.SceneManagement.Scene next)
        {
            UpdateAmbience(next.name);
        }

        void UpdateAmbience(string sceneName)
        {
            Audio.SetAmbience(sceneName == hospitalScene ? AudioAmbience.Hospital :
                sceneName == homeScene ? AudioAmbience.Home : AudioAmbience.None);
        }

        void BindComposer(SceneComposer composer) => composer.Initialize(this);

        public void Initialize(CaseCatalog source, string id, IEnumerable<LocationRoute> routes)
        {
            if (IsDuplicate || Services != null) return;
            try
            {
                var definition = new JsonCaseRepository(new TextAssetCaseTextSource(source),
                    new ContentValidator()).Load(id);
                var configuredRoutes = new List<LocationRoute>();
                foreach (var route in routes)
                {
                    configuredRoutes.Add(new LocationRoute
                    {
                        locationId = route.locationId,
                        sceneName = route.sceneName == "$hospital" ? hospitalScene :
                            route.sceneName == "$home" ? homeScene : route.sceneName,
                        spawnPointId = route.spawnPointId
                    });
                }
                var map = new LocationRouteMap(configuredRoutes);
                routeMap = map;
                foreach (var location in definition.locations) map.Resolve(location.id);
                Services = GameServicesFactory.Create(definition);
                inputLock = new InputLock(Services.Modals);
                var transitions = gameObject.AddComponent<SceneFlowController>();
                transitions.BindAudio(Audio);
                transitions.ConfigureAudioScenes(hospitalScene, homeScene);
                transitions.Initialize(Services, map);
                Flow = new GameFlow(Services, transitions, map, menuScene);
                settings.Volume = settings.Volume;
                LoadError = null;
            }
            catch (Exception exception)
            {
                LoadError = exception.Message;
                Debug.LogError(LoadError, this);
            }
        }

        void OnDestroy()
        {
            if (instance != this) return;
            inputLock?.Dispose();
            Flow?.Dispose();
            instance = null;
        }

        public bool IsLocalLocation(string locationId)
        {
            return routeMap.Resolve(locationId).sceneName ==
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        }
    }
}
