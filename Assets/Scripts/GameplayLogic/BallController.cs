using System;
using UnityEngine;

namespace MiniIT.GameplayLogic {
    [RequireComponent(typeof(Rigidbody2D))]
    public class BallController : MonoBehaviour {
        private Transform ballTransform = null;
        private Rigidbody2D rigidbody = null;

        [SerializeField] private float testForce = 200;
        [SerializeField] private float horForce = 200;
        [SerializeField] private float vertForce = 200;
        [SerializeField] private PlatformController platform;

        [Range(0.0001f, 10f)]
        [SerializeField] private float velocityLimit;

        [SerializeField] private float velocityTime;

        [SerializeField] private float velocitySqr;
        private Vector3 defaultPosition;
        private float velocityLimitSquared;

        private void Awake() {
            ballTransform = transform;
            rigidbody = GetComponent<Rigidbody2D>();

            velocityLimitSquared = velocityLimit * velocityLimit;
            defaultPosition = ballTransform.position;
        }

        private void Update() {
            if (Input.GetKeyDown(KeyCode.Escape)) {
                ResetBall();
            }

            if (Input.GetKeyDown(KeyCode.Space)) {
                LaunchBallTest();
            }

            velocitySqr = rigidbody.velocity.sqrMagnitude;
        }

        [ContextMenu("Launch Ball")]
        public void LaunchBallTest() {
            rigidbody.AddForce(Vector2.up * testForce);
        }

        [ContextMenu("Reset Ball")]
        public void ResetBall() {
            rigidbody.Sleep();
            ballTransform.position = defaultPosition;
            rigidbody.velocity = Vector2.zero;
            rigidbody.WakeUp();
        }

        private void OnCollisionEnter2D(Collision2D collision) {
            if (collision.gameObject.CompareTag("Player")) {
                //float rigidbodyVelocity = platform.HorizontalVelocity;
                float sqrVelocity = rigidbody.velocity.sqrMagnitude;
                velocityTime = Mathf.Min(1, sqrVelocity / velocityLimitSquared);
                Vector2 platformRigidbodyVelocity =
                    new Vector2(
                        (platform.HorizontalVelocity + platform.GetOffset(ballTransform.position)) *
                        Mathf.Lerp(horForce, horForce * 0.05f, velocityTime),
                        Mathf.Lerp(vertForce, vertForce * 0.05f, velocityTime));
                rigidbody.AddForce(platformRigidbodyVelocity);
            }
        }
    }
}