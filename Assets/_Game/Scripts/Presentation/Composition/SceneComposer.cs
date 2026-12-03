using System.Collections.Generic;
using TrabajoSocial.Infrastructure;
using TrabajoSocial.Presentation.Player;
using TrabajoSocial.Presentation.Scenes;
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

        void Start()
        {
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
            bootstrapper = root;
            if (root.Services == null)
            {
                Debug.LogError(root.LoadError ?? "Game services have not been configured.", this);
                return;
            }
            foreach (var consumer in consumers)
            {
                if (consumer is IGameServicesConsumer target) target.Bind(root.Services);
                else Debug.LogError("Scene consumer must implement IGameServicesConsumer.", consumer);
            }
        }
    }
}
