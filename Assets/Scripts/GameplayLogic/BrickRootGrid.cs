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

        private Transform brickRoot = null;
        private Transform BrickRoot => brickRoot ??= transform;
        private Vector3 rootPostion;
        private bool initialized;

        private void Awake() {
            brickRoot = transform;
            rootPostion = BrickRoot.position;

            initialized = true;
        }

        public int PlaceBricks(Action onBrickDestroyed) {
            if (!initialized) {
                rootPostion = BrickRoot.position;
            }

            ClearGrid();

            float posX = 0;
            float posY = 0;

            BasicBrick brick;
            for (int x = 0; x < gridSizeX; x++) {
                for (int y = 0; y < gridSizeY; y++) {
                    posX = rootPostion.x + (x - (gridSizeX - 1) / 2f) * gridHorizontalDelta;
                    posY = rootPostion.y + (y - (gridSizeY - 1) / 2f) * gridVerticalDelta;
                    brick = Instantiate(_brickPrefab, new Vector3(posX, posY, rootPostion.z), Quaternion.identity,
                        BrickRoot);

                    brick.SetOnHit(onBrickDestroyed);
                }
            }

            return gridSizeX * gridSizeY;
        }

        private void ClearGrid() {
            foreach (Transform child in BrickRoot) {
                Destroy(child.gameObject);
            }
        }
    }
}