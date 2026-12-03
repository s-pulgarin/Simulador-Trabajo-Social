using System;

namespace TrabajoSocial.Presentation.Composition
{
    internal static class GameContext
    {
        internal static event Action<SceneComposer> BindingRequested;

        internal static bool RequestBinding(SceneComposer composer)
        {
            BindingRequested?.Invoke(composer);
            return composer.Bootstrapper != null;
        }
    }
}
