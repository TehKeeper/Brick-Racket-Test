using GameplayLogic;
using MiniIT.SceneLogic;
using UnityEngine;

namespace MiniIT.GameplayLogic
{
    /// <summary>Bouncing platform controlled by player </summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class PlatformController : MonoBehaviour, ISetBounds, IPausable
    {
        [Tooltip("Main scene camera")]
        [SerializeField] private Camera mainCamera = null;

        [Tooltip("Default platform dimensions")]
        [SerializeField] private Vector2 platformDimensions = new Vector2(1f, 0.25f);

        [Tooltip("Box collider that will reflect ball")]
        [SerializeField] private BoxCollider2D bounceBox = null;

        private SpriteRenderer spriteRenderer = null;

        /// <summary>Offset difference betweeen real postion of platform and pointer hit </summary>
        private Vector3 dragOffset;

        /// <summary>Flag up if platform is currently dragged </summary>
        private bool isDragging = false;

        /// <summary>Postion for calculation platform velocity </summary>
        private float previousPositionX;

        public float HorizontalVelocity { get; private set; }

        /// <summary>Flag to lock controls. If true platform cannot be moved by player </summary>
        private bool controlsLocked = true;


        #region Cached values

        private float screenLeftBound = 0;
        private float screenRightBound = 0;
        private float platformExtentX = 0;

        /// <summary>Cached transform </summary>
        public Transform PlatformTransform => platformTransform ??= transform;

        //Caching transform because transform actually is a GetComponent<Transform> method.
        private Transform platformTransform = null;

        /// <summary>Platform dimensions </summary>
        public Vector2 Dimensions => platformDimensions;

        private Vector3 defaultPosition;

        #endregion

        /// <summary>Flag if objec is initialized </summary>
        private bool initialized = false;

        private void Awake()
        {
            if (!VariablesCheckup())
            {
                enabled = false;
                return;
            }

            SetUpDimensions(Dimensions);

            defaultPosition = PlatformTransform.position;
            previousPositionX = defaultPosition.x;

            ScreenManager.Subscribe(this);
            GameplayManager.Subscribe(this);

            initialized = true;
        }

        /// <summary>Sets up sizes for sprite and bounce box </summary>
        /// <param name="dimensions">Dimensions to change</param>
        private void SetUpDimensions(Vector2 dimensions)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.size = dimensions;
            bounceBox.size = dimensions;
            platformExtentX = dimensions.x / 2f;
        }

        /// <summary> Checks if variables is set in inspector</summary>
        /// <returns>True is all variables set in inspector, false if not</returns>
        private bool VariablesCheckup()
        {
            if (!mainCamera)
            {
                Debug.LogError("Camera is missing!");
                return false;
            }

            return true;
        }

        private void Update()
        {
            if (!isDragging)
                return;

            Vector3 newPosition = ClampPositionToBounds(GetMouseWorldPosition() + dragOffset);
            PlatformTransform.position = newPosition;
            HorizontalVelocity = newPosition.x - previousPositionX;
            previousPositionX = newPosition.x;
        }

        public void OnMouseDown()
        {
            if (controlsLocked)
                return;

            isDragging = true;
            dragOffset = PlatformTransform.position - GetMouseWorldPosition();
        }

        public void OnMouseUp()
        {
            if (!isDragging)
                return;

            isDragging = false;
            HorizontalVelocity = 0;
        }

        /// <summary>Translates mouse screen position to world </summary>
        /// <returns></returns>
        private Vector3 GetMouseWorldPosition()
        {
            Vector3 mousePosition = Input.mousePosition;
            return mainCamera.ScreenToWorldPoint(
                new Vector3(mousePosition.x, mousePosition.y, mainCamera.nearClipPlane)
            );
        }

        /// <summary>Limits movement of platform so it's never exit playground </summary>
        /// <param name="position">Desired position</param>
        /// <returns>Limited position</returns>
        private Vector3 ClampPositionToBounds(Vector3 position)
        {
            float clampedX = Mathf.Clamp(position.x, screenLeftBound + platformExtentX,
                screenRightBound - platformExtentX
            );

            return new Vector3(clampedX, defaultPosition.y, defaultPosition.z);
        }

        /// <summary>Define world bound by bottomLeftCorner, width and height of screen</summary>
        public void SetWorldBounds(Vector3 bottomLeftCorner, float width, float height)
        {
            screenLeftBound = bottomLeftCorner.x;
            screenRightBound = screenLeftBound + width;
            Debug.Log($"Bounds set: {screenLeftBound}, {screenRightBound}");
        }

        /// <summary>Calculates horizontal offset between center of platform and submitted position </summary>
        /// <param name="ballTransformPosition">Target position</param>
        /// <returns>horizontal offset between center of platform and submitted position</returns>
        public float GetOffset(Vector3 ballTransformPosition)
        {
            return ballTransformPosition.x - PlatformTransform.position.x;
        }

        public void Pause(bool b)
        {
            controlsLocked = b;
        }

        /// <summary>Sets platform to default position</summary>
        public void ResetPosition()
        {
            if (!initialized)
            {
                return;
            }

            PlatformTransform.position = defaultPosition;
        }

        private void OnDisable()
        {
            ScreenManager.Unsubscribe(this);
            GameplayManager.Unsubscribe(this);
        }
    }
}