using System;
using System.Collections.Generic;
using UnityEngine;

// Arrumar para essa classe funcionar como um dictionary, tipo chave valor

namespace OneBlock.Features.Blocks.Data {
	[CreateAssetMenu(fileName = "BlockDatabase", menuName = "OneBlock/BlockDatabase")]
	public class BlockDatabase : ScriptableObject {
		// Campos estáticos e constantes

		// Campos expostos no Inspector
		public List<GameObject> Blocks;

		// Propriedades para acesso controlado externo

		// Campos privados para o estado interno da classe

		#region Métodos do ciclo de vida do ScriptableObject (OnEnable, OnDisable, OnDestroy)

		#endregion

		#region Métodos públicos e privados da lógica da classe
		
		public GameObject GetBlock(int index) {
			return Blocks[index];
		}
		
		#endregion
	}

	// [Serializable]
	// public struct KeyValuePair<TKey, TValue> {
	// 	public TKey Key;
	// 	public TValue Value;
	// }
}