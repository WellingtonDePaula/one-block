using System.Collections.Generic;
using OneBlock.Core.Game;
using OneBlock.Core.Input;
using OneBlock.Features.Blocks;
using OneBlock.Features.Blocks.Data;
using UnityEngine;
using UnityEngine.InputSystem;

namespace OneBlock.Features.World {
	public class WorldGrid : MonoBehaviour {
		// Campos estáticos e constantes

		// Campos expostos no Inspector
		[SerializeField] private Camera mainCamera;
		[SerializeField] private Transform highlightTransform;
		[SerializeField] private Transform enviromentTransform;
		[SerializeField] private BlockDatabase blockDatabase;

		// Propriedades para acesso controlado externo

		// Campos privados para o estado interno da classe
		private Vector2Int _hoverPos;
		private static PlayerControls InputActions => InputManager.Instance.InputActions;

		// Grid de layers de gridCell
		private Grid<GridCell> _world;

		#region Métodos do ciclo de vida da Unity (Awake, OnEnable, Start, OnDisable)

		private void Awake() {
			InitializeWorld();
		}

		private void OnEnable() {
			InputActions.Gameplay.Interact.performed += HandleOnGameplayInteractPerformed;
		}

		private void OnDisable() {
			InputActions.Gameplay.Interact.performed -= HandleOnGameplayInteractPerformed;
		}

		private void Update() {
			Vector2 s_mousePos = InputActions.Gameplay.Position.ReadValue<Vector2>(); // Screen point

			Vector2 w_mousePos = mainCamera.ScreenToWorldPoint(s_mousePos); // World point

			Vector2Int g_mousePos = _world.GetGridPosition(w_mousePos); // Grid point
			
			_hoverPos = g_mousePos;
			
			// if (_world.TryGetGridValue(g_mousePos, out GridCell g_cell)) {
			// 	_hoverCell = g_cell;
			// }
			// else {
			// 	_hoverCell = null;
			// }

			highlightTransform.position = new Vector2(g_mousePos.x + 0.5f, g_mousePos.y + 0.5f);
		}

		#endregion

		#region Métodos públicos e privados da lógica da classe

		private void HandleOnGameplayInteractPerformed(InputAction.CallbackContext context) {
			if (_world.TryGetGridValue(_hoverPos, out GridCell gridCell)) {
				gridCell.InteractCell();
				return;
			}
			
			BlockController baseBlockController =
				Instantiate(blockDatabase.GetBlock(1), enviromentTransform).GetComponent<BlockController>();
			GridCell baseCell = new GridCell(baseBlockController);
			baseBlockController.transform.position = (Vector2) _hoverPos;
			_world.TryAddCell(_hoverPos, baseCell);
		}

		private void InitializeWorld() {
			Dictionary<Vector2Int, GridCell> grid = new();
			
			// Instancia o bloco de recursos
			BlockController resourceBlockController =
				Instantiate(blockDatabase.GetBlock(0), enviromentTransform).GetComponent<BlockController>();
			GridCell resourceCell = new GridCell(resourceBlockController);

			Vector2Int baseBlockPos = new Vector2Int(1, 0);
			BlockController baseBlockController =
				Instantiate(blockDatabase.GetBlock(1), enviromentTransform).GetComponent<BlockController>();
			GridCell baseCell = new GridCell(baseBlockController);
			baseBlockController.transform.position = (Vector2) baseBlockPos;

			// Adiciona o resource block no world
			grid.Add(Vector2Int.zero, resourceCell);
			grid.Add(baseBlockPos, baseCell);

			_world = new Grid<GridCell>(1, grid);
		}

		#endregion
	}
}