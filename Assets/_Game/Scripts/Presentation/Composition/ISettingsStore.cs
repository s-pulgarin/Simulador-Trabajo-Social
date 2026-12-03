using UnityEngine;

namespace TrabajoSocial.Presentation.Composition
{
    public interface ISettingsStore
    {
        float Read(string key, float fallback);
        void Write(string key, float value);
    }

    public sealed class PlayerPrefsSettingsStore : ISettingsStore
    {
        public float Read(string key, float fallback) => PlayerPrefs.GetFloat(key, fallback);

        public void Write(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            PlayerPrefs.Save();
        }
    }
}
