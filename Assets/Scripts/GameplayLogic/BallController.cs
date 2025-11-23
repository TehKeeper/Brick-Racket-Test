using System;
using UnityEngine;

namespace MiniIT.GameplayLogic {
    [RequireComponent(typeof(Rigidbody2D))]
    public class BallController : MonoBehaviour {
        private Transform BallTransform => ballTransform ??= transform;
        private Transform ballTransform = null;
        private Rigidbody2D rigidBody = null;

        [SerializeField] private float testForce = 200;
        [SerializeField] private float horForce = 200;
        [SerializeField] private float vertForce = 200;
        [SerializeField] private PlatformController platform;

        public float Radius => BALL_RADIUS;
        private const float BALL_RADIUS = 0.135f;

        [Range(0.0001f, 10f)]
        [SerializeField] private float velocityLimit = 6;

        [SerializeField] private float velocityTime; //todo make private after tests

        private Vector3 defaultPosition;
        private float velocityLimitSquared = 1;
        private bool initialized = false;

        private void Awake() {
            ballTransform = transform;
            rigidBody = GetComponent<Rigidbody2D>();

            velocityLimitSquared = velocityLimit * velocityLimit;
            defaultPosition = ballTransform.position;

            initialized = true;
        }


        [ContextMenu("Launch Ball")]
        public void LaunchBallTest() {
            rigidBody.AddForce(Vector2.up * testForce);
        }

        [ContextMenu("Reset Ball")]
        public void ResetBall() {
            rigidBody.Sleep();
            ballTransform.position = defaultPosition;
            rigidBody.velocity = Vector2.zero;
            rigidBody.WakeUp();
        }

        private void OnCollisionEnter2D(Collision2D collision) {
            if (collision.gameObject.CompareTag("Player")) {
                //float rigidbodyVelocity = platform.HorizontalVelocity;
                float sqrVelocity = rigidBody.velocity.sqrMagnitude;
                velocityTime = Mathf.Min(1, sqrVelocity / velocityLimitSquared);
                Vector2 platformRigidbodyVelocity =
                    new Vector2(
                        (platform.HorizontalVelocity + platform.GetOffset(ballTransform.position)) *
                        Mathf.Lerp(horForce, horForce * 0.05f, velocityTime),
                        Mathf.Lerp(vertForce, vertForce * 0.05f, velocityTime));
                rigidBody.AddForce(platformRigidbodyVelocity);
            }
        }

        /// <summary>Puts ball to a new position </summary>
        /// <param name="newPosition">New position root</param>
        /// <param name="vOffset">Vertical offset</param>
        public void SetPosition(Vector3 newPosition, float vOffset) {
            if(initialized) {
                rigidBody.Sleep();
            }
            BallTransform.position = newPosition + Vector3.up * (vOffset + Radius);
            if (initialized) {
                rigidBody.velocity = Vector2.zero;
                rigidBody.WakeUp();
            }
        }

        /// <summary>Pushes ball towards direction </summary>
        /// <param name="direction">Normalized direction vector</param>
        /// <param name="force">Optional force. If not specified default force is used</param>
        public void ApplyForce(Vector2 direction, float force = -1) {
            if (rigidBody.isKinematic)
                rigidBody.isKinematic = false;
            
            rigidBody.AddForce(direction * (force < 0 ? testForce : force));
        }
    }
}