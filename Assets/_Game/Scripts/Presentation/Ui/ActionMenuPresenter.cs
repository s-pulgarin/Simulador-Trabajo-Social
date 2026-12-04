using System;
using System.Collections.Generic;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Interaction;
using UnityEngine;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class ActionMenuPresenter : ScrollModalPresenter, IActionMenuPresenter
    {
        string heading = "";
        IReadOnlyList<ActionAvailability> actions = new List<ActionAvailability>();
        Action<string> selected;
        Action closed;
        bool selecting;
        protected override Vector2 PanelMin => new Vector2(0.29f, 0.2f);
        protected override Vector2 PanelMax => new Vector2(0.71f, 0.8f);
        protected override float HeaderHeight => 118f;
        protected override float FooterHeight => 104f;

        public void Open(string title, IReadOnlyList<ActionAvailability> available,
            Action<string> onSelected, Action onClose)
        {
            Close();
            selected = onSelected;
            closed = onClose;
            heading = title;
            actions = available;
            Open();
            if (!IsOpen)
            {
                Close();
                return;
            }
            ApplyTextScale(TextScale);
            Scroll.verticalNormalizedPosition = 1f;
        }

        protected override void Render()
        {
            HeaderTitle(heading, "Acciones disponibles");
            foreach (var action in actions)
            {
                var entry = action;
                var available = string.IsNullOrEmpty(entry.UnavailableReason);
                var button = UiBuilder.CardButton(Content, UiButtonKind.Option, () => Select(entry));
                button.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(22, 22, 14, 14);
                var row = UiBuilder.RowOf(button.transform, "Row", 16f);
                var title = UiBuilder.Text(row, entry.Title, UiTheme.Body - 1f,
                    available ? UiTheme.OnDark : UiTheme.WithAlpha(UiTheme.OnDark, 0.5f));
                button.RegisterLabel(title);
                UiBuilder.Size(title, -1f, -1f, 1f);
                UiBuilder.Chip(row, entry.CostMinutes + " min", UiTheme.WithAlpha(UiTheme.Paper, 0.14f),
                    available ? UiTheme.Accent : UiTheme.OnDarkSoft, UiIcon.Clock);
                if (!string.IsNullOrWhiteSpace(entry.Description))
                {
                    var description = UiBuilder.Text(button.transform, entry.Description,
                        UiTheme.Small, UiTheme.OnDarkSoft);
                    UiBuilder.Size(description, -1f, -1f, 1f);
                }
            }
            FooterButton("Cerrar", Close, Skin.Secondary);
            // Altura según el número de acciones (con tope; si hay más, el cuerpo hace scroll).
            var pixels = HeaderHeight + FooterHeight + ContentPadding * 2f + actions.Count * 90f;
            foreach (var action in actions)
                if (!string.IsNullOrWhiteSpace(action.Description)) pixels += 40f;
            var fraction = Mathf.Clamp(pixels * TextScale / 1080f, 0.3f, 0.8f);
            Panel.anchorMin = new Vector2(0.29f, 0.5f - fraction / 2f);
            Panel.anchorMax = new Vector2(0.71f, 0.5f + fraction / 2f);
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
