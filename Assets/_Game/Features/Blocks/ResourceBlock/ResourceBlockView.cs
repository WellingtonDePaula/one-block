using DG.Tweening;
using UnityEngine;

namespace OneBlock.Features.Blocks.ResourceBlock {
	public class ResourceBlockView : BlockView {
		// Campos estáticos e constantes

		// Campos expostos no Inspector
		[SerializeField] private SpriteRenderer spriteRenderer;

		[Header("Shake")]
		[SerializeField] private float duration = 0.25f;
		[SerializeField] private Vector3 positionStrength = new Vector3(0.15f, 0.15f, 0f);
		[SerializeField] private float rotationStrength = 8f;
		[SerializeField] private int vibrato = 20;


		[Header("Impacto")]
		[SerializeField] private Vector3 strechAmount = new Vector3(-0.1f, -0.1f, 0f);
		[SerializeField] private Vector3 squashAmount = new Vector3(-0.1f, -0.1f, 0f);

		// Propriedades para acesso controlado externo

		// Campos privados para o estado interno da classe
		private Color _originalColor;
		private Vector3 _originalPosition;
		private Vector3 _originalScale;
		private Quaternion _originalRotation;
		
		private Sequence _hitSequence;

		#region Métodos do ciclo de vida da Unity (Awake, OnEnable, Start, OnDisable)
		private void Awake() {
			_originalColor = spriteRenderer.color;
			_originalPosition = transform.position;
			_originalScale = transform.localScale;
			_originalRotation = transform.rotation;
		}
		private void OnDestroy() {
			_hitSequence?.Kill();
		}
		#endregion

		#region Métodos públicos e privados da lógica da classe

		public override void PlayInteractAnimation() {
			_hitSequence?.Kill();
			ResetTransform();

			_hitSequence = DOTween.Sequence().SetLink(gameObject);

			_hitSequence.Join(transform.DOShakePosition(
				duration, positionStrength, vibrato, 90f, false, true));

			_hitSequence.Join(transform.DOShakeRotation(
				duration, new Vector3(0f, 0f, rotationStrength), vibrato, 90f, true));

			float strechDuration, squashDuration;

			strechDuration = duration * 0.7f;
			squashDuration = duration * 0.3f;

			_hitSequence.Join(transform.DOPunchScale(
				strechAmount, strechDuration, 8, 0.5f));

			_hitSequence.Join(transform.DOPunchScale(
				squashAmount, squashDuration, 8, 0.5f));

			_hitSequence.OnComplete(ResetTransform);
		}
		private void ResetTransform() {
			transform.localPosition = _originalPosition;
			transform.localScale = _originalScale;
			transform.localRotation = _originalRotation;
		}
		#endregion
	}
}