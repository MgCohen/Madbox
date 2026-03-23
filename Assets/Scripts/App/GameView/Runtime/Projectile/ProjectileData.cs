using Madbox.Entities;
using UnityEngine;

namespace Madbox.App.GameView.Projectile
{
    /// <summary>
    /// Projectile stats as attributes (damage, speed); list matching <see cref="EntityAttribute"/> entries on the component.
    /// </summary>
    public sealed class ProjectileData : Entity
    {
        [SerializeField]
        private EntityAttribute damageAttribute;

        [SerializeField]
        private EntityAttribute speedAttribute;

        public float Damage
        {
            get => GetFloatAttribute(damageAttribute);
            set => SetFloatAttribute(damageAttribute, value);
        }

        public float Speed
        {
            get => GetFloatAttribute(speedAttribute);
            set => SetFloatAttribute(speedAttribute, value);
        }
    }
}
