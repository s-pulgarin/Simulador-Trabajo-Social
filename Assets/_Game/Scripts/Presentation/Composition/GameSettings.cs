using System;
using UnityEngine;

namespace TrabajoSocial.Presentation.Composition
{
    [Serializable]
    public sealed class GameSettings
    {
        [SerializeField, Range(0f, 1f)] float volume = 1f;
        [SerializeField, Range(19.2f, 33.6f)] float textSize = 24f;
        public event Action<float> TextScaleChanged;
        public float TextScale
        {
            get => Mathf.Clamp(textSize / 24f, 0.8f, 1.4f);
            set
            {
                textSize = Mathf.Clamp(value, 0.8f, 1.4f) * 24f;
                TextScaleChanged?.Invoke(TextScale);
            }
        }
        public float Volume
        {
            get => volume;
            set
            {
                volume = Mathf.Clamp01(value);
                AudioListener.volume = volume;
            }
        }
        public float TextSize
        {
            get => textSize;
            set => TextScale = value / 24f;
        }
    }
}
