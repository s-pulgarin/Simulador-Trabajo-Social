using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    public static class UiBuilder
    {
        public static Canvas CreateCanvas(string name)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        public static RectTransform Panel(Transform parent, string name)
        {
            var rect = Rect(parent, name);
            rect.gameObject.AddComponent<Image>().color = new Color(0.04f, 0.05f, 0.07f, 0.94f);
            return rect;
        }

        public static RectTransform Rect(Transform parent, string name)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            return rect;
        }

        public static void Place(RectTransform rect, Vector2 min, Vector2 max, float inset = 0f)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
        }

        public static TextMeshProUGUI Text(Transform parent, string value, float size = 28f)
        {
            var text = Rect(parent, "Text").gameObject.AddComponent<TextMeshProUGUI>();
            text.text = value;
            text.fontSize = size;
            text.color = Color.white;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.overflowMode = TextOverflowModes.Overflow;
            text.raycastTarget = false;
            text.richText = false;
            return text;
        }

        public static Button Button(Transform parent, string title, UnityAction selected)
        {
            var rect = Panel(parent, "Button");
            rect.GetComponent<Image>().color = new Color(0.16f, 0.19f, 0.24f, 1f);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = rect.GetComponent<Image>();
            button.onClick.AddListener(selected);
            var group = rect.gameObject.AddComponent<VerticalLayoutGroup>();
            group.padding = new RectOffset(12, 12, 6, 6);
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = false;
            group.childAlignment = TextAnchor.MiddleLeft;
            Text(rect, title);
            var layout = rect.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = 44f;
            layout.flexibleHeight = 0f;
            return button;
        }

        public static void FitButton(Button button)
        {
            button.GetComponent<LayoutElement>().preferredHeight = -1f;
        }

        public static ScrollRect ScrollList(Transform parent, string name)
        {
            var root = Panel(parent, name);
            var scroll = root.gameObject.AddComponent<ScrollRect>();
            var viewport = Rect(root, "Viewport");
            Place(viewport, Vector2.zero, Vector2.one);
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = Rect(viewport, "Content");
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = Vector2.one;
            content.pivot = new Vector2(0.5f, 1f);
            content.sizeDelta = Vector2.zero;
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(12, 12, 12, 12);
            layout.spacing = 8f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit =
                ContentSizeFitter.FitMode.PreferredSize;
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;
            return scroll;
        }

        public static Image[] Bar(Transform parent)
        {
            var root = Rect(parent, "Trust segments");
            root.gameObject.AddComponent<LayoutElement>().preferredHeight = 14f;
            var layout = root.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 8f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            var segments = new Image[5];
            for (var i = 0; i < segments.Length; i++)
                segments[i] = Panel(root, "Segment").GetComponent<Image>();
            return segments;
        }
    }
}
