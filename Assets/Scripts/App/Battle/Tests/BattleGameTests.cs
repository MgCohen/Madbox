using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Madbox.Addressables.Contracts;
using Madbox.Battle;
using Madbox.Entities;
using Madbox.Enemies;
using Madbox.Levels;
using Madbox.Levels.Rules;
using Madbox.Players;
using Madbox.SceneFlow;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Madbox.Battle.Tests
{
    public class BattleGameTests
    {
        [Test]
        public void Tick_AfterElapsedRule_CompletesWithReason()
        {
            TimeElapsedCompleteRule rule = ScriptableObject.CreateInstance<TimeElapsedCompleteRule>();
            SetPrivateField(rule, "elapsedSeconds", 1f);
            SetPrivateField(rule, "endReason", GameEndReason.Win);

            LevelDefinition level = ScriptableObject.CreateInstance<LevelDefinition>();
            SetPrivateField(level, "sceneAssetReference", CreateSceneReference("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"));
            SetPrivateField(level, "enemyEntries", new List<LevelEnemySpawnEntry>());
            SetPrivateField(level, "gameRules", new List<LevelRuleDefinition> { rule });

            RuleHandlerRegistry ruleRegistry = new RuleHandlerRegistry();

            EnemyService enemyService = new EnemyService(new EnemyFactory());
            BattleGame game = new BattleGame(level, enemyService, ruleRegistry);

            GameEndReason? completedReason = null;
            game.OnCompleted += reason => completedReason = reason;

            game.Start();
            game.Tick(1.1f);

            Assert.AreEqual(BattleGameState.Done, game.CurrentState);
            Assert.AreEqual(GameEndReason.Win, completedReason);
            UnityEngine.Object.DestroyImmediate(level);
            UnityEngine.Object.DestroyImmediate(rule);
        }

        [Test]
        public void SpawnEnemyCopies_WithEnemySpawnParent_ParentsSpawnedEnemiesUnderTransform()
        {
            LevelDefinition level = ScriptableObject.CreateInstance<LevelDefinition>();
            SetPrivateField(level, "sceneAssetReference", CreateSceneReference("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"));
            SetPrivateField(level, "enemyEntries", new List<LevelEnemySpawnEntry>());
            SetPrivateField(level, "gameRules", new List<LevelRuleDefinition>());

            RuleHandlerRegistry ruleRegistry = new RuleHandlerRegistry();
            EnemyService enemyService = new EnemyService(new EnemyFactory());
            GameObject parentGo = new GameObject("EnemySpawnRoot");
            BattleGame game = new BattleGame(level, enemyService, ruleRegistry, parentGo.transform);

            Enemy prefab = CreateEnemyPrefab();
            game.SpawnEnemyCopies(prefab, 2, Vector3.zero, 2f);

            Assert.AreEqual(2, enemyService.AliveEnemies);
            foreach (Enemy alive in enemyService.GetAllAlive())
            {
                Assert.AreEqual(parentGo.transform, alive.transform.parent);
            }

            foreach (Enemy alive in enemyService.GetAllAlive())
            {
                UnityEngine.Object.DestroyImmediate(alive.gameObject);
            }

            UnityEngine.Object.DestroyImmediate(level);
            UnityEngine.Object.DestroyImmediate(prefab.gameObject);
            UnityEngine.Object.DestroyImmediate(parentGo);
        }

        private static Enemy CreateEnemyPrefab()
        {
            GameObject go = new GameObject("EnemyPrefab");
            go.AddComponent<EnemyMoveForwardBehaviour>();
            return go.AddComponent<Enemy>();
        }

        private static AssetReference CreateSceneReference(string guid)
        {
            return new AssetReference(guid);
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Field '{fieldName}' not found on {target.GetType().Name}.");
            field.SetValue(target, value);
        }

        [Test]
        public void CreatePrepareStartAfterAdditiveSceneLoadAsync_WithoutSessionCollaborators_ThrowsInvalidOperationException()
        {
            BattleGameFactory factory = new BattleGameFactory(new NullAddressablesGateway());
            SceneFlowLoadResult loadResult = new SceneFlowLoadResult(Guid.NewGuid(), "NonExistentScene", false);
            LevelDefinition level = ScriptableObject.CreateInstance<LevelDefinition>();
            try
            {
                Task<BattleGame> task = factory.CreatePrepareStartAfterAdditiveSceneLoadAsync(loadResult, level);
                InvalidOperationException caught = null;
                try
                {
                    task.GetAwaiter().GetResult();
                }
                catch (InvalidOperationException ex)
                {
                    caught = ex;
                }

                Assert.IsNotNull(caught);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(level);
            }
        }

        [Test]
        public void CreatePrepareStartAsync_WithoutPlayerFactory_ThrowsInvalidOperationException()
        {
            BattleGameFactory factory = new BattleGameFactory(new NullAddressablesGateway());
            LevelDefinition level = ScriptableObject.CreateInstance<LevelDefinition>();
            SetPrivateField(level, "sceneAssetReference", CreateSceneReference("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"));
            SetPrivateField(level, "enemyEntries", new List<LevelEnemySpawnEntry>());
            SetPrivateField(level, "gameRules", new List<LevelRuleDefinition>());

            EnemyService enemyService = new EnemyService(new EnemyFactory());
            RuleHandlerRegistry ruleRegistry = new RuleHandlerRegistry();
            GameObject root = new GameObject("SessionWorld");
            try
            {
                MethodInfo createPrepareStart = GetCreatePrepareStartAsyncMethod();
                Exception thrown = null;
                try
                {
                    object taskObject = createPrepareStart.Invoke(
                        factory,
                        new object[]
                        {
                            level,
                            enemyService,
                            ruleRegistry,
                            null,
                            root.transform,
                            null,
                            2f,
                            CancellationToken.None
                        });
                    ((Task)taskObject).GetAwaiter().GetResult();
                }
                catch (TargetInvocationException ex)
                {
                    thrown = ex.InnerException;
                }
                catch (Exception ex)
                {
                    thrown = ex;
                }

                InvalidOperationException io = thrown as InvalidOperationException
                    ?? (thrown as AggregateException)?.InnerException as InvalidOperationException;
                Assert.IsNotNull(io);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
                UnityEngine.Object.DestroyImmediate(level);
            }
        }

        private static MethodInfo GetCreatePrepareStartAsyncMethod()
        {
            foreach (MethodInfo method in typeof(BattleGameFactory).GetMethods(BindingFlags.Public | BindingFlags.Instance))
            {
                if (method.Name != nameof(BattleGameFactory.CreatePrepareStartAsync))
                {
                    continue;
                }

                ParameterInfo[] parameters = method.GetParameters();
                if (parameters.Length == 8)
                {
                    return method;
                }
            }

            throw new InvalidOperationException(
                "Expected BattleGameFactory.CreatePrepareStartAsync(LevelDefinition, EnemyService, RuleHandlerRegistry, Arena, Transform, Transform, float, CancellationToken).");
        }

        private sealed class NullAddressablesGateway : IAddressablesGateway
        {
            public Task InitializeAsync(CancellationToken cancellationToken = default)
            {
                return Task.CompletedTask;
            }

            public Task<IAssetGroupHandle<T>> LoadAsync<T>(AssetLabelReference label, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new System.NotSupportedException();
            }

            public Task<IAssetHandle<T>> LoadAsync<T>(AssetReference reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new System.NotSupportedException();
            }

            public Task<IAssetHandle<T>> LoadAsync<T>(AssetReferenceT<T> reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new System.NotSupportedException();
            }

            public IAssetGroupHandle<T> Load<T>(AssetLabelReference label, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new System.NotSupportedException();
            }

            public IAssetHandle<T> Load<T>(AssetReference reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new System.NotSupportedException();
            }

            public IAssetHandle<T> Load<T>(AssetReferenceT<T> reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new System.NotSupportedException();
            }
        }

        private sealed class FakeAddressablesGateway : IAddressablesGateway
        {
            private readonly Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>();

            public Task InitializeAsync(CancellationToken cancellationToken = default)
            {
                return Task.CompletedTask;
            }

            public Task<IAssetGroupHandle<T>> LoadAsync<T>(AssetLabelReference label, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new NotSupportedException();
            }

            public Task<IAssetHandle<T>> LoadAsync<T>(AssetReference reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (typeof(T) != typeof(GameObject))
                {
                    throw new NotSupportedException();
                }

                string key = reference.RuntimeKey.ToString();
                if (!prefabs.TryGetValue(key, out GameObject prefab))
                {
                    throw new InvalidOperationException("Missing fake prefab for key '" + key + "'.");
                }

                IAssetHandle<T> handle = (IAssetHandle<T>)(object)new ImmediateHandle<GameObject>(prefab);
                return Task.FromResult(handle);
            }

            public Task<IAssetHandle<T>> LoadAsync<T>(AssetReferenceT<T> reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                return LoadAsync<T>((AssetReference)reference, cancellationToken);
            }

            public IAssetGroupHandle<T> Load<T>(AssetLabelReference label, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new NotSupportedException();
            }

            public IAssetHandle<T> Load<T>(AssetReference reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new NotSupportedException();
            }

            public IAssetHandle<T> Load<T>(AssetReferenceT<T> reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new NotSupportedException();
            }

            public void Register(AssetReference reference, GameObject prefab)
            {
                string key = reference.RuntimeKey.ToString();
                prefabs[key] = prefab;
            }
        }

        private sealed class ImmediateHandle<T> : IAssetHandle<T> where T : UnityEngine.Object
        {
            public ImmediateHandle(T assetValue)
            {
                asset = assetValue;
            }

            private readonly T asset;
            private bool released;

            public Type AssetType => typeof(T);

            public UnityEngine.Object UntypedAsset => asset;

            public bool IsReleased => released;

            public AssetHandleState State => released ? AssetHandleState.Released : AssetHandleState.Ready;

            public bool IsReady => true;

            public Task WhenReady => Task.CompletedTask;

            public T Asset => asset;

            public void Release()
            {
                released = true;
            }
        }

    }
}
