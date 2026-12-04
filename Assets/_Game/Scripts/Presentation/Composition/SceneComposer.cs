using System.Collections.Generic;
using TrabajoSocial.Infrastructure;
using TrabajoSocial.Presentation.Audio;
using TrabajoSocial.Presentation.Player;
using TrabajoSocial.Presentation.Scenes;
using TrabajoSocial.Presentation.Ui;
using UnityEngine;

namespace TrabajoSocial.Presentation.Composition
{
    public sealed class SceneComposer : MonoBehaviour
    {
        [SerializeField] GameBootstrapper bootstrapper;
        [SerializeField] List<MonoBehaviour> consumers = new List<MonoBehaviour>();
        [SerializeField] CaseCatalog fallbackCatalog;
        [SerializeField] string fallbackCaseId = "case01";
        [SerializeField] List<LocationRoute> fallbackRoutes = new List<LocationRoute>();
        [SerializeField] PlayerController player;
        [SerializeField] List<SpawnPoint> spawnPoints = new List<SpawnPoint>();
        public PlayerController Player => player;
        public IReadOnlyList<SpawnPoint> SpawnPoints => spawnPoints;
        public GameBootstrapper Bootstrapper => bootstrapper;
        readonly ModalCoordinator modalCoordinator = new ModalCoordinator();
        UiTextScale textScale;

        void Start()
        {
            bootstrapper = ResolveBootstrapper(bootstrapper);
            if (bootstrapper != null)
            {
                Initialize(bootstrapper);
                return;
            }
            if (GameContext.RequestBinding(this)) return;
            var root = new GameObject("FIXTURE GameBootstrapper");
            var fallback = root.AddComponent<GameBootstrapper>();
            fallback.Initialize(fallbackCatalog, fallbackCaseId, fallbackRoutes);
            Initialize(fallback);
        }

        public void Initialize(GameBootstrapper root)
        {
            root = ResolveBootstrapper(root);
            if (root == null)
            {
                Debug.LogError("No active game bootstrapper is available.", this);
                return;
            }
            bootstrapper = root;
            foreach (var sceneRoot in gameObject.scene.GetRootGameObjects())
            {
                foreach (var behaviour in sceneRoot.GetComponentsInChildren<MonoBehaviour>(true))
                    if (behaviour is IAudioConsumer audioConsumer) audioConsumer.BindAudio(root.Audio);
            }
            if (root.Services == null)
            {
                Debug.LogError(root.LoadError ?? "Game services have not been configured.", this);
            }
            textScale?.Dispose();
            textScale = new UiTextScale(root.Settings);
            foreach (var consumer in consumers)
            {
                if (consumer is ModalPresenterBase modal) modal.SetCoordinator(modalCoordinator);
                if (consumer is IGameServicesConsumer target) target.Bind(root.Services);
                else Debug.LogError("Scene consumer must implement IGameServicesConsumer.", consumer);
                if (consumer is IGameContextConsumer context) context.BindContext(root);
                if (consumer is ITextScaleListener listener) textScale.Register(listener);
            }
        }

        static GameBootstrapper ResolveBootstrapper(GameBootstrapper configured)
        {
            var active = GameBootstrapper.Active;
            return BootstrapperResolver.Resolve(
                configured != null && !configured.IsDuplicate ? configured : null,
                active != null && !active.IsDuplicate ? active : null);
        }

        void OnDestroy() => textScale?.Dispose();
    }
}
