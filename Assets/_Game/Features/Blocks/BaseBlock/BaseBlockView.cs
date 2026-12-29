using DG.Tweening;
using OneBlock.Features.Blocks;
using UnityEngine;

namespace Features.Blocks.BaseBlock {
	public class BaseBlockView : BlockView {
		// Campos estáticos e constantes

		// Campos expostos no Inspector
		
		// Propriedades para acesso controlado externo

		// Campos privados para o estado interno da classe

		#region Métodos do ciclo de vida da Unity (Awake, OnEnable, Start, OnDisable)
		#endregion

		#region Métodos públicos e privados da lógica da classe
		public override void PlayInteractAnimation() {
			transform.DOJump(transform.position, 0.5f, 0, 0.5f);
		}
		#endregion
	}
}