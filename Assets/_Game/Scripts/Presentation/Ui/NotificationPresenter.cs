using System.Linq;
using System.Collections.Generic;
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
        readonly Queue<string> queued = new Queue<string>();
        readonly Queue<string> deferred = new Queue<string>();
        float nextQueued;
        bool normalToast;
        bool dialogueWasActive;
        bool pendingHomeNotice;
        CaseSession session;

        public void BindContext(GameBootstrapper value)
        {
            bootstrapper = value;
            if (Services != null) StateChanged(Services.Session.GetSnapshot());
        }

        protected override void StateChanged(CaseSnapshot snapshot)
        {
            if (session != Services.Session)
            {
                session = Services.Session;
                queued.Clear();
                deferred.Clear();
                dialogueWasActive = false;
                pendingHomeNotice = false;
                if (toast != null) toast.gameObject.SetActive(false);
            }
            var endedConversation = dialogueWasActive && string.IsNullOrEmpty(snapshot.ActiveDialogueId);
            dialogueWasActive = !string.IsNullOrEmpty(snapshot.ActiveDialogueId);
            if (dialogueWasActive) return;
            var presentation = bootstrapper?.Flow?.Presentation;
            if (presentation == null || presentation.HomeVisitNoticeShown) return;
            var visit = Services.Definition.actions.SingleOrDefault(action => action.id == "INV09");
            if (visit == null || Services.Actions.GetAccess(visit, snapshot) != ActionAccess.Available) return;
            if (endedConversation)
            {
                pendingHomeNotice = true;
                return;
            }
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
            if (Services != null && !string.IsNullOrEmpty(Services.Session.GetSnapshot().ActiveDialogueId))
            {
                deferred.Enqueue(value);
                return;
            }
            Audio.PlayEffect(AudioCueId.Notify);
            normalToast = true;
            Display(value);
        }

        public void ShowQueued(IReadOnlyList<string> messages)
        {
            if (messages == null) return;
            foreach (var value in messages)
            {
                if (string.IsNullOrWhiteSpace(value)) continue;
                if (value == ConversationOutcome.VisitText && queued.Contains(value)) continue;
                queued.Enqueue(value);
            }
            nextQueued = Mathf.Max(nextQueued, Time.unscaledTime + 0.1f);
        }

        void Display(string value)
        {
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
            if (Services != null && !string.IsNullOrEmpty(Services.Session.GetSnapshot().ActiveDialogueId)) return;
            if (pendingHomeNotice)
            {
                pendingHomeNotice = false;
                ShowQueued(new[] { ConversationOutcome.VisitText });
            }
            if (normalToast && toast.gameObject.activeSelf) return;
            if (deferred.Count > 0)
            {
                Show(deferred.Dequeue());
                return;
            }
            if (queued.Count == 0 || Time.unscaledTime < nextQueued) return;
            var value = queued.Dequeue();
            if (value == ConversationOutcome.VisitText &&
                bootstrapper?.Flow?.Presentation?.HomeVisitNoticeShown == true) return;
            if (value == ConversationOutcome.VisitText)
            {
                bootstrapper?.Flow?.Presentation?.MarkHomeVisitNoticeShown();
                value = "Visita domiciliaria autorizada: sal por la puerta del hospital.";
            }
            normalToast = false;
            Audio.PlayEffect(AudioCueId.NotifyProgress);
            Display(value);
            nextQueued = Time.unscaledTime + 1.4f;
        }

        protected override void OnDisable()
        {
            if (toast != null) toast.gameObject.SetActive(false);
            queued.Clear();
            deferred.Clear();
            pendingHomeNotice = false;
            base.OnDisable();
        }
    }
}
