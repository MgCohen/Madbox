using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using GameModuleDTO.Modules.Level;
using Madbox.Levels;
using Madbox.Levels.Rules;
using Madbox.Scope.Contracts;
using Scaffold.MVVM;
using UnityEngine;
using VContainer;

namespace Madbox.App.Gameplay
{
    public sealed class GameViewModel : ViewModel
    {
        public GameViewModel(LevelDefinition selectedLevel)
        {
            this.selectedLevel = selectedLevel ?? throw new System.ArgumentNullException(nameof(selectedLevel));
        }

        private readonly LevelDefinition selectedLevel;

        [Inject]
        private GameSessionCoordinator sessionCoordinator;
        [Inject]
        private ILevelService levelService;

        public event System.Action<GameEndReason> SessionCompleted;

        public void BeginSessionLoad(MonoBehaviour coroutineHost)
        {
            if (sessionCoordinator != null)
            {
                sessionCoordinator.SessionCompleted -= HandleSessionCompleted;
                sessionCoordinator.SessionCompleted += HandleSessionCompleted;
            }
            coroutineHost.StartCoroutine(LoadSessionRoutine(coroutineHost, coroutineHost != null ? coroutineHost.transform : null));
        }

        public void Tick(float deltaTime)
        {
            sessionCoordinator?.Tick(deltaTime);
        }

        public void TryEquipWeaponSlot(int weaponSlotIndex)
        {
            sessionCoordinator?.TryEquipWeaponSlot(weaponSlotIndex);
        }

        private IEnumerator LoadSessionRoutine(MonoBehaviour host, Transform gameViewRoot)
        {
            Task sessionTask = sessionCoordinator.RunSessionAsync(selectedLevel, gameViewRoot, CancellationToken.None);
            yield return new WaitUntil(() => sessionTask.IsCompleted);
            if (sessionTask.IsFaulted && sessionTask.Exception != null)
            {
                Debug.LogException(sessionTask.Exception.GetBaseException(), host);
            }
        }

        public void ExitToMenu(MonoBehaviour coroutineHost)
        {
            if (coroutineHost == null || navigation == null)
            {
                return;
            }

            if (sessionCoordinator != null)
            {
                sessionCoordinator.SessionCompleted -= HandleSessionCompleted;
            }

            coroutineHost.StartCoroutine(ExitRoutine());
        }

        private IEnumerator ExitRoutine()
        {
            if (sessionCoordinator != null)
            {
                Task teardown = sessionCoordinator.TeardownSessionAsync(CancellationToken.None);
                yield return new WaitUntil(() => teardown.IsCompleted);
            }

            navigation.Return();
        }

        private async void HandleSessionCompleted(GameEndReason reason)
        {
            if (reason == GameEndReason.Win && levelService != null)
            {
                try
                {
                    AvailableLevel selectedAvailableLevel = FindSelectedAvailableLevel();
                    if (selectedAvailableLevel != null)
                    {
                        await levelService.CompleteLevelAsync(selectedAvailableLevel, CancellationToken.None);
                    }
                }
                catch (System.Exception ex)
                {
                    UnityEngine.Debug.LogException(ex);
                }
            }

            SessionCompleted?.Invoke(reason);
        }

        private AvailableLevel FindSelectedAvailableLevel()
        {
            var levels = levelService.GetAvailableLevels();
            if (levels == null)
            {
                return null;
            }

            for (int i = 0; i < levels.Count; i++)
            {
                AvailableLevel level = levels[i];
                if (level?.Definition == null)
                {
                    continue;
                }

                if (ReferenceEquals(level.Definition, selectedLevel) || level.Definition.LevelId == selectedLevel.LevelId)
                {
                    return level;
                }
            }

            return new AvailableLevel(selectedLevel, LevelAvailabilityState.Unlocked);
        }

    }
}
