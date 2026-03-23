using Scaffold.MVVM;
using TMPro;
using Madbox.Levels.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace Madbox.App.Gameplay
{
    public sealed class GameView : UIView<GameViewModel>
    {
        [SerializeField] private Button backToMenuButton;
        [SerializeField] private GameObject endStatePopupRoot;
        [SerializeField] private TMP_Text endStateLabel;
        [SerializeField] private Button endStateCloseButton;

        protected override void OnBind()
        {
            if (backToMenuButton != null)
            {
                backToMenuButton.onClick.AddListener(OnBackClicked);
            }

            if (endStateCloseButton != null)
            {
                endStateCloseButton.onClick.AddListener(OnBackClicked);
            }

            if (endStatePopupRoot != null)
            {
                endStatePopupRoot.SetActive(false);
            }

            if (viewModel != null)
            {
                viewModel.SessionCompleted += HandleSessionCompleted;
            }

            viewModel?.BeginSessionLoad(this);
        }

        protected override void OnUnbind()
        {
            if (backToMenuButton != null)
            {
                backToMenuButton.onClick.RemoveListener(OnBackClicked);
            }

            if (endStateCloseButton != null)
            {
                endStateCloseButton.onClick.RemoveListener(OnBackClicked);
            }

            if (viewModel != null)
            {
                viewModel.SessionCompleted -= HandleSessionCompleted;
            }
        }

        private void Update()
        {
            viewModel?.Tick(Time.deltaTime);
        }

        private void OnBackClicked()
        {
            viewModel?.ExitToMenu(this);
        }

        private void HandleSessionCompleted(GameEndReason reason)
        {
            if (endStatePopupRoot != null)
            {
                endStatePopupRoot.SetActive(true);
            }

            if (endStateLabel == null)
            {
                return;
            }

            endStateLabel.text = reason == GameEndReason.Win ? "You Win" : "You Lose";
        }
    }
}
