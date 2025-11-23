using MiniIT.SceneLogic;
using UnityEngine;

namespace MiniIT.GameplayLogic {
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class PlatformController : MonoBehaviour, ISetBounds, IPaused {
        [SerializeField] private Camera mainCamera;
        [SerializeField] private Vector2 platformDimensions = new Vector2(1f, 0.25f);

        private SpriteRenderer spriteRenderer = null;

        private Vector3 dragOffset;
        private bool isDragging = false;

        private float previousPositionX;
        public float HorizontalVelocity { get; private set; }

        private bool controlsLocked = true;


        #region Cached values

        private float screenLeftBound = 0;
        private float screenRightBound = 0;
        private float platformHalfWidth = 0;

        /// <summary>Cached transform </summary>
        public Transform PlatformTransform => platformTransform ??= transform;

        //Caching transform because transform actually is a GetComponent<Transform> method.
        private Transform platformTransform = null;

        public Vector2 Dimensions => platformDimensions;

        private Vector3 defaultPosition;
        private bool initialized = false;

        #endregion

        private void Awake() {
            if (!VariablesCheckup()) {
                enabled = false;
                return;
            }

            spriteRenderer = GetComponent<SpriteRenderer>();
            platformHalfWidth = spriteRenderer.bounds.size.x / 2f;


            defaultPosition = PlatformTransform.position;
            previousPositionX = defaultPosition.x;


            ScreenManager.Subscribe(this);
            GameplayManager.Subscribe(this);

            initialized = true;
        }

        /// <summary> Checks if variables is set in inspector</summary>
        /// <returns>True is all variables set in inspector, false if not</returns>
        private bool VariablesCheckup() {
            if (!mainCamera) {
                Debug.LogError("Camera is missing!");
                return false;
            }

            return true;
        }

        private void Update() {
            if (!isDragging)
                return;

            Vector3 newPosition = ClampPositionToBounds(GetMouseWorldPosition() + dragOffset);
            PlatformTransform.position = newPosition;
            HorizontalVelocity = newPosition.x - previousPositionX;
            previousPositionX = newPosition.x;
        }

        public void OnMouseDown() {
            if (controlsLocked)
                return;

            isDragging = true;
            dragOffset = PlatformTransform.position - GetMouseWorldPosition();
        }

        public void OnMouseUp() {
            if (!isDragging)
                return;

            isDragging = false;
            HorizontalVelocity = 0;
        }

        private Vector3 GetMouseWorldPosition() {
            return mainCamera.ScreenToWorldPoint(
                new Vector3(Input.mousePosition.x, Input.mousePosition.y, mainCamera.nearClipPlane)
            );
        }

        private Vector3 ClampPositionToBounds(Vector3 position) {
            float clampedX = Mathf.Clamp(position.x, screenLeftBound + platformHalfWidth,
                screenRightBound - platformHalfWidth
            );

            return new Vector3(clampedX, defaultPosition.y, defaultPosition.z);
        }

        public void SetWorldBounds(Vector3 bottomLeftCorner, float width, float height) {
            screenLeftBound = bottomLeftCorner.x;
            screenRightBound = screenLeftBound + width;
            Debug.Log($"Bounds set: {screenLeftBound}, {screenRightBound}");
        }

        public float GetOffset(Vector3 ballTransformPosition) {
            return ballTransformPosition.x - PlatformTransform.position.x;
        }

        public void Pause(bool b) {
            controlsLocked = b;
            Debug.Log($"Controls locked: {b}");
        }

        private void OnDisable() {
            ScreenManager.Unsubscribe(this);
            GameplayManager.Unsubscribe(this);
        }

        public void ResetPosition() {
            if (!initialized) {
                return;
            }
            
            PlatformTransform.position = defaultPosition;
        }
    }
}