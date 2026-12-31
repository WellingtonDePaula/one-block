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

			_hoverPos = _world.GetGridPosition(w_mousePos); // Grid point

			highlightTransform.position = new Vector2(_hoverPos.x + 0.5f, _hoverPos.y + 0.5f);
		}

		#endregion

		#region Métodos públicos e privados da lógica da classe

		private void HandleOnGameplayInteractPerformed(InputAction.CallbackContext context) {
			if (_world.TryGetGridValue(_hoverPos, out GridCell cell)) {
				cell.InteractCell();
				return;
			}

			TryPlaceBlock(1, _hoverPos);
		}

		public bool TryPlaceBlock(int blockId, Vector2Int pos) {
			Block prefab = blockDatabase.GetBlock(blockId).GetComponent<Block>();
			_world.TryGetGridValue(pos, out GridCell cell);

			if (!CanPlace(prefab, cell)) return false;

			Vector2 worldPos = (Vector2) pos * _world.Size;
			Block block = Instantiate(prefab, worldPos, Quaternion.identity, enviromentTransform);

			if (cell == null) {
				cell = new GridCell();
				_world.TryAddCell(pos, cell);
			}

			if (block is FloorBlock floor) cell.TryPlace(floor);
			else cell.TryPlace((StructureBlock) block);

			return true;
		}

		public bool TryRemoveTop(Vector2Int pos) {
			if (!_world.TryGetGridValue(pos, out GridCell cell)) return false;

			Block top = cell.Top;
			cell.RemoveTop();
			Destroy(top.gameObject);

			if (cell.IsEmpty) _world.RemoveCellAt(pos);
			return true;
		}

		private static bool CanPlace(Block block, GridCell cell) {
			if (block is FloorBlock) return cell == null;
			if (block is StructureBlock) return cell?.Floor != null && cell.Structure == null;
			return false;
		}

		private void InitializeWorld() {
			_world = new Grid<GridCell>(1);

			TryPlaceBlock(1, Vector2Int.zero);
			TryPlaceBlock(0, Vector2Int.zero);
			TryPlaceBlock(1, new Vector2Int(1, 0));
		}
		#endregion
	}
}