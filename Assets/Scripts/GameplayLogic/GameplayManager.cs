using System;
using Doozy.Runtime.UIManager.Components;
using GameplayLogic;
using UnityEngine;

namespace MiniIT.GameplayLogic
{
    /// <summary>Main manager that controls the game processes</summary>
    public class GameplayManager : MonoBehaviour
    {
        /// <summary>Static link to manager </summary>
        public static GameplayManager Instance { get; private set; }

        [Tooltip("Main ball controller")]
        [SerializeField] private BallController ball;

        [Tooltip("Scene Platform controller")]
        [SerializeField] private PlatformController platform;

        [Tooltip("Slider that allow change of vector during ball first launch")]
        [SerializeField] private UISlider inclineSlider;

        [Tooltip("LineRender that will display ball initial launch vector")]
        [SerializeField] private LineRenderer inclineLine;

        [Tooltip("Bricks spawner")]
        [SerializeField] private BrickRootGrid brickRootGrid;

        [Space]
        [Tooltip("Separate module for displaying win/lose notice")]
        [SerializeField] private NoticeModule notice;


        private GameObject sliderGameObject = null;

        /// <summary>Used to define victory. If ball count is 0 </summary>
        private float inclination = 0.5f;

        /// <summary>Flag to display if game is paused. Used to block control of platform</summary>
        private bool isPaused = true;

        /// <summary>Used to define victory. If brick count is 0 game is won </summary>
        private int currentBrickCount = 1;

        /// <summary>Used to define loss. If ball count is 0 game is lost </summary>
        private int currentBallCount = 1;

        /// <summary>Event that occurs if game is lost</summary>
        private static event Action OnGameLost = delegate { Debug.Log("You lose!"); };

        /// <summary>Event that occurs if game is won</summary>
        private static event Action OnGameWon = delegate { Debug.Log("You won!"); };

        /// <summary>Event that occurs game paused or unpaused</summary>
        public static event Action<bool> OnPaused;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject); //destroy object if one already exists on scene
                return;
            }

            if (!VariablesCheckup())
            {
                enabled = false;
                return;
            }

            Instance = this;
            //DontDestroyOnLoad(gameObject); //assumed that this manager will only exist on scene

            sliderGameObject = inclineSlider.gameObject;
            NewGame();

            OnGameLost += notice.ShowGameLost;
            OnGameWon += notice.ShowGameWon;
        }

        /// <summary>Resets playground and starts new game </summary>
        private void NewGame()
        {
            notice.Deactivate();
            currentBallCount = 1;
            ResetPlayground();
            currentBrickCount = brickRootGrid.PlaceBricks(BrickDestroyed);
        }

        /// <summary>Resets playground to it's default state </summary>
        private void ResetPlayground()
        {
            Pause(true);
            sliderGameObject.SetActive(true);
            platform.ResetPosition();

            ball.SetKinematic(true);
            ball.SetPosition(platform.PlatformTransform.position, platform.Dimensions.y);
            ball.Enable(true);
        }

        /// <summary>Changes inclination of ball during first launch</summary>
        public void ChangeInclination(float incline)
        {
            inclination = incline;
            Vector3 ballTransformPosition = ball.BallTransform.position;
            inclineLine.SetPositions(new[]
                {ballTransformPosition, ballTransformPosition + GetDirectionFromIncline(inclination) * 2f});
        }

        /// <summary>Launches ball. Used by incline slider on pointer up </summary>
        public void LaunchBall()
        {
            ball.ApplyForce(GetDirectionFromIncline(inclination));
            inclineSlider.SetValueWithoutNotify(0.5f);
            inclination = 0.5f;
            inclineLine.enabled = false;
            sliderGameObject.SetActive(false);

            Pause(false);
        }

        /// <summary>Pausing game </summary>
        /// <param name="b"></param>
        private void Pause(bool b)
        {
            if (isPaused == b)
            {
                return;
            }

            isPaused = b;
            OnPaused?.Invoke(isPaused);
            //this bit is a two-state Final State Machine
        }

        /// <summary>Calculates direction vector from inclination value </summary>
        /// <param name="f">Inclination value from 0 to 1</param>
        /// <param name="angleDelta">Direction angle deviation from 90 degrees (12-hours clock arrow for reference)</param>
        /// <returns>Direction vector</returns>
        private Vector3 GetDirectionFromIncline(float f, float angleDelta = 45)
        {
            float degrees = Mathf.Lerp(90 + angleDelta, 90 - angleDelta, f);
            return new Vector3(Mathf.Cos(Mathf.Deg2Rad * degrees), Mathf.Sin(Mathf.Deg2Rad * degrees), 0);
        }

        /// <summary>Subscribing to event on pause state changed </summary>
        /// <param name="observer"></param>
        public static void Subscribe(IPausable observer)
        {
            observer.Pause(Instance == null ? true : Instance.isPaused);
            OnPaused += observer.Pause;
        }

        /// <summary>Unsubscribing from event on pause state changed. Use on subscriber destruction </summary>
        /// <param name="observer"></param>
        public static void Unsubscribe(IPausable observer)
        {
            OnPaused -= observer.Pause;
        }

        /// <summary>Event that happen on destruction of one of the bricks </summary>
        private void BrickDestroyed()
        {
            currentBrickCount--;
            if (currentBrickCount > 0)
            {
                return;
            }

            OnGameWon?.Invoke();
            Pause(true);
            ball.Enable(false);
        }

        public void RemoveBall(BallController ballController)
        {
            currentBallCount--;
            if (currentBallCount > 0)
            {
                ballController.DestroyBall();

                return;
            }

            Pause(true);
            ball = ballController;
            ball.Enable(false);
            ball.SetKinematic(true);

            OnGameLost?.Invoke();
        }

        private void OnDestroy()
        {
            OnGameLost -= notice.ShowGameLost;
            OnGameWon -= notice.ShowGameWon;
        }

        /// <summary> Checks if variables is set in inspector</summary>
        /// <returns>True is all variables set in inspector, false if not</returns>
        private bool VariablesCheckup()
        {
            if (!ball)
            {
                Debug.LogError("Ball controller is missing!");
                return false;
            }

            if (!platform)
            {
                Debug.LogError("Platform controller is missing!");
                return false;
            }

            if (!inclineSlider)
            {
                Debug.LogError("Incline slider is missing!");
                return false;
            }

            if (!inclineLine)
            {
                Debug.LogError("Incline line is missing!");
                return false;
            }

            if (brickRootGrid)
            {
                return true;
            }

            Debug.LogError("Brick root grid is missing!");
            return true;
        }
    }
}