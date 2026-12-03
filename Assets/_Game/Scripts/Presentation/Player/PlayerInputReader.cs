using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TrabajoSocial.Presentation.Player
{
    public sealed class PlayerInputReader : MonoBehaviour
    {
        InputAction move;
        InputAction look;
        InputAction sprint;
        InputAction interact;
        InputAction pause;
        InputAction dossier;
        public Vector2 Move => move.ReadValue<Vector2>();
        public Vector2 Look => look.ReadValue<Vector2>();
        public bool Sprint => sprint.IsPressed();
        public bool InteractPressed => interact.WasPressedThisFrame();
        public event Action PauseRequested;
        public event Action DossierRequested;

        void Awake()
        {
            move = new InputAction("Move", InputActionType.Value);
            move.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            move.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow").With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            look = new InputAction("Look", InputActionType.Value, "<Mouse>/delta");
            sprint = new InputAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
            interact = new InputAction("Interact", InputActionType.Button, "<Keyboard>/e");
            pause = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            dossier = new InputAction("Dossier", InputActionType.Button, "<Keyboard>/tab");
        }

        void OnEnable()
        {
            move.Enable();
            look.Enable();
            sprint.Enable();
            interact.Enable();
            pause.Enable();
            dossier.Enable();
        }

        void Update()
        {
            if (pause.WasPressedThisFrame()) PauseRequested?.Invoke();
            if (dossier.WasPressedThisFrame()) DossierRequested?.Invoke();
        }

        void OnDisable()
        {
            move.Disable();
            look.Disable();
            sprint.Disable();
            interact.Disable();
            pause.Disable();
            dossier.Disable();
        }

        void OnDestroy()
        {
            move.Dispose();
            look.Dispose();
            sprint.Dispose();
            interact.Dispose();
            pause.Dispose();
            dossier.Dispose();
        }
    }
}
