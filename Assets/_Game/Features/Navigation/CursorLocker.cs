using UnityEngine;
using UnityEngine.InputSystem;

namespace OneBlock.Features.Navigation {
    public class CursorLocker : MonoBehaviour {
        [SerializeField] private GameObject fakeCursor;
        [SerializeField] private Camera worldCamera;

        private void Awake() {
            fakeCursor.SetActive(false);
        }

        public void LockCursor(Vector2 screenPos) {
            Vector3 worldPos = worldCamera.ScreenToWorldPoint(screenPos);
            worldPos.z = fakeCursor.transform.position.z;
            fakeCursor.transform.position = worldPos;
            fakeCursor.SetActive(true);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void UnlockCursor() {
            Vector2 screenPos = worldCamera.WorldToScreenPoint(fakeCursor.transform.position);
            screenPos.x = Mathf.Clamp(screenPos.x, 0f, Screen.width - 1f);
            screenPos.y = Mathf.Clamp(screenPos.y, 0f, Screen.height - 1f);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Mouse.current.WarpCursorPosition(screenPos);

            fakeCursor.SetActive(false);
        }
    }
}