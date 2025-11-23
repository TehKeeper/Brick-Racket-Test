using System;
using Doozy.Runtime.UIManager.Components;
using UnityEngine;
using UnityEngine.UI;

namespace MiniIT.GameplayLogic {
    public class GameplayManager : MonoBehaviour {
        public static GameplayManager Instance { get; private set; }
        public bool BallLaunched { get; private set; }

        [SerializeField] private BallController ball;
        [SerializeField] private PlatformController platform;
        [SerializeField] private UISlider inclineSlider;
        private float inclination;
        private GameObject sliderGameObject;
        private bool isPaused = true;

        public static event Action<bool> OnPaused;

        private void Awake() {
            if (Instance != null) {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            sliderGameObject = inclineSlider.gameObject;
            ResetBall();
        }

        private void Update() {
            if (Input.GetKeyDown(KeyCode.Escape)) {
                ResetBall();
            }
        }
        
        public void ChangeInclination(float incline) {
            inclination = incline;
        }

        public void LaunchBall() {
            ball.ApplyForce(GetDirectionFromIncline(inclination));
            inclineSlider.SetValueWithoutNotify(0.5f);
            inclination = 0.5f;
            sliderGameObject.SetActive(false);

            Pause(false);
        }

        private void Pause(bool b) {
            isPaused = b;
            OnPaused?.Invoke(isPaused);
        }

        private Vector2 GetDirectionFromIncline(float f) {
            float degrees = Mathf.Lerp(135, 45, f);
            return new Vector2(Mathf.Cos(Mathf.Deg2Rad * degrees), Mathf.Sin(Mathf.Deg2Rad * degrees));
        }

        


        private void ResetBall() {
            ball.SetPosition(platform.PlatformTransform.position, platform.Dimensions.y);
        }

        public static void Subscribe(IPaused observer) {
            observer.Pause(Instance == null ? true : Instance.isPaused);
            OnPaused += observer.Pause;
        }

        public static void Unsubscribe(IPaused observer) {
            OnPaused -= observer.Pause;
        }
    }

    public interface IPaused {
        public void Pause(bool b);
    }
}