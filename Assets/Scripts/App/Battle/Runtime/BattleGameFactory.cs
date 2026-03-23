using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Madbox.Addressables.Contracts;
using Madbox.App.GameView.Arenas;
using Madbox.Enemies;
using Madbox.Levels;
using Madbox.Players;
using Madbox.SceneFlow;
using Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Madbox.Battle
{
    public sealed class BattleGameFactory
    {
        private const float DefaultEnemySpacingPerIndex = 2f;

        public BattleGameFactory(
            IAddressablesGateway addressablesGateway,
            PlayerFactory playerFactory = null,
            Func<EnemyService> enemyServiceFactory = null,
            RuleHandlerRegistry ruleRegistry = null)
        {
            if (addressablesGateway == null)
            {
                throw new ArgumentNullException(nameof(addressablesGateway));
            }

            this.addressablesGateway = addressablesGateway;
            this.playerFactory = playerFactory;
            this.enemyServiceFactory = enemyServiceFactory;
            this.ruleRegistry = ruleRegistry;
        }

        private readonly IAddressablesGateway addressablesGateway;

        private readonly PlayerFactory playerFactory;

        private readonly Func<EnemyService> enemyServiceFactory;

        private readonly RuleHandlerRegistry ruleRegistry;

        public BattleGame CreateGame(LevelDefinition level, EnemyService enemyService, RuleHandlerRegistry ruleHandlers)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            return new BattleGame(level, enemyService, ruleHandlers);
        }

        /// <summary>
        /// After an additive level scene load, creates session world root, resolves arena spawn data, then runs
        /// <see cref="CreatePrepareStartAsync"/>.
        /// </summary>
        public async Task<BattleGame> CreatePrepareStartAfterAdditiveSceneLoadAsync(SceneFlowLoadResult loadResult, LevelDefinition level, CancellationToken cancellationToken = default)
        {
            GuardSessionCollaborators();
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            Scene levelScene = ResolveLoadedSceneOrThrow(loadResult.SceneName);
            Arena.TryFindInScene(levelScene, out Arena arena);
            GameObject worldRoot = CreateSessionWorldRootInScene(levelScene);
            EnemyService enemyService = enemyServiceFactory();
            return await CreatePrepareStartAsync(level, enemyService, ruleRegistry, arena, worldRoot.transform, DefaultEnemySpacingPerIndex, cancellationToken);
        }

        private static GameObject CreateSessionWorldRootInScene(Scene levelScene)
        {
            GameObject worldRoot = new GameObject("SessionWorld");
            SceneManager.MoveGameObjectToScene(worldRoot, levelScene);
            return worldRoot;
        }

        /// <summary>
        /// Spawns enemies from the level, starts the battle, then spawns the player and wires the arena battle camera when configured.
        /// </summary>
        public async Task<BattleGame> CreatePrepareStartAsync(
            LevelDefinition level,
            EnemyService enemyService,
            RuleHandlerRegistry ruleRegistry,
            Arena arena,
            Transform sessionWorldRoot,
            float enemySpacingPerIndex,
            CancellationToken cancellationToken = default)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            if (playerFactory == null)
            {
                throw new InvalidOperationException($"{nameof(BattleGameFactory)} requires {nameof(PlayerFactory)} for session orchestration.");
            }

            if (sessionWorldRoot == null)
            {
                throw new ArgumentNullException(nameof(sessionWorldRoot));
            }

            Vector3 enemySpawnOrigin = Vector3.zero;
            Vector3 playerPos = Vector3.zero;
            Quaternion playerRot = Quaternion.identity;
            if (arena != null)
            {
                enemySpawnOrigin = arena.EnemySpawnWorldPosition;
                playerPos = arena.PlayerSpawnWorldPosition;
                playerRot = arena.transform.rotation;
            }

            BattleGame game = new BattleGame(level, enemyService, ruleRegistry, sessionWorldRoot);
            await PrepareAndSpawnEnemiesFromLevelAsync(game, enemySpawnOrigin, enemySpacingPerIndex, cancellationToken);
            game.Start();

            Player player = await playerFactory.CreateReadyPlayerAsync(sessionWorldRoot, playerPos, playerRot, cancellationToken);
            TryWireBattleCamera(arena, player.transform);
            return game;
        }

        private void GuardSessionCollaborators()
        {
            if (enemyServiceFactory == null)
            {
                throw new InvalidOperationException($"{nameof(BattleGameFactory)} requires {nameof(enemyServiceFactory)} for additive session setup.");
            }

            if (ruleRegistry == null)
            {
                throw new InvalidOperationException($"{nameof(BattleGameFactory)} requires {nameof(ruleRegistry)} for additive session setup.");
            }
        }

        private Scene ResolveLoadedSceneOrThrow(string sceneName)
        {
            Scene levelScene = SceneManager.GetSceneByName(sceneName);
            if (!levelScene.IsValid() || !levelScene.isLoaded)
            {
                throw new InvalidOperationException($"Loaded scene '{sceneName}' is not available on SceneManager.");
            }

            return levelScene;
        }

        private static void TryWireBattleCamera(Arena arena, Transform playerFollowTarget)
        {
            if (arena == null || playerFollowTarget == null)
            {
                return;
            }

            CinemachineVirtualCamera vcam = arena.BattleVirtualCamera;
            if (vcam == null)
            {
                return;
            }

            vcam.Follow = playerFollowTarget;
        }

        public async Task PrepareAndSpawnEnemiesFromLevelAsync(BattleGame game, Vector3 origin, float spacingPerIndex, CancellationToken cancellationToken = default)
        {
            if (game == null)
            {
                throw new ArgumentNullException(nameof(game));
            }

            IReadOnlyList<LevelEnemySpawnEntry> entries = game.Level.EnemyEntries;
            if (entries == null || entries.Count == 0)
            {
                return;
            }

            await RunAllEnemyEntriesAsync(game, entries, origin, spacingPerIndex, cancellationToken);
        }

        private async Task RunAllEnemyEntriesAsync(BattleGame game, IReadOnlyList<LevelEnemySpawnEntry> entries, Vector3 origin, float spacingPerIndex, CancellationToken cancellationToken)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                await TrySpawnFromEntryAsync(game, entries[i], i, origin, spacingPerIndex, cancellationToken);
            }
        }

        private async Task TrySpawnFromEntryAsync(BattleGame game, LevelEnemySpawnEntry entry, int entryIndex, Vector3 origin, float spacingPerIndex, CancellationToken cancellationToken)
        {
            if (entry == null || entry.Count <= 0)
            {
                return;
            }

            await SpawnFromLoadedEntryAsync(game, entry, entryIndex, origin, spacingPerIndex, cancellationToken);
        }

        private async Task SpawnFromLoadedEntryAsync(BattleGame game, LevelEnemySpawnEntry entry, int entryIndex, Vector3 origin, float spacingPerIndex, CancellationToken cancellationToken)
        {
            IAssetHandle<GameObject> handle = await addressablesGateway.LoadAsync<GameObject>(entry.EnemyAssetReference, cancellationToken);
            try
            {
                GameObject prefabRoot = handle.Asset;
                Enemy enemyPrefab = FromEnemyPrefab(prefabRoot, entryIndex);
                game.SpawnEnemyCopies(enemyPrefab, entry.Count, origin, spacingPerIndex);
            }
            finally
            {
                handle.Release();
            }
        }

        private static Enemy FromEnemyPrefab(GameObject prefabRoot, int entryIndex)
        {
            if (prefabRoot == null)
            {
                throw new InvalidOperationException($"Enemy load failed for entry {entryIndex} (null asset).");
            }

            Enemy enemyPrefab = prefabRoot.GetComponentInChildren<Enemy>(true);
            if (enemyPrefab == null)
            {
                throw new InvalidOperationException($"Prefab for entry {entryIndex} has no {nameof(Enemy)}.");
            }

            return enemyPrefab;
        }
    }
}
