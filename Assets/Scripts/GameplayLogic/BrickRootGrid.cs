using System;
using MiniIT.GameplayLogic;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameplayLogic
{
    /// <summary>Instantiates bricks in a pattern </summary>
    public class BrickRootGrid : MonoBehaviour
    {
        [FormerlySerializedAs("_brickPrefab")] [SerializeField]
        private BasicBrick brickPrefab;

        [Space]
        [Header("Distance between center of each brick")]
        [SerializeField] private float gridHorizontalDelta = 0.5f;

        [SerializeField] private float gridVerticalDelta = 0.25f;

        [Space]
        [Header("Grid dimensions")]
        [SerializeField] private int gridSizeX = 4;

        [SerializeField] private int gridSizeY = 4;

        private Transform brickRoot = null;
        private Transform BrickRoot => brickRoot ??= transform;
        private Vector3 rootPosition;

        private bool initialized;

        private void Awake()
        {
            if (!VariablesCheckup())
            {
                enabled = false;
                return;
            }

            brickRoot = transform;
            rootPosition = BrickRoot.position;

            initialized = true;
        }

        /// <summary>Places bricks in rectangular pattern</summary>
        /// <param name="onBrickDestroyed">Action if brick is destroyed</param>
        /// <returns>Amount of bricks instantiated</returns>
        public int PlaceBricks(Action onBrickDestroyed)
        {
            if (!initialized)
            {
                rootPosition = BrickRoot.position;
            }

            ClearGrid();

            float posX = 0; //caching those values before iterator lowers memory allocations
            float posY = 0;
            BasicBrick brick;

            for (int x = 0; x < gridSizeX; x++)
            {
                for (int y = 0; y < gridSizeY; y++)
                {
                    posX = rootPosition.x + (x - (gridSizeX - 1) / 2f) * gridHorizontalDelta;
                    posY = rootPosition.y + (y - (gridSizeY - 1) / 2f) * gridVerticalDelta;
                    brick = Instantiate(brickPrefab, new Vector3(posX, posY, rootPosition.z), Quaternion.identity,
                        BrickRoot);

                    brick.SetOnHit(onBrickDestroyed);
                }
            }

            return gridSizeX * gridSizeY;
        }

        /// <summary>Destroys all objects in grid if there is any </summary>
        private void ClearGrid()
        {
            foreach (Transform child in BrickRoot)
            {
                Destroy(child.gameObject);
            }
        }

        /// <summary> Checks if variables is set in inspector</summary>
        /// <returns>True is all variables set in inspector, false if not</returns>
        private bool VariablesCheckup()
        {
            if (!brickPrefab)
            {
                Debug.LogError("Brick prefab is missing!");
                return false;
            }

            return true;
        }
    }
}