using DG.Tweening;
using OneBlock.Core.Input;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace OneBlock.Features.Blocks {
    public abstract class BlockView : MonoBehaviour {
        // Campos estáticos e constantes

        // Campos expostos no Inspector

        // Propriedades para acesso controlado externo

        // Campos privados para o estado interno da classe

        #region Métodos do ciclo de vida da Unity (Awake, OnEnable, Start, OnDisable)
        #endregion

        #region Métodos públicos e privados da lógica da classe
        public abstract void PlayInteractAnimation();
        #endregion
    }
}