using System;
using System.Collections.Generic;
using OneBlock.Core.Input;
using OneBlock.Features.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace OneBlock.Features.Tools {
	public class ToolManager : MonoBehaviour {
		// Campos estáticos e constantes

		// Campos expostos no Inspector
		[SerializeField] private WorldGrid worldGrid;
		[SerializeField] private Camera mainCamera;
		[SerializeField] private Transform highlightTransform;

		// Propriedades para acesso controlado externo
		private static PlayerControls InputActions => InputManager.Instance.InputActions;

		// Campos privados para o estado interno da classe
		private ITool _currentTool, _handTool, _buildTool;
		private Vector2Int _hoverPos;

		#region Métodos do ciclo de vida da Unity (Awake, OnEnable, Start, OnDisable)

		private void Awake() {
			_handTool = new HandTool(worldGrid);
			_buildTool = new BuildTool(worldGrid);

			_currentTool = _handTool;
		}

		private void Update() {
			Vector2 screenPos = InputActions.Gameplay.Position.ReadValue<Vector2>();
			Vector2 worldPoint = mainCamera.ScreenToWorldPoint(screenPos); // World point
			_hoverPos = worldGrid.WorldToGrid(worldPoint);

			highlightTransform.position = new Vector2(_hoverPos.x + 0.5f, _hoverPos.y + 0.5f);
		}

		private void OnEnable() {
			InputActions.Gameplay.Interact.performed += HandleOnGameplayInteractPerformed;
			InputActions.Gameplay.ToolSelect.performed += HandleOnGameplayToolSelectPerformed;
		}

		private void OnDisable() {
			InputActions.Gameplay.Interact.performed -= HandleOnGameplayInteractPerformed;
			InputActions.Gameplay.ToolSelect.performed += HandleOnGameplayToolSelectPerformed;
		}

		#endregion

		#region Métodos públicos e privados da lógica da classe

		private void HandleOnGameplayInteractPerformed(InputAction.CallbackContext context) {
			_currentTool.Use(_hoverPos);
		}

		private void HandleOnGameplayToolSelectPerformed(InputAction.CallbackContext context) {
			int value = Mathf.RoundToInt(context.ReadValue<float>());
			Debug.Log($"Value: {value}");
			if (value == 1) {
				_currentTool = _handTool;
			}

			if (value == 2) {
				_currentTool = _buildTool;
			}
		}

		#endregion
	}
}