using System.Linq;
using TMPro;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Audio;
using TrabajoSocial.Presentation.Interaction;
using UnityEngine;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class NotificationPresenter : UiPresenterBase, INotificationPresenter, IGameContextConsumer
    {
        [SerializeField, Min(1f)] float duration = 5f;
        RectTransform toast;
        TextMeshProUGUI message;
        float expires;
        GameBootstrapper bootstrapper;

        public void BindContext(GameBootstrapper value)
        {
            bootstrapper = value;
            if (Services != null) StateChanged(Services.Session.GetSnapshot());
        }

        protected override void StateChanged(CaseSnapshot snapshot)
        {
            var presentation = bootstrapper?.Flow?.Presentation;
            if (presentation == null || presentation.HomeVisitNoticeShown) return;
            var visit = Services.Definition.actions.SingleOrDefault(action => action.id == "INV09");
            if (visit == null || Services.Actions.GetAccess(visit, snapshot) != ActionAccess.Available) return;
            presentation.MarkHomeVisitNoticeShown();
            Show("Visita domiciliaria autorizada: sal por la puerta del hospital.");
        }

        protected override void BuildUi()
        {
            Root.GetComponentInParent<Canvas>().sortingOrder = 100;
            toast = UiBuilder.Surface(Root, "Notification", UiTheme.WithAlpha(UiTheme.Primary, 0.97f));
            UiBuilder.Place(toast, new Vector2(0.28f, 0.855f), new Vector2(0.72f, 0.965f));
            var shadow = toast.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.4f);
            shadow.effectDistance = new Vector2(0f, -6f);
            var accent = UiBuilder.Surface(toast, "Accent", UiTheme.Accent, false);
            accent.anchorMin = Vector2.zero;
            accent.anchorMax = new Vector2(0f, 1f);
            accent.pivot = new Vector2(0f, 0.5f);
            accent.sizeDelta = new Vector2(8f, 0f);
            var scroll = UiBuilder.ScrollList(toast, "Notification text", 22, 4f);
            UiBuilder.Place((RectTransform)scroll.transform, Vector2.zero, Vector2.one);
            ((RectTransform)scroll.transform).offsetMin = new Vector2(12f, 0f);
            message = UiBuilder.Text(scroll.content, "", UiTheme.Body - 2f, UiTheme.Paper);
            foreach (var graphic in toast.GetComponentsInChildren<Graphic>(true)) graphic.raycastTarget = false;
            toast.gameObject.SetActive(false);
        }

        public void Show(string value)
        {
            Audio.PlayEffect(AudioCueId.Notify);
            ApplyTextScale(TextScale);
            message.text = value == "InsufficientTime"
                ? "Tiempo insuficiente: puedes cerrar el caso desde el informe final o el menú de pausa"
                : value;
            expires = Time.unscaledTime + duration;
            toast.gameObject.SetActive(true);
        }

        void Update()
        {
            if (toast.gameObject.activeSelf && Time.unscaledTime >= expires) toast.gameObject.SetActive(false);
        }

        protected override void OnDisable()
        {
            if (toast != null) toast.gameObject.SetActive(false);
            base.OnDisable();
        }
    }
}
