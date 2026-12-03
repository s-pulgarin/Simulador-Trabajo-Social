using System;
using TrabajoSocial.Application;
using TrabajoSocial.Presentation.Composition;
using TrabajoSocial.Presentation.Player;
using UnityEngine;

namespace TrabajoSocial.Presentation.Interaction
{
    public sealed class Interactor : MonoBehaviour, IGameServicesConsumer
    {
        [SerializeField] Camera viewCamera;
        [SerializeField] PlayerInputReader input;
        [SerializeField] float maximumDistance = 2.5f;
        [SerializeField] LayerMask layers = ~0;
        GameServices services;
        public IInteractable CurrentTarget { get; private set; }
        public event Action<IInteractable> TargetChanged;
        public void Bind(GameServices services) => this.services = services;

        void Update()
        {
            IInteractable target = null;
            if (services != null && !services.Modals.MovementBlocked && viewCamera != null &&
                Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out var hit,
                    maximumDistance, layers, QueryTriggerInteraction.Ignore))
            {
                foreach (var behaviour in hit.collider.GetComponentsInParent<MonoBehaviour>())
                {
                    if (!(behaviour is IInteractable candidate) || !candidate.CanInteract) continue;
                    target = candidate;
                    break;
                }
            }
            SetTarget(target);
            if (target != null && input != null && input.InteractPressed) target.Interact();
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
