using TMPro;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Interaction;
using UnityEngine;
using UnityEngine.UI;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class HudPresenter : UiPresenterBase
    {
        [SerializeField] Interactor interactor;
        TextMeshProUGUI clock;
        GameObject closing;
        TextMeshProUGUI prompt;
        GameObject promptPill;
        bool observingTarget;

        protected override void BuildUi()
        {
            var clockPill = UiBuilder.Surface(Root, "Reloj", UiTheme.WithAlpha(UiTheme.PrimaryDeep, 0.82f));
            Corner(clockPill, new Vector2(0f, 1f), new Vector2(40f, -36f));
            var row = UiBuilder.Row(clockPill, 12f, TextAnchor.MiddleCenter);
            row.padding = new RectOffset(20, 24, 10, 10);
            UiBuilder.Icon(clockPill, UiIcon.Clock, 34f, UiTheme.Accent);
            clock = UiBuilder.Text(clockPill, "", UiTheme.Subheading + 2f, UiTheme.Paper, true);
            clock.textWrappingMode = TextWrappingModes.NoWrap;
            UiBuilder.Fit(clockPill);
            var banner = UiBuilder.Rect(Root, "Cierre");
            Corner(banner, new Vector2(0f, 1f), new Vector2(40f, -112f));
            UiBuilder.Row(banner, 0f);
            UiBuilder.Chip(banner, "Cierre del caso", UiTheme.Accent, UiTheme.Ink, UiIcon.Exclaim);
            UiBuilder.Fit(banner);
            closing = banner.gameObject;
            closing.SetActive(false);

            var hints = UiBuilder.RowOf(Root, "Atajos", 14f);
            Corner(hints, new Vector2(1f, 1f), new Vector2(-40f, -36f));
            Hint(hints, "Tab", "Expediente");
            Hint(hints, "Esc", "Pausa");
            UiBuilder.Fit(hints);

            var dot = UiBuilder.Icon(Root, UiIcon.Dot, 10f, UiTheme.WithAlpha(UiTheme.Paper, 0.8f));
            dot.rectTransform.anchorMin = dot.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            dot.rectTransform.sizeDelta = new Vector2(10f, 10f);
            dot.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var shadow = dot.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            shadow.effectDistance = new Vector2(1.5f, -1.5f);

            var pill = UiBuilder.Surface(Root, "Interacción", UiTheme.WithAlpha(UiTheme.PrimaryDeep, 0.88f));
            Corner(pill, new Vector2(0.5f, 0f), new Vector2(0f, 150f));
            var pillRow = UiBuilder.Row(pill, 16f, TextAnchor.MiddleCenter);
            pillRow.padding = new RectOffset(14, 28, 12, 12);
            var key = UiBuilder.Surface(pill, "Tecla", UiTheme.Accent);
            UiBuilder.Size(key, 48f, 48f).minWidth = 48f;
            var letter = UiBuilder.Text(key, "E", UiTheme.Subheading, UiTheme.Ink, true);
            letter.alignment = TextAlignmentOptions.Center;
            UiBuilder.Place(letter.rectTransform, Vector2.zero, Vector2.one);
            prompt = UiBuilder.Text(pill, "", UiTheme.Body, UiTheme.Paper, true);
            prompt.textWrappingMode = TextWrappingModes.NoWrap;
            UiBuilder.Fit(pill);
            promptPill = pill.gameObject;
            promptPill.SetActive(false);
        }

        static void Corner(RectTransform rect, Vector2 anchor, Vector2 offset)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(anchor.x, anchor.y);
            rect.anchoredPosition = offset;
        }

        static void Hint(Transform parent, string key, string label)
        {
            var chip = UiBuilder.Surface(parent, "Atajo", UiTheme.WithAlpha(UiTheme.PrimaryDeep, 0.7f));
            var row = UiBuilder.Row(chip, 10f, TextAnchor.MiddleCenter);
            row.padding = new RectOffset(10, 16, 8, 8);
            var cap = UiBuilder.Surface(chip, "Tecla", UiTheme.WithAlpha(UiTheme.Paper, 0.9f));
            UiBuilder.Size(cap, -1f, 32f).minWidth = 40f;
            var cl = UiBuilder.Column(cap, 0f, 0);
            cl.padding = new RectOffset(10, 10, 0, 0);
            cl.childAlignment = TextAnchor.MiddleCenter;
            var keyText = UiBuilder.Text(cap, key, UiTheme.Caption, UiTheme.Ink, true);
            keyText.textWrappingMode = TextWrappingModes.NoWrap;
            keyText.alignment = TextAlignmentOptions.Center;
            var text = UiBuilder.Text(chip, label, UiTheme.Small, UiTheme.Paper);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            UiBuilder.Fit(chip);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (interactor == null || observingTarget) return;
            interactor.TargetChanged += TargetChanged;
            observingTarget = true;
            TargetChanged(interactor.CurrentTarget);
        }

        protected override void StateChanged(CaseSnapshot snapshot)
        {
            clock.text = ClockFormatter.Format(snapshot.MinuteOfDay);
            closing.SetActive(snapshot.Status == CaseStatus.Closing);
        }

        void TargetChanged(IInteractable target)
        {
            prompt.text = target == null ? "" : target.Prompt;
            promptPill.SetActive(target != null);
        }

        protected override void ModalChanged()
        {
            Root.gameObject.SetActive(Services == null || !Services.Modals.MovementBlocked);
            if (interactor != null) TargetChanged(interactor.CurrentTarget);
        }

        protected override void OnDisable()
        {
            if (observingTarget && interactor != null) interactor.TargetChanged -= TargetChanged;
            observingTarget = false;
            base.OnDisable();
        }
    }
}
