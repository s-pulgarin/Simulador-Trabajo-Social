using TMPro;
using TrabajoSocial.Presentation.Interaction;
using UnityEngine;

namespace TrabajoSocial.Presentation.Ui
{
    public sealed class NotificationPresenter : UiPresenterBase, INotificationPresenter
    {
        [SerializeField, Min(1f)] float duration = 5f;
        RectTransform toast;
        TextMeshProUGUI message;
        float expires;

        protected override void BuildUi()
        {
            Root.GetComponentInParent<Canvas>().sortingOrder = 100;
            toast = UiBuilder.Panel(Root, "Notification");
            toast.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
            UiBuilder.Place(toast, new Vector2(0.2f, 0.78f), new Vector2(0.8f, 0.94f));
            var scroll = UiBuilder.ScrollList(toast, "Notification text");
            UiBuilder.Place((RectTransform)scroll.transform, Vector2.zero, Vector2.one);
            message = UiBuilder.Text(scroll.content, "");
            toast.gameObject.SetActive(false);
        }

        public void Show(string value)
        {
            ApplyTextScale(TextScale);
            message.text = value == "InsufficientTime"
                ? "Tiempo insuficiente: puedes cerrar el caso desde el informe final o el menú de pausa"
                : value;
            expires = Time.unscaledTime + duration;
            toast.gameObject.SetActive(true);
        }

        void Update()
        {
            if (toast.gameObject.activeSelf && Time.unscaledTime >= expires) toast.gameObject.SetActive(false);
        }

        protected override void OnDisable()
        {
            if (toast != null) toast.gameObject.SetActive(false);
            base.OnDisable();
        }
    }
}
