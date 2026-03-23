using Madbox.Players;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Madbox.Enemies.Tests
{
    public sealed class BeeEnemyBehaviorsTests
    {
        [Test]
        public void DashAttack_WhenTargetInsideRange_ClaimsAndMovesAlongX()
        {
            var enemyGo = new GameObject("Enemy");
            var playerGo = new GameObject("Player");
            enemyGo.transform.position = Vector3.zero;
            playerGo.transform.position = new Vector3(3f, 0f, 0f);

            var enemy = enemyGo.AddComponent<Enemy>();
            enemy.Initialize();
            var dash = enemyGo.AddComponent<BeeDashAttackEnemyBehavior>();
            var chase = enemyGo.AddComponent<BeeChaseEnemyBehavior>();

            var player = playerGo.AddComponent<Player>();
            var input = new EnemyInputContext(player);

            RunEnemyFrame(enemy, in input, 0.05f, dash, chase);

            Assert.Greater(enemyGo.transform.position.x, 0.01f, "Dash should advance toward the player on X.");

            Object.DestroyImmediate(enemyGo);
            Object.DestroyImmediate(playerGo);
        }

        [Test]
        public void Runner_WhenAttackOnCooldown_ChaseMovesEnemy()
        {
            var enemyGo = new GameObject("Enemy");
            var playerGo = new GameObject("Player");
            enemyGo.transform.position = Vector3.zero;
            playerGo.transform.position = new Vector3(3f, 0f, 0f);

            var enemy = enemyGo.AddComponent<Enemy>();
            enemy.Initialize();
            var dash = enemyGo.AddComponent<BeeDashAttackEnemyBehavior>();
            var chase = enemyGo.AddComponent<BeeChaseEnemyBehavior>();
            SerializedObject dashSo = new SerializedObject(dash);
            dashSo.FindProperty("attackRange").floatValue = 5f;
            dashSo.FindProperty("attackCooldownSeconds").floatValue = 10f;
            dashSo.FindProperty("dashDurationSeconds").floatValue = 0.15f;
            dashSo.FindProperty("dashSpeed").floatValue = 15f;
            dashSo.ApplyModifiedPropertiesWithoutUndo();
            SerializedObject chaseSo = new SerializedObject(chase);
            chaseSo.FindProperty("chaseSpeed").floatValue = 4f;
            chaseSo.ApplyModifiedPropertiesWithoutUndo();

            var player = playerGo.AddComponent<Player>();
            var input = new EnemyInputContext(player);

            for (int i = 0; i < 20; i++)
            {
                RunEnemyFrame(enemy, in input, 0.05f, dash, chase);
            }

            playerGo.transform.position = new Vector3(40f, 0f, 0f);
            float xBeforeChaseOnly = enemyGo.transform.position.x;

            for (int i = 0; i < 15; i++)
            {
                RunEnemyFrame(enemy, in input, 0.05f, dash, chase);
            }

            Assert.Greater(enemyGo.transform.position.x, xBeforeChaseOnly, "Chase should advance while attack cooldown blocks a new dash.");

            Object.DestroyImmediate(enemyGo);
            Object.DestroyImmediate(playerGo);
        }

        [Test]
        public void DashAttack_WhenTargetOutOfRange_DoesNotClaimSoChaseCanRun()
        {
            var enemyGo = new GameObject("Enemy");
            var playerGo = new GameObject("Player");
            enemyGo.transform.position = Vector3.zero;
            playerGo.transform.position = new Vector3(50f, 0f, 0f);

            var enemy = enemyGo.AddComponent<Enemy>();
            enemy.Initialize();
            var dash = enemyGo.AddComponent<BeeDashAttackEnemyBehavior>();
            var chase = enemyGo.AddComponent<BeeChaseEnemyBehavior>();

            var player = playerGo.AddComponent<Player>();
            var input = new EnemyInputContext(player);

            RunEnemyFrame(enemy, in input, 0.05f, dash, chase);

            Assert.Greater(enemyGo.transform.position.x, 0.01f, "Chase should move when attack is out of range.");

            Object.DestroyImmediate(enemyGo);
            Object.DestroyImmediate(playerGo);
        }

        private static void RunEnemyFrame(
            Enemy enemy,
            in EnemyInputContext input,
            float deltaTime,
            BeeDashAttackEnemyBehavior dash,
            BeeChaseEnemyBehavior chase)
        {
            IEnemyBehavior winner = null;
            if (dash.TryAcceptControl(enemy, in input))
            {
                winner = dash;
            }
            else if (chase.TryAcceptControl(enemy, in input))
            {
                winner = chase;
            }

            winner?.Execute(enemy, in input, deltaTime);
        }
    }
}
