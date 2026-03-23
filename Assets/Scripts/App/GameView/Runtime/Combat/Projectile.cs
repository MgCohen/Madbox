using Madbox.App.GameView.Projectile;
using Madbox.Entities;
using UnityEngine;

namespace Madbox.App.GameView.Combat
{
    /// <summary>
    /// Presentation projectile: optional forward motion, scheduled lifetime, and trigger impact self-destruct.
    /// Use a trigger collider (and typically a Rigidbody) on this object. Assign the root to the <b>Projectile</b> layer; physics matrix disables Projectile–Projectile and Projectile–Character (player).
    /// </summary>
    public sealed class Projectile : MonoBehaviour
    {
        [SerializeField]
        private bool driveForwardMovement = true;

        [SerializeField]
        private float speed = 12f;

        [SerializeField]
        private ProjectileData projectileData;

        [SerializeField]
        [Min(0f)]
        private float lifetimeSeconds = 3f;

        [SerializeField]
        private bool destroyOnImpact = true;

        [SerializeField]
        [Min(0f)]
        private float damageWhenNoProjectileData = 1f;

        private bool destroyed;

        private void Start()
        {
            if (lifetimeSeconds > 0f)
            {
                ScheduleDestroyAfterSeconds(lifetimeSeconds);
            }
        }

        public void ScheduleDestroyAfterSeconds(float seconds)
        {
            if (seconds <= 0f)
            {
                return;
            }

            Destroy(gameObject, seconds);
        }

        // todo: Sets impact damage for this shot (weapon base plus modifiers at cast time); updates ProjectileData base when assigned.
        public void SetCastDamage(float damage)
        {
            float clamped = Mathf.Max(0f, damage);
            if (projectileData != null)
            {
                projectileData.Damage = clamped;
            }
            else
            {
                damageWhenNoProjectileData = clamped;
            }
        }

        private void Update()
        {
            if (!driveForwardMovement || destroyed)
            {
                return;
            }

            float moveSpeed = projectileData != null ? projectileData.Speed : speed;
            transform.position += transform.forward * (moveSpeed * Time.deltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            TryHandleImpact(other);
        }

        private void TryHandleImpact(Collider other)
        {
            if (!destroyOnImpact || destroyed || other == null)
            {
                return;
            }

            Damageable damageable = other.GetComponentInParent<Damageable>();
            if (damageable != null && damageable.IsAlive)
            {
                float damage = projectileData != null ? projectileData.Damage : damageWhenNoProjectileData;
                damageable.DoDamage(damage);
            }

            DestroySelf();
        }

        private void DestroySelf()
        {
            if (destroyed)
            {
                return;
            }

            destroyed = true;
            Destroy(gameObject);
        }
    }
}
