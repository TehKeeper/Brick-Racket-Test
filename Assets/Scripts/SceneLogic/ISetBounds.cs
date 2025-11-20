using UnityEngine;

namespace MiniIT.SceneLogic {
    public interface ISetBounds {
        public void SetWorldBounds(Vector3 bottomLeftCorner, float width, float height);
    }
}