using TrabajoSocial.Application;
using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Audio;
using UnityEngine;

namespace TrabajoSocial.Presentation.Player
{
    [RequireComponent(typeof(CharacterController), typeof(PlayerInputReader))]
    public sealed class PlayerController : MonoBehaviour, IGameServicesConsumer, IAudioConsumer
    {
        [SerializeField] Camera viewCamera;
        [SerializeField] float speed = 3f;
        [SerializeField] float sprintMultiplier = 1.5f;
        [SerializeField] float sensitivity = 0.1f;
        [SerializeField] float gravity = -20f;
        CharacterController controller;
        PlayerInputReader input;
        GameServices services;
        IAudioService audioService = new NullAudioService();
        float stepTimer;
        int lastStep = -1;
        public void BindAudio(IAudioService value) => audioService = value ?? new NullAudioService();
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
            if (services == null || services.Modals.MovementBlocked || !controller.enabled)
            {
                stepTimer = 0f;
                return;
            }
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
            var actualMovement = controller.velocity;
            actualMovement.y = 0f;
            if (!controller.isGrounded || movement.sqrMagnitude < 0.01f || actualMovement.sqrMagnitude < 0.01f)
            {
                stepTimer = 0f;
                return;
            }
            stepTimer += Time.deltaTime * (input.Sprint ? sprintMultiplier : 1f);
            if (stepTimer < 0.5f) return;
            stepTimer %= 0.5f;
            var step = Random.Range(0, lastStep < 0 ? 4 : 3);
            if (lastStep >= 0 && step >= lastStep) step++;
            lastStep = step;
            audioService.PlayEffect((AudioCueId)((int)AudioCueId.Step1 + step));
        }

        void OnDisable() => stepTimer = 0f;

        public void Teleport(Vector3 position, Quaternion rotation)
        {
            var wasEnabled = controller.enabled;
            controller.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            verticalSpeed = 0f;
            stepTimer = 0f;
            pitch = 0f;
            if (viewCamera != null) viewCamera.transform.localRotation = Quaternion.identity;
            controller.enabled = wasEnabled;
            Physics.SyncTransforms();
        }

        public void OrientView(Vector3 direction)
        {
            if (direction.sqrMagnitude < 0.0001f) return;
            var rotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Euler(0f, rotation.eulerAngles.y, 0f);
            pitch = Mathf.Clamp(Mathf.DeltaAngle(0f, rotation.eulerAngles.x), -85f, 85f);
            if (viewCamera != null) viewCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }
}
