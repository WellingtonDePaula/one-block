using System;
using System.Collections.Generic;
using OneBlock.Core.Game;
using UnityEngine;

namespace OneBlock.Features.World {
	public class GridLayer {
		// Campos estáticos e constantes

		// Campos privados para o estado interno da classe
		private readonly Grid<GridCell> _cells;

		// Propriedades para acesso controlado externo

		// Construtores
		public GridLayer(float cellSize) {
			_cells = new Grid<GridCell>(cellSize);
		}

		#region Métodos públicos e privados da lógica da classe

		public bool TryGet(Vector2Int pos, out GridCell cell) {
			return _cells.TryGetGridValue(pos, out cell);
		}

		public bool IsOccupied(Vector2Int pos) {
			return TryGet(pos, out _);
		}

		public bool TryAdd(Vector2Int pos, GridCell cell) {
			return _cells.TryAddCell(pos, cell);
		}
		#endregion
	}
}