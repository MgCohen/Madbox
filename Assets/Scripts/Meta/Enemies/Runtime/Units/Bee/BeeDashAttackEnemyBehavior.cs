using Madbox.Entities;
using UnityEngine;

namespace Madbox.Enemies
{
    /// <summary>
    /// High-priority behavior: when the target is within range and attack cooldown has elapsed,
    /// performs a short dash toward the target (transform step or optional rigidbody impulse).
    /// Dash and cooldown timings are read from <see cref="Enemy"/> via <see cref="EntityAttribute"/> keys,
    /// matching the entity-attribute pattern used by player attack view logic.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BeeDashAttackEnemyBehavior : MonoBehaviour, IEnemyBehavior
    {
        [Header("Attack (dash)")]
        [SerializeField]
        private EntityAttribute attackRangeAttribute;

        [SerializeField]
        private EntityAttribute attackCooldownSecondsAttribute;

        [SerializeField]
        private EntityAttribute dashDurationSecondsAttribute;

        [SerializeField]
        private EntityAttribute dashSpeedAttribute;

        [SerializeField]
        private EntityAttribute dashImpulseAttribute;

        [SerializeField]
        private EntityAttribute dashDamageAttribute;

        [SerializeField]
        private bool useRigidbodyImpulseForDash;

        private float attackCooldownRemaining;
        private float dashTimeRemaining;
        private Vector3 dashDirectionFlat;
        private bool impulseAppliedForCurrentDash;

        public bool TryAcceptControl(Enemy data, in EnemyInputContext input)
        {
            if (data == null)
            {
                return false;
            }

            float dt = Time.deltaTime;
            if (dashTimeRemaining <= 0f && attackCooldownRemaining > 0f)
            {
                attackCooldownRemaining = Mathf.Max(0f, attackCooldownRemaining - dt);
            }

            Transform self = data != null ? data.transform : null;
            Transform target = input.PlayerData != null ? input.PlayerData.Transform : null;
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

            float attackRange = data != null ? data.GetFloatAttribute(attackRangeAttribute) : 0f;
            if (attackRange <= 0f)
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
            Transform target = input.PlayerData != null ? input.PlayerData.Transform : null;
            Rigidbody body = data != null ? data.GetComponent<Rigidbody>() : null;
            if (self == null)
            {
                return;
            }

            if (dashTimeRemaining > 0f)
            {
                float dashBefore = dashTimeRemaining;
                float dashSpeed = data != null ? data.GetFloatAttribute(dashSpeedAttribute) : 0f;
                float dashImpulse = data != null ? data.GetFloatAttribute(dashImpulseAttribute) : 0f;
                TickDash(self, body, dashSpeed, dashImpulse, deltaTime);
                if (dashBefore > 0f && dashTimeRemaining <= 0f)
                {
                    float cooldown = data != null ? data.GetFloatAttribute(attackCooldownSecondsAttribute) : 0f;
                    attackCooldownRemaining = Mathf.Max(0f, cooldown);
                }

                return;
            }

            if (target == null)
            {
                return;
            }

            float range = data != null ? data.GetFloatAttribute(attackRangeAttribute) : 0f;
            if (range <= 0f)
            {
                return;
            }

            Vector3 toTarget = target.position - self.position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;
            if (distance > range || distance <= Mathf.Epsilon)
            {
                return;
            }

            dashDirectionFlat = toTarget / distance;
            float duration = data != null ? data.GetFloatAttribute(dashDurationSecondsAttribute) : 0f;
            dashTimeRemaining = Mathf.Max(0f, duration);
            impulseAppliedForCurrentDash = false;
            if (dashDirectionFlat.sqrMagnitude > Mathf.Epsilon)
            {
                self.rotation = Quaternion.LookRotation(dashDirectionFlat, Vector3.up);
            }

            TryApplyDashDamageToPlayer(data, in input);
            float dashSpeedExecute = data != null ? data.GetFloatAttribute(dashSpeedAttribute) : 0f;
            float dashImpulseExecute = data != null ? data.GetFloatAttribute(dashImpulseAttribute) : 0f;
            TickDash(self, body, dashSpeedExecute, dashImpulseExecute, deltaTime);
            if (dashTimeRemaining <= 0f)
            {
                float cooldown = data != null ? data.GetFloatAttribute(attackCooldownSecondsAttribute) : 0f;
                attackCooldownRemaining = Mathf.Max(0f, cooldown);
            }
        }

        private void TryApplyDashDamageToPlayer(Enemy data, in EnemyInputContext input)
        {
            if (dashDamageAttribute == null || data == null || !TryResolvePlayerDamageable(in input, out Damageable damageable))
            {
                return;
            }

            float amount = data.GetFloatAttribute(dashDamageAttribute);
            if (amount > 0f)
            {
                damageable.TryApplyDamage(amount, data.transform.position);
            }
        }

        private bool TryResolvePlayerDamageable(in EnemyInputContext input, out Damageable damageable)
        {
            damageable = null;
            Transform playerRoot = input.PlayerData != null ? input.PlayerData.Transform : null;
            if (playerRoot == null)
            {
                return false;
            }

            damageable = playerRoot.GetComponentInChildren<Damageable>(true);
            return damageable != null && damageable.IsAlive;
        }

        private void TickDash(Transform self, Rigidbody body, float dashSpeed, float dashImpulse, float deltaTime)
        {
            if (useRigidbodyImpulseForDash && body != null && body.isKinematic == false)
            {
                ApplyDashImpulseIfNeeded(body, dashImpulse);
            }
            else if (body != null && body.isKinematic == false && dashSpeed > 0f)
            {
                Vector3 v = body.velocity;
                Vector3 planar = dashDirectionFlat * dashSpeed;
                body.velocity = new Vector3(planar.x, v.y, planar.z);
            }
            else if (dashSpeed > 0f)
            {
                self.position += dashDirectionFlat * (dashSpeed * deltaTime);
            }

            dashTimeRemaining = Mathf.Max(0f, dashTimeRemaining - deltaTime);
        }

        private void ApplyDashImpulseIfNeeded(Rigidbody body, float dashImpulse)
        {
            if (impulseAppliedForCurrentDash)
            {
                return;
            }

            body.AddForce(dashDirectionFlat * dashImpulse, ForceMode.Impulse);
            impulseAppliedForCurrentDash = true;
        }

        public void OnQuit(Enemy data)
        {
            if (data == null)
            {
                return;
            }

            dashTimeRemaining = 0f;
            impulseAppliedForCurrentDash = false;
        }
    }
}
