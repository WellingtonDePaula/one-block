using OneBlock.Features.World;
using UnityEngine;

namespace OneBlock.Features.Tools {
	public class HandTool : ITool {
		private readonly WorldGrid _world;
		
		public HandTool(WorldGrid world) {
			_world = world;
		}

		public void Use(Vector2Int gridPos) {
			_world.TryInteractTopBlock(gridPos);
		}
	}
}