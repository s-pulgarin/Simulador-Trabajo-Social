using System;
using System.Linq;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using UnityEngine;

namespace TrabajoSocial.Presentation.Scenes
{
    public sealed class GameFlow : IDisposable
    {
        readonly GameServices services;
        readonly SceneFlowController scenes;
        readonly LocationRouteMap routes;
        readonly string menuScene;
        CaseSession observedSession;
        string location;
        IDisposable menuLock;
        public SessionPresentationState Presentation { get; private set; }

        public GameFlow(GameServices services, SceneFlowController scenes, LocationRouteMap routes, string menuScene)
        {
            this.services = services;
            this.scenes = scenes;
            this.routes = routes;
            this.menuScene = menuScene;
            services.SessionChanged += ObserveSession;
            ObserveSession();
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == menuScene)
                menuLock = services.Modals.Acquire();
        }

        void ObserveSession()
        {
            Presentation = new SessionPresentationState();
            if (observedSession != null) observedSession.StateChanged -= OnStateChanged;
            observedSession = services.Session;
            observedSession.StateChanged += OnStateChanged;
            location = observedSession.GetSnapshot().CurrentLocationId;
        }

        void OnStateChanged(CaseSnapshot snapshot)
        {
            if (snapshot.CurrentLocationId == location) return;
            location = snapshot.CurrentLocationId;
            var route = routes.Resolve(location);
            var lastAction = snapshot.History.LastOrDefault()?.ActionId;
            var movedByAction = services.Definition.actions.Any(action =>
                action.id == lastAction && action.moveToLocationId == location);
            if (movedByAction ||
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != route.sceneName)
                scenes.Travel(route);
        }

        public void StartNewCase()
        {
            if (scenes.IsTransitioning) return;
            menuLock?.Dispose();
            menuLock = null;
            services.Restart();
            scenes.Travel(routes.Resolve(services.Definition.startLocationId));
        }

        public void RestartCase() => StartNewCase();

        public void ReturnToMenu()
        {
            if (scenes.IsTransitioning) return;
            if (menuLock == null) menuLock = services.Modals.Acquire();
            scenes.LoadScene(menuScene);
        }

        public void QuitGame() => UnityEngine.Application.Quit();

        public void Dispose()
        {
            services.SessionChanged -= ObserveSession;
            if (observedSession != null) observedSession.StateChanged -= OnStateChanged;
            menuLock?.Dispose();
        }
    }
}
