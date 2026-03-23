using System;
using GameModuleDTO.Modules.Gold;
using Madbox.Gold.Contracts;
using Madbox.LiveOps;
using UnityEngine;

namespace Madbox.Gold
{
    public class GoldService : IGoldService, IResponseHandler<GoldChangedResponse>
    {
        public GoldService()
        {
            wallet = new GoldWallet();
        }

        private readonly GoldWallet wallet;

        public GoldWallet GetWallet()
        {
            return wallet;
        }

        public void Add(int amount)
        {
            GuardAmount(amount);
            wallet.Add(amount);
        }

        public void Handle(GoldChangedResponse response)
        {
            Debug.Log("gold changed");
            if (response == null || response.Diff <= 0)
            {
                return;
            }

            int toAdd = response.Diff > int.MaxValue ? int.MaxValue : (int)response.Diff;
            wallet.Add(toAdd);
        }

        private void GuardAmount(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
            }
        }
    }
}
