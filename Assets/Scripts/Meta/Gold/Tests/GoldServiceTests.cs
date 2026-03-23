using System.Threading;
using System.Threading.Tasks;
using GameModuleDTO.GameModule;
using GameModuleDTO.Modules.Gold;
using Madbox.LiveOps;
using Madbox.Scope.Contracts;
using NUnit.Framework;
using Newtonsoft.Json;
using VContainer;

namespace Madbox.Gold.Tests
{
    public class GoldServiceTests
    {
        private const string GoldPrefsKey = "Madbox.Meta.Gold.Current";

        [SetUp]
        public void SetUp()
        {
            UnityEngine.PlayerPrefs.DeleteKey(GoldPrefsKey);
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.PlayerPrefs.DeleteKey(GoldPrefsKey);
        }

        [Test]
        public void Add_WhenCalled_UpdatesCurrentGold()
        {
            GoldService service = new GoldService();
            service.Add(1);
            Assert.AreEqual(1, service.GetWallet().CurrentGold);
        }

        [Test]
        public void GetWallet_WhenCalled_ReturnsStableModelInstance()
        {
            GoldService service = new GoldService();
            GoldWallet first = service.GetWallet();
            GoldWallet second = service.GetWallet();
            Assert.AreSame(first, second);
        }

        [Test]
        public void Handle_GoldChangedResponse_AddsDiffToWallet()
        {
            GoldService service = new GoldService();
            service.Handle(new GoldChangedResponse(10, 10));
            Assert.AreEqual(10, service.GetWallet().CurrentGold);
        }

        [Test]
        public void Handle_GoldChangedResponse_WhenDiffZero_DoesNotChangeWallet()
        {
            GoldService service = new GoldService();
            service.Add(5);
            service.Handle(new GoldChangedResponse(5, 0));
            Assert.AreEqual(5, service.GetWallet().CurrentGold);
        }

        [Test]
        public void Constructor_WhenGoldWasPersisted_RestoresPersistedValue()
        {
            GoldService first = new GoldService();
            first.Add(9);

            GoldService second = new GoldService();
            Assert.AreEqual(9, second.GetWallet().CurrentGold);
        }

        [Test]
        public void InitializeAsync_WhenLiveOpsProvidesCurrentGold_SetsWalletCurrentGold()
        {
            const string json = "{\"_current\":42,\"_min\":0,\"_max\":999999,\"_defaultRewardAmount\":50}";
            GoldGameData data = JsonConvert.DeserializeObject<GoldGameData>(json);

            ContainerBuilder builder = new ContainerBuilder();
            builder.RegisterInstance<ILiveOpsService>(new StubLiveOps(data));
            builder.Register<GoldService>(Lifetime.Singleton).AsSelf().As<IAsyncLayerInitializable>();

            using (IObjectResolver container = builder.Build())
            {
                GoldService service = container.Resolve<GoldService>();
                ((IAsyncLayerInitializable)service).InitializeAsync(container, CancellationToken.None).GetAwaiter().GetResult();
                Assert.AreEqual(42, service.GetWallet().CurrentGold);
            }
        }

        [Test]
        public void InitializeAsync_WhenPersistedGoldIsHigherThanLiveOps_KeepsPersistedGold()
        {
            GoldService first = new GoldService();
            first.Add(9);

            const string json = "{\"_current\":0,\"_min\":0,\"_max\":999999,\"_defaultRewardAmount\":50}";
            GoldGameData data = JsonConvert.DeserializeObject<GoldGameData>(json);

            ContainerBuilder builder = new ContainerBuilder();
            builder.RegisterInstance<ILiveOpsService>(new StubLiveOps(data));
            builder.Register<GoldService>(Lifetime.Singleton).AsSelf().As<IAsyncLayerInitializable>();

            using (IObjectResolver container = builder.Build())
            {
                GoldService service = container.Resolve<GoldService>();
                ((IAsyncLayerInitializable)service).InitializeAsync(container, CancellationToken.None).GetAwaiter().GetResult();
                Assert.AreEqual(9, service.GetWallet().CurrentGold);
            }
        }

        private sealed class StubLiveOps : ILiveOpsService
        {
            public StubLiveOps(GoldGameData data)
            {
                this.data = data;
            }

            private readonly GoldGameData data;

            public T GetModuleData<T>() where T : class, IGameModuleData
            {
                return data as T;
            }

            public Task<TResponse> CallAsync<TResponse>(GameModuleDTO.ModuleRequests.ModuleRequest<TResponse> request, CancellationToken cancellationToken = default) where TResponse : GameModuleDTO.ModuleRequests.ModuleResponse
            {
                return Task.FromResult(default(TResponse));
            }
        }
    }
}


