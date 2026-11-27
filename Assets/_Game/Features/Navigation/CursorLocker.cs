using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.InputSystem;

namespace OneBlock.Features.Navigation {
    public class CursorLocker : MonoBehaviour {
        // Campos estáticos e constantes

        // Campos expostos no Inspector
        [SerializeField] private GameObject fakeCursor;

        // Propriedades para acesso controlado externo

        // Campos privados para o estado interno da classe
        private Vector2 _lockPosition;
        private bool _isLocked = false;

        #region Métodos do ciclo de vida da Unity (Awake, OnEnable, Start, OnDisable)
        private void Awake() {
            fakeCursor.SetActive(false);
        }
        private void Update() {
            if(!_isLocked) { return; }

            Mouse.current.WarpCursorPosition(_lockPosition);
        }
        #endregion

        #region Métodos públicos e privados da lógica da classe
        public void LockCursor(Vector2 lockPos) {
            _isLocked = true;
            _lockPosition = lockPos;
            fakeCursor.transform.position = lockPos;

            Cursor.visible = false;

            fakeCursor.SetActive(true);
        }
        public void UnlockCursor() {
            Cursor.visible = true;

            Mouse.current.WarpCursorPosition(_lockPosition);

            fakeCursor.SetActive(false);

            _isLocked = false;
        }
        #endregion
    }
}
