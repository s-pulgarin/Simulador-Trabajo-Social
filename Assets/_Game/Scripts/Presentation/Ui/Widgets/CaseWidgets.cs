using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui.Widgets
{
    public static class ToggleRow
    {
        // Fila de selección con indicador de casilla (compatibilidad con usos simples).
        public static Button Create(Transform parent, string label, bool selected, Action<bool> changed,
            UiSkin skin = null)
        {
            skin = skin ?? UiSkin.Paper;
            var button = UiBuilder.CardButton(parent, skin.Card, () => changed(!selected));
            button.Toggled = selected;
            var row = UiBuilder.RowOf(button.transform, "Row", 16f);
            Checkbox(row, selected, skin);
            var text = UiBuilder.Text(row, label, UiTheme.Body - 1f, skin == UiSkin.Paper ? UiTheme.Ink : UiTheme.OnDark);
            button.RegisterLabel(text);
            UiBuilder.Size(text, -1f, -1f, 1f);
            return button;
        }

        public static void Checkbox(Transform parent, bool selected, UiSkin skin, float size = 34f,
            Color? accent = null)
        {
            var box = UiBuilder.Surface(parent, "Checkbox", selected ? accent ?? UiTheme.Accent :
                UiTheme.WithAlpha(skin.Text, 0.08f));
            UiBuilder.Size(box, size, size).minWidth = size;
            box.GetComponent<LayoutElement>().minHeight = size;
            UiBuilder.Outline(box, selected ? accent ?? UiTheme.Accent : skin.TextSoft);
            if (selected)
            {
                var mark = UiBuilder.Icon(box, UiIcon.Check, size * 0.7f, UiTheme.Ink);
                var rect = mark.rectTransform;
                rect.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(size * 0.7f, size * 0.7f);
                rect.anchoredPosition = Vector2.zero;
            }
        }
    }

    public static class TabStrip
    {
        // Pestañas tipo separador de expediente (en la subcabecera).
        public static void Create(Transform parent, string[] labels, int selected, Action<int> changed)
        {
            for (var i = 0; i < labels.Length; i++)
            {
                var index = i;
                var tab = (UiButton)UiBuilder.Button(parent, labels[i], () => changed(index), UiButtonKind.Tab);
                tab.Toggled = selected == i;
                UiBuilder.Size(tab, -1f, -1f, 1f, 1f);
                var layout = tab.GetComponent<LayoutElement>();
                layout.minHeight = 56f;
            }
        }
    }

    public static class ConfirmDialog
    {
        // Mensaje + botones «Confirmar» / «Volver» (etiquetas exactas conservadas).
        public static void Create(Transform parent, string message, Action confirm, Action cancel,
            UiSkin skin = null)
        {
            skin = skin ?? UiSkin.Dark;
            var card = UiBuilder.Surface(parent, "Confirm", skin == UiSkin.Paper ? UiTheme.AlertTint :
                UiTheme.WithAlpha(UiTheme.Alert, 0.22f));
            UiBuilder.Column(card, 16f, 28);
            UiBuilder.Outline(card, UiTheme.Alert, true);
            var row = UiBuilder.RowOf(card, "Message", 16f);
            UiBuilder.Icon(row, UiIcon.Exclaim, 40f, UiTheme.Alert);
            var text = UiBuilder.Text(row, message, UiTheme.Body, skin.Text, true);
            UiBuilder.Size(text, -1f, -1f, 1f);
            var actions = UiBuilder.RowOf(card, "Actions", 16f, TextAnchor.MiddleRight);
            UiBuilder.Size(actions, -1f, 60f);
            var cancelButton = UiBuilder.Button(actions, "Volver", () => cancel(), skin.Secondary);
            UiBuilder.Size(cancelButton, 220f, 60f);
            var confirmButton = UiBuilder.Button(actions, "Confirmar", () => confirm(), UiButtonKind.Danger);
            UiBuilder.Size(confirmButton, 260f, 60f);
        }
    }
}
