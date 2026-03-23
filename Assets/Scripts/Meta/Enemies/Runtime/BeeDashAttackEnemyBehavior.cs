using Madbox.Entities;
using UnityEngine;

namespace Madbox.Enemies
{
    /// <summary>
    /// High-priority behavior: when the target is within range and attack cooldown has elapsed,
    /// performs a short dash toward the target (transform step or optional rigidbody impulse).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BeeDashAttackEnemyBehavior : MonoBehaviour, IEnemyBehavior
    {
        [Header("Attack (dash)")]
        [SerializeField]
        [Min(0f)]
        private float attackRange = 4f;

        [SerializeField]
        [Min(0f)]
        private float attackCooldownSeconds = 1.25f;

        [SerializeField]
        [Min(0f)]
        private float dashDurationSeconds = 0.35f;

        [SerializeField]
        [Min(0f)]
        private float dashSpeed = 12f;

        [SerializeField]
        private bool useRigidbodyImpulseForDash;

        [SerializeField]
        [Min(0f)]
        private float dashImpulse = 8f;

        private float attackCooldownRemaining;
        private float dashTimeRemaining;
        private Vector3 dashDirectionFlat;
        private bool impulseAppliedForCurrentDash;

        public bool TryAcceptControl(Enemy data, in EnemyInputContext input)
        {
            float dt = Time.deltaTime;
            if (dashTimeRemaining <= 0f && attackCooldownRemaining > 0f)
            {
                attackCooldownRemaining = Mathf.Max(0f, attackCooldownRemaining - dt);
            }

            Transform self = data != null ? data.transform : null;
            Transform target = GetPlayerTransform(in input);
            if (self == null)
            {
                return false;
            }

            if (dashTimeRemaining > 0f)
            {
                return true;
            }

            if (target == null || attackCooldownRemaining > 0f)
            {
                return false;
            }

            Vector3 toTarget = target.position - self.position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;
            if (distance > attackRange || distance <= Mathf.Epsilon)
            {
                return false;
            }

            return true;
        }

        public void Execute(Enemy data, in EnemyInputContext input, float deltaTime)
        {
            Transform self = data != null ? data.transform : null;
            Transform target = GetPlayerTransform(in input);
            Rigidbody body = data != null ? data.GetComponent<Rigidbody>() : null;
            if (self == null)
            {
                return;
            }

            if (dashTimeRemaining > 0f)
            {
                float dashBefore = dashTimeRemaining;
                TickDash(self, body, deltaTime);
                if (dashBefore > 0f && dashTimeRemaining <= 0f)
                {
                    attackCooldownRemaining = attackCooldownSeconds;
                }

                return;
            }

            if (target == null)
            {
                return;
            }

            Vector3 toTarget = target.position - self.position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;
            if (distance > attackRange || distance <= Mathf.Epsilon)
            {
                return;
            }

            dashDirectionFlat = toTarget / distance;
            dashTimeRemaining = dashDurationSeconds;
            impulseAppliedForCurrentDash = false;
            ApplyFacing(self, dashDirectionFlat);
            TickDash(self, body, deltaTime);
            if (dashTimeRemaining <= 0f)
            {
                attackCooldownRemaining = attackCooldownSeconds;
            }
        }

        public void OnQuit(Enemy data)
        {
            dashTimeRemaining = 0f;
            impulseAppliedForCurrentDash = false;
        }

        private void TickDash(Transform self, Rigidbody body, float deltaTime)
        {
            if (useRigidbodyImpulseForDash && body != null && body.isKinematic == false)
            {
                if (impulseAppliedForCurrentDash == false)
                {
                    body.AddForce(dashDirectionFlat * dashImpulse, ForceMode.Impulse);
                    impulseAppliedForCurrentDash = true;
                }
            }
            else if (dashSpeed > 0f)
            {
                self.position += dashDirectionFlat * (dashSpeed * deltaTime);
            }

            dashTimeRemaining = Mathf.Max(0f, dashTimeRemaining - deltaTime);
        }

        private static void ApplyFacing(Transform self, Vector3 flatForward)
        {
            if (flatForward.sqrMagnitude <= Mathf.Epsilon)
            {
                return;
            }

            self.rotation = Quaternion.LookRotation(flatForward, Vector3.up);
        }

        private static Transform GetPlayerTransform(in EnemyInputContext input)
        {
            return input.PlayerData != null ? input.PlayerData.Transform : null;
        }
    }
}
