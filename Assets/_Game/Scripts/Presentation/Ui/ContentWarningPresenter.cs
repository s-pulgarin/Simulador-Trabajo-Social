using System;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class ContentWarningPresenter : ScrollModalPresenter
    {
        Action continued;
        Action returned;
        protected override Vector2 PanelMin => new Vector2(0.31f, 0.28f);
        protected override Vector2 PanelMax => new Vector2(0.69f, 0.72f);
        protected override float HeaderHeight => 118f;
        protected override float FooterHeight => 104f;

        public void Show(Action onContinue, Action onReturn)
        {
            continued = onContinue;
            returned = onReturn;
            Open();
        }

        protected override void Render()
        {
            HeaderTitle("Advertencia de contenido", "Antes de comenzar");
            var row = UiBuilder.RowOf(Content, "Aviso", 24f, TextAnchor.UpperLeft);
            UiBuilder.Icon(row, UiIcon.Exclaim, 56f, UiTheme.Accent);
            var text = Write("[Texto provisional] Esta simulación educativa aborda temas de " +
                "violencia familiar y situaciones de vulnerabilidad.");
            text.transform.SetParent(row, false);
            UiBuilder.Size(text, -1f, -1f, 1f);
            FooterButton("Volver", Close, Skin.Secondary).GetComponent<UnityEngine.UI.LayoutElement>()
                .preferredWidth = 220f;
            FooterButton("Continuar", () =>
            {
                Bootstrapper.Settings.ContentWarningAccepted = true;
                var callback = continued;
                returned = null;
                base.Close();
                callback?.Invoke();
            }, Skin.Primary);
        }

        public override void Close()
        {
            var callback = IsOpen ? returned : null;
            returned = null;
            base.Close();
            callback?.Invoke();
        }
    }
}
