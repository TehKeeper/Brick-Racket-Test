using UnityEngine;

namespace MiniIT.SceneLogic
{
    /// <summary>Set world bounds</summary>
    public interface ISetBounds
    {
        /// <summary>Set world bounds</summary>
        /// <param name="bottomLeftCorner">BottomLeftCorner of scene</param>
        /// <param name="width">Scene world width</param>
        /// <param name="height">Scene world height</param>
        public void SetWorldBounds(Vector3 bottomLeftCorner, float width, float height);
    }
}