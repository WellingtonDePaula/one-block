using OneBlock.Features.World;
using UnityEngine;

namespace OneBlock.Features.Tools {
	public class BuildTool : ITool {
		private readonly WorldGrid _world;
		
		public BuildTool(WorldGrid world) {
			_world = world;
		}

		public void Use(Vector2Int gridPos) {
			_world.TryPlaceBlock(1, gridPos);
		}
	}
}