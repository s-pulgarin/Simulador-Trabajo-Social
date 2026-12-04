using System.Collections.Generic;
using TMPro;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Audio;
using TrabajoSocial.Presentation.Composition;
using UnityEngine;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    public abstract class UiPresenterBase : MonoBehaviour, IGameServicesConsumer, ITextScaleListener, IAudioConsumer
    {
        [SerializeField] Canvas canvas;
        readonly Dictionary<TextMeshProUGUI, float> fontSizes = new Dictionary<TextMeshProUGUI, float>();
        CaseSession observedSession;
        protected IAudioService Audio { get; private set; } = new NullAudioService();
        public void BindAudio(IAudioService audio) => Audio = audio ?? new NullAudioService();
        bool subscribed;
        protected GameServices Services { get; private set; }
        protected RectTransform Root { get; private set; }
        protected float TextScale { get; private set; } = 1f;

        protected virtual void Awake() => EnsureUi();

        void EnsureUi()
        {
            if (Root != null) return;
            UiEventSystem.Ensure();
            if (canvas == null)
            {
                canvas = UiBuilder.CreateCanvas(GetType().Name + " Canvas");
                canvas.transform.SetParent(transform, false);
            }
            Root = UiBuilder.Rect(canvas.transform, GetType().Name);
            UiBuilder.Place(Root, Vector2.zero, Vector2.one);
            BuildUi();
        }

        protected abstract void BuildUi();

        public virtual void Bind(GameServices services)
        {
            Unsubscribe();
            Services = services;
            EnsureUi();
            if (isActiveAndEnabled) Subscribe();
        }

        protected virtual void OnEnable()
        {
            EnsureUi();
            Root.gameObject.SetActive(true);
            Subscribe();
        }

        void Subscribe()
        {
            if (Services == null || subscribed) return;
            subscribed = true;
            Services.SessionChanged += ObserveSession;
            Services.Modals.Changed += ModalChanged;
            ObserveSession();
            ModalChanged();
        }

        void ObserveSession()
        {
            if (observedSession != null) observedSession.StateChanged -= StateChanged;
            observedSession = Services.Session;
            observedSession.StateChanged += StateChanged;
            StateChanged(observedSession.GetSnapshot());
        }

        void Unsubscribe()
        {
            if (!subscribed) return;
            Services.SessionChanged -= ObserveSession;
            Services.Modals.Changed -= ModalChanged;
            if (observedSession != null) observedSession.StateChanged -= StateChanged;
            observedSession = null;
            subscribed = false;
        }

        protected virtual void StateChanged(CaseSnapshot snapshot) { }
        protected virtual void ModalChanged() { }

        protected virtual void OnDisable()
        {
            Unsubscribe();
            if (Root != null) Root.gameObject.SetActive(false);
        }

        public virtual void ApplyTextScale(float scale)
        {
            EnsureUi();
            TextScale = Mathf.Clamp(scale, 0.8f, 1.4f);
            foreach (var text in Root.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (!fontSizes.TryGetValue(text, out var size))
                {
                    size = text.fontSize;
                    fontSizes.Add(text, size);
                }
                text.fontSize = size * TextScale;
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(Root);
            foreach (var button in Root.GetComponentsInChildren<Button>(true)) UiBuilder.FitButton(button);
            LayoutRebuilder.ForceRebuildLayoutImmediate(Root);
        }

        protected void Clear(Transform content)
        {
            foreach (var text in content.GetComponentsInChildren<TextMeshProUGUI>(true)) fontSizes.Remove(text);
            for (var i = content.childCount - 1; i >= 0; i--)
            {
                var child = content.GetChild(i);
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
        }

        protected virtual void OnDestroy()
        {
            Unsubscribe();
            if (Root != null) Destroy(Root.gameObject);
        }
    }
}
