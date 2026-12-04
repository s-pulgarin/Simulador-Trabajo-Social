using TrabajoSocial.Presentation.Composition;
using UnityEngine;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class MainMenuPresenter : ScrollModalPresenter
    {
        [SerializeField] ContentWarningPresenter warning;
        [SerializeField] SettingsPresenter settings;
        bool credits;
        protected override bool AllowWithoutServices => true;
        protected override Vector2 PanelMin => Vector2.zero;
        protected override Vector2 PanelMax => Vector2.one;
        protected override bool ShowBackdrop => false;
        protected override bool PanelVisible => false;

        public override void BindContext(GameBootstrapper root)
        {
            base.BindContext(root);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Open();
        }

        protected override void BuildPanel()
        {
            BuildBackground();
            var column = UiBuilder.Rect(Panel, "Column");
            UiBuilder.Place(column, new Vector2(0.065f, 0.06f), new Vector2(0.5f, 0.94f));
            var layout = UiBuilder.Column(column, 14f);
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childForceExpandWidth = false;
            Content = column;
        }

        void BuildBackground()
        {
            // El fondo vive en un canvas propio para seguir visible bajo aviso, configuración y créditos.
            var backdrop = UiBuilder.CreateCanvas("MenuBackdrop Canvas");
            backdrop.sortingOrder = -10;
            var texture = Resources.Load<Texture2D>("Ui/MenuBackground");
            var background = UiBuilder.Rect(backdrop.transform, "Background");
            background.anchorMin = background.anchorMax = new Vector2(0.5f, 0.5f);
            background.pivot = new Vector2(0.5f, 0.5f);
            if (texture != null)
            {
                var image = background.gameObject.AddComponent<RawImage>();
                texture.wrapMode = TextureWrapMode.Clamp;
                image.texture = texture;
                image.uvRect = new Rect(-0.2f, 0f, 1f, 1f); // desplaza el motivo hacia la derecha
                image.raycastTarget = false;
                var fitter = background.gameObject.AddComponent<AspectRatioFitter>();
                fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fitter.aspectRatio = texture.width / (float)texture.height;
            }
            else
            {
                UiBuilder.Place(background, Vector2.zero, Vector2.one);
                var flat = background.gameObject.AddComponent<Image>();
                flat.color = UiTheme.PrimaryDeep;
                flat.raycastTarget = false;
            }
            var dim = UiBuilder.Surface(Panel, "Dim", UiTheme.WithAlpha(UiTheme.PrimaryDeep, 0.28f), false);
            UiBuilder.Place(dim, Vector2.zero, Vector2.one);
            dim.GetComponent<Image>().raycastTarget = false;
            var veil = UiBuilder.Rect(Panel, "Gradient");
            UiBuilder.Place(veil, Vector2.zero, Vector2.one);
            var gradient = veil.gameObject.AddComponent<RawImage>();
            gradient.texture = UiSprites.HorizontalGradient();
            gradient.color = UiTheme.WithAlpha(UiTheme.PrimaryDeep, 0.97f);
            gradient.raycastTarget = false;
        }

        protected override void Render()
        {
            if (credits)
            {
                RenderCredits();
                return;
            }
            var title = UiBuilder.Text(Content, "TRABAJO SOCIAL", UiTheme.Display - 6f, UiTheme.Paper, true);
            title.characterSpacing = 4f;
            UiBuilder.Size(title, -1f, -1f, 1f);
            var rule = UiBuilder.Surface(Content, "Rule", UiTheme.Accent, false);
            UiBuilder.Size(rule, 110f, 6f).minHeight = 6f;
            var subtitle = UiBuilder.Text(Content, "Simulador de intervención sociofamiliar", UiTheme.Heading - 2f,
                UiTheme.OnDarkSoft);
            UiBuilder.Size(subtitle, -1f, -1f, 1f);
            var slogan = UiBuilder.Text(Content, "Decisiones que transforman vidas", UiTheme.Subheading,
                UiTheme.Accent);
            UiBuilder.Size(slogan, -1f, -1f, 1f);
            UiBuilder.Spacer(Content, 38f);
            if (!string.IsNullOrEmpty(Bootstrapper.LoadError))
            {
                var error = UiBuilder.Surface(Content, "Diagnóstico de carga", UiTheme.WithAlpha(UiTheme.Alert, 0.3f));
                UiBuilder.Column(error, 6f, 18);
                UiBuilder.Text(error, "No se pudo cargar el caso.\n" + Bootstrapper.LoadError, UiTheme.Small);
            }
            var play = UiBuilder.Button(Content, "Iniciar caso", Play, UiButtonKind.Primary);
            play.interactable = Bootstrapper.Flow != null && string.IsNullOrEmpty(Bootstrapper.LoadError) &&
                warning != null;
            UiBuilder.Size(play, 500f, 72f);
            var configure = UiBuilder.Button(Content, "Configuración", () =>
            {
                Close();
                settings.Show(Open);
            }, UiButtonKind.Menu);
            configure.interactable = settings != null;
            UiBuilder.Size(configure, 500f);
            var showCredits = UiBuilder.Button(Content, "Créditos", () =>
            {
                credits = true;
                Refresh();
            }, UiButtonKind.Menu);
            UiBuilder.Size(showCredits, 500f);
            var quit = UiBuilder.Button(Content, "Salir", () =>
            {
                if (Bootstrapper.Flow != null) Bootstrapper.Flow.QuitGame();
                else UnityEngine.Application.Quit();
            }, UiButtonKind.Menu);
            UiBuilder.Size(quit, 500f);
        }

        void RenderCredits()
        {
            var overline = UiBuilder.Text(Content, "Información", UiTheme.Caption, UiTheme.Accent, true);
            overline.characterSpacing = 6f;
            overline.fontStyle = TMPro.FontStyles.UpperCase;
            UiBuilder.Text(Content, "Créditos", UiTheme.Display - 24f, UiTheme.Paper, true);
            var rule = UiBuilder.Surface(Content, "Rule", UiTheme.Accent, false);
            UiBuilder.Size(rule, 110f, 6f).minHeight = 6f;
            UiBuilder.Spacer(Content, 8f);
            Line("Simulador de intervención sociofamiliar: proyecto educativo de Trabajo Social.");
            Line("[Créditos del equipo pendientes de completar]");
            Line("Arte de terceros: Hodaart (Low Poly Character Collection), Low Poly Interiors y paquetes " +
                "de hospital y oficina de bajo polígono, usados según su licencia.");
            Line("Tipografía: Roboto (licencia Apache 2.0).");
            UiBuilder.Spacer(Content, 24f);
            var back = UiBuilder.Button(Content, "Volver", () =>
            {
                credits = false;
                Refresh();
            }, UiButtonKind.Secondary);
            UiBuilder.Size(back, 300f, 60f);
        }

        void Line(string value)
        {
            var text = UiBuilder.Text(Content, value, UiTheme.Body - 2f, UiTheme.OnDark);
            UiBuilder.Size(text, -1f, -1f, 1f);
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
