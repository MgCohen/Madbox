using System;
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
        [SerializeField] private Button[] weaponSlotButtons;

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

            BindWeaponSlotButtons();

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

            UnbindWeaponSlotButtons();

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

        private void BindWeaponSlotButtons()
        {
            if (weaponSlotButtons == null || viewModel == null)
            {
                return;
            }

            for (int i = 0; i < weaponSlotButtons.Length; i++)
            {
                Button button = weaponSlotButtons[i];
                if (button == null)
                {
                    continue;
                }

                int slotIndex = i;
                Action onWeaponSlotClicked = () => viewModel.TryEquipWeaponSlot(slotIndex);
                button.onClick.AddListener(onWeaponSlotClicked.Invoke);
            }
        }

        private void UnbindWeaponSlotButtons()
        {
            if (weaponSlotButtons == null)
            {
                return;
            }

            for (int i = 0; i < weaponSlotButtons.Length; i++)
            {
                Button button = weaponSlotButtons[i];
                if (button == null)
                {
                    continue;
                }

                button.onClick.RemoveAllListeners();
            }
        }
    }
}
