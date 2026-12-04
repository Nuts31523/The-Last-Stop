using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastStop
{
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(StarterAssetsInputs), typeof(PlayerInput))]
    public sealed class FirstPersonCursor : MonoBehaviour
    {
        private StarterAssetsInputs inputs;
        private PlayerInput playerInput;
        private bool captured;
        private bool gameplaySuspended;

        private void Awake()
        {
            inputs = GetComponent<StarterAssetsInputs>();
            playerInput = GetComponent<PlayerInput>();
        }

        private void Start() => SetCaptured(true);

        private void Update()
        {
            if (gameplaySuspended) return;

            if (captured && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                SetCaptured(false);
            else if (!captured && Application.isFocused && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                SetCaptured(true);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus && inputs != null)
                SetCaptured(false);
        }

        private void OnDisable()
        {
            if (inputs != null)
                SetCaptured(false);
        }

        private void SetCaptured(bool value)
        {
            captured = value;
            ApplyCapture();
        }

        public void SetGameplaySuspended(bool suspended)
        {
            if (gameplaySuspended == suspended) return;

            gameplaySuspended = suspended;
            ApplyCapture();
        }

        private void ApplyCapture()
        {
            bool acceptsGameplayInput = captured && !gameplaySuspended;
            inputs.cursorLocked = captured;
            inputs.cursorInputForLook = acceptsGameplayInput;
            inputs.MoveInput(Vector2.zero);
            inputs.LookInput(Vector2.zero);
            inputs.JumpInput(false);
            inputs.SprintInput(false);

            if (acceptsGameplayInput)
                playerInput.ActivateInput();
            else
                playerInput.DeactivateInput();

            Cursor.lockState = captured ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !captured;
        }
    }
}
