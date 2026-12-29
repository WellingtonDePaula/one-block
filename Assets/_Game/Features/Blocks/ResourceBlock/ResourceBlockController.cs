using System;
using OneBlock.Features.Inventory;
using OneBlock.Features.Resources;
using OneBlock.Features.Resources.Data;
using UnityEngine;
using Random = UnityEngine.Random;

namespace OneBlock.Features.Blocks.ResourceBlock {
	public class ResourceBlockController : BlockController {
		// Campos estáticos e constantes

		// Campos expostos no Inspector
		[SerializeField] private Rigidbody2D resourcePrefab;
		[SerializeField] private float force;
		[SerializeField] private ResourceDatabase resources;
		
		// Problemas futuros no inventário por campo serialize em relação ao instanciamento via loading inicial do WorldGrid
		// Bolar outro modo de comunicação dos blocos com os sistemas core do jogo
		[SerializeField] private InventoryController inventory;
		
		// Propriedades para acesso controlado externo

		// Campos privados para o estado interno da classe

		#region Métodos do ciclo de vida da Unity (Awake, OnEnable, Start, OnDisable)

		protected override void Awake() {
			Model = new ResourceBlockModel();
			View = GetComponent<ResourceBlockView>();
		}

		protected override void OnEnable() {
			base.OnEnable();
			
			Model.OnInteract += SpawnResource;
		}

		protected override void OnDisable() {
			base.OnDisable();
			
			Model.OnInteract -= SpawnResource;
		}

		#endregion

		#region Métodos públicos e privados da lógica da classe
		private void SpawnResource() {
			Rigidbody2D resourceBody = Instantiate(resourcePrefab, transform.position, transform.rotation);

			Vector2 direction = new Vector2(Random.Range(-1f, 1f), Random.Range(0.7f, 1f)).normalized;
			resourceBody.gravityScale = 1f;

			resourceBody.AddForce(direction*force, ForceMode2D.Impulse);

			var resource = resources.GetRandom();

			resourceBody.GetComponent<ResourcePickup>().SetGround(true);
			resourceBody.GetComponent<ResourcePickup>().Setup(direction, resource, inventory);
		}
		#endregion
	}
}