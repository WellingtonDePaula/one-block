using OneBlock.Core.Game;
using System.Collections.Generic;
using UnityEngine;

namespace OneBlock.Features.WorldGrid {
    public class WorldGrid : MonoBehaviour {
        // Campos estáticos e constantes

        // Campos expostos no Inspector

        // Propriedades para acesso controlado externo

        // Campos privados para o estado interno da classe

        // Grid de layers de gridCell
        private Grid<Stack<GridCell>> _world;

        #region Métodos do ciclo de vida da Unity (Awake, OnEnable, Start, OnDisable)

        private void Awake() {
            _world = new Grid<Stack<GridCell>>();
        }

        #endregion

        #region Métodos públicos e privados da lógica da classe
        #endregion
    }
}
