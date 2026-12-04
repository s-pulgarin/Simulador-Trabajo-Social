using UnityEngine;

namespace TrabajoSocial.Presentation.Characters
{
    // Desfasa el ciclo del Idle para que los personajes de pie no respiren sincronizados.
    [RequireComponent(typeof(Animator))]
    public sealed class IdlePhase : MonoBehaviour
    {
        [Range(0f, 1f)] public float offset;

        void Start()
        {
            var animator = GetComponent<Animator>();
            if (animator.runtimeAnimatorController == null) return;
            animator.Play(0, 0, Mathf.Repeat(offset, 1f));
        }
    }
}
