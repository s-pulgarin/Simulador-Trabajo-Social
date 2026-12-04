using System;
using TrabajoSocial.Application;
using TrabajoSocial.Presentation.Audio;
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
        protected RectTransform Backdrop { get; private set; }
        protected virtual Vector2 PanelMin => new Vector2(0.15f, 0.1f);
        protected virtual Vector2 PanelMax => new Vector2(0.85f, 0.9f);
        protected virtual UiSkin Skin => UiSkin.Dark;
        protected virtual bool ShowBackdrop => true;
        protected virtual bool PanelVisible => true;
        public bool IsOpen { get; private set; }
        public virtual int Priority => 0;
        protected virtual bool AllowWithoutServices => false;
        protected virtual AudioCueId? OpenCue => null;
        protected virtual AudioCueId? CloseCue => null;

        public void SetCoordinator(ModalCoordinator value)
        {
            Close();
            coordinator = value;
        }

        protected override void BuildUi()
        {
            if (ShowBackdrop)
            {
                Backdrop = UiBuilder.Surface(Root, "Backdrop", Skin.Backdrop, false);
                UiBuilder.Place(Backdrop, Vector2.zero, Vector2.one);
            }
            Panel = UiBuilder.Surface(Root, "Modal", PanelVisible ? Skin.Surface : Color.clear, false);
            UiBuilder.Place(Panel, PanelMin, PanelMax);
            if (PanelVisible)
            {
                var shadow = Panel.gameObject.AddComponent<UnityEngine.UI.Shadow>();
                shadow.effectColor = new Color(0f, 0f, 0f, 0.38f);
                shadow.effectDistance = new Vector2(0f, -10f);
            }
            else Panel.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
            BuildPanel();
            SetVisible(false);
        }

        void SetVisible(bool visible)
        {
            if (Panel != null) Panel.gameObject.SetActive(visible);
            if (Backdrop != null) Backdrop.gameObject.SetActive(visible);
        }

        protected abstract void BuildPanel();

        public virtual void Open()
        {
            if (IsOpen || (Services == null && !AllowWithoutServices) || !isActiveAndEnabled) return;
            if (coordinator == null) coordinator = new ModalCoordinator();
            if (!coordinator.TryOpen(this, Priority)) return;
            IsOpen = true;
            if (OpenCue.HasValue) Audio.PlayEffect(OpenCue.Value);
            openedFrame = Time.frameCount;
            modalLock = Services?.Modals.Acquire();
            SetVisible(true);
            ApplyTextScale(TextScale);
        }

        public virtual void Close()
        {
            if (IsOpen && CloseCue.HasValue) Audio.PlayEffect(CloseCue.Value);
            IsOpen = false;
            SetVisible(false);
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
                notifications.BindAudio(Audio);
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
