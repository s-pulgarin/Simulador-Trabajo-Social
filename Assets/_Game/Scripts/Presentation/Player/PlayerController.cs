using TrabajoSocial.Application;
using TrabajoSocial.Presentation.Composition;
using UnityEngine;

namespace TrabajoSocial.Presentation.Player
{
    [RequireComponent(typeof(CharacterController), typeof(PlayerInputReader))]
    public sealed class PlayerController : MonoBehaviour, IGameServicesConsumer
    {
        [SerializeField] Camera viewCamera;
        [SerializeField] float speed = 3f;
        [SerializeField] float sprintMultiplier = 1.5f;
        [SerializeField] float sensitivity = 0.1f;
        [SerializeField] float gravity = -20f;
        CharacterController controller;
        PlayerInputReader input;
        GameServices services;
        float verticalSpeed;
        float pitch;
        public Camera ViewCamera => viewCamera;
        public void Bind(GameServices services) => this.services = services;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = GetComponent<PlayerInputReader>();
            if (viewCamera == null) viewCamera = GetComponentInChildren<Camera>();
        }

        void Update()
        {
            if (services == null || services.Modals.MovementBlocked || !controller.enabled) return;
            if (viewCamera != null)
            {
                var delta = input.Look * sensitivity;
                transform.Rotate(0f, delta.x, 0f);
                pitch = Mathf.Clamp(pitch - delta.y, -85f, 85f);
                viewCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }
            var movement = Vector2.ClampMagnitude(input.Move, 1f);
            var velocity = (transform.right * movement.x + transform.forward * movement.y) * speed;
            if (input.Sprint) velocity *= sprintMultiplier;
            if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
            verticalSpeed += gravity * Time.deltaTime;
            velocity.y = verticalSpeed;
            controller.Move(velocity * Time.deltaTime);
        }

        public void Teleport(Vector3 position, Quaternion rotation)
        {
            var wasEnabled = controller.enabled;
            controller.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            verticalSpeed = 0f;
            pitch = 0f;
            if (viewCamera != null) viewCamera.transform.localRotation = Quaternion.identity;
            controller.enabled = wasEnabled;
            Physics.SyncTransforms();
        }
    }
}
