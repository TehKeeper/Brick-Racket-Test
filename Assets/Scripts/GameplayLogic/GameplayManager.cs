using UnityEngine;

namespace MiniIT.GameplayLogic {
    public class GameplayManager : MonoBehaviour {
        
        public static GameplayManager Instance { get; private set; }
        public bool BallLaunched { get; private set; }

        [SerializeField] private BallController ball;
        [SerializeField] private PlatformController platform;

        private void Awake() {
            if (Instance != null) {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(this);
            
            
        }
        
        private void Update() {
            if (Input.GetKeyDown(KeyCode.Escape)) {
                ResetBall();
            }
            
        }

        

        private void ResetBall() {
            ball.SetPosition(platform.PlatformTransform.position, platform.Dimensions.y);
        }
    }
}