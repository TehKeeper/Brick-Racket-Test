using System;
using UnityEngine;

namespace MiniIT.GameplayLogic {
    public class BasicBrick : MonoBehaviour {
        private Action onHitHandler;

        public void SetOnHit(Action brickDestroyed) {
            onHitHandler = brickDestroyed;
        }

        private void OnCollisionEnter2D(Collision2D col) {
            if (col.transform.CompareTag("Ball")) {
                onHitHandler?.Invoke();
                onHitHandler = null;
                Destroy(gameObject);
            }
        }
    }
}