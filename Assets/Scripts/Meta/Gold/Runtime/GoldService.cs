using System;
using GameModuleDTO.Modules.Gold;
using Madbox.LiveOps;
using Madbox.Gold.Contracts;
using System.Threading.Tasks;
using UnityEngine;

namespace Madbox.Gold
{
    public class GoldService : GameClientModuleBase<GoldGameData>, IGoldService, IResponseHandler<GoldChangedResponse>
    {
        private const string GoldPrefsKey = "Madbox.Meta.Gold.Current";

        public GoldService()
        {
            wallet = new GoldWallet(LoadPersistedGold());
        }

        private GoldWallet wallet;

        public GoldWallet GetWallet()
        {
            return wallet;
        }

        public void Add(int amount)
        {
            GuardAmount(amount);
            wallet.Add(amount);
            PersistCurrentGold();
        }

        public void Handle(GoldChangedResponse response)
        {
            if (response == null || response.Diff <= 0)
            {
                return;
            }

            int toAdd = response.Diff > int.MaxValue ? int.MaxValue : (int)response.Diff;
            wallet.Add(toAdd);
            PersistCurrentGold();
        }

        protected override Task OnInitializedAsync(GoldGameData moduleData)
        {
            int persistedGold = LoadPersistedGold();
            int liveOpsGold = moduleData != null
                ? (moduleData.Current > int.MaxValue ? int.MaxValue : (int)moduleData.Current)
                : 0;
            int initialGold = Math.Max(persistedGold, liveOpsGold);
            wallet = new GoldWallet(initialGold);
            PersistCurrentGold();
            return Task.CompletedTask;
        }

        private static int LoadPersistedGold()
        {
            return Mathf.Max(0, PlayerPrefs.GetInt(GoldPrefsKey, 0));
        }

        private void PersistCurrentGold()
        {
            PlayerPrefs.SetInt(GoldPrefsKey, wallet.CurrentGold);
            PlayerPrefs.Save();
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
