using System.Collections.Generic;
using System.Linq;
using TMPro;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Audio;
using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Interaction;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class DialoguePresenter : ModalPresenterBase, IGameContextConsumer
    {
        [SerializeField, Range(2f, 4f)] float callRingSeconds = 3f;
        [SerializeField] NotificationPresenter progressNotifications;
        INotificationPresenter outcomes;
        GameBootstrapper bootstrapper;
        readonly DialogueInputGate spaceGate = new DialogueInputGate();
        readonly DialogueInputGate enterGate = new DialogueInputGate();
        readonly List<GameObject> responseObjects = new List<GameObject>();
        TypewriterTimeline timeline;
        TextMeshProUGUI line;
        Button endButton;
        DialogueViewModel currentView;
        CaseSnapshot previousSnapshot;
        CaseSnapshot conversationStart;
        CaseSession observedSession;
        CaseSession pendingEnd;
        int pendingEndFrame;
        int nodeFrame;
        bool forceNode;
        bool responsesVisible;
        bool phoneCall;
        bool ringing;
        float ringStarted;
        float nextBlip;
        int lettersUntilBlip;
        TextMeshProUGUI speaker;
        TextMeshProUGUI trustLabel;
        GameObject trustGroup;
        ScrollRect body;
        Image[] segments;
        IReadOnlyList<DialogueOptionViewModel> options;
        bool selecting;
        public override int Priority => 100;
        protected override Vector2 PanelMin => new Vector2(0.07f, 0.03f);
        protected override Vector2 PanelMax => new Vector2(0.93f, 0.37f);
        protected override bool ShowBackdrop => false;

        public void BindContext(GameBootstrapper value)
        {
            bootstrapper = value;
            if (progressNotifications != null) progressNotifications.BindContext(value);
        }

        public void Initialize(INotificationPresenter notifications)
        {
            outcomes = notifications;
        }

        protected override void BuildPanel()
        {
            var top = UiBuilder.Surface(Panel, "Speaker bar", UiTheme.WithAlpha(UiTheme.PrimaryDeep, 0.6f), false);
            top.anchorMin = new Vector2(0f, 1f);
            top.anchorMax = Vector2.one;
            top.pivot = new Vector2(0.5f, 1f);
            top.sizeDelta = new Vector2(0f, 72f);
            var row = UiBuilder.Row(top, 18f);
            row.padding = new RectOffset(36, 36, 0, 0);
            var accent = UiBuilder.Surface(top, "Accent", UiTheme.Accent, false);
            UiBuilder.Size(accent, 6f, 40f);
            speaker = UiBuilder.Text(top, "", UiTheme.Heading - 2f, UiTheme.OnDark, true);
            speaker.textWrappingMode = TextWrappingModes.NoWrap;
            UiBuilder.Size(speaker, -1f, -1f, 1f);
            var trust = UiBuilder.ColumnOf(top, "Confianza", 6f);
            trustGroup = trust.gameObject;
            UiBuilder.Size(trust, 230f);
            trustLabel = UiBuilder.Text(trust, "", UiTheme.Caption, UiTheme.OnDarkSoft);
            trustLabel.alignment = TextAlignmentOptions.Right;
            segments = UiBuilder.Bar(trust);
            body = UiBuilder.ScrollList(Panel, "Conversation", 30, 10f);
            var rect = (RectTransform)body.transform;
            UiBuilder.Place(rect, Vector2.zero, Vector2.one);
            rect.offsetMin = new Vector2(0f, 64f);
            rect.offsetMax = new Vector2(0f, -72f);
            var bottom = UiBuilder.Surface(Panel, "Actions", UiTheme.WithAlpha(UiTheme.PrimaryDeep, 0.6f), false);
            bottom.anchorMin = Vector2.zero;
            bottom.anchorMax = new Vector2(1f, 0f);
            bottom.pivot = new Vector2(0.5f, 0f);
            bottom.sizeDelta = new Vector2(0f, 64f);
            var actions = UiBuilder.Row(bottom, 16f, TextAnchor.MiddleRight);
            actions.padding = new RectOffset(36, 36, 8, 8);
            actions.childForceExpandHeight = true;
            var hint = UiBuilder.Text(bottom, "1–9: responder  ·  Espacio / Enter: completar", UiTheme.Caption,
                UiTheme.OnDarkSoft);
            UiBuilder.Size(hint, -1f, -1f, 1f);
            endButton = UiBuilder.Button(bottom, "Terminar entrevista", EndFromButton, UiButtonKind.Secondary);
            UiBuilder.Size(endButton, 330f, 52f);
        }

        protected override void StateChanged(CaseSnapshot snapshot)
        {
            Present(snapshot);
        }

        void Present(CaseSnapshot snapshot)
        {
            if (observedSession != Services.Session)
            {
                StopEffects();
                base.Close();
                observedSession = Services.Session;
                previousSnapshot = null;
                conversationStart = null;
                currentView = null;
                pendingEnd = null;
            }
            var view = Services.Dialogue.GetView(snapshot, Services.Definition);
            if (view == null)
            {
                var before = conversationStart;
                conversationStart = null;
                if (phoneCall) Audio.PlayEffect(AudioCueId.PhoneHangup);
                phoneCall = false;
                StopEffects();
                options = null;
                currentView = null;
                pendingEnd = null;
                base.Close();
                previousSnapshot = snapshot;
                if (before != null)
                    QueueOutcomes(ConversationOutcome.Compute(before, snapshot, Services.Definition));
                return;
            }
            var opening = currentView == null;
            var changed = opening || forceNode || currentView.DialogueId != view.DialogueId ||
                currentView.NodeId != view.NodeId || currentView.Text != view.Text;
            previousSnapshot = previousSnapshot ?? snapshot;
            if (opening)
            {
                conversationStart = previousSnapshot;
                var action = Services.Definition.actions.SingleOrDefault(a => a.id == snapshot.ActiveDialogueActionId);
                phoneCall = action?.channel == "call";
                ringing = phoneCall;
                ringStarted = Time.unscaledTime;
                if (ringing) Audio.StartRingback();
            }
            previousSnapshot = snapshot;
            currentView = view;
            forceNode = false;
            if (!changed) return;
            BuildNode(view);
        }

        void BuildNode(DialogueViewModel view)
        {
            Audio.StopBlips();
            ResetInput();
            nodeFrame = Time.frameCount;
            responsesVisible = false;
            lettersUntilBlip = Random.Range(2, 4);
            nextBlip = Time.unscaledTime;
            speaker.text = view.SpeakerName;
            var character = Services.Definition.characters.Single(item => item.id == view.SpeakerId);
            var showTrust = character.role != "Servicio externo simulado" && character.role != "Medicina interna";
            trustGroup.SetActive(showTrust);
            trustLabel.text = TrustBarMapper.Label(view.TrustLevel);
            var filled = TrustBarMapper.Segments(view.TrustLevel);
            for (var i = 0; i < segments.Length; i++)
                segments[i].color = i < filled ? UiTheme.Accent : UiTheme.WithAlpha(UiTheme.Paper, 0.2f);
            options = view.Options;
            responseObjects.Clear();
            endButton.gameObject.SetActive(false);
            Clear(body.content);
            var quote = UiBuilder.RowOf(body.content, "Intervención", 18f, TextAnchor.UpperLeft);
            var bar = UiBuilder.Surface(quote, "Quote bar", UiTheme.Secondary, false);
            UiBuilder.Size(bar, 5f).minWidth = 5f;
            line = UiBuilder.Text(quote, view.Text, UiTheme.Body, UiTheme.OnDark);
            timeline = new TypewriterTimeline(view.Text);
            line.maxVisibleCharacters = 0;
            UiBuilder.Size(line, -1f, -1f, 1f);
            quote.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;
            if (options.Count > 0 && !view.AutoClose)
            {
                UiBuilder.Spacer(body.content, 4f);
                var overline = UiBuilder.Text(body.content, "Elige tu respuesta", UiTheme.Caption,
                    UiTheme.Accent, true);
                overline.characterSpacing = 6f;
                overline.fontStyle = FontStyles.UpperCase;
                responseObjects.Add(overline.gameObject);
            }
            for (var i = 0; i < options.Count; i++)
            {
                var index = options[i].Index;
                var option = UiBuilder.CardButton(body.content, UiButtonKind.Option, () => Select(index));
                var group = option.GetComponent<VerticalLayoutGroup>();
                group.padding = new RectOffset(20, 22, 12, 12);
                var row = UiBuilder.RowOf(option.transform, "Row", 18f);
                if (i < 9)
                {
                    var chip = UiBuilder.Surface(row, "Número", UiTheme.Accent);
                    UiBuilder.Size(chip, 44f, 44f).minWidth = 44f;
                    var number = UiBuilder.Text(chip, (i + 1).ToString(), UiTheme.Body, UiTheme.Ink, true);
                    number.alignment = TextAlignmentOptions.Center;
                    UiBuilder.Place(number.rectTransform, Vector2.zero, Vector2.one);
                }
                var label = UiBuilder.Text(row, options[i].Text, UiTheme.Body - 1f, UiTheme.OnDark);
                option.RegisterLabel(label);
                UiBuilder.Size(label, -1f, -1f, 1f);
                responseObjects.Add(option.gameObject);
            }
            if (view.AutoClose)
            {
                var next = UiBuilder.Button(body.content, "Continuar", EndFromButton, UiButtonKind.Option);
                responseObjects.Add(next.gameObject);
            }
            foreach (var item in responseObjects) item.SetActive(false);
            if (ringing) ShowCalling();
            else if (timeline.IsComplete) RevealResponses();
            Open();
            ApplyTextScale(TextScale);
            Canvas.ForceUpdateCanvases();
            body.StopMovement();
            body.verticalNormalizedPosition = 1f;
        }

        void Select(int index)
        {
            if (selecting || !IsOpen || !responsesVisible || ringing || options == null ||
                index < 0 || index >= options.Count || CompletionHeld() || nodeFrame == Time.frameCount) return;
            selecting = true;
            try
            {
                forceNode = true;
                var result = Services.Session.Execute(new SelectChoiceCommand(options[index].ChoiceId));
                if (!result.Success) NotifyError(result.Error);
            }
            finally
            {
                selecting = false;
                forceNode = false;
            }
        }

        public override void Close()
        {
            if (!IsOpen || Services == null || !isActiveAndEnabled)
            {
                StopEffects();
                base.Close();
                return;
            }
            if (ringing)
            {
                if (Time.unscaledTime - ringStarted >= 0.8f) ConnectCall();
                return;
            }
            // Close can be requested by modal coordination during any StateChanged subscriber.
            // Always execute on a later Update, outside the session notification transaction.
            if (pendingEnd != null) return;
            if (phoneCall) Audio.PlayEffect(AudioCueId.PhoneHangup);
            phoneCall = false;
            StopEffects();
            base.Close();
            pendingEnd = Services.Session;
            pendingEndFrame = Time.frameCount;
        }

        protected override void OnDisable()
        {
            StopEffects();
            pendingEnd = null;
            currentView = null;
            conversationStart = null;
            previousSnapshot = null;
            phoneCall = false;
            base.Close();
            base.OnDisable();
        }

        protected override void OnDestroy()
        {
            StopEffects();
            base.Close();
            base.OnDestroy();
        }

        protected override void Update()
        {
            if (pendingEnd != null && Time.frameCount > pendingEndFrame)
            {
                var session = pendingEnd;
                pendingEnd = null;
                if (Services.Session == session && !string.IsNullOrEmpty(session.GetSnapshot().ActiveDialogueId))
                {
                    var result = session.Execute(new EndDialogueCommand());
                    if (!result.Success) NotifyError(result.Error);
                }
            }
            base.Update();
            if (!IsOpen || currentView == null || pendingEnd != null || nodeFrame == Time.frameCount) return;
            var keyboard = Keyboard.current;
            var click = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            var camera = Root.GetComponentInParent<Canvas>().worldCamera;
            var onPanel = click && RectTransformUtility.RectangleContainsScreenPoint(
                ringing ? Panel : line.rectTransform, Mouse.current.position.ReadValue(), camera);
            if (ringing)
            {
                ShowCalling();
                var elapsed = Time.unscaledTime - ringStarted;
                if (elapsed >= Mathf.Clamp(callRingSeconds, 2f, 4f) || (elapsed >= 0.8f && onPanel)) ConnectCall();
                return;
            }
            var space = spaceGate.CanAccept(keyboard != null && keyboard.spaceKey.wasPressedThisFrame,
                keyboard != null && keyboard.spaceKey.isPressed);
            var enter = enterGate.CanAccept(keyboard != null && keyboard.enterKey.wasPressedThisFrame,
                keyboard != null && keyboard.enterKey.isPressed);
            if (!timeline.IsComplete)
            {
                if (space || enter || onPanel)
                {
                    timeline.Complete();
                    Audio.StopBlips();
                    ResetInput();
                }
                else
                {
                    timeline.Advance(Time.unscaledDeltaTime);
                    foreach (var c in timeline.NewCharacters)
                    {
                        if (!char.IsLetterOrDigit(c)) continue;
                        lettersUntilBlip--;
                        if (lettersUntilBlip > 0 || Time.unscaledTime < nextBlip) continue;
                        Audio.PlayBlip(currentView.SpeakerId);
                        lettersUntilBlip = Random.Range(2, 4);
                        nextBlip = Time.unscaledTime + 0.06f;
                    }
                }
                line.maxVisibleCharacters = timeline.VisibleCharacters;
                if (timeline.IsComplete) RevealResponses();
                return;
            }
            if (currentView.AutoClose && (space || enter))
            {
                Close();
                return;
            }
            if (!responsesVisible || keyboard == null) return;
            for (var i = 0; i < options.Count && i < 9; i++)
            {
                if (!keyboard[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) continue;
                Select(options[i].Index);
                break;
            }
        }

        static bool CompletionHeld()
        {
            var keyboard = Keyboard.current;
            return keyboard != null && (keyboard.spaceKey.isPressed || keyboard.enterKey.isPressed);
        }

        void ResetInput()
        {
            spaceGate.Reset();
            enterGate.Reset();
            var keyboard = Keyboard.current;
            spaceGate.CanAccept(false, keyboard != null && keyboard.spaceKey.isPressed);
            enterGate.CanAccept(false, keyboard != null && keyboard.enterKey.isPressed);
        }

        void EndFromButton()
        {
            if (responsesVisible && !ringing && !CompletionHeld()) Close();
        }

        void RevealResponses()
        {
            responsesVisible = true;
            foreach (var item in responseObjects) item.SetActive(true);
            endButton.gameObject.SetActive(!currentView.AutoClose);
            ApplyTextScale(TextScale);
        }

        void ShowCalling()
        {
            var dots = 1 + (int)((Time.unscaledTime - ringStarted) / 0.4f) % 3;
            line.text = "Llamando a " + currentView.SpeakerName + new string('.', dots);
            line.maxVisibleCharacters = int.MaxValue;
        }

        void ConnectCall()
        {
            ringing = false;
            Audio.StopRingback();
            Audio.PlayEffect(AudioCueId.PhoneConnect);
            BuildNode(currentView);
        }

        void StopEffects()
        {
            timeline = null;
            ringing = false;
            responsesVisible = false;
            Audio.StopBlips();
            Audio.StopRingback();
        }

        void QueueOutcomes(IReadOnlyList<OutcomeNotice> notices)
        {
            if (notices.Count == 0) return;
            if (outcomes == null)
            {
                if (progressNotifications == null)
                {
                    progressNotifications = GetComponent<NotificationPresenter>();
                    if (progressNotifications == null)
                        progressNotifications = gameObject.AddComponent<NotificationPresenter>();
                    progressNotifications.BindAudio(Audio);
                    progressNotifications.Bind(Services);
                    progressNotifications.BindContext(bootstrapper);
                }
                outcomes = progressNotifications;
            }
            outcomes.ShowQueued(notices.Where(notice => notice.Category != "visit" ||
                bootstrapper?.Flow?.Presentation?.HomeVisitNoticeShown != true).Select(notice => notice.Text)
                .ToList().AsReadOnly());
        }
    }
}
