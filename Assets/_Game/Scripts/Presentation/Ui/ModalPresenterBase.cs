using System;
using TrabajoSocial.Application;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TrabajoSocial.Presentation.Ui
{
    public abstract class ModalPresenterBase : UiPresenterBase
    {
        [SerializeField] NotificationPresenter notifications;
        ModalCoordinator coordinator;
        IDisposable modalLock;
        int openedFrame = -1;
        static int escapeHandledFrame = -1;
        public static bool EscapeHandledThisFrame => escapeHandledFrame == Time.frameCount;
        protected RectTransform Panel { get; private set; }
        public bool IsOpen { get; private set; }
        public virtual int Priority => 0;
        protected virtual bool AllowWithoutServices => false;

        public void SetCoordinator(ModalCoordinator value)
        {
            Close();
            coordinator = value;
        }

        protected override void BuildUi()
        {
            Panel = UiBuilder.Panel(Root, "Modal");
            UiBuilder.Place(Panel, new Vector2(0.15f, 0.1f), new Vector2(0.85f, 0.9f));
            BuildPanel();
            Panel.gameObject.SetActive(false);
        }

        protected abstract void BuildPanel();

        public virtual void Open()
        {
            if (IsOpen || (Services == null && !AllowWithoutServices) || !isActiveAndEnabled) return;
            if (coordinator == null) coordinator = new ModalCoordinator();
            if (!coordinator.TryOpen(this, Priority)) return;
            IsOpen = true;
            openedFrame = Time.frameCount;
            modalLock = Services?.Modals.Acquire();
            Panel.gameObject.SetActive(true);
            ApplyTextScale(TextScale);
        }

        public virtual void Close()
        {
            IsOpen = false;
            if (Panel != null) Panel.gameObject.SetActive(false);
            modalLock?.Dispose();
            modalLock = null;
            coordinator?.Release(this);
        }

        public override void Bind(GameServices services)
        {
            Close();
            base.Bind(services);
        }

        protected virtual void Update()
        {
            if (IsOpen && openedFrame != Time.frameCount && !EscapeHandledThisFrame &&
                Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                escapeHandledFrame = Time.frameCount;
                Close();
            }
        }

        protected void NotifyError(string error)
        {
            if (notifications == null)
            {
                notifications = gameObject.AddComponent<NotificationPresenter>();
                notifications.Bind(Services);
            }
            notifications.ApplyTextScale(TextScale);
            notifications.Show(error == "InsufficientTime"
                ? "Tiempo insuficiente: puedes cerrar el caso desde el informe final o el menú de pausa"
                : "No se pudo completar la acción: " + error);
        }

        protected override void OnDisable()
        {
            Close();
            base.OnDisable();
        }

        protected override void OnDestroy()
        {
            Close();
            base.OnDestroy();
        }
    }
}
