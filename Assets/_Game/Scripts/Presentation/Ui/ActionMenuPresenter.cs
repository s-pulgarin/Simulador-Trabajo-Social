using System;
using System.Collections.Generic;
using TMPro;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Interaction;
using UnityEngine;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class ActionMenuPresenter : ModalPresenterBase, IActionMenuPresenter
    {
        TextMeshProUGUI title;
        ScrollRect list;
        Action<string> selected;
        Action closed;
        bool selecting;

        protected override void BuildPanel()
        {
            title = UiBuilder.Text(Panel, "", 34f);
            UiBuilder.Place(title.rectTransform, new Vector2(0.04f, 0.84f), new Vector2(0.96f, 0.98f));
            list = UiBuilder.ScrollList(Panel, "Actions");
            UiBuilder.Place((RectTransform)list.transform, new Vector2(0.03f, 0.18f), new Vector2(0.97f, 0.83f));
            var close = UiBuilder.Button(Panel, "Cerrar", Close);
            UiBuilder.Place((RectTransform)close.transform, new Vector2(0.04f, 0.025f), new Vector2(0.96f, 0.15f));
        }

        public void Open(string heading, IReadOnlyList<ActionAvailability> actions,
            Action<string> onSelected, Action onClose)
        {
            Close();
            selected = onSelected;
            closed = onClose;
            title.text = heading;
            Clear(list.content);
            foreach (var action in actions)
            {
                var entry = action;
                UiBuilder.Button(list.content, entry.Title + "  ·  " + entry.CostMinutes + " min",
                    () => Select(entry));
            }
            Open();
            if (!IsOpen)
            {
                Close();
                return;
            }
            ApplyTextScale(TextScale);
            list.verticalNormalizedPosition = 1f;
        }

        void Select(ActionAvailability entry)
        {
            if (!IsOpen || selecting) return;
            if (!string.IsNullOrEmpty(entry.UnavailableReason))
            {
                NotifyError(entry.UnavailableReason);
                return;
            }
            selecting = true;
            var callback = selected;
            // The interactable releases its own lease inside the selection callback.
            selected = null;
            closed = null;
            base.Close();
            try
            {
                if (callback != null) callback(entry.Id);
                else
                {
                    var result = Services.Session.Execute(new PerformActionCommand(entry.Id));
                    if (!result.Success) NotifyError(result.Error);
                }
            }
            finally
            {
                selecting = false;
            }
        }

        public override void Close()
        {
            var callback = closed;
            selected = null;
            closed = null;
            base.Close();
            callback?.Invoke();
        }

        protected override void StateChanged(CaseSnapshot snapshot)
        {
            if (!string.IsNullOrEmpty(snapshot.ActiveDialogueId) || snapshot.Status != CaseStatus.Active) Close();
        }
    }
}
