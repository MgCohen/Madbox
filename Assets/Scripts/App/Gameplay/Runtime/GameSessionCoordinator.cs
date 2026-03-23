using System;
using System.Threading;
using System.Threading.Tasks;
using Madbox.Battle;
using Madbox.Levels.Rules;
using Madbox.Players;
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

        private BattleGame activeGame;

        public GameEndReason LastEndReason { get; private set; } = GameEndReason.None;

        public bool IsSessionCompleted => LastEndReason != GameEndReason.None;

        public event Action<GameEndReason> SessionCompleted;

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
            LastEndReason = GameEndReason.None;

            try
            {
                activeGame = await battleGameFactory.CreatePrepareStartAfterAdditiveSceneLoadAsync(loadResult, level, gameViewRoot, cancellationToken);
                if (activeGame != null)
                {
                    activeGame.OnCompleted += HandleGameCompleted;
                }
            }
            catch
            {
                await TeardownSessionAsync(cancellationToken);
                throw;
            }
        }

        public void Tick(float deltaTime)
        {
            activeGame?.Tick(deltaTime);
        }

        /// <summary>
        /// Equips the weapon at the given loadout index for the session player, if a running session exists.
        /// </summary>
        public void TryEquipWeaponSlot(int weaponSlotIndex)
        {
            if (activeGame == null || !activeGame.IsRunning)
            {
                return;
            }

            Player sessionPlayer = activeGame.SessionPlayer;
            if (sessionPlayer == null)
            {
                return;
            }

            sessionPlayer.EquipWeaponAtIndex(weaponSlotIndex);
        }

        public async Task TeardownSessionAsync(CancellationToken cancellationToken = default)
        {
            if (activeGame != null)
            {
                activeGame.OnCompleted -= HandleGameCompleted;
                activeGame = null;
            }

            LastEndReason = GameEndReason.None;
            if (!sceneLoadActive)
            {
                return;
            }

            await sceneFlowService.UnloadAsync(activeSceneLoad, cancellationToken);
            sceneLoadActive = false;
        }

        private void HandleGameCompleted(GameEndReason reason)
        {
            LastEndReason = reason;
            SessionCompleted?.Invoke(reason);
        }
    }
}
