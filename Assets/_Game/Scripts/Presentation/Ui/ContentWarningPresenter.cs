using System;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class ContentWarningPresenter : ScrollModalPresenter
    {
        Action continued;
        Action returned;

        public void Show(Action onContinue, Action onReturn)
        {
            continued = onContinue;
            returned = onReturn;
            Open();
        }

        protected override void Render()
        {
            UiBuilder.Text(Content, "Advertencia de contenido", 36f);
            UiBuilder.Text(Content, "[Texto provisional] Esta simulación educativa aborda temas de " +
                "violencia familiar y situaciones de vulnerabilidad.");
            UiBuilder.Button(Content, "Continuar", () =>
            {
                Bootstrapper.Settings.ContentWarningAccepted = true;
                var callback = continued;
                returned = null;
                base.Close();
                callback?.Invoke();
            });
            UiBuilder.Button(Content, "Volver", Close);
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
