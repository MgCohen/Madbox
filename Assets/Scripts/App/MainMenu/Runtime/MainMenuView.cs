using Madbox.Levels;
using Scaffold.MVVM;
using TMPro;
using UnityEngine;
using Scaffold.MVVM.Binding;
using UnityEngine.UI;

namespace Madbox.App.MainMenu
{
    public class MainMenuView : UIView<MainMenuViewModel>
    {
        [SerializeField] private TextMeshProUGUI goldLabel;
        [SerializeField] private Button addGoldButton;
        [SerializeField] private LevelButtonCollectionHandlerBehaviour levelButtonCollectionHandler;
        IBindedCollection<AvailableLevel, MainMenuLevelListItem> bindToken;

        protected override void OnBind()
        {
            if (goldLabel != null)
            {
                Bind<int, int>(() => viewModel.Wallet.CurrentGold, UpdateGoldText);
            }

            if (addGoldButton != null)
            {
                BindAddGoldButton();
            }

            if (levelButtonCollectionHandler != null)
            {
                levelButtonCollectionHandler.SetLevelSelectHandler(viewModel.PlayLevel);
                bindToken = BindCollection(() => viewModel.AvailableLevels, levelButtonCollectionHandler);
            }
        }

        protected override void OnUnbind()
        {
            if (addGoldButton != null)
            {
                addGoldButton.onClick.RemoveListener(OnAddGoldClicked);
            }
            bindToken.Dispose();
        }

        private void BindAddGoldButton()
        {
            addGoldButton.onClick.AddListener(OnAddGoldClicked);
        }

        private void UpdateGoldText(int value)
        {
            goldLabel.text = $"Gold: {value}";
        }

        public void OnAddGoldClicked()
        {
            viewModel?.AddOneGold();
        }
    }
}
