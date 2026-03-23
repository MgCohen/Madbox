using System;
using Madbox.Entities;
using Madbox.Players;
using TMPro;
using UnityEngine;

namespace Madbox.App.Gameplay
{
    [DisallowMultipleComponent]
    public sealed class PlayerHealthHudView : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text healthLabel;

        private Player observedPlayer;
        private Damageable observedDamageable;

        public void Initialize(Player player)
        {
            if (ReferenceEquals(player, observedPlayer))
            {
                return;
            }

            observedPlayer = player;
            Damageable nextDamageable = observedPlayer != null
                ? observedPlayer.GetComponentInChildren<Damageable>(true)
                : null;
            Rebind(nextDamageable);
        }

        private void OnDisable()
        {
            Rebind(null);
            observedPlayer = null;
        }

        private void Rebind(Damageable nextDamageable)
        {
            if (ReferenceEquals(nextDamageable, observedDamageable))
            {
                RefreshLabel();
                return;
            }

            if (observedDamageable != null)
            {
                observedDamageable.Damaged -= OnHealthChanged;
                observedDamageable.Died -= OnHealthChanged;
            }

            observedDamageable = nextDamageable;

            if (observedDamageable != null)
            {
                observedDamageable.Damaged += OnHealthChanged;
                observedDamageable.Died += OnHealthChanged;
            }

            RefreshLabel();
        }

        private void OnHealthChanged(object _, EventArgs __)
        {
            RefreshLabel();
        }

        private void RefreshLabel()
        {
            if (healthLabel == null)
            {
                return;
            }

            if (observedDamageable == null)
            {
                healthLabel.text = "0 / 0";
                return;
            }

            int cur = Mathf.CeilToInt(observedDamageable.CurrentHp);
            int max = Mathf.CeilToInt(observedDamageable.MaxHp);
            healthLabel.text = $"{cur} / {max}";
        }
    }
}
