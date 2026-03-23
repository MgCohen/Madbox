using UnityEngine;

namespace Madbox.Enemies
{
    /// <summary>
    /// Delays root destroy after death so death animation can play; disables combat/trigger colliders immediately.
    /// Used by <see cref="EnemyService"/> when scheduling delayed destroys.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EnemyDeathLifecycle : MonoBehaviour
    {
        [SerializeField]
        [Min(0f)]
        private float destroyDelaySeconds = 1.5f;

        public float DestroyDelaySeconds => destroyDelaySeconds;

        private void Awake()
        {
            enabled = false;
        }

        /// <summary>
        /// Called when the enemy is considered dead (HP depleted). Safe to call once.
        /// </summary>
        public void BeginDeathPresentation()
        {
            DisableInteractionColliders();
            DisableEnemyBehaviours();
            enabled = true;
        }

        private void DisableInteractionColliders()
        {
            Collider[] colliders = GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = false;
            }
        }

        private void DisableEnemyBehaviours()
        {
            MonoBehaviour[] behaviours = GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour b = behaviours[i];
                if (b == null || b == this)
                {
                    continue;
                }

                if (b is IEnemyBehavior || b is EnemyBehaviorRunner || b is EnemyFrameContextProvider)
                {
                    b.enabled = false;
                }
            }
        }
    }
}
