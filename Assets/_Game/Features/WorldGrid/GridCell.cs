using OneBlock.Features.Blocks;
using System;
using UnityEngine;

namespace OneBlock.Features.World {
	public class GridCell {
		// Campos estáticos e constantes

		// Campos privados para o estado interno da classe

		// Propriedades para acesso controlado externo
		public FloorBlock Floor { get; private set; }
		public StructureBlock Structure { get; private set; }

		public Block Top => Structure != null ? Structure : Floor;
		public bool IsEmpty => Top == null;

		// Construtores

		#region Métodos públicos e privados da lógica da classe
		
		public bool TryPlace(FloorBlock floor) {
			if (!IsEmpty) return false;
			Floor = floor;
			return true;
		}

		public bool TryPlace(StructureBlock structure) {
			if (Floor == null || Structure != null) return false;
			Structure = structure;
			return true;
		}

		public void InteractCell() {
			if (!IsEmpty) Top.InteractBlock();
		}

		public void RemoveTop() {
			if (Structure != null) Structure = null;
			else Floor = null;
		}
		
		#endregion
	}
}