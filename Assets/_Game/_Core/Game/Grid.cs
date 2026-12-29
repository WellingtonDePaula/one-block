using System;
using System.Collections.Generic;
using UnityEngine;

namespace OneBlock.Core.Game {
    public class Grid<T> {
        // Campos estáticos e constantes

        // Campos privados para o estado interno da classe
        private Dictionary<Vector2Int, T> _grid;
        private float _size;

        // Propriedades para acesso controlado externo
        public float Size => _size;

        // Construtores
        public Grid(float size) {
            _grid = new Dictionary<Vector2Int, T>();
            _size = size;
        }
        public Grid(float size, Dictionary<Vector2Int, T>  grid) {
            _grid = grid;
            _size = size;
        }

        #region Métodos públicos e privados da lógica da classe

        public Vector2Int GetGridPosition(Vector2 worldPosition) {
            int x = Mathf.FloorToInt(worldPosition.x / _size);
            int y = Mathf.FloorToInt(worldPosition.y / _size);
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
