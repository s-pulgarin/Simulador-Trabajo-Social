using System.Collections.Generic;
using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Interaction;
using TrabajoSocial.Presentation.Player;
using TrabajoSocial.Presentation.Scenes;
using TrabajoSocial.Presentation.Ui;
using UnityEngine;

namespace TrabajoSocial.Editor
{
    internal sealed class ProvisionalSceneWiring
    {
        readonly List<MonoBehaviour> consumers = new List<MonoBehaviour>();
        readonly List<SpawnPoint> spawns = new List<SpawnPoint>();
        public SceneComposer Composer { get; }
        public Transform Root { get; }
        public PlayerController Player { get; private set; }
        ActionMenuPresenter menu;
        NotificationPresenter notifications;
        DossierPresenter dossier;
        ReportPresenter report;
        InterconsultaPresenter interconsulta;

        public ProvisionalSceneWiring(SceneComposer composer)
        {
            Composer = composer;
            Root = composer.transform.parent;
        }

        public T Consumer<T>(GameObject root = null) where T : MonoBehaviour
        {
            if (root == null)
            {
                root = new GameObject(typeof(T).Name);
                root.transform.SetParent(Root, false);
            }
            var component = root.AddComponent<T>();
            consumers.Add(component);
            return component;
        }

        public void Menu()
        {
            var warning = Consumer<ContentWarningPresenter>();
            var settings = Consumer<SettingsPresenter>();
            var main = Consumer<MainMenuPresenter>();
            SceneBuildSerialization.Set(main, "warning", warning);
            SceneBuildSerialization.Set(main, "settings", settings);
        }

        public void Gameplay()
        {
            var root = new GameObject("Player");
            root.transform.SetParent(Root, false);
            var controller = root.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.3f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            var input = root.AddComponent<PlayerInputReader>();
            Player = Consumer<PlayerController>(root);
            var cameraRoot = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraRoot.tag = "MainCamera";
            cameraRoot.transform.SetParent(root.transform, false);
            cameraRoot.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            var camera = cameraRoot.GetComponent<Camera>();
            camera.nearClipPlane = 0.05f;
            var interactor = Consumer<Interactor>(root);
            SceneBuildSerialization.Set(Player, "viewCamera", camera);
            SceneBuildSerialization.Set(interactor, "viewCamera", camera);
            SceneBuildSerialization.Set(interactor, "input", input);
            var hud = Consumer<HudPresenter>();
            SceneBuildSerialization.Set(hud, "interactor", interactor);
            notifications = Consumer<NotificationPresenter>();
            menu = Consumer<ActionMenuPresenter>();
            var dialogue = Consumer<DialoguePresenter>();
            SceneBuildSerialization.Set(dialogue, "progressNotifications", notifications);
            dossier = Consumer<DossierPresenter>();
            report = Consumer<ReportPresenter>();
            interconsulta = Consumer<InterconsultaPresenter>();
            Consumer<EventMessagePresenter>();
            var context = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(
                "Assets/_Game/Content/Case01/interconsulta.txt");
            if (context == null) throw new System.InvalidOperationException("Falta interconsulta.txt.");
            SceneBuildSerialization.Set(interconsulta, "interconsulta", context);
            var results = Consumer<ResultsPresenter>();
            var pause = Consumer<PausePresenter>();
            var settings = Consumer<SettingsPresenter>();
            SceneBuildSerialization.Set(dossier, "input", input);
            SceneBuildSerialization.Set(report, "dossier", dossier);
            SceneBuildSerialization.Set(report, "results", results);
            SceneBuildSerialization.Set(pause, "input", input);
            SceneBuildSerialization.Set(pause, "settings", settings);
            SceneBuildSerialization.Set(pause, "report", report);
            SceneBuildSerialization.Set(Composer, "player", Player);
            foreach (var consumer in consumers)
            {
                if (consumer is ModalPresenterBase)
                    SceneBuildSerialization.Set(consumer, "notifications", notifications);
            }
        }

        public void Interactable(GameObject root, ProvisionalInteraction plan)
        {
            ActionInteractable target;
            if (plan.Kind == ProvisionalInteractionKind.Phone)
            {
                var tool = Consumer<ToolInteractable>(root);
                SceneBuildSerialization.Set(tool, "toolKind", (int)ToolKind.Phone);
                target = tool;
            }
            else if (plan.Kind == ProvisionalInteractionKind.Document)
            {
                var document = Consumer<DocumentInteractable>(root);
                SceneBuildSerialization.Set(document, "documentKind", (int)plan.DocumentKind);
                SceneBuildSerialization.Set(document, "interconsultaPresenter", interconsulta);
                SceneBuildSerialization.Set(document, "dossierPresenter", dossier);
                SceneBuildSerialization.Set(document, "closingFlow", report);
                target = document;
            }
            else if (plan.Kind == ProvisionalInteractionKind.Desk) target = Consumer<DeskInteractable>(root);
            else target = Consumer<ActionInteractable>(root);
            SceneBuildSerialization.Set(target, "label", plan.Label);
            SceneBuildSerialization.Set(target, "actionIds", plan.ActionIds);
            SceneBuildSerialization.Set(target, "actionMenuPresenter", menu);
            SceneBuildSerialization.Set(target, "notificationPresenter", notifications);
        }

        public void Spawn(Transform parent, string id, Vector3 position, float yaw = 0f)
        {
            var point = new GameObject("SpawnPoint " + id).AddComponent<SpawnPoint>();
            point.transform.SetParent(parent, false);
            point.transform.position = position;
            point.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            SceneBuildSerialization.Set(point, "id", "spawn:" + id);
            spawns.Add(point);
        }

        public void Complete()
        {
            SceneBuildSerialization.Set(Composer, "consumers", consumers);
            SceneBuildSerialization.Set(Composer, "spawnPoints", spawns);
        }
    }
}
