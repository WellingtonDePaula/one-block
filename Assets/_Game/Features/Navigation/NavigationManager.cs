using OneBlock.Core.Input;
using UnityEngine;

namespace OneBlock.Features.Navigation {
    public class NavigationManager : MonoBehaviour {
        // Campos estáticos e constantes

        // Campos expostos no Inspector

        // Propriedades para acesso controlado externo
        public PlayerControls inputActions => InputManager.Instance.InputActions;

        // Campos privados para o estado interno da classe

        #region Métodos do ciclo de vida da Unity (Awake, OnEnable, Start, OnDisable)
        #endregion

        #region Métodos públicos e privados da lógica da classe
        #endregion
    }
}
