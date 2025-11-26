using UnityEngine;

// ReSharper disable CheckNamespace
namespace MiniIT.SceneLogic
{
    public class ScreenBoundsCollider : MonoBehaviour, ISetBounds
    {
        [SerializeField] private BoxCollider2D ceiling = null;
        [SerializeField] private BoxCollider2D floor = null;
        [SerializeField] private BoxCollider2D wallLeft = null;
        [SerializeField] private BoxCollider2D wallRight = null;
        [Header("Colliders in top left and right corners inclined by 45 degrees")]
        [SerializeField] private BoxCollider2D cornerLeft = null;
        [SerializeField] private BoxCollider2D cornerRight = null;

        [Range(0.1f, 2f)]
        [SerializeField] private float colliderThickness = 0.5f;

        private void Awake()
        {
            if (!VariablesCheckup())
            {
                enabled = false;
                return;
            }

            ScreenManager.Subscribe(this);
        }

        /// <summary> Checks if variables is set in inspector</summary>
        /// <returns>True is all variables set in inspector, false if not</returns>
        private bool VariablesCheckup()
        {
            if (!ceiling)
            {
                Debug.LogError("Ceiling is missing!");
                return false;
            }

            if (!floor)
            {
                Debug.LogError("Floor is missing!");
                return false;
            }

            if (!wallLeft)
            {
                Debug.LogError("Left wall is missing!");
                return false;
            }

            if (!wallRight)
            {
                Debug.LogError("Right wall is missing!");
                return false;
            }

            if (ScreenManager.Instance)
                return true;

            Debug.LogError("Screen manager is missing!");
            return false;
        }


        /// <summary> Adjusts colliders to screen bounds </summary>
        public void SetWorldBounds(Vector3 bottomLeftCorner, float width, float height)
        {
            floor.size = new Vector2(width + colliderThickness * 2, colliderThickness);
            floor.offset = new Vector2(0, bottomLeftCorner.y - colliderThickness / 2f);

            ceiling.size = new Vector2(width + colliderThickness * 2, colliderThickness);
            ceiling.offset = new Vector2(0, height + bottomLeftCorner.y + colliderThickness / 2f);

            wallLeft.size = new Vector2(colliderThickness, height);
            wallLeft.offset = new Vector2(bottomLeftCorner.x - colliderThickness / 2f, 0);

            wallRight.size = new Vector2(colliderThickness, height);
            wallRight.offset = new Vector2(width + bottomLeftCorner.x + colliderThickness / 2f, 0);

            cornerLeft.size = new Vector2(colliderThickness * 1.5f, height / 5f);
            cornerLeft.transform.position = new Vector3(bottomLeftCorner.x, height / 2f, 0);

            cornerRight.size = new Vector2(colliderThickness * 1.5f, height / 5f);
            cornerRight.transform.position = new Vector3(bottomLeftCorner.x + width, height / 2f, 0);
        }

        private void OnDisable()
        {
            ScreenManager.Unsubscribe(this);
        }
    }
}