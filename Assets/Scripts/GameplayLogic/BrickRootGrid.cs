using System;
using MiniIT.GameplayLogic;
using UnityEngine;

namespace GameplayLogic {
    public class BrickRootGrid : MonoBehaviour {
        [SerializeField] private BasicBrick _brickPrefab;
        [SerializeField] private float gridHorizontalDelta = 0.5f;
        [SerializeField] private float gridVerticalDelta = 0.25f;

        [SerializeField] private int gridSizeX = 4;
        [SerializeField] private int gridSizeY = 4;
        
        private Transform brickRoot;
        private Vector3 rootPostion;

        private void Awake() {
            brickRoot = transform;
            rootPostion = brickRoot.position;
        }

        [ContextMenu("Test PlaceBricks")]
        public void PlaceBricks() {
            ClearGrid();

            for (int x = 0; x < gridSizeX; x++) {
                for (int y = 0; y < gridSizeY; y++) {
                    brickRoot = transform;
                    float posX = rootPostion.x + (x - (gridSizeX - 1) / 2f) * gridHorizontalDelta;
                    float posY = rootPostion.y + (y - (gridSizeY - 1) / 2f) * gridVerticalDelta;
                    Instantiate(_brickPrefab, new Vector3(posX, posY, rootPostion.z), Quaternion.identity, brickRoot);
                }
            }
        }
        
        public int PlaceBricks(Action onBrickDestroyed) {
            ClearGrid();

            float posX = 0;
            float posY = 0;

            BasicBrick brick;
            for (int x = 0; x < gridSizeX; x++) {
                for (int y = 0; y < gridSizeY; y++) {
                    brickRoot = transform;
                    posX = rootPostion.x + (x - (gridSizeX - 1) / 2f) * gridHorizontalDelta;
                    posY = rootPostion.y + (y - (gridSizeY - 1) / 2f) * gridVerticalDelta;
                    brick = Instantiate(_brickPrefab, new Vector3(posX, posY, rootPostion.z), Quaternion.identity, brickRoot);

                    brick.SetOnHit(onBrickDestroyed);
                }
            }

            return gridSizeX * gridSizeY;
        }

        private void ClearGrid() {
            foreach (Transform child in brickRoot) {
                Destroy(child.gameObject);
            }
        }
    }
}