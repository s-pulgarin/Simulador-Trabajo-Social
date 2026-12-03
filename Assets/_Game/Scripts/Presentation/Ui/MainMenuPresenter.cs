using TrabajoSocial.Presentation.Composition;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class MainMenuPresenter : ScrollModalPresenter
    {
        [SerializeField] ContentWarningPresenter warning;
        [SerializeField] SettingsPresenter settings;
        bool credits;
        protected override bool AllowWithoutServices => true;

        public override void BindContext(GameBootstrapper root)
        {
            base.BindContext(root);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Open();
        }

        protected override void Render()
        {
            UiBuilder.Text(Content, "Simulador de Trabajo Social", 36f);
            if (credits)
            {
                UiBuilder.Text(Content, "[Créditos pendientes]");
                UiBuilder.Button(Content, "Volver", () =>
                {
                    credits = false;
                    Refresh();
                });
                return;
            }
            if (!string.IsNullOrEmpty(Bootstrapper.LoadError))
            {
                var error = UiBuilder.Panel(Content, "Diagnóstico de carga");
                error.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
                UiBuilder.Text(error, "No se pudo cargar el caso.\n" + Bootstrapper.LoadError);
            }
            UiBuilder.Button(Content, "Jugar", Play).interactable = Bootstrapper.Flow != null &&
                string.IsNullOrEmpty(Bootstrapper.LoadError) && warning != null;
            UiBuilder.Button(Content, "Configuración", () =>
            {
                Close();
                settings.Show(Open);
            }).interactable = settings != null;
            UiBuilder.Button(Content, "Créditos", () =>
            {
                credits = true;
                Refresh();
            });
            UiBuilder.Button(Content, "Salir", () =>
            {
                if (Bootstrapper.Flow != null) Bootstrapper.Flow.QuitGame();
                else UnityEngine.Application.Quit();
            });
        }

        void Play()
        {
            Close();
            if (Bootstrapper.Settings.ContentWarningAccepted) Bootstrapper.Flow.StartNewCase();
            else warning.Show(() => Bootstrapper.Flow.StartNewCase(), Open);
        }

        protected override void Update() { }
    }
}
