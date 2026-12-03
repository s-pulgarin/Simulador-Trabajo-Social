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
        ScrollRect body;
        Image[] segments;
        IReadOnlyList<DialogueOptionViewModel> options;
        bool selecting;
        public override int Priority => 100;

        protected override void BuildPanel()
        {
            speaker = UiBuilder.Text(Panel, "", 34f);
            UiBuilder.Place(speaker.rectTransform, new Vector2(0.04f, 0.87f), new Vector2(0.96f, 0.98f));
            trustLabel = UiBuilder.Text(Panel, "", 22f);
            UiBuilder.Place(trustLabel.rectTransform, new Vector2(0.04f, 0.79f), new Vector2(0.7f, 0.87f));
            segments = UiBuilder.Bar(Panel);
            UiBuilder.Place((RectTransform)segments[0].transform.parent,
                new Vector2(0.72f, 0.82f), new Vector2(0.96f, 0.84f));
            body = UiBuilder.ScrollList(Panel, "Conversation");
            UiBuilder.Place((RectTransform)body.transform, new Vector2(0.03f, 0.18f), new Vector2(0.97f, 0.78f));
            var end = UiBuilder.Button(Panel, "Terminar entrevista", Close);
            UiBuilder.Place((RectTransform)end.transform, new Vector2(0.04f, 0.025f), new Vector2(0.96f, 0.15f));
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
            trustLabel.gameObject.SetActive(showTrust);
            segments[0].transform.parent.gameObject.SetActive(showTrust);
            trustLabel.text = TrustBarMapper.Label(view.TrustLevel);
            var filled = TrustBarMapper.Segments(view.TrustLevel);
            for (var i = 0; i < segments.Length; i++)
                segments[i].color = i < filled ? new Color(0.4f, 0.8f, 0.7f) : new Color(0.2f, 0.24f, 0.28f);
            options = view.Options;
            Clear(body.content);
            UiBuilder.Text(body.content, view.Text);
            for (var i = 0; i < options.Count; i++)
            {
                var index = i;
                var prefix = i < 9 ? "[" + (i + 1) + "] " : "";
                UiBuilder.Button(body.content, prefix + options[i].Text, () => Select(index));
            }
            Open();
            ApplyTextScale(TextScale);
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
