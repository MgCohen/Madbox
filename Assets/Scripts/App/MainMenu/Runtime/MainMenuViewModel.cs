using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Madbox.App.Gameplay;
using Madbox.Gold;
using Madbox.Gold.Contracts;
using Madbox.Levels;
using Scaffold.MVVM;
using VContainer;

namespace Madbox.App.MainMenu
{
    public partial class MainMenuViewModel : ViewModel
    {
        [ObservableProperty] private ObservableCollection<AvailableLevel> availableLevels = new ObservableCollection<AvailableLevel>();
        [ObservableProperty] private GoldWallet wallet = new GoldWallet();

        [Inject] private IGoldService goldService;
        [Inject] private ILevelService levelService;

        protected override void Initialize()
        {
            AvailableLevels.Clear();
            var levels = levelService.GetAvailableLevels();
            foreach (AvailableLevel level in levels)
            {
                if (level?.Definition != null)
                {
                    AvailableLevels.Add(level);
                }
            }

            Wallet = goldService.GetWallet();
        }

        public void AddOneGold()
        {
            if (goldService == null)
            {
                return;
            }
            goldService.Add(1);
        }

        public void PlayLevel(AvailableLevel entry)
        {
            if (entry?.Definition == null || navigation == null)
            {
                return;
            }

            navigation.Open(new GameViewModel(entry.Definition), closeCurrent: false);
        }
    }
}
