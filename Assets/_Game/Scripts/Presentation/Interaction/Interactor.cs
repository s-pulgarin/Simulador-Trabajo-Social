using System;
using TrabajoSocial.Application;
using TrabajoSocial.Presentation.Audio;
using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Player;
using UnityEngine;

namespace TrabajoSocial.Presentation.Interaction
{
    public sealed class Interactor : MonoBehaviour, IGameServicesConsumer, IAudioConsumer
    {
        [SerializeField] Camera viewCamera;
        [SerializeField] PlayerInputReader input;
        [SerializeField] float maximumDistance = 2.5f;
        [SerializeField] LayerMask layers = ~0;
        GameServices services;
        IAudioService audioService = new NullAudioService();
        public void BindAudio(IAudioService value) => audioService = value ?? new NullAudioService();
        readonly Collider[] overlapBuffer = new Collider[16];
        public IInteractable CurrentTarget { get; private set; }
        public event Action<IInteractable> TargetChanged;
        public void Bind(GameServices services) => this.services = services;

        void Update()
        {
            IInteractable target = null;
            if (services != null && !services.Modals.MovementBlocked && viewCamera != null)
            {
                // El rayo exacto manda (apuntar a la puerta tras una mesa con documentos); la esfera solo asiste si el rayo no encuentra nada.
                var origin = viewCamera.transform.position;
                if (Physics.Raycast(origin, viewCamera.transform.forward, out var exact, maximumDistance,
                    layers, QueryTriggerInteraction.Ignore))
                    target = Resolve(exact);
                if (target == null && TryHit(out var hit)) target = Resolve(hit);
            }
            SetTarget(target);
            if (target != null && input != null && input.InteractPressed)
            {
                target.Interact();
                audioService.PlayEffect(AudioCueId.Interact);
            }
        }

        static IInteractable Resolve(RaycastHit hit)
        {
            foreach (var behaviour in hit.collider.GetComponentsInParent<MonoBehaviour>())
            {
                if (!(behaviour is IInteractable candidate) || !candidate.CanInteract) continue;
                if (candidate is IRevealable revealable && !revealable.IsRevealed) continue;
                return candidate;
            }
            return null;
        }

        bool TryHit(out RaycastHit hit)
        {
            var origin = viewCamera.transform.position;
            var direction = viewCamera.transform.forward;
            const float radius = 0.25f;
            var count = Physics.OverlapSphereNonAlloc(origin, radius, overlapBuffer,
                layers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
            {
                if (overlapBuffer[i].transform.IsChildOf(transform)) continue;
                return Physics.Raycast(origin, direction, out hit, maximumDistance,
                    layers, QueryTriggerInteraction.Ignore);
            }
            return Physics.SphereCast(origin, radius, direction, out hit, maximumDistance,
                layers, QueryTriggerInteraction.Ignore);
        }

        void SetTarget(IInteractable target)
        {
            if (ReferenceEquals(CurrentTarget, target)) return;
            CurrentTarget = target;
            TargetChanged?.Invoke(target);
        }

        void OnDisable() => SetTarget(null);
    }
}
