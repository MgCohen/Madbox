using GameModuleDTO.Modules.Gold;
using NUnit.Framework;

namespace Madbox.Gold.Tests
{
    public class GoldServiceTests
    {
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
    }
}


