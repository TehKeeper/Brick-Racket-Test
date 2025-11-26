using UnityEngine;
using UnityEngine.Serialization;

namespace MiniIT.GameplayLogic
{
    /// <summary>Class that controls ingame ball - applies forces to it and turns it on and off</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class BallController : MonoBehaviour
    {
        [Tooltip("Force applied on first launch")]
        [SerializeField] private float startForce = 200;

        [FormerlySerializedAs("horForce")]
        [Tooltip("Max horizontal force applied to ball on bounce")]
        [SerializeField] private float horizontalForce = 200;

        [FormerlySerializedAs("vertForce")]
        [Tooltip("Max horizontal force applied to ball on bounce")]
        [SerializeField] private float verticalForce = 200;

        [Tooltip("Bounce platform")]
        [SerializeField] private PlatformController platform;

        [Range(0.0001f, 10f)]
        [Tooltip(
            "Max velocicity of ball\nThe more the velocity - the less horizontal and vertical forces will be applied")]
        [SerializeField] private float velocityLimit = 6;

        #region Cached object values with lazy initialization

        public Transform BallTransform => ballTransform ??= transform;
        private Transform ballTransform = null;
        private Rigidbody2D rigidBody = null;
        private Rigidbody2D RigidBody => rigidBody ??= GetComponent<Rigidbody2D>();
        private GameObject ballGameObject = null;
        private GameObject BallGameObject => ballGameObject ??= gameObject;

        #endregion

        public float Radius => BALL_RADIUS;

        //ball radius might be changed during gameplay in further iterations
        private const float BALL_RADIUS = 0.135f;

        #region Cached values

        /// <summary>Cached squared value of velocity limit for better calculations </summary>
        private float velocityTime = 0;

        private Vector3 defaultPosition;

        /// <summary>Cached squared value of velocity limit for better calculations </summary>
        private float velocityLimitSquared = 1;

        #endregion

        /// <summary> Initialization flag </summary>
        private bool initialized = false;

        private void Awake()
        {
            ballTransform = transform;
            rigidBody = GetComponent<Rigidbody2D>();

            velocityLimitSquared = velocityLimit * velocityLimit;
            defaultPosition = ballTransform.position;

            initialized = true;
        }


        [ContextMenu("Launch Ball")]
        public void LaunchBallTest()
        {
            rigidBody.AddForce(Vector2.up * startForce);
        }

        [ContextMenu("Reset Ball")]
        public void ResetBall()
        {
            RigidBody.Sleep();
            ballTransform.position = defaultPosition;
            RigidBody.velocity = Vector2.zero;
            RigidBody.WakeUp();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                float sqrVelocity = RigidBody.velocity.sqrMagnitude;
                velocityTime = Mathf.Min(1, sqrVelocity / velocityLimitSquared);
                Vector2 platformRigidbodyVelocity =
                    new Vector2(
                        (platform.HorizontalVelocity + platform.GetOffset(ballTransform.position)) *
                        Mathf.Lerp(horizontalForce, horizontalForce * 0.05f, velocityTime),
                        Mathf.Lerp(verticalForce, verticalForce * 0.05f, velocityTime));
                RigidBody.AddForce(platformRigidbodyVelocity);
            }
        }

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (col.gameObject.CompareTag("DeathZone"))
            {
                GameplayManager.Instance.RemoveBall(this);
            }
        }

        /// <summary>Puts ball to a new position </summary>
        /// <param name="newPosition">New position root</param>
        /// <param name="vOffset">Vertical offset</param>
        public void SetPosition(Vector3 newPosition, float vOffset)
        {
            if (initialized)
            {
                RigidBody.Sleep();
            }

            BallTransform.position = newPosition + Vector3.up * (vOffset + Radius);
            if (initialized)
            {
                RigidBody.velocity = Vector2.zero;
                RigidBody.WakeUp();
            }
        }

        /// <summary>Pushes ball towards direction </summary>
        /// <param name="direction">Normalized direction vector</param>
        /// <param name="force">Optional force. If not specified default force is used</param>
        public void ApplyForce(Vector2 direction, float force = -1)
        {
            if (RigidBody.isKinematic)
                RigidBody.isKinematic = false;

            RigidBody.AddForce(direction * (force < 0 ? startForce : force));
        }

        /// <summary>Makes ball kinematic if true, dynamic is false </summary>
        public void SetKinematic(bool b)
        {
            RigidBody.isKinematic = b;
        }

        /// <summary>Turns on and off game object </summary>
        public void Enable(bool b)
        {
            BallGameObject.SetActive(b);
        }

        /// <summary>Destroys game object </summary>
        public void DestroyBall()
        {
            Destroy(BallGameObject);
        }
    }
}