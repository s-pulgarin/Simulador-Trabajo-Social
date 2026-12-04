using System.Collections.Generic;
using TMPro;
using System;
using TrabajoSocial.Presentation.Audio;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    public enum UiButtonKind { Primary, Secondary, PaperSecondary, Menu, Card, Tab, Option, Danger, Ghost }

    struct UiButtonLook
    {
        public Color Back, BackHover, BackPressed, BackToggled, BackDisabled;
        public Color Text, TextToggled, TextDisabled;
        public Color Ring, RingHover, RingToggled, Focus;
        public Color Bar;
        public bool BarOnTop;
        public bool BarWhenToggledOnly;
    }

    // Botón con estados propios: normal, hover, pulsado, foco (teclado), seleccionado (toggle) y deshabilitado.
    public sealed class UiButton : Button
    {
        // Evento específico: los botones dinámicos no necesitan resolver el composition root.
        public static event Action<AudioCueId> Activated;
        public AudioCueId ClickCue { get; set; } = AudioCueId.UiClick;

        public override void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && IsActive() && IsInteractable())
                Activated?.Invoke(ClickCue);
            base.OnPointerClick(eventData);
        }

        public override void OnSubmit(BaseEventData eventData)
        {
            if (IsActive() && IsInteractable()) Activated?.Invoke(ClickCue);
            base.OnSubmit(eventData);
        }

        Image back;
        Image ring;
        Image bar;
        UiButtonKind kind;
        UiButtonLook look;
        bool toggled;
        readonly List<TMP_Text> labels = new List<TMP_Text>();

        public bool Toggled
        {
            get => toggled;
            set
            {
                toggled = value;
                Apply(currentSelectionState);
            }
        }

        SelectionState currentSelectionState = SelectionState.Normal;

        public static UiButton Create(Transform parent, UiButtonKind kind)
        {
            var rect = UiBuilder.Rect(parent, "Button");
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = UiSprites.Rounded;
            image.type = Image.Type.Sliced;
            var button = rect.gameObject.AddComponent<UiButton>();
            button.kind = kind;
            button.look = LookFor(kind);
            button.back = image;
            button.targetGraphic = image;
            button.transition = Transition.None;
            var navigation = button.navigation;
            navigation.mode = Navigation.Mode.Automatic;
            button.navigation = navigation;
            button.ring = Overlay(rect, "Ring", UiSprites.Ring, Image.Type.Sliced);
            button.bar = Overlay(rect, "Bar", UiSprites.Square, Image.Type.Simple);
            var bar = button.bar.rectTransform;
            if (button.look.BarOnTop)
            {
                bar.anchorMin = new Vector2(0f, 1f);
                bar.anchorMax = Vector2.one;
                bar.pivot = new Vector2(0.5f, 1f);
                bar.sizeDelta = new Vector2(0f, 5f);
            }
            else
            {
                bar.anchorMin = Vector2.zero;
                bar.anchorMax = new Vector2(0f, 1f);
                bar.pivot = new Vector2(0f, 0.5f);
                bar.sizeDelta = new Vector2(6f, 0f);
            }
            button.Apply(SelectionState.Normal);
            return button;
        }

        static Image Overlay(RectTransform parent, string name, Sprite sprite, Image.Type type)
        {
            var rect = UiBuilder.Rect(parent, name);
            UiBuilder.Place(rect, Vector2.zero, Vector2.one);
            rect.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = type;
            image.raycastTarget = false;
            return image;
        }

        public void RegisterLabel(TMP_Text text)
        {
            if (!labels.Contains(text)) labels.Add(text);
            Apply(currentSelectionState);
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            currentSelectionState = state;
            if (back != null) Apply(state);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (back != null) Apply(currentSelectionState);
        }

        void Apply(SelectionState state)
        {
            if (back == null || ring == null || bar == null) return;
            var disabled = !IsInteractable();
            var hover = state == SelectionState.Highlighted;
            var pressed = state == SelectionState.Pressed;
            var focus = state == SelectionState.Selected;
            var background = disabled ? look.BackDisabled : pressed ? look.BackPressed :
                toggled ? look.BackToggled : hover || focus ? look.BackHover : look.Back;
            var outline = disabled ? UiTheme.WithAlpha(look.Ring, look.Ring.a * 0.4f) :
                focus ? look.Focus : toggled ? look.RingToggled : hover || pressed ? look.RingHover : look.Ring;
            var text = disabled ? look.TextDisabled : toggled ? look.TextToggled : look.Text;
            back.color = background;
            ring.color = outline;
            ring.enabled = outline.a > 0.01f;
            var showBar = !disabled && (toggled || (!look.BarWhenToggledOnly && (hover || focus || pressed)));
            bar.enabled = showBar;
            bar.color = look.Bar;
            foreach (var label in labels)
                if (label != null) label.color = text;
        }

        protected override void OnDidApplyAnimationProperties()
        {
            base.OnDidApplyAnimationProperties();
            Apply(currentSelectionState);
        }

        public UiButtonKind Kind => kind;

        static UiButtonLook LookFor(UiButtonKind kind)
        {
            var clear = new Color(0f, 0f, 0f, 0f);
            switch (kind)
            {
                case UiButtonKind.Primary:
                    return new UiButtonLook
                    {
                        Back = UiTheme.Accent, BackHover = Hex("E4BB86"), BackPressed = Hex("BD8D52"),
                        BackToggled = UiTheme.Accent, BackDisabled = Hex("6E7F82"),
                        Text = UiTheme.Ink, TextToggled = UiTheme.Ink, TextDisabled = Hex("B2BEC0"),
                        Ring = clear, RingHover = clear, RingToggled = clear, Focus = UiTheme.Paper, Bar = clear
                    };
                case UiButtonKind.Danger:
                    return new UiButtonLook
                    {
                        Back = UiTheme.Alert, BackHover = Hex("B9615B"), BackPressed = Hex("8A3A36"),
                        BackToggled = UiTheme.Alert, BackDisabled = Hex("8E6F6D"),
                        Text = UiTheme.Paper, TextToggled = UiTheme.Paper, TextDisabled = Hex("D8C7C5"),
                        Ring = clear, RingHover = clear, RingToggled = clear, Focus = UiTheme.Paper, Bar = clear
                    };
                case UiButtonKind.Menu:
                    return new UiButtonLook
                    {
                        Back = clear, BackHover = UiTheme.WithAlpha(UiTheme.Paper, 0.12f),
                        BackPressed = UiTheme.WithAlpha(UiTheme.Paper, 0.2f),
                        BackToggled = UiTheme.WithAlpha(UiTheme.Paper, 0.16f),
                        BackDisabled = clear, Text = UiTheme.OnDark, TextToggled = UiTheme.Accent,
                        TextDisabled = UiTheme.WithAlpha(UiTheme.OnDark, 0.4f),
                        Ring = clear, RingHover = clear, RingToggled = clear, Focus = clear, Bar = UiTheme.Accent
                    };
                case UiButtonKind.Option:
                    return new UiButtonLook
                    {
                        Back = UiTheme.WithAlpha(UiTheme.Paper, 0.07f),
                        BackHover = UiTheme.WithAlpha(UiTheme.Paper, 0.17f),
                        BackPressed = UiTheme.WithAlpha(UiTheme.Accent, 0.3f),
                        BackToggled = UiTheme.WithAlpha(UiTheme.Accent, 0.25f),
                        BackDisabled = UiTheme.WithAlpha(UiTheme.Paper, 0.03f),
                        Text = UiTheme.OnDark, TextToggled = UiTheme.OnDark,
                        TextDisabled = UiTheme.WithAlpha(UiTheme.OnDark, 0.4f),
                        Ring = UiTheme.WithAlpha(UiTheme.Paper, 0.18f), RingHover = UiTheme.Accent,
                        RingToggled = UiTheme.Accent, Focus = UiTheme.Accent, Bar = UiTheme.Accent
                    };
                case UiButtonKind.Card:
                    return new UiButtonLook
                    {
                        Back = UiTheme.PaperCard, BackHover = Color.white, BackPressed = UiTheme.PaperDark,
                        BackToggled = UiTheme.AccentTint, BackDisabled = UiTheme.PaperDark,
                        Text = UiTheme.Ink, TextToggled = UiTheme.Ink, TextDisabled = UiTheme.InkSoft,
                        Ring = UiTheme.PaperLine, RingHover = UiTheme.Secondary, RingToggled = UiTheme.Accent,
                        Focus = UiTheme.Primary, Bar = UiTheme.Accent, BarWhenToggledOnly = true
                    };
                case UiButtonKind.Tab:
                    return new UiButtonLook
                    {
                        Back = UiTheme.PaperDark, BackHover = Hex("EFE9DA"), BackPressed = Hex("DAD2BE"),
                        BackToggled = UiTheme.Paper, BackDisabled = UiTheme.PaperDark,
                        Text = UiTheme.InkSoft, TextToggled = UiTheme.Primary, TextDisabled = UiTheme.InkSoft,
                        Ring = UiTheme.PaperLine, RingHover = UiTheme.PaperLine, RingToggled = UiTheme.PaperLine,
                        Focus = UiTheme.Primary, Bar = UiTheme.Accent, BarOnTop = true, BarWhenToggledOnly = true
                    };
                case UiButtonKind.PaperSecondary:
                    return new UiButtonLook
                    {
                        Back = UiTheme.PaperCard, BackHover = Color.white, BackPressed = UiTheme.PaperDark,
                        BackToggled = UiTheme.AccentTint, BackDisabled = UiTheme.PaperDark,
                        Text = UiTheme.Primary, TextToggled = UiTheme.Primary, TextDisabled = UiTheme.InkSoft,
                        Ring = UiTheme.Secondary, RingHover = UiTheme.Primary, RingToggled = UiTheme.Accent,
                        Focus = UiTheme.Primary, Bar = clear
                    };
                case UiButtonKind.Ghost:
                    return new UiButtonLook
                    {
                        Back = clear, BackHover = UiTheme.WithAlpha(UiTheme.Paper, 0.12f),
                        BackPressed = UiTheme.WithAlpha(UiTheme.Paper, 0.2f),
                        BackToggled = UiTheme.WithAlpha(UiTheme.Paper, 0.16f), BackDisabled = clear,
                        Text = UiTheme.OnDarkSoft, TextToggled = UiTheme.Accent,
                        TextDisabled = UiTheme.WithAlpha(UiTheme.OnDark, 0.3f),
                        Ring = clear, RingHover = UiTheme.WithAlpha(UiTheme.Paper, 0.4f),
                        RingToggled = UiTheme.Accent, Focus = UiTheme.Accent, Bar = clear
                    };
                default:
                    return new UiButtonLook
                    {
                        Back = UiTheme.WithAlpha(UiTheme.Paper, 0.08f),
                        BackHover = UiTheme.WithAlpha(UiTheme.Paper, 0.18f),
                        BackPressed = UiTheme.WithAlpha(UiTheme.Paper, 0.27f),
                        BackToggled = UiTheme.WithAlpha(UiTheme.Accent, 0.25f),
                        BackDisabled = UiTheme.WithAlpha(UiTheme.Paper, 0.04f),
                        Text = UiTheme.OnDark, TextToggled = UiTheme.OnDark,
                        TextDisabled = UiTheme.WithAlpha(UiTheme.OnDark, 0.4f),
                        Ring = UiTheme.WithAlpha(UiTheme.Paper, 0.32f), RingHover = UiTheme.Accent,
                        RingToggled = UiTheme.Accent, Focus = UiTheme.Accent, Bar = clear
                    };
            }
        }

        static Color Hex(string value) => UiTheme.Hex(value);
    }
}
