using System;
using UnityEngine;

namespace MiniIT.SceneLogic {
    public class ScreenManager : MonoBehaviour {
        [SerializeField] private Camera mainCamera = null;
        private float screenWidth = -1;
        private float screenHeight = -1;
        private Vector3 screenBottomLeft;

        public float ScreenWidth => screenWidth;
        public float ScreenHeight => screenHeight;

        public Vector3 ScreenBottomLeft => screenBottomLeft;

        public static ScreenManager Instance { get; private set; }
        
        private static event Action<Vector3, float, float> OnWorldBoundsSet;
        
        public static bool Initialized { get; private set; }

        private void Awake() {
            if (Instance != null) {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(this);

            CalculateWorldBounds();
            Initialized = true;
        }

        

        /// <summary>Projecting screen bounds to world </summary>
        private void CalculateWorldBounds() {
            screenBottomLeft = mainCamera.ScreenToWorldPoint(new Vector3(0, 0, mainCamera.nearClipPlane));
            Vector3 screenTopRight =
                mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, mainCamera.nearClipPlane));

            screenWidth = screenTopRight.x - screenBottomLeft.x;
            screenHeight = screenTopRight.y - screenBottomLeft.y;

            OnWorldBoundsSet?.Invoke(screenBottomLeft, screenWidth, screenHeight);
        }

        /// <summary>Subscribing to changes of screen bounds to execute dependent scripts after changes applied </summary>
        public static void Subscribe(ISetBounds subscriber) {
            if (Instance) {
                subscriber.SetWorldBounds(Instance.screenBottomLeft, Instance.screenWidth, Instance.screenHeight);
            }

            OnWorldBoundsSet += subscriber.SetWorldBounds;
        }

        /// <summary>Unsubscribe to changes before subscriber cease to exist </summary>
        public static void Unsubscribe(ISetBounds subscriber) {
            OnWorldBoundsSet -= subscriber.SetWorldBounds;
        }
    }
}