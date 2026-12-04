using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    // Mantiene visible el elemento con foco de teclado dentro de una lista con scroll.
    public sealed class UiAutoScroll : MonoBehaviour
    {
        ScrollRect scroll;
        GameObject lastSelected;

        public void Bind(ScrollRect target) => scroll = target;

        void LateUpdate()
        {
            var system = EventSystem.current;
            if (scroll == null || system == null) return;
            var selected = system.currentSelectedGameObject;
            if (selected == lastSelected) return;
            lastSelected = selected;
            if (selected == null || !selected.transform.IsChildOf(scroll.content)) return;
            var item = selected.GetComponent<RectTransform>();
            if (item == null) return;
            Canvas.ForceUpdateCanvases();
            var corners = new Vector3[4];
            item.GetWorldCorners(corners);
            var view = new Vector3[4];
            scroll.viewport.GetWorldCorners(view);
            var content = new Vector3[4];
            scroll.content.GetWorldCorners(content);
            var hidden = content[1].y - content[0].y - (view[1].y - view[0].y);
            if (hidden <= 0.01f) return;
            var shift = 0f;
            if (corners[1].y > view[1].y) shift = corners[1].y - view[1].y + 16f;
            else if (corners[0].y < view[0].y) shift = corners[0].y - view[0].y - 16f;
            if (Mathf.Abs(shift) < 0.01f) return;
            var normalized = scroll.verticalNormalizedPosition + shift / hidden;
            scroll.verticalNormalizedPosition = Mathf.Clamp01(normalized);
        }
    }
}
