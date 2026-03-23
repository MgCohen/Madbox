using System;
using System.Threading;
using System.Threading.Tasks;
using Madbox.Battle;
using Madbox.SceneFlow;
using UnityEngine;

namespace Madbox.App.Gameplay
{
    public sealed class GameSessionCoordinator
    {
        public GameSessionCoordinator(ISceneFlowService sceneFlowService, BattleGameFactory battleGameFactory)
        {
            this.sceneFlowService = sceneFlowService ?? throw new ArgumentNullException(nameof(sceneFlowService));
            this.battleGameFactory = battleGameFactory ?? throw new ArgumentNullException(nameof(battleGameFactory));
        }

        private readonly ISceneFlowService sceneFlowService;

        private readonly BattleGameFactory battleGameFactory;

        private SceneFlowLoadResult activeSceneLoad;

        private bool sceneLoadActive;

        public async Task RunSessionAsync(
            Madbox.Levels.LevelDefinition level,
            Transform gameViewRoot = null,
            CancellationToken cancellationToken = default)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            await TeardownSessionAsync(cancellationToken);

            SceneFlowLoadResult loadResult = await sceneFlowService.LoadAdditiveAsync(level.SceneAssetReference, SceneFlowLoadOptions.Default, cancellationToken);

            activeSceneLoad = loadResult;
            sceneLoadActive = true;

            try
            {
                await battleGameFactory.CreatePrepareStartAfterAdditiveSceneLoadAsync(loadResult, level, gameViewRoot, cancellationToken);
            }
            catch
            {
                await TeardownSessionAsync(cancellationToken);
                throw;
            }
        }

        public async Task TeardownSessionAsync(CancellationToken cancellationToken = default)
        {
            if (!sceneLoadActive)
            {
                return;
            }

            await sceneFlowService.UnloadAsync(activeSceneLoad, cancellationToken);
            sceneLoadActive = false;
        }
    }
}
