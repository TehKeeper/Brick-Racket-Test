using System;
using Doozy.Runtime.UIManager.Components;
using GameplayLogic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MiniIT.GameplayLogic {
    public class GameplayManager : MonoBehaviour {
        public static GameplayManager Instance { get; private set; }

        [SerializeField] private BallController ball;
        [SerializeField] private PlatformController platform;
        [SerializeField] private UISlider inclineSlider;
        [SerializeField] private LineRenderer inclineLine;
        [SerializeField] private BrickRootGrid brickRootGrid;

        [SerializeField] private NoticeModule notice;

        private float inclination;
        private GameObject sliderGameObject;
        private bool isPaused = true;
        private int currentBrickCount = 0;
        private int currentBallCount;
        private static event Action OnGameLost = delegate { Debug.Log("You lose!"); };
        private static event Action OnGameWon = delegate { Debug.Log("You won!"); };


        public static event Action<bool> OnPaused;

        private void Awake() {
            if (Instance != null) {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            sliderGameObject = inclineSlider.gameObject;
            NewGame();
            
            OnGameLost += GameLost;
            OnGameWon += GameWon;
        }

        private void GameWon() {
            notice.Activate("You won!");
        }

        private void GameLost() {
            notice.Activate("You lose!");
        }

        public void NewGame() {
            notice.Deactivate();
            currentBallCount = 1;
            ResetPlayground();
            currentBrickCount = brickRootGrid.PlaceBricks(BrickDestroyed);
        }

        private void Update() {
            if (Input.GetKeyDown(KeyCode.Escape)) {
                ResetPlayground();
            }
        }

        /// <summary>Changes inclination of ball during first launch</summary>
        public void ChangeInclination(float incline) {
            inclination = incline;
            Vector3 ballTransformPosition = ball.BallTransform.position;
            inclineLine.SetPositions(new []{ballTransformPosition, ballTransformPosition + GetDirectionFromIncline(inclination)*2f});
        }

        /// <summary>Launches ball. Used by incline slider on pointer up </summary>
        public void LaunchBall() {
            ball.ApplyForce(GetDirectionFromIncline(inclination));
            inclineSlider.SetValueWithoutNotify(0.5f);
            inclination = 0.5f;
            inclineLine.enabled = false;
            sliderGameObject.SetActive(false);

            Pause(false);
        }

        private void Pause(bool b) {
            isPaused = b;
            OnPaused?.Invoke(isPaused);
        }

        private Vector3 GetDirectionFromIncline(float f) {
            float degrees = Mathf.Lerp(135, 45, f);
            return new Vector3(Mathf.Cos(Mathf.Deg2Rad * degrees), Mathf.Sin(Mathf.Deg2Rad * degrees),0);
        }


        private void ResetPlayground() {
            Pause(true);
            sliderGameObject.SetActive(true);
            platform.ResetPosition();

            ball.SetKinematic(true);
            ball.SetPosition(platform.PlatformTransform.position, platform.Dimensions.y);
            ball.Enable(true);
        }

        public static void Subscribe(IPaused observer) {
            observer.Pause(Instance == null ? true : Instance.isPaused);
            OnPaused += observer.Pause;
        }

        public static void Unsubscribe(IPaused observer) {
            OnPaused -= observer.Pause;
        }

        private void BrickDestroyed() {
            currentBrickCount--;
            if (currentBrickCount > 0) {
                return;
            }
            
            OnGameWon?.Invoke();
            Pause(true);
            ball.Enable(false);
        }

        public void RemoveBall(BallController ballController) {
            
            
            currentBallCount--;
            if (currentBallCount > 0) {
                ballController.DestroyBall();
                
                return;
            }

            Pause(true);
            ball = ballController;
            ball.Enable(false);
            ball.SetKinematic(true);

            OnGameLost?.Invoke();
            
        }
    }

    public interface IPaused {
        public void Pause(bool b);
    }

    [Serializable]
    public class NoticeModule  {
        [SerializeField] private GameObject noticeRoot;
        [SerializeField] private TMP_Text displayText;
        
        public void Activate(string message) {
            displayText.text = message;
            noticeRoot.SetActive(true);
        }

        public void Deactivate() {
            noticeRoot.SetActive(false);
        }
    }
}