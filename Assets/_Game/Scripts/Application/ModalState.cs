using System;

namespace TrabajoSocial.Application
{
    public sealed class ModalState
    {
        public int MovementLocks { get; private set; }
        public int CursorLocks { get; private set; }
        public bool MovementBlocked => MovementLocks > 0;
        public bool CursorReleased => CursorLocks > 0;
        public event Action Changed;

        public IDisposable Acquire(bool blockMovement = true, bool releaseCursor = true)
        {
            if (blockMovement) MovementLocks++;
            if (releaseCursor) CursorLocks++;
            Changed?.Invoke();
            return new Lease(this, blockMovement, releaseCursor);
        }

        sealed class Lease : IDisposable
        {
            ModalState owner;
            readonly bool movement;
            readonly bool cursor;

            public Lease(ModalState owner, bool movement, bool cursor)
            {
                this.owner = owner;
                this.movement = movement;
                this.cursor = cursor;
            }

            public void Dispose()
            {
                if (owner == null) return;
                var previous = owner;
                owner = null;
                if (movement) previous.MovementLocks--;
                if (cursor) previous.CursorLocks--;
                previous.Changed?.Invoke();
            }
        }
    }
}
