using System;
using System.Collections.Generic;
using Madbox.Entities;
using UnityEngine;

namespace Madbox.Enemies
{
    /// <summary>
    /// Orchestrates enemy lifecycle: spawns via <see cref="EnemyFactory"/> and tracks alive instances.
    /// </summary>
    public sealed class EnemyService
    {
        public EnemyService(EnemyFactory factory)
        {
            if (factory == null)
            {
                throw new ArgumentNullException(nameof(factory));
            }

            this.factory = factory;
        }

        public int AliveEnemies
        {
            get
            {
                PruneDeadEnemies();
                return alive.Count;
            }
        }

        private readonly EnemyFactory factory;

        private readonly HashSet<Enemy> alive = new HashSet<Enemy>();

        public Enemy Spawn(Enemy prefab, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            if (prefab == null)
            {
                throw new ArgumentNullException(nameof(prefab));
            }

            Enemy enemy = factory.Create(prefab, position, rotation, parent);
            Register(enemy);
            return enemy;
        }

        public bool Register(Enemy enemy)
        {
            if (enemy == null || enemy.IsInitialized == false)
            {
                return false;
            }

            return alive.Add(enemy);
        }

        public bool Unregister(Enemy enemy)
        {
            if (enemy == null)
            {
                return false;
            }

            return alive.Remove(enemy);
        }

        public IReadOnlyCollection<Enemy> GetAllAlive()
        {
            PruneDeadEnemies();
            return alive;
        }

        private void PruneDeadEnemies()
        {
            if (alive.Count == 0)
            {
                return;
            }

            List<Enemy> deadEnemies = null;
            foreach (Enemy enemy in alive)
            {
                if (!IsAliveEnemy(enemy))
                {
                    deadEnemies ??= new List<Enemy>();
                    deadEnemies.Add(enemy);
                }
            }

            if (deadEnemies == null)
            {
                return;
            }

            for (int i = 0; i < deadEnemies.Count; i++)
            {
                Enemy dead = deadEnemies[i];
                alive.Remove(dead);
                if (dead != null)
                {
                    if (Application.isPlaying)
                    {
                        UnityEngine.Object.Destroy(dead.gameObject);
                    }
                    else
                    {
                        UnityEngine.Object.DestroyImmediate(dead.gameObject);
                    }
                }
            }
        }

        private static bool IsAliveEnemy(Enemy enemy)
        {
            if (enemy == null)
            {
                return false;
            }

            Damageable damageable = enemy.GetComponentInChildren<Damageable>(true);
            if (damageable == null)
            {
                return true;
            }

            return damageable.IsAlive;
        }
    }
}
