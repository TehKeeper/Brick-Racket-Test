using System;
using ArrowheadInteractive.Sound;
using UnityEngine;

namespace MiniIT.GameplayLogic
{
    /// <summary>Basic behaviour of brick</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class BasicBrick : MonoBehaviour
    {
        /// <summary>Event that invoked when brick hit </summary>
        private event Action OnHitHandler;

        /// <summary>Sets executable code </summary>
        /// <param name="brickDestroyed"></param>
        public void SetOnHit(Action brickDestroyed)
        {
            OnHitHandler += brickDestroyed;
        }

        private void OnCollisionEnter2D(Collision2D col)
        {
            if (col.transform.CompareTag("Ball"))
            {
                OnHitHandler?.Invoke();
                OnHitHandler = null;    //prevents repetitive execution of event

                SoundManager.PlaySound(SysSoundKey.BrickPop);

                Destroy(gameObject);
            }
        }
    }
}