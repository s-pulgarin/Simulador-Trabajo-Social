using UnityEditor;
using UnityEditor.Animations;
using TrabajoSocial.Presentation.Characters;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    // Idle natural en bucle para personajes de pie. Sin movimiento de raíz: no hay desplazamientos.
    public static class HospitalArtIdle
    {
        public const string ControllerPath = "Assets/_Art/Animation/StandingIdle.controller";
        const string IdlePath = HospitalArtRules.CharacterRoot + "Animations/Idle.anim";

        public static AnimatorController LoadOrCreateController()
        {
            var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(IdlePath);
            if (clip == null)
            {
                return null;
            }
            if (existing != null && existing.layers[0].stateMachine.states.Length > 0)
            {
                return existing;
            }
            if (!AssetDatabase.IsValidFolder("Assets/_Art/Animation"))
            {
                AssetDatabase.CreateFolder("Assets/_Art", "Animation");
            }
            var controller = existing != null ? existing :
                AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            var state = controller.AddMotion(clip);
            state.name = "Idle";
            controller.layers[0].stateMachine.defaultState = state;
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            return controller;
        }

        // Fase distinta por personaje para que no respiren sincronizados.
        public static float CycleOffset(int characterIndex)
        {
            return Mathf.Repeat(characterIndex * 0.37f, 1f);
        }

        public static bool Attach(GameObject model, Avatar avatar, int characterIndex)
        {
            var controller = LoadOrCreateController();
            if (controller == null || avatar == null || !avatar.isValid)
            {
                Debug.LogWarning(model.name + ": sin Idle/avatar válido; se conserva la pose estática.");
                return false;
            }
            var animator = model.GetComponent<Animator>();
            if (animator == null)
            {
                animator = model.AddComponent<Animator>();
            }
            animator.avatar = avatar;
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            animator.updateMode = AnimatorUpdateMode.Normal;
            var state = controller.layers[0].stateMachine.defaultState;
            // cycleOffset es un parámetro del estado, común a todos; la fase se aplica con un componente en tiempo de ejecución.
            var phase = model.GetComponent<IdlePhase>();
            if (phase == null)
            {
                phase = model.AddComponent<IdlePhase>();
            }
            phase.offset = CycleOffset(characterIndex);
            return state != null;
        }
    }
}
