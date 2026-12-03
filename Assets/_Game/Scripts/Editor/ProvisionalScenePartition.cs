using System.Collections.Generic;
using System.Linq;

namespace TrabajoSocial.Editor
{
    public static class ProvisionalScenePartition
    {
        public const string GeneratedRoot = "[GENERATED] Functional";
        public const string ArtRoot = "[ART] Persistent";

        public static bool IsGenerated(string name) => name == GeneratedRoot;

        public static bool IsPersistent(string name) => !IsGenerated(name);

        public static bool IsLegacy(IEnumerable<string> rootNames)
        {
            var names = rootNames.ToArray();
            return !names.Contains(GeneratedRoot) && names.Contains("SceneComposer");
        }

        public static bool IsKnownLegacyRoot(string name)
        {
            return new[]
            {
                "SceneComposer", "Directional Light", "Bootstrapper", "Main Camera", "Player",
                "hospital_office", "hospital_room", "medical_station", "home", "Extremo pasillo",
                "Suelo provisional sin ubicaciones", "ContentWarningPresenter", "SettingsPresenter",
                "MainMenuPresenter", "HudPresenter", "NotificationPresenter", "ActionMenuPresenter",
                "DialoguePresenter", "DossierPresenter", "ReportPresenter", "InterconsultaPresenter",
                "EventMessagePresenter", "ResultsPresenter", "PausePresenter"
            }.Contains(name);
        }
    }
}
