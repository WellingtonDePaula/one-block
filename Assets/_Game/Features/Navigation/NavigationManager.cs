using OneBlock.Core.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace OneBlock.Features.Navigation {
    public class NavigationManager : MonoBehaviour {
        // Campos estáticos e constantes

        // Campos expostos no Inspector
        [SerializeField] private CursorLocker cursorLocker;

        // Propriedades para acesso controlado externo
        public PlayerControls inputActions => InputManager.Instance.InputActions;

        // Campos privados para o estado interno da classe
        private bool _navigating = false;
        private Vector2 _lockPosition;

        #region Métodos do ciclo de vida da Unity (Awake, OnEnable, Start, OnDisable)
        private void OnEnable() {
            inputActions.Gameplay.Navigate.performed += HandleOnGameplayNavigatePerformed;
            inputActions.Gameplay.Navigate.canceled += HandleOnGameplayNavigateCanceled;

        }
        private void OnDisable() {
            inputActions.Gameplay.Navigate.performed -= HandleOnGameplayNavigatePerformed;
            inputActions.Gameplay.Navigate.canceled -= HandleOnGameplayNavigateCanceled;

        }
        private void FixedUpdate() {
            if(_navigating && !_lockPosition.Equals(null)) {

            }
        }
        #endregion

        #region Métodos públicos e privados da lógica da classe
        private void HandleOnGameplayNavigatePerformed(UnityEngine.InputSystem.InputAction.CallbackContext callbackContext) {
            _navigating = true;
            _lockPosition = Mouse.current.position.ReadValue();

            cursorLocker.LockCursor(_lockPosition);
        }
        private void HandleOnGameplayNavigateCanceled(UnityEngine.InputSystem.InputAction.CallbackContext callbackContext) {
            _navigating = false;

            cursorLocker.UnlockCursor();
        }
        #endregion
    }
}
