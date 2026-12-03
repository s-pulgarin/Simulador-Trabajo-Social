using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

namespace TrabajoSocial.Presentation.Ui
{
    public static class UiEventSystem
    {
        public static void Ensure()
        {
            var system = EventSystem.current;
            if (system == null)
            {
                foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
                {
                    system = root.GetComponentInChildren<EventSystem>(true);
                    if (system != null) break;
                }
            }
            if (system == null)
                system = new GameObject("UI EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();
            foreach (var module in system.GetComponents<BaseInputModule>())
            {
                if (module is InputSystemUIInputModule) continue;
                module.enabled = false;
                Object.Destroy(module);
            }
            var input = system.GetComponent<InputSystemUIInputModule>();
            if (input == null) input = system.gameObject.AddComponent<InputSystemUIInputModule>();
            system.gameObject.SetActive(true);
            system.enabled = true;
            input.enabled = true;
            if (input.actionsAsset == null) input.AssignDefaultActions();
        }
    }
}
