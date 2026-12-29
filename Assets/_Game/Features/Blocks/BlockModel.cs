using System;
using UnityEngine;

namespace OneBlock.Features.Blocks {
    public abstract class BlockModel {
        // Campos estáticos e constantes

        // Campos privados para o estado interno da classe

        // Propriedades para acesso controlado externo
        public event Action OnInteract;

        // Construtores
        public BlockModel() {
        }

        #region Métodos públicos e privados da lógica da classe

        public void Interact() {
            OnInteract?.Invoke();
        }
        
        #endregion
    }
}