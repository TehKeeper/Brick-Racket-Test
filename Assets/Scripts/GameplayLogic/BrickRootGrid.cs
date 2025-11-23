using UnityEngine;

namespace GameplayLogic {
    public class BrickRootGrid : MonoBehaviour {
        [SerializeField] private GameObject _brickPrefab;
        [SerializeField] private float gridHorizontalDelta = 0.5f;
        [SerializeField] private float gridVerticalDelta = 0.25f;
        
        [SerializeField] private int gridSizeX = 4;
        [SerializeField] private int gridSizeY = 4;

        [ContextMenu("Test PlaceBricks")]
        public void PlaceBricks() {
            for (int x = 0; x < gridSizeX; x++) {
                for (int y = 0; y < gridSizeY; y++) {
                
                }
            }
        }
    }
}