using System;
using System.Collections;
using Madbox.App.Animation;
using Madbox.Entities;
using UnityEngine;

namespace Madbox.Enemies
{
    /// <summary>
    /// Hit reaction: optional planar knockback away from the attacker (applied in <see cref="LateUpdate"/> so chase/dash
    /// velocity from <see cref="EnemyBehaviorRunner"/> cannot overwrite the same frame), optional hit stun that disables
    /// the runner, hit animation, and death presentation.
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
        private Rigidbody knockbackRigidbody;

        [SerializeField]
        [Min(0f)]
        private float knockbackImpulseForce = 10f;

        [SerializeField]
        [Min(0f)]
        private float hitStunSeconds;

        [SerializeField]
        private EnemyBehaviorRunner behaviorRunner;

        private Coroutine hitStunRoutine;

        private bool hasPendingKnockback;

        private Vector3 pendingKnockbackAttackerWorldPosition;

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

            if (knockbackRigidbody == null)
            {
                knockbackRigidbody = GetComponent<Rigidbody>();
            }

            if (behaviorRunner == null)
            {
                behaviorRunner = GetComponent<EnemyBehaviorRunner>();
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

            if (hitStunRoutine != null)
            {
                StopCoroutine(hitStunRoutine);
                hitStunRoutine = null;
            }

            hasPendingKnockback = false;

            if (behaviorRunner != null && hitStunSeconds > 0f && damageable != null && damageable.IsAlive)
            {
                behaviorRunner.enabled = true;
            }
        }

        private void OnDamaged(object sender, DamagedEventArgs e)
        {
            bool alive = damageable != null && damageable.IsAlive;

            if (!alive)
            {
                if (hitStunRoutine != null)
                {
                    StopCoroutine(hitStunRoutine);
                    hitStunRoutine = null;
                }
            }
            else if (hitStunSeconds > 0f && behaviorRunner != null)
            {
                if (hitStunRoutine != null)
                {
                    StopCoroutine(hitStunRoutine);
                }

                hitStunRoutine = StartCoroutine(HitStunRoutine());
            }

            QueueKnockback(e.AttackerWorldPosition);

            if (alive && animationController != null && !string.IsNullOrEmpty(hitStateName))
            {
                animationController.Play(hitStateName);
            }
        }

        private IEnumerator HitStunRoutine()
        {
            if (behaviorRunner != null)
            {
                behaviorRunner.enabled = false;
            }

            yield return new WaitForSeconds(hitStunSeconds);

            if (behaviorRunner != null && damageable != null && damageable.IsAlive)
            {
                behaviorRunner.enabled = true;
            }

            hitStunRoutine = null;
        }

        private void LateUpdate()
        {
            if (!hasPendingKnockback)
            {
                return;
            }

            hasPendingKnockback = false;
            ApplyKnockbackImpulse(pendingKnockbackAttackerWorldPosition);
        }

        private void QueueKnockback(Vector3 attackerWorldPosition)
        {
            hasPendingKnockback = true;
            pendingKnockbackAttackerWorldPosition = attackerWorldPosition;
        }

        private void ApplyKnockbackImpulse(Vector3 attackerWorldPosition)
        {
            if (knockbackRigidbody == null || knockbackRigidbody.isKinematic || knockbackImpulseForce <= 0f)
            {
                return;
            }

            Vector3 push = ComputePlanarPushAway(attackerWorldPosition);
            Vector3 v = knockbackRigidbody.velocity;
            Vector3 planar = push * knockbackImpulseForce;
            knockbackRigidbody.velocity = new Vector3(planar.x, v.y, planar.z);
        }

        private Vector3 ComputePlanarPushAway(Vector3 attackerWorldPosition)
        {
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

            return push;
        }

        private void OnDied(object sender, EventArgs _)
        {
            if (hitStunRoutine != null)
            {
                StopCoroutine(hitStunRoutine);
                hitStunRoutine = null;
            }

            if (animationController != null && !string.IsNullOrEmpty(deathStateName))
            {
                animationController.Play(deathStateName);
            }

            deathLifecycle?.BeginDeathPresentation();
        }
    }
}
