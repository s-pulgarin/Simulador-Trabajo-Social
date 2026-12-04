using System.Collections.Generic;
using System.Linq;
using TMPro;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class DialoguePresenter : ModalPresenterBase
    {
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
            var hint = UiBuilder.Text(bottom, "Teclas 1 a 9 para responder  ·  Ratón o flechas y Enter", UiTheme.Caption,
                UiTheme.OnDarkSoft);
            UiBuilder.Size(hint, -1f, -1f, 1f);
            var end = UiBuilder.Button(bottom, "Terminar entrevista", Close, UiButtonKind.Secondary);
            UiBuilder.Size(end, 330f, 52f);
        }

        protected override void StateChanged(CaseSnapshot snapshot)
        {
            var view = Services.Dialogue.GetView(snapshot, Services.Definition);
            if (view == null)
            {
                options = null;
                base.Close();
                return;
            }
            speaker.text = view.SpeakerName;
            var character = Services.Definition.characters.Single(item => item.id == view.SpeakerId);
            var showTrust = character.role != "Servicio externo simulado" && character.role != "Medicina interna";
            trustGroup.SetActive(showTrust);
            trustLabel.text = TrustBarMapper.Label(view.TrustLevel);
            var filled = TrustBarMapper.Segments(view.TrustLevel);
            for (var i = 0; i < segments.Length; i++)
                segments[i].color = i < filled ? UiTheme.Accent : UiTheme.WithAlpha(UiTheme.Paper, 0.2f);
            options = view.Options;
            Clear(body.content);
            var quote = UiBuilder.RowOf(body.content, "Intervención", 18f, TextAnchor.UpperLeft);
            var bar = UiBuilder.Surface(quote, "Quote bar", UiTheme.Secondary, false);
            UiBuilder.Size(bar, 5f).minWidth = 5f;
            var line = UiBuilder.Text(quote, view.Text, UiTheme.Body, UiTheme.OnDark);
            UiBuilder.Size(line, -1f, -1f, 1f);
            quote.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;
            if (options.Count > 0)
            {
                UiBuilder.Spacer(body.content, 4f);
                var overline = UiBuilder.Text(body.content, "Elige tu respuesta", UiTheme.Caption, UiTheme.Accent, true);
                overline.characterSpacing = 6f;
                overline.fontStyle = FontStyles.UpperCase;
            }
            for (var i = 0; i < options.Count; i++)
            {
                var index = i;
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
            }
            Open();
            ApplyTextScale(TextScale);
            Canvas.ForceUpdateCanvases();
            body.StopMovement();
            body.verticalNormalizedPosition = 1f;
        }

        void Select(int index)
        {
            if (selecting || !IsOpen || options == null || index >= options.Count) return;
            selecting = true;
            try
            {
                var result = Services.Session.Execute(new SelectChoiceCommand(options[index].ChoiceId));
                if (!result.Success) NotifyError(result.Error);
            }
            finally
            {
                selecting = false;
            }
        }

        public override void Close()
        {
            if (!IsOpen || Services == null)
            {
                base.Close();
                return;
            }
            var result = Services.Session.Execute(new EndDialogueCommand());
            if (!result.Success) NotifyError(result.Error);
        }

        protected override void OnDisable()
        {
            base.Close();
            base.OnDisable();
        }

        protected override void OnDestroy()
        {
            base.Close();
            base.OnDestroy();
        }

        protected override void Update()
        {
            base.Update();
            if (!IsOpen || Keyboard.current == null || options == null) return;
            for (var i = 0; i < options.Count && i < 9; i++)
            {
                if (!Keyboard.current[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) continue;
                Select(i);
                break;
            }
        }
    }
}
