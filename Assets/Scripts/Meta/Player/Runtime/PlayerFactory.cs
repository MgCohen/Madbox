using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Madbox.Addressables.Contracts;
using Madbox.Entities;
using Madbox.Levels;
using Madbox.Players;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Madbox.Players
{
    public sealed class PlayerFactory
    {
        public PlayerFactory(PlayerService playerService, IAddressablesGateway gateway)
        {
            this.playerService = playerService ?? throw new System.ArgumentNullException(nameof(playerService));
            this.gateway = gateway ?? throw new System.ArgumentNullException(nameof(gateway));
        }

        private readonly PlayerService playerService;

        private readonly IAddressablesGateway gateway;

        public async Task<Madbox.Players.Player> CreateReadyPlayerAsync(Transform parent, Vector3 position, Quaternion rotation, CancellationToken cancellationToken = default)
        {
            PlayerLoadoutDefinition loadout = playerService.Loadout;
            GameObject playerInstance = null;
            bool restoreActiveAfterSetup = false;
            try
            {
                playerInstance = await InstantiatePlayerFromReferenceAsync(loadout.PlayerPrefab, parent, position, rotation, cancellationToken);
                restoreActiveAfterSetup = playerInstance.activeSelf;
                if (restoreActiveAfterSetup)
                {
                    playerInstance.SetActive(false);
                }

                Madbox.Players.Player playerData = await AttachWeaponsAsync(loadout, playerInstance, cancellationToken);
                playerInstance.transform.SetPositionAndRotation(position, rotation);
                if (restoreActiveAfterSetup)
                {
                    playerInstance.SetActive(true);
                }

                return playerData;
            }
            catch
            {
                if (playerInstance != null)
                {
                    if (Application.isPlaying)
                    {
                        UnityEngine.Object.Destroy(playerInstance);
                    }
                    else
                    {
                        UnityEngine.Object.DestroyImmediate(playerInstance);
                    }
                }

                throw;
            }
        }

        private async Task<Madbox.Players.Player> AttachWeaponsAsync(PlayerLoadoutDefinition loadout, GameObject playerInstance, CancellationToken cancellationToken)
        {
            WeaponVisualController visual = playerInstance.GetComponentInChildren<WeaponVisualController>(true);
            if (visual == null)
            {
                throw new InvalidOperationException("Player prefab must contain a WeaponVisualController (including inactive children).");
            }

            Madbox.Players.Player playerData = playerInstance.GetComponentInChildren<Madbox.Players.Player>(true);
            if (playerData == null)
            {
                throw new InvalidOperationException("Player prefab must contain a Player (including inactive children).");
            }

            PlayerWeaponController playerWeaponController = playerInstance.GetComponentInChildren<PlayerWeaponController>(true);
            if (playerWeaponController == null)
            {
                playerWeaponController = playerData.gameObject.AddComponent<PlayerWeaponController>();
            }
            IReadOnlyList<AssetReference> weaponRefs = loadout.WeaponPrefabs;
            int count = weaponRefs.Count;
            var spawned = new List<GameObject>(count);
            for (int i = 0; i < count; i++)
            {
                spawned.Add(await InstantiateWeaponAtSocketAsync(weaponRefs[i], visual, cancellationToken));
            }

            visual.SetWeaponInstances(spawned);

            playerWeaponController.Bind(playerData, visual);

            playerData.SetAvailableWeapons(spawned);
            return playerData;
        }

        private async Task<GameObject> InstantiatePlayerFromReferenceAsync(
            AssetReference playerReference,
            Transform parent,
            Vector3 position,
            Quaternion rotation,
            CancellationToken cancellationToken)
        {
            IAssetHandle<GameObject> handle = await gateway.LoadAsync<GameObject>(playerReference, cancellationToken);
            try
            {
                GameObject prefab = handle.Asset;
                return UnityEngine.Object.Instantiate(prefab, position, rotation, parent);
            }
            finally
            {
                handle.Release();
            }
        }

        private async Task<GameObject> InstantiateWeaponAtSocketAsync(
            AssetReference weaponReference,
            WeaponVisualController visual,
            CancellationToken cancellationToken)
        {
            Transform socket = visual.WeaponSocket;
            if (socket == null)
            {
                throw new InvalidOperationException("Weapon socket is not assigned on WeaponVisualController.");
            }

            IAssetHandle<GameObject> handle = await gateway.LoadAsync<GameObject>(weaponReference, cancellationToken);
            try
            {
                GameObject prefab = handle.Asset;
                return UnityEngine.Object.Instantiate(prefab, socket);
            }
            finally
            {
                handle.Release();
            }
        }
    }
}
