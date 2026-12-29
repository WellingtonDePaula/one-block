using OneBlock.Core.Game;
using OneBlock.Core.Input;
using OneBlock.Features.Blocks;
using SoWell.Utils.Core;
using System;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;

namespace OneBlock.Features.World {
	public class WorldGrid : MonoBehaviour {
		// Campos estáticos e constantes

		// Campos expostos no Inspector
		[SerializeField] private Camera mainCamera;
		[SerializeField] private Transform highlightTransform;

		// Propriedades para acesso controlado externo

		// Campos privados para o estado interno da classe
		private static PlayerControls InputActions => InputManager.Instance.InputActions;

		// Grid de layers de gridCell
		private Grid<GridCell> _world;

		#region Métodos do ciclo de vida da Unity (Awake, OnEnable, Start, OnDisable)

		private void Awake() {
			_world = new Grid<GridCell>(1);
		}

		private void OnEnable() {
			InputActions.Gameplay.Interact.performed += HandleOnGameplayInteractPerformed;
		}

		private void OnDisable() {
			InputActions.Gameplay.Interact.performed -= HandleOnGameplayInteractPerformed;
		}

		private void Update() {
			Vector2 screenPosition = InputActions.Gameplay.Position.ReadValue<Vector2>();

			Vector2 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);

			Vector2Int gridPosition = _world.GetGridPosition(worldPosition);

			highlightTransform.position = new Vector2(gridPosition.x + 0.5f, gridPosition.y + 0.5f);
		}

		#endregion

		#region Métodos públicos e privados da lógica da classe

		private void HandleOnGameplayInteractPerformed(InputAction.CallbackContext context) {
			Vector2 screenPosition = InputActions.Gameplay.Position.ReadValue<Vector2>();

			Vector2 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);

			Vector2Int gridPosition = _world.GetGridPosition(worldPosition);

			Debug.Log("Interact performed at position: " + worldPosition + " -> Grid Position: " + gridPosition);

			GridCell cell = new GridCell(null);

			_world.TryAddCell(gridPosition, cell);
		}

		public void AddExistingBlock(Vector2 position, BlockController block) {
			Vector2Int gridPosition = _world.GetGridPosition(position);

			GridCell grid = new GridCell(block);

			_world.TryAddCell(gridPosition, grid);
		}

		#endregion
	}
}