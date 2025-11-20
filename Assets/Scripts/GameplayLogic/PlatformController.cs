using MiniIT.SceneLogic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MiniIT.GameplayLogic {
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class PlatformController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, ISetBounds {
        [SerializeField] private Camera mainCamera;

        private SpriteRenderer spriteRenderer;

        private Vector3 dragOffset;
        private bool isDragging;


        #region Cached values

        private float screenLeftBound;
        private float screenRightBound;
        private float platformHalfWidth;

        /// <summary>Cached transform </summary>
        private Transform platformTransform;

        #endregion

        private void Awake() {
            if (!VariablesCheckup()) {
                enabled = false;
                return;
            }

            spriteRenderer = GetComponent<SpriteRenderer>();
            platformHalfWidth = spriteRenderer.bounds.size.x / 2f;

            //Caching transform because transform actually is a GetComponent<Transform> method.
            platformTransform = transform;

            ScreenManager.Subscribe(this);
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

        public void OnBeginDrag(PointerEventData eventData) {
            Debug.Log("Begin Drag");
            isDragging = true;

            dragOffset = transform.position - MousePosition(eventData);
        }

        public void OnDrag(PointerEventData eventData) {
            if (!isDragging)
                return;

            Vector3 newPosition = ClampPositionToBounds(MousePosition(eventData) + dragOffset);

            Vector3 platformPosition = platformTransform.position;
            platformTransform.position = new Vector3(newPosition.x, transform.position.y, platformPosition.z);
        }

        public void OnEndDrag(PointerEventData eventData) {
            isDragging = false;
        }

        private Vector3 MousePosition(PointerEventData eventData) {
            return mainCamera.ScreenToWorldPoint(
                new Vector3(eventData.position.x, eventData.position.y, mainCamera.nearClipPlane)
            );
        }

        private Vector3 ClampPositionToBounds(Vector3 position) {
            float clampedX = Mathf.Clamp(position.x, screenLeftBound + platformHalfWidth,
                screenRightBound - platformHalfWidth
            );

            return new Vector3(clampedX, position.y, position.z);
        }

        public void SetWorldBounds(Vector3 bottomLeftCorner, float width, float height) {
            screenLeftBound = bottomLeftCorner.x;
            screenRightBound = screenLeftBound + width;
            Debug.Log($"Bounds set: {screenLeftBound}, {screenRightBound}");
        }
    }
}