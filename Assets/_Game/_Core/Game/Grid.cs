using System;
using System.Collections.Generic;
using UnityEngine;

namespace OneBlock.Core.Game {
    public class Grid<T> {
        // Campos estáticos e constantes

        // Campos privados para o estado interno da classe
        private Dictionary<Vector2Int, T> _grid;
        private int _size;

        // Propriedades para acesso controlado externo

        // Construtores
        public Grid(int size) {
            _grid = new Dictionary<Vector2Int, T>();
            _size = size;
        }

        #region Métodos públicos e privados da lógica da classe

        public Vector2Int GetGridPosition(Vector2 worldPosition) {
            int x = (int) worldPosition.x / _size;
            int y = (int) worldPosition.y / _size;
            return new Vector2Int(x, y);
        }

        public T GetGridValue(Vector2Int position) {
            if(_grid.TryGetValue(position, out T value)) {
                return value;
            }
            return default(T);
        }

        public bool TryAddCell(Vector2Int position, T value) {
            if(Equals(GetGridValue(position), default(T))) {
                _grid.Add(position, value);
                Debug.Log("Célula não ocupada: " + value.ToString());
                return true;
            }
            Debug.Log("Célula ocupada: " + value.ToString());
            return false;
        }

        #endregion
    }
}
