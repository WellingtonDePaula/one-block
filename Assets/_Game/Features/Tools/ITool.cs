using UnityEngine;

namespace OneBlock.Features.Tools {
	public interface ITool {
		void Use(Vector2Int gridPos);
	}
}