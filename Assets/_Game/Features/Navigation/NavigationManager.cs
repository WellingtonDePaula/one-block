using OneBlock.Core.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace OneBlock.Features.Navigation {
    public class NavigationManager : MonoBehaviour {
        [SerializeField] private CursorLocker cursorLocker;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private float limit = 10f;
        [SerializeField] private float sensitivity = 1f;

        public PlayerControls inputActions => InputManager.Instance.InputActions;

        private bool _navigating = false;

        private void OnEnable() {
            inputActions.Gameplay.Navigate.performed += HandleOnGameplayNavigatePerformed;
            inputActions.Gameplay.Navigate.canceled += HandleOnGameplayNavigateCanceled;
        }

        private void OnDisable() {
            inputActions.Gameplay.Navigate.performed -= HandleOnGameplayNavigatePerformed;
            inputActions.Gameplay.Navigate.canceled -= HandleOnGameplayNavigateCanceled;
        }

        private void Update() {
            if (!_navigating) { return; }

            Vector2 delta = Mouse.current.delta.ReadValue();
            if (delta == Vector2.zero) { return; }

            float unitsPerPixel = worldCamera.orthographicSize * 2f / Screen.height;

            Vector3 pos = worldCamera.transform.position - (Vector3)(delta * unitsPerPixel * sensitivity);
            pos.x = Mathf.Clamp(pos.x, -limit, limit);
            pos.y = Mathf.Clamp(pos.y, -limit, limit);

            worldCamera.transform.position = pos;
        }

        private void HandleOnGameplayNavigatePerformed(InputAction.CallbackContext ctx) {
            _navigating = true;
            cursorLocker.LockCursor(Mouse.current.position.ReadValue());
        }

        private void HandleOnGameplayNavigateCanceled(InputAction.CallbackContext ctx) {
            _navigating = false;
            cursorLocker.UnlockCursor();
        }
    }
}