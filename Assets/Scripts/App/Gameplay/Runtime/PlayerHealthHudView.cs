using Scaffold.MVVM;
using Scaffold.MVVM.Binding;
using TMPro;
using UnityEngine;

namespace Madbox.App.Gameplay
{
    [DisallowMultipleComponent]
    public sealed class PlayerHealthHudView : ViewElement<GameView, PlayerViewModel>
    {
        [SerializeField]
        private TMP_Text healthLabel;

        protected override void OnBind()
        {
            if (viewModel == null)
            {
                return;
            }

            Bind<int, int>(() => viewModel.CurrentHealth, ApplyCurrentHealthToLabel);
        }

        private void ApplyCurrentHealthToLabel(int currentHealth)
        {
            if (healthLabel == null)
            {
                return;
            }

            healthLabel.text = currentHealth.ToString();
        }
    }
}
