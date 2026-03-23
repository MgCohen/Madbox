using System;
using Madbox.App.Animation;
using Madbox.Entities;
using UnityEngine;

namespace Madbox.Enemies
{
    /// <summary>
    /// Knockback on hit, death animation and lifecycle when HP reaches zero.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EnemyCombatFeedback : MonoBehaviour
    {
        [SerializeField]
        private Damageable damageable;

        [SerializeField]
        private AnimationController animationController;

        [SerializeField]
        private string hitStateName = "Damage";

        [SerializeField]
        private string deathStateName = "Die";

        [SerializeField]
        private EnemyDeathLifecycle deathLifecycle;

        [SerializeField]
        [Min(0f)]
        private float knockbackDistance = 0.35f;

        private void Awake()
        {
            if (damageable == null)
            {
                damageable = GetComponentInChildren<Damageable>(true);
            }

            if (animationController == null)
            {
                animationController = GetComponentInChildren<AnimationController>(true);
            }

            if (deathLifecycle == null)
            {
                deathLifecycle = GetComponent<EnemyDeathLifecycle>();
            }
        }

        private void OnEnable()
        {
            if (damageable != null)
            {
                damageable.Damaged += OnDamaged;
                damageable.Died += OnDied;
            }
        }

        private void OnDisable()
        {
            if (damageable != null)
            {
                damageable.Damaged -= OnDamaged;
                damageable.Died -= OnDied;
            }
        }

        private void OnDamaged(object sender, DamagedEventArgs e)
        {
            ApplyKnockback(e.AttackerWorldPosition);
            if (animationController != null && !string.IsNullOrEmpty(hitStateName))
            {
                animationController.Play(hitStateName);
            }
        }

        private void OnDied(object sender, EventArgs _)
        {
            if (animationController != null && !string.IsNullOrEmpty(deathStateName))
            {
                animationController.Play(deathStateName);
            }

            deathLifecycle?.BeginDeathPresentation();
        }

        private void ApplyKnockback(Vector3 attackerWorldPosition)
        {
            if (knockbackDistance <= 0f)
            {
                return;
            }

            Vector3 self = transform.position;
            Vector3 push = self - attackerWorldPosition;
            push.y = 0f;
            if (push.sqrMagnitude < 0.0001f)
            {
                push = -transform.forward;
            }
            else
            {
                push.Normalize();
            }

            transform.position += push * knockbackDistance;
        }
    }
}
