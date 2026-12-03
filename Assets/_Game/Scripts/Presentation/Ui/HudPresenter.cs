using TMPro;
using TrabajoSocial.Domain;
using TrabajoSocial.Presentation.Interaction;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class HudPresenter : UiPresenterBase
    {
        [SerializeField] Interactor interactor;
        TextMeshProUGUI clock;
        TextMeshProUGUI prompt;
        bool observingTarget;

        protected override void BuildUi()
        {
            clock = UiBuilder.Text(Root, "", 32f);
            UiBuilder.Place(clock.rectTransform, new Vector2(0.04f, 0.88f), new Vector2(0.4f, 0.96f));
            prompt = UiBuilder.Text(Root, "");
            prompt.alignment = TextAlignmentOptions.Center;
            UiBuilder.Place(prompt.rectTransform, new Vector2(0.2f, 0.12f), new Vector2(0.8f, 0.24f));
            var dot = UiBuilder.Text(Root, "·", 36f);
            dot.alignment = TextAlignmentOptions.Center;
            UiBuilder.Place(dot.rectTransform, new Vector2(0.49f, 0.47f), new Vector2(0.51f, 0.53f));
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
            clock.text = ClockFormatter.Format(snapshot.MinuteOfDay) +
                (snapshot.Status == CaseStatus.Closing ? "  |  Cierre del caso" : "");
        }

        void TargetChanged(IInteractable target)
        {
            prompt.text = target == null ? "" : "[E] " + target.Prompt;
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
