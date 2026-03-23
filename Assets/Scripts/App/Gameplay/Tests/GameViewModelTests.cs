using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using GameModuleDTO.ModuleRequests;
using Madbox.Levels;
using Madbox.Levels.Rules;
using NUnit.Framework;
using UnityEngine;

namespace Madbox.App.Gameplay.Tests
{
    public sealed class GameViewModelTests
    {
        [Test]
        public void HandleSessionCompleted_WhenWin_CompletesSelectedLevel()
        {
            LevelDefinition level = CreateLevelDefinition(7);
            try
            {
                GameViewModel viewModel = new GameViewModel(level);
                FakeLevelService levelService = new FakeLevelService();
                InjectPrivateField(viewModel, "levelService", levelService);

                bool eventRaised = false;
                viewModel.SessionCompleted += _ => eventRaised = true;

                InvokeHandleSessionCompleted(viewModel, GameEndReason.Win);

                Assert.IsTrue(levelService.WaitForCall(500), "Expected CompleteLevelAsync to be called.");
                Assert.AreEqual(7, levelService.LastCompletedLevelId);
                Assert.IsTrue(eventRaised);
            }
            finally
            {
                Object.DestroyImmediate(level);
            }
        }

        [Test]
        public void HandleSessionCompleted_WhenLose_DoesNotCompleteLevel()
        {
            LevelDefinition level = CreateLevelDefinition(7);
            try
            {
                GameViewModel viewModel = new GameViewModel(level);
                FakeLevelService levelService = new FakeLevelService();
                InjectPrivateField(viewModel, "levelService", levelService);

                InvokeHandleSessionCompleted(viewModel, GameEndReason.Lose);

                Assert.IsFalse(levelService.WaitForCall(100));
            }
            finally
            {
                Object.DestroyImmediate(level);
            }
        }

        private static void InvokeHandleSessionCompleted(GameViewModel viewModel, GameEndReason reason)
        {
            MethodInfo method = typeof(GameViewModel).GetMethod("HandleSessionCompleted", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(method);
            method.Invoke(viewModel, new object[] { reason });
        }

        private static void InjectPrivateField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field);
            field.SetValue(target, value);
        }

        private static LevelDefinition CreateLevelDefinition(int levelId)
        {
            LevelDefinition def = ScriptableObject.CreateInstance<LevelDefinition>();
            FieldInfo field = typeof(LevelDefinition).GetField("levelId", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(field);
            field.SetValue(def, levelId);
            return def;
        }

        private sealed class FakeLevelService : ILevelService
        {
            private readonly ManualResetEventSlim completedCall = new ManualResetEventSlim(false);

            public int LastCompletedLevelId { get; private set; }

            public System.Collections.Generic.IReadOnlyList<AvailableLevel> GetAvailableLevels()
            {
                return System.Array.Empty<AvailableLevel>();
            }

            public Task<CompleteLevelResponse> CompleteLevelAsync(AvailableLevel level, CancellationToken cancellationToken = default)
            {
                LastCompletedLevelId = level?.Definition?.LevelId ?? 0;
                completedCall.Set();
                return Task.FromResult<CompleteLevelResponse>(null);
            }

            public bool WaitForCall(int millisecondsTimeout)
            {
                return completedCall.Wait(millisecondsTimeout);
            }
        }
    }
}
