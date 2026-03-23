using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Madbox.Addressables.Contracts;
using Madbox.Enemies;
using Madbox.Levels;
using UnityEngine;

namespace Madbox.Battle
{
    public sealed class BattleGameFactory
    {
        public BattleGameFactory(IAddressablesGateway addressablesGateway)
        {
            if (addressablesGateway == null) throw new ArgumentNullException(nameof(addressablesGateway));
            this.addressablesGateway = addressablesGateway;
        }

        private readonly IAddressablesGateway addressablesGateway;

        public BattleGame CreateGame(LevelDefinition level, EnemyService enemyService, RuleHandlerRegistry ruleHandlers)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            return new BattleGame(level, enemyService, ruleHandlers);
        }

        public async Task<BattleGame> CreatePrepareStartAsync(LevelDefinition level, EnemyService enemyService, RuleHandlerRegistry ruleRegistry, Vector3 enemySpawnOrigin, float enemySpacingPerIndex, CancellationToken cancellationToken = default)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            BattleGame game = new BattleGame(level, enemyService, ruleRegistry);
            await PrepareAndSpawnEnemiesFromLevelAsync(game, enemySpawnOrigin, enemySpacingPerIndex, cancellationToken);
            game.Start();
            return game;
        }

        public async Task PrepareAndSpawnEnemiesFromLevelAsync(BattleGame game, Vector3 origin, float spacingPerIndex, CancellationToken cancellationToken = default)
        {
            if (game == null) throw new ArgumentNullException(nameof(game));
            IReadOnlyList<LevelEnemySpawnEntry> entries = game.Level.EnemyEntries;
            if (entries == null || entries.Count == 0) return;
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
            if (entry == null || entry.Count <= 0) return;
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
            if (prefabRoot == null) throw new InvalidOperationException($"Enemy load failed for entry {entryIndex} (null asset).");
            Enemy enemyPrefab = prefabRoot.GetComponentInChildren<Enemy>(true);
            if (enemyPrefab == null) throw new InvalidOperationException($"Prefab for entry {entryIndex} has no {nameof(Enemy)}.");
            return enemyPrefab;
        }
    }
}
