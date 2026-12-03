using System;
using System.Collections.Generic;
using TrabajoSocial.Presentation.Composition;

namespace TrabajoSocial.Presentation.Ui
{
    public interface ITextScaleListener
    {
        void ApplyTextScale(float scale);
    }

    public sealed class UiTextScale : IDisposable
    {
        readonly GameSettings settings;
        readonly List<ITextScaleListener> listeners = new List<ITextScaleListener>();

        public UiTextScale(GameSettings settings)
        {
            this.settings = settings;
            settings.TextScaleChanged += Apply;
        }

        public void Register(ITextScaleListener listener)
        {
            if (!listeners.Contains(listener)) listeners.Add(listener);
            listener.ApplyTextScale(settings.TextScale);
        }

        void Apply(float scale)
        {
            foreach (var listener in listeners) listener.ApplyTextScale(scale);
        }

        public void Dispose()
        {
            settings.TextScaleChanged -= Apply;
            listeners.Clear();
        }
    }
}
