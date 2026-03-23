using UnityEngine;

namespace Madbox.Entities
{
    /// <summary>
    /// Tracks local current HP against an <see cref="Entity"/>'s max-HP attribute.
    /// Attackers resolve <see cref="Damageable"/> on the target (e.g. from collision) and call <see cref="DoDamage"/>.
    /// Use <see cref="Entity"/> for target identity (type checks, <see cref="Component"/> queries on the same object).
    /// </summary>
    public sealed class Damageable : MonoBehaviour
    {
        [SerializeField]
        private Entity entity;

        [SerializeField]
        private EntityAttribute maxHpAttribute;

        [SerializeField]
        private float currentHp;

        [SerializeField]
        private bool resetHealthInAwake = true;

        public Entity Entity => entity;

        public float CurrentHp => currentHp;

        public bool IsAlive => currentHp > 0f;

        public float MaxHp => ComputeMaxHp();

        private float ComputeMaxHp()
        {
            if (entity == null || maxHpAttribute == null)
            {
                return 0f;
            }

            return entity.GetFloatAttribute(maxHpAttribute);
        }

        private void Awake()
        {
            if (resetHealthInAwake)
            {
                ResetToFullHealth();
            }
        }

        public void ResetToFullHealth()
        {
            float max = ComputeMaxHp();
            currentHp = Mathf.Max(0f, max);
        }

        /// <summary>
        /// Applies damage to local current HP (clamped to zero). Returns false if no damage was applied.
        /// </summary>
        public bool DoDamage(float amount)
        {
            if (amount <= 0f || currentHp <= 0f)
            {
                return false;
            }

            currentHp = Mathf.Max(0f, currentHp - amount);
            return true;
        }
    }
}
