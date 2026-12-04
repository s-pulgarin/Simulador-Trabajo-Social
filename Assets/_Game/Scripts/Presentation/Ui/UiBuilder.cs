using TMPro;
using UnityEngine;
using TrabajoSocial.Presentation.Audio;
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

        public static RectTransform Rect(Transform parent, string name)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            return rect;
        }

        // Superficie redondeada genérica (compatibilidad con presenters existentes).
        public static RectTransform Panel(Transform parent, string name)
        {
            return Surface(parent, name, UiTheme.WithAlpha(UiTheme.PrimaryDeep, 0.94f));
        }

        public static RectTransform Surface(Transform parent, string name, Color color, bool rounded = true)
        {
            var rect = Rect(parent, name);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            if (rounded)
            {
                image.sprite = UiSprites.Rounded;
                image.type = Image.Type.Sliced;
            }
            return rect;
        }

        public static Image Outline(RectTransform parent, Color color, bool thick = false)
        {
            var rect = Rect(parent, "Outline");
            Place(rect, Vector2.zero, Vector2.one);
            rect.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = thick ? UiSprites.RingThick : UiSprites.Ring;
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        public static void Place(RectTransform rect, Vector2 min, Vector2 max, float inset = 0f)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
        }

        public static TextMeshProUGUI Text(Transform parent, string value, float size = UiTheme.Body,
            Color? color = null, bool bold = false)
        {
            var text = Rect(parent, "Text").gameObject.AddComponent<TextMeshProUGUI>();
            text.font = bold ? UiTheme.BoldFont : UiTheme.BodyFont;
            text.text = value;
            text.fontSize = size;
            text.color = color ?? UiTheme.OnDark;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.overflowMode = TextOverflowModes.Overflow;
            text.raycastTarget = false;
            text.richText = false;
            text.lineSpacing = 4f;
            return text;
        }

        public static VerticalLayoutGroup Column(RectTransform rect, float spacing = 8f, int padding = 0)
        {
            var group = rect.gameObject.AddComponent<VerticalLayoutGroup>();
            group.padding = new RectOffset(padding, padding, padding, padding);
            group.spacing = spacing;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = false;
            return group;
        }

        public static HorizontalLayoutGroup Row(RectTransform rect, float spacing = 12f,
            TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            var group = rect.gameObject.AddComponent<HorizontalLayoutGroup>();
            group.spacing = spacing;
            group.childAlignment = alignment;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = false;
            group.childForceExpandHeight = false;
            return group;
        }

        public static RectTransform RowOf(Transform parent, string name, float spacing = 12f,
            TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            var rect = Rect(parent, name);
            Row(rect, spacing, alignment);
            return rect;
        }

        public static RectTransform ColumnOf(Transform parent, string name, float spacing = 8f)
        {
            var rect = Rect(parent, name);
            Column(rect, spacing);
            return rect;
        }

        public static LayoutElement Size(Component target, float width = -1f, float height = -1f,
            float flexibleWidth = -1f, float flexibleHeight = -1f)
        {
            var layout = target.GetComponent<LayoutElement>() ?? target.gameObject.AddComponent<LayoutElement>();
            if (width >= 0f)
            {
                layout.preferredWidth = width;
                if (flexibleWidth < 0f) layout.flexibleWidth = 0f;
            }
            if (height >= 0f) layout.preferredHeight = height;
            if (flexibleWidth >= 0f) layout.flexibleWidth = flexibleWidth;
            if (flexibleHeight >= 0f) layout.flexibleHeight = flexibleHeight;
            return layout;
        }

        public static void Fit(Component target, bool horizontal = true, bool vertical = true)
        {
            var fitter = target.GetComponent<ContentSizeFitter>() ?? target.gameObject.AddComponent<ContentSizeFitter>();
            if (horizontal) fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            if (vertical) fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        public static Image Icon(Transform parent, UiIcon icon, float size, Color color)
        {
            var rect = Rect(parent, "Icon " + icon);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = UiSprites.Icon(icon);
            image.color = color;
            image.raycastTarget = false;
            Size(rect, size, size);
            var layout = rect.GetComponent<LayoutElement>();
            layout.minWidth = size;
            layout.minHeight = size;
            return image;
        }

        public static RectTransform Divider(Transform parent, Color color, float height = 2f)
        {
            var rect = Surface(parent, "Divider", color, false);
            rect.GetComponent<Image>().raycastTarget = false;
            var layout = Size(rect, -1f, height);
            layout.minHeight = height;
            return rect;
        }

        public static RectTransform Spacer(Transform parent, float height)
        {
            var rect = Rect(parent, "Spacer");
            var layout = Size(rect, -1f, height);
            layout.minHeight = height;
            return rect;
        }

        // Etiqueta compacta (estado, tipo de evidencia...). Devuelve el texto para ajustes finos.
        public static TextMeshProUGUI Chip(Transform parent, string value, Color background, Color textColor,
            UiIcon icon = UiIcon.None)
        {
            var chip = Surface(parent, "Chip", background);
            var row = Row(chip, 8f, TextAnchor.MiddleCenter);
            row.padding = new RectOffset(icon == UiIcon.None ? 14 : 10, 14, 4, 4);
            if (icon != UiIcon.None) Icon(chip, icon, 22f, textColor);
            var text = Text(chip, value, UiTheme.Caption, textColor, true);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.characterSpacing = 2f;
            chip.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            return text;
        }

        public static Button Button(Transform parent, string title, UnityAction selected,
            UiButtonKind kind = UiButtonKind.Secondary)
        {
            var button = UiButton.Create(parent, kind);
            button.onClick.AddListener(selected);
            var group = Column(button.GetComponent<RectTransform>(), 0f);
            if (title == "Confirmar" || title == "Presentar informe" || title == "Comenzar intervención")
                button.ClickCue = AudioCueId.UiConfirm;
            var big = kind == UiButtonKind.Menu;
            group.padding = new RectOffset(big ? 28 : 24, 24, big ? 12 : 10, big ? 12 : 10);
            group.childAlignment = kind == UiButtonKind.Primary || kind == UiButtonKind.Danger || kind == UiButtonKind.Secondary ||
                kind == UiButtonKind.PaperSecondary || kind == UiButtonKind.Tab ? TextAnchor.MiddleCenter :
                TextAnchor.MiddleLeft;
            var bold = kind == UiButtonKind.Primary || kind == UiButtonKind.Danger || kind == UiButtonKind.Tab;
            var text = Text(button.transform, title, big ? UiTheme.Subheading + 4f : kind == UiButtonKind.Primary ? UiTheme.Body : UiTheme.Body - 2f,
                UiTheme.OnDark, bold);
            if (group.childAlignment == TextAnchor.MiddleCenter) text.alignment = TextAlignmentOptions.Center;
            button.RegisterLabel(text);
            var layout = button.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = big ? 68f : 54f;
            layout.flexibleHeight = 0f;
            return button;
        }

        // Botón vacío con diseño vertical para componer tarjetas (se añaden textos con AddLabel).
        public static UiButton CardButton(Transform parent, UiButtonKind kind, UnityAction selected)
        {
            var button = UiButton.Create(parent, kind);
            button.onClick.AddListener(selected);
            var group = Column(button.GetComponent<RectTransform>(), 6f);
            group.padding = new RectOffset(28, 22, 16, 16);
            var layout = button.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = 54f;
            layout.flexibleHeight = 0f;
            return button;
        }

        public static TextMeshProUGUI Label(UiButton button, Transform parent, string value, float size,
            bool bold = false, bool register = true)
        {
            var text = Text(parent, value, size, UiTheme.Ink, bold);
            if (register) button.RegisterLabel(text);
            return text;
        }

        public static void FitButton(Button button)
        {
            // La altura la fija el contenido (crece con la escala de texto) salvo que se indique otra con Size.
        }

        public static ScrollRect ScrollList(Transform parent, string name, int padding = 16, float spacing = 10f)
        {
            var root = Rect(parent, name);
            var catcher = root.gameObject.AddComponent<Image>();
            catcher.color = Color.clear;
            var scroll = root.gameObject.AddComponent<ScrollRect>();
            var viewport = Rect(root, "Viewport");
            Place(viewport, Vector2.zero, Vector2.one);
            viewport.offsetMax = new Vector2(-14f, 0f);
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = Rect(viewport, "Content");
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = Vector2.one;
            content.pivot = new Vector2(0.5f, 1f);
            content.sizeDelta = Vector2.zero;
            var layout = Column(content, spacing, padding);
            layout.childAlignment = TextAnchor.UpperLeft;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit =
                ContentSizeFitter.FitMode.PreferredSize;
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 45f;
            BuildScrollbar(root, scroll);
            root.gameObject.AddComponent<UiAutoScroll>().Bind(scroll);
            return scroll;
        }

        static void BuildScrollbar(RectTransform root, ScrollRect scroll)
        {
            var track = Surface(root, "Scrollbar", UiTheme.WithAlpha(UiTheme.Ink, 0.12f));
            track.anchorMin = new Vector2(1f, 0f);
            track.anchorMax = Vector2.one;
            track.pivot = new Vector2(1f, 0.5f);
            track.sizeDelta = new Vector2(8f, -8f);
            track.anchoredPosition = new Vector2(-2f, 0f);
            var bar = track.gameObject.AddComponent<Scrollbar>();
            var area = Rect(track, "Sliding Area");
            Place(area, Vector2.zero, Vector2.one);
            var handle = Surface(area, "Handle", UiTheme.Secondary);
            Place(handle, Vector2.zero, Vector2.one);
            bar.handleRect = handle;
            bar.targetGraphic = handle.GetComponent<Image>();
            bar.direction = Scrollbar.Direction.BottomToTop;
            scroll.verticalScrollbar = bar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            scroll.verticalScrollbarSpacing = 0f;
        }

        public static Image[] Bar(Transform parent)
        {
            var root = Rect(parent, "Trust segments");
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.preferredHeight = 8f;
            layout.preferredWidth = 180f;
            var row = root.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 5f;
            row.childControlWidth = true;
            row.childControlHeight = true;
            row.childForceExpandWidth = true;
            var segments = new Image[5];
            for (var i = 0; i < segments.Length; i++)
                segments[i] = Surface(root, "Segment", UiTheme.WithAlpha(UiTheme.Paper, 0.2f))
                    .GetComponent<Image>();
            return segments;
        }
    }
}
