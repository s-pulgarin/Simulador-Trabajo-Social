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
        protected override Vector2 PanelMin => new Vector2(0.31f, 0.2f);
        protected override Vector2 PanelMax => new Vector2(0.69f, 0.8f);
        protected override float HeaderHeight => 118f;
        protected override float FooterHeight => 104f;

        public void Show(Action onReturn)
        {
            returned = onReturn;
            Open();
        }

        protected override void Render()
        {
            HeaderTitle("Configuración", "Preferencias");
            Write("Volumen", UiText.Subheading);
            CreateSlider(0f, 1f, Bootstrapper.Settings.Volume, value =>
            {
                Bootstrapper.Settings.Volume = value;
                AudioListener.volume = Bootstrapper.Settings.Volume;
            });
            UiBuilder.Spacer(Content, 14f);
            Write("Tamaño del texto", UiText.Subheading);
            CreateSlider(0.8f, 1.4f, Bootstrapper.Settings.TextScale,
                value => Bootstrapper.Settings.TextScale = value);
            Write("Ajusta la lectura de menús, diálogos y expediente.", UiText.Small);
            FooterButton("Volver", Close, Skin.Primary);
        }

        void CreateSlider(float min, float max, float value, UnityAction<float> changed)
        {
            var root = UiBuilder.Rect(Content, "Slider");
            UiBuilder.Size(root, -1f, 56f);
            var slider = root.gameObject.AddComponent<Slider>();
            var track = UiBuilder.Surface(root, "Track", UiTheme.WithAlpha(UiTheme.Paper, 0.22f));
            track.anchorMin = new Vector2(0f, 0.5f);
            track.anchorMax = new Vector2(1f, 0.5f);
            track.sizeDelta = new Vector2(0f, 10f);
            var fillArea = UiBuilder.Rect(root, "Fill Area");
            fillArea.anchorMin = new Vector2(0f, 0.5f);
            fillArea.anchorMax = new Vector2(1f, 0.5f);
            fillArea.sizeDelta = new Vector2(-28f, 10f);
            fillArea.anchoredPosition = Vector2.zero;
            var fill = UiBuilder.Surface(fillArea, "Fill", UiTheme.Accent);
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(0f, 1f);
            fill.sizeDelta = new Vector2(14f, 0f);
            var handleArea = UiBuilder.Rect(root, "Handle Slide Area");
            // El Slider estira el tirador a todo el alto del área: se acota el área a 30 px para un círculo.
            handleArea.anchorMin = new Vector2(0f, 0.5f);
            handleArea.anchorMax = new Vector2(1f, 0.5f);
            handleArea.offsetMin = new Vector2(14f, -15f);
            handleArea.offsetMax = new Vector2(-14f, 15f);
            var handle = UiBuilder.Rect(handleArea, "Handle");
            handle.sizeDelta = new Vector2(30f, 0f);
            var knob = handle.gameObject.AddComponent<Image>();
            knob.sprite = UiSprites.Icon(UiIcon.Circle);
            knob.color = UiTheme.Paper;
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = knob;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = min;
            slider.maxValue = max;
            slider.SetValueWithoutNotify(value);
            slider.onValueChanged.AddListener(changed);
            var colors = slider.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = UiTheme.AccentTint;
            colors.pressedColor = UiTheme.Accent;
            colors.selectedColor = UiTheme.AccentTint;
            slider.colors = colors;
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
