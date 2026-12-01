using DG.Tweening;
using OneBlock.Core.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace OneBlock.Features.Navigation {
    public class NavigationManager : MonoBehaviour {
        [SerializeField] private CursorLocker cursorLocker;
        [SerializeField] private Camera worldCamera;
        [Header("Navigation")]
        [SerializeField, Tooltip("Caso 0, limite indefinido")] private float limit = 10f;
        [SerializeField] private float sensitivity = 1f;
        [SerializeField] private float navigationDuration = 0.2f;
        [Header("Zoom")]
        [SerializeField] private float zoomDuration = 0.5f;
        [SerializeField] private float zoomStep = 0.6f;
        [SerializeField] private float minZoom = 1f;
        [SerializeField] private float maxZoom = 15f;

        public PlayerControls inputActions => InputManager.Instance.InputActions;

        private bool _navigating = false;

        private void OnEnable() {
            inputActions.Gameplay.Navigate.performed += HandleOnGameplayNavigatePerformed;
            inputActions.Gameplay.Navigate.canceled += HandleOnGameplayNavigateCanceled;

            inputActions.Gameplay.Zoom.performed += HandleOnGameplayScrollPerformed;
        }

        private void OnDisable() {
            inputActions.Gameplay.Navigate.performed -= HandleOnGameplayNavigatePerformed;
            inputActions.Gameplay.Navigate.canceled -= HandleOnGameplayNavigateCanceled;

            inputActions.Gameplay.Zoom.performed -= HandleOnGameplayScrollPerformed;
        }

        private void Update() {
            if (!_navigating) { return; }

            Vector2 delta = Mouse.current.delta.ReadValue();
            if (delta == Vector2.zero) { return; }

            float unitsPerPixel = worldCamera.orthographicSize * 2f / Screen.height;

            Vector3 pos = worldCamera.transform.position - (Vector3)(delta * unitsPerPixel * sensitivity);

            if(limit == 0) {
                worldCamera.transform.DOMove(pos, navigationDuration);
                return;
            }

            pos.x = Mathf.Clamp(pos.x, -limit, limit);
            pos.y = Mathf.Clamp(pos.y, -limit, limit);

            worldCamera.transform.DOMove(pos, navigationDuration);
        }

        private void HandleOnGameplayNavigatePerformed(InputAction.CallbackContext ctx) {
            _navigating = true;
            cursorLocker.LockCursor(Mouse.current.position.ReadValue());
        }

        private void HandleOnGameplayNavigateCanceled(InputAction.CallbackContext ctx) {
            _navigating = false;
            cursorLocker.UnlockCursor();
        }

        private void HandleOnGameplayScrollPerformed(InputAction.CallbackContext ctx) {
            float direction = ctx.ReadValue<float>();

            float endZoom = worldCamera.orthographicSize - direction * zoomStep * worldCamera.orthographicSize;
            endZoom = Mathf.Clamp(endZoom, minZoom, maxZoom);
            worldCamera.DOOrthoSize(endZoom, zoomDuration);
        }
    }
}