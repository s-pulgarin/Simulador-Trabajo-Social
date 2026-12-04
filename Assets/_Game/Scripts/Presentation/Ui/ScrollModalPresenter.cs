using System.Collections.Generic;
using System.Linq;
using TMPro;
using TrabajoSocial.Application;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Composition;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    // Modal con cabecera, subcabecera (pestañas), cuerpo con scroll y barra de acciones inferior.
    public abstract class ScrollModalPresenter : ModalPresenterBase, IGameContextConsumer
    {
        int focusIndex = -1;
        protected RectTransform Content { get; set; }
        protected RectTransform Header { get; private set; }
        protected RectTransform SubHeader { get; private set; }
        protected RectTransform Footer { get; private set; }
        protected ScrollRect Scroll { get; private set; }
        protected GameBootstrapper Bootstrapper { get; private set; }
        protected virtual float HeaderHeight => 0f;
        protected virtual float SubHeaderHeight => 0f;
        protected virtual float FooterHeight => 0f;
        protected virtual int ContentPadding => 36;
        protected virtual float ContentSpacing => 12f;

        public virtual void BindContext(GameBootstrapper root) => Bootstrapper = root;

        protected override void BuildPanel()
        {
            var header = HeaderHeight;
            var sub = SubHeaderHeight;
            var footer = FooterHeight;
            if (header > 0f)
            {
                Header = UiBuilder.Surface(Panel, "Header", Skin.HeaderBand, false);
                Stretch(Header, true, header, 0f);
                var row = UiBuilder.Row(Header, 16f);
                row.padding = new RectOffset(40, 36, 0, 0);
            }
            if (sub > 0f)
            {
                SubHeader = UiBuilder.Surface(Panel, "SubHeader", UiTheme.PaperDark, false);
                Stretch(SubHeader, true, sub, header);
                var row = UiBuilder.Row(SubHeader, 4f, TextAnchor.LowerLeft);
                row.padding = new RectOffset(32, 32, 14, 0);
                row.childForceExpandWidth = true;
                row.childForceExpandHeight = true;
            }
            Scroll = UiBuilder.ScrollList(Panel, "Contenido", ContentPadding, ContentSpacing);
            var rect = (RectTransform)Scroll.transform;
            UiBuilder.Place(rect, Vector2.zero, Vector2.one);
            rect.offsetMin = new Vector2(0f, footer);
            rect.offsetMax = new Vector2(0f, -(header + sub));
            Content = Scroll.content;
            if (footer > 0f)
            {
                Footer = UiBuilder.Surface(Panel, "Footer", Skin.FooterBand, false);
                Stretch(Footer, false, footer, 0f);
                var row = UiBuilder.Row(Footer, 16f, TextAnchor.MiddleRight);
                row.padding = new RectOffset(40, 40, 12, 12);
                row.childForceExpandHeight = true;
            }
        }

        static void Stretch(RectTransform rect, bool top, float height, float offset)
        {
            rect.anchorMin = new Vector2(0f, top ? 1f : 0f);
            rect.anchorMax = new Vector2(1f, top ? 1f : 0f);
            rect.pivot = new Vector2(0.5f, top ? 1f : 0f);
            rect.sizeDelta = new Vector2(0f, height);
            rect.anchoredPosition = new Vector2(0f, top ? -offset : offset);
        }

        protected abstract void Render();

        public override void Open()
        {
            focusIndex = -1;
            base.Open();
            if (!IsOpen) return;
            Refresh();
            SelectDefault();
        }

        protected void Refresh()
        {
            RememberFocus();
            Clear(Content);
            if (Header != null) Clear(Header);
            if (SubHeader != null) Clear(SubHeader);
            if (Footer != null) Clear(Footer);
            Render();
            ApplyTextScale(TextScale);
            RestoreFocus();
        }

        // Título en cabecera: barra de acento + texto; devuelve el contenedor para añadir acciones a la derecha.
        protected void HeaderTitle(string title, string overline = null)
        {
            if (Header == null) return;
            UiBuilder.Surface(Header, "Accent", UiTheme.Accent, false).gameObject.AddComponent<LayoutElement>()
                .preferredWidth = 6f;
            var accent = Header.GetChild(Header.childCount - 1).GetComponent<LayoutElement>();
            accent.preferredHeight = overline == null ? 44f : 62f;
            var column = UiBuilder.ColumnOf(Header, "Título", 0f);
            UiBuilder.Size(column, -1f, -1f, 1f);
            if (overline != null)
            {
                var small = UiBuilder.Text(column, overline, UiTheme.Caption, UiTheme.Accent, true);
                small.characterSpacing = 6f;
                small.fontStyle = FontStyles.UpperCase;
            }
            UiBuilder.Text(column, title, UiTheme.Title - 6f, Skin.HeaderText, true);
        }

        protected UiButton HeaderButton(string label, UnityAction action,
            UiButtonKind kind = UiButtonKind.Secondary)
        {
            var button = (UiButton)UiBuilder.Button(Header, label, action, kind);
            UiBuilder.Size(button, 250f, 54f);
            return button;
        }

        protected UiButton FooterButton(string label, UnityAction action, UiButtonKind kind)
        {
            var button = (UiButton)UiBuilder.Button(Footer, label, action, kind);
            UiBuilder.Size(button, 300f, 60f);
            return button;
        }

        protected TextMeshProUGUI Write(string value, UiText role = UiText.Body, Color? color = null)
        {
            return Skin.Write(Content, value, role, color);
        }

        protected void RememberFocus()
        {
            focusIndex = -1;
            var system = EventSystem.current;
            var selected = system != null ? system.currentSelectedGameObject : null;
            if (selected == null || Panel == null || !selected.transform.IsChildOf(Panel)) return;
            var list = Focusable();
            focusIndex = list.FindIndex(item => item != null && item.gameObject == selected);
        }

        protected void RestoreFocus()
        {
            var system = EventSystem.current;
            if (focusIndex < 0 || system == null) return;
            var list = Focusable();
            if (list.Count > 0) system.SetSelectedGameObject(list[Mathf.Min(focusIndex, list.Count - 1)].gameObject);
        }

        void SelectDefault()
        {
            var system = EventSystem.current;
            if (system == null) return;
            var primary = Focusable().OfType<UiButton>().FirstOrDefault(button => button.Kind == UiButtonKind.Primary);
            if (primary != null) system.SetSelectedGameObject(primary.gameObject);
        }

        List<Selectable> Focusable()
        {
            return Panel.GetComponentsInChildren<Selectable>(false)
                .Where(item => item.IsInteractable() && !(item is Scrollbar) && item.gameObject.activeInHierarchy)
                .ToList();
        }

        protected override void StateChanged(CaseSnapshot snapshot)
        {
            if (IsOpen) Refresh();
        }

        protected void Execute(ICaseCommand command)
        {
            var result = Services.Session.Execute(command);
            if (!result.Success) NotifyError(result.Error);
        }
    }
}
