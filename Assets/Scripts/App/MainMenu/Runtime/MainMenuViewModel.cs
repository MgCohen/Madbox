using CommunityToolkit.Mvvm.ComponentModel;
using Madbox.Battle.Services;
using Madbox.Gold;
using Madbox.Gold.Contracts;
using Madbox.Levels;
using Madbox.Levels.Contracts;
using Scaffold.MVVM;
using VContainer;

namespace Madbox.App.MainMenu
{
    public partial class MainMenuViewModel : ViewModel
    {
        [ObservableProperty] private int gold;
        [ObservableProperty] private string selectedLevelId;
        [ObservableProperty] private GoldWallet wallet = new GoldWallet();

        private IGoldService goldService;

        [Inject] public void Construct(IGoldService goldService, ILevelService levelService)
        {
            EnsureLevelSelection(levelService);
            ApplyGoldFromService(goldService);
        }

        private void EnsureLevelSelection(ILevelService levelService)
        {
            if (levelService == null)
            {
                SelectedLevelId = "whitebox-level-1";
                return;
            }
            SelectedLevelId = levelService.DefaultLevelId.Value;
        }

        private void ApplyGoldFromService(IGoldService goldService)
        {
            if (goldService == null)
            {
                return;
            }
            this.goldService = goldService;
            Wallet = goldService.GetWallet();
        }

        protected override void Initialize()
        {
            Bind(() => Wallet.CurrentGold, () => Gold);
            Gold = Wallet.CurrentGold;
        }

        public void AddOneGold()
        {
            if (goldService == null)
            {
                return;
            }
            goldService.Add(1);
        }

        public void StartGame()
        {
            if (navigation == null)
            {
                return;
            }
            LevelId levelId = new LevelId(SelectedLevelId);
            GameViewModel controller = new GameViewModel(levelId);
            navigation.Open(controller);
        }

    }
}

