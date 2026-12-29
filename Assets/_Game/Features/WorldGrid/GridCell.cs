using OneBlock.Features.Blocks;
using System;
using UnityEngine;

namespace OneBlock.Features.World {
	public class GridCell {
		// Campos estáticos e constantes

		// Campos privados para o estado interno da classe
		private BlockController _block;

		// Propriedades para acesso controlado externo

		// Construtores
		public GridCell(BlockController block) {
			this._block = block;
		}

		#region Métodos públicos e privados da lógica da classe

		public void InteractCell() {
			_block.InteractBlock();
		}
		
		#endregion
	}
}