using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class SettingsPresenter : ScrollModalPresenter
    {
        Action returned;
        protected override bool AllowWithoutServices => true;

        public void Show(Action onReturn)
        {
            returned = onReturn;
            Open();
        }

        protected override void Render()
        {
            UiBuilder.Text(Content, "Configuración", 36f);
            UiBuilder.Text(Content, "Volumen");
            CreateSlider(0f, 1f, Bootstrapper.Settings.Volume, value =>
            {
                Bootstrapper.Settings.Volume = value;
                AudioListener.volume = Bootstrapper.Settings.Volume;
            });
            UiBuilder.Text(Content, "Tamaño del texto");
            CreateSlider(0.8f, 1.4f, Bootstrapper.Settings.TextScale,
                value => Bootstrapper.Settings.TextScale = value);
            UiBuilder.Button(Content, "Volver", Close);
        }

        void CreateSlider(float min, float max, float value, UnityAction<float> changed)
        {
            var root = UiBuilder.Panel(Content, "Slider");
            root.gameObject.AddComponent<LayoutElement>().preferredHeight = 64f;
            var slider = root.gameObject.AddComponent<Slider>();
            var handle = UiBuilder.Panel(root, "Control");
            UiBuilder.Place(handle, Vector2.zero, Vector2.one);
            handle.sizeDelta = new Vector2(30f, 0f);
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = min;
            slider.maxValue = max;
            slider.SetValueWithoutNotify(value);
            slider.onValueChanged.AddListener(changed);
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
