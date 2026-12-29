using UnityEngine;

namespace OneBlock.Features.Blocks {
	[RequireComponent(typeof(Collider2D), typeof(BlockView))]
	public abstract class BlockController : MonoBehaviour {
		// Campos expostos no Inspector

		// Propriedades para acesso controlado externo


		// Campos privados para o estado interno da classe
		protected BlockModel Model;
		protected BlockView View;

		#region Métodos do ciclo de vida da Unity

		protected virtual void Awake() {
			
			Model = new BlockModel();
			View = GetComponent<BlockView>();
		}

		protected virtual void OnEnable() {
			// View
			Model.OnInteract += View.PlayInteractAnimation;
		}

		protected virtual void OnDisable() {
			// View
			Model.OnInteract -= View.PlayInteractAnimation;
		}

		#endregion

		#region Métodos públicos e privados da lógica da classe

		public void InteractBlock() {
			Model.Interact();
		}

		#endregion
	}
}