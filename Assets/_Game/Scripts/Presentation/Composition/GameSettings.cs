using System;
using UnityEngine;

namespace TrabajoSocial.Presentation.Composition
{
    [Serializable]
    public sealed class GameSettings
    {
        [SerializeField, Range(0f, 1f)] float volume = 1f;
        [SerializeField, Range(12f, 48f)] float textSize = 24f;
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
            set => textSize = Mathf.Clamp(value, 12f, 48f);
        }
    }
}
