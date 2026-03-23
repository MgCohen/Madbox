using Madbox.App.Animation;
using Madbox.Enemies;
using Madbox.Entities;
using UnityEngine;

namespace Madbox.Players
{
    /// <summary>
    /// Overlap sphere using attack range for colliders with <see cref="Enemy"/>; drives the attack animator bool while a target is held.
    /// Facing runs in <see cref="Execute"/> while a target is held.
    /// </summary>
    public sealed class PlayerAttackViewBehavior : MonoBehaviour, IPlayerBehavior
    {
        [SerializeField]
        private AnimationController animationController;

        [SerializeField]
        private AnimationAttribute attackingParameter;

        [SerializeField]
        private AnimationEventRouter animationEventRouter;

        [SerializeField]
        private AnimationEventDefinition attackHitEvent;

        [SerializeField]
        private EntityAttribute attackRangeAttribute;

        [SerializeField]
        private EntityAttribute attackDamageAttribute;

        [SerializeField]
        private EntityAttribute isAliveAttribute;

        [SerializeField]
        private LayerMask enemyLayers = ~0;

        [SerializeField]
        private float rayOriginHeight = 0.5f;

        [SerializeField]
        [Min(0f)]
        private float attackDamageWhenAttributeMissing = 1f;

        private Player currentPlayerData;
        private Transform currentAttackTarget;

        private void Awake()
        {
            if (animationController == null)
            {
                animationController = GetComponentInChildren<AnimationController>(true);
            }

            if (animationEventRouter == null)
            {
                animationEventRouter = GetComponentInChildren<AnimationEventRouter>(true);
            }
        }

        private void OnEnable()
        {
            if (animationEventRouter != null && attackHitEvent != null)
            {
                animationEventRouter.Register(attackHitEvent, OnAttackHitEvent);
            }
        }

        private void OnDisable()
        {
            if (animationEventRouter != null && attackHitEvent != null)
            {
                animationEventRouter.Unregister(attackHitEvent, OnAttackHitEvent);
            }

            currentPlayerData = null;
            currentAttackTarget = null;
            SetAttacking(false);
        }

        public bool TryAcceptControl(Player data, in PlayerInputContext _)
        {
            if (data == null || !IsEnabled(data, isAliveAttribute))
            {
                currentPlayerData = null;
                return false;
            }

            currentPlayerData = data;

            float range = data.GetFloatAttribute(attackRangeAttribute);
            if (range <= 0f)
            {
                return false;
            }

            if (currentAttackTarget != null)
            {
                if (!IsViableAttackTarget(currentAttackTarget) || !IsInHorizontalRange(currentAttackTarget, range))
                {
                    currentAttackTarget = null;
                }
                else
                {
                    SetAttacking(true);
                    return true;
                }
            }

            if (TryAcquireEnemyByOverlapSphere(range, out Transform enemy))
            {
                currentAttackTarget = enemy;
                SetAttacking(true);
                return true;
            }

            return false;
        }

        private static bool IsEnabled(Player data, EntityAttribute attribute)
        {
            if (attribute == null)
            {
                return true;
            }

            return data.GetBoolAttribute(attribute);
        }

        public void Execute(Player data, in PlayerInputContext _, float deltaTime)
        {
            if (currentAttackTarget != null)
            {
                FaceToward(currentAttackTarget);
            }
        }

        public void OnQuit(Player data)
        {
            currentPlayerData = null;
            currentAttackTarget = null;
            SetAttacking(false);
        }

        private void OnAttackHitEvent(AnimationEventContext _)
        {
            if (currentPlayerData == null || currentAttackTarget == null)
            {
                return;
            }

            float range = currentPlayerData.GetFloatAttribute(attackRangeAttribute);
            if (!IsInHorizontalRange(currentAttackTarget, range))
            {
                return;
            }

            Damageable damageable = TryResolveEnemyDamageable(currentAttackTarget);
            if (damageable == null || !damageable.IsAlive)
            {
                return;
            }

            float damage = ResolveAttackDamage(currentPlayerData);
            if (damage <= 0f)
            {
                return;
            }

            damageable.TryApplyDamage(damage, transform.position);
        }

        private float ResolveAttackDamage(Player data)
        {
            if (data == null || attackDamageAttribute == null)
            {
                return attackDamageWhenAttributeMissing;
            }

            return data.GetFloatAttribute(attackDamageAttribute);
        }

        private void SetAttacking(bool value)
        {
            if (animationController != null && attackingParameter != null)
            {
                animationController.SetBool(attackingParameter, value);
            }
        }

        private void FaceToward(Transform target)
        {
            Vector3 dir = target.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f)
            {
                return;
            }

            transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
        }

        private bool IsInHorizontalRange(Transform target, float range)
        {
            if (target == null)
            {
                return false;
            }

            Vector3 delta = target.position - transform.position;
            delta.y = 0f;
            return delta.sqrMagnitude <= range * range;
        }

        private static bool IsViableAttackTarget(Transform target)
        {
            if (target == null)
            {
                return false;
            }

            Damageable d = TryResolveEnemyDamageable(target);
            return d != null && d.IsAlive;
        }

        /// <summary>
        /// Attack targeting uses the enemy root (see <see cref="TryAcquireEnemyByOverlapSphere"/>). Damageable may live on a child (e.g. a "reactors" sub-object), so we resolve from descendants, not parents.
        /// </summary>
        private static Damageable TryResolveEnemyDamageable(Transform enemyRoot)
        {
            return enemyRoot != null ? enemyRoot.GetComponentInChildren<Damageable>(true) : null;
        }

        private Vector3 RayOrigin => transform.position + Vector3.up * rayOriginHeight;

        private bool TryAcquireEnemyByOverlapSphere(float range, out Transform enemy)
        {
            enemy = null;
            Vector3 origin = RayOrigin;
            Collider[] hits = Physics.OverlapSphere(origin, range, enemyLayers, QueryTriggerInteraction.Collide);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider c = hits[i];
                if (c == null)
                {
                    continue;
                }

                Enemy enemyData = c.GetComponentInParent<Enemy>();
                if (enemyData == null)
                {
                    continue;
                }

                if (!IsViableAttackTarget(enemyData.transform))
                {
                    continue;
                }

                enemy = enemyData.transform;
                return true;
            }

            return false;
        }
    }
}
