using System;
using UnityEngine;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui.Widgets
{
    public static class ToggleRow
    {
        public static Button Create(Transform parent, string label, bool selected, Action<bool> changed)
        {
            return UiBuilder.Button(parent, (selected ? "[✓] " : "[ ] ") + label, () => changed(!selected));
        }
    }

    public static class TabStrip
    {
        public static void Create(Transform parent, string[] labels, int selected, Action<int> changed)
        {
            for (var i = 0; i < labels.Length; i++)
            {
                var index = i;
                UiBuilder.Button(parent, (selected == i ? "• " : "") + labels[i], () => changed(index));
            }
        }
    }

    public static class ConfirmDialog
    {
        public static void Create(Transform parent, string message, Action confirm, Action cancel)
        {
            UiBuilder.Text(parent, message);
            UiBuilder.Button(parent, "Confirmar", () => confirm());
            UiBuilder.Button(parent, "Volver", () => cancel());
        }
    }
}
