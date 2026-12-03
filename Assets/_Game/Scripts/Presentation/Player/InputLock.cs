using System;
using TrabajoSocial.Application;
using UnityEngine;

namespace TrabajoSocial.Presentation.Player
{
    public sealed class InputLock : IDisposable
    {
        readonly ModalState state;
        public InputLock(ModalState state)
        {
            this.state = state;
            state.Changed += ApplyCursor;
            ApplyCursor();
        }

        void ApplyCursor()
        {
            Cursor.lockState = state.CursorReleased ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = state.CursorReleased;
        }

        public void Dispose()
        {
            state.Changed -= ApplyCursor;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
