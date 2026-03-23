using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Madbox.Addressables.Contracts;
using Madbox.Entities;
using Madbox.Levels;
using Madbox.Players;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Madbox.App.Bootstrap.Tests
{
    public sealed class PlayerFactoryTests
    {
        [Test]
        public void CreateReadyPlayerAsync_ReturnsPlayerWithWeaponsWired()
        {
            EntityAttribute moveSpeed = ScriptableObject.CreateInstance<EntityAttribute>();
            moveSpeed.name = "MoveSpeed";
            GameObject playerPrefabRoot = BuildPlayerPrefabWithWeaponSocket(moveSpeed, 10f);
            GameObject weaponPrefab0 = BuildWeaponPrefab("weaponPrefab0", moveSpeed, 1.5f);
            GameObject weaponPrefab1 = new GameObject("weaponPrefab1");
            GameObject weaponPrefab2 = new GameObject("weaponPrefab2");

            PlayerLoadoutDefinition loadout = ScriptableObject.CreateInstance<PlayerLoadoutDefinition>();
            SetPrivateAssetReference(loadout, "playerPrefab", new AssetReference("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"));
            SetPrivateWeaponPrefabs(
                loadout,
                new AssetReference("bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb"),
                new AssetReference("cccccccccccccccccccccccccccccccc"),
                new AssetReference("dddddddddddddddddddddddddddddddd"));

            var fake = new FakeAddressablesGateway();
            fake.Register(new AssetReference("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"), playerPrefabRoot);
            fake.Register(new AssetReference("bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb"), weaponPrefab0);
            fake.Register(new AssetReference("cccccccccccccccccccccccccccccccc"), weaponPrefab1);
            fake.Register(new AssetReference("dddddddddddddddddddddddddddddddd"), weaponPrefab2);

            var playerService = new PlayerService(loadout);
            var factory = new PlayerFactory(playerService, fake);

            Task<Player> task = factory.CreateReadyPlayerAsync(null, Vector3.zero, Quaternion.identity);
            Player player = task.GetAwaiter().GetResult();

            Assert.IsNotNull(player);
            WeaponVisualController visual = player.GetComponentInChildren<WeaponVisualController>(true);
            Assert.IsNotNull(visual);
            Assert.AreEqual(0, visual.SelectedWeaponIndex);
            Assert.That(player.GetFloatAttribute(moveSpeed), Is.EqualTo(11.5f).Within(0.0001f));
            UnityEngine.Object.DestroyImmediate(player.gameObject);
            UnityEngine.Object.DestroyImmediate(playerPrefabRoot);
            UnityEngine.Object.DestroyImmediate(weaponPrefab0);
            UnityEngine.Object.DestroyImmediate(weaponPrefab1);
            UnityEngine.Object.DestroyImmediate(weaponPrefab2);
            UnityEngine.Object.DestroyImmediate(moveSpeed);
        }

        [Test]
        public void CreateReadyPlayerAsync_ThrowsWhenWeaponVisualControllerMissing()
        {
            EntityAttribute moveSpeed = ScriptableObject.CreateInstance<EntityAttribute>();
            moveSpeed.name = "MoveSpeed";
            GameObject playerPrefabRoot = BuildPlayerPrefabWithoutWeaponVisual(moveSpeed, 10f);
            GameObject weaponPrefab0 = new GameObject("weaponPrefab0");

            PlayerLoadoutDefinition loadout = ScriptableObject.CreateInstance<PlayerLoadoutDefinition>();
            SetPrivateAssetReference(loadout, "playerPrefab", new AssetReference("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"));
            SetPrivateWeaponPrefabs(loadout, new AssetReference("bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb"));

            var fake = new FakeAddressablesGateway();
            fake.Register(new AssetReference("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"), playerPrefabRoot);
            fake.Register(new AssetReference("bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb"), weaponPrefab0);

            var playerService = new PlayerService(loadout);
            var factory = new PlayerFactory(playerService, fake);

            Task<Player> task = factory.CreateReadyPlayerAsync(null, Vector3.zero, Quaternion.identity);
            Assert.Throws<InvalidOperationException>(() => task.GetAwaiter().GetResult());

            UnityEngine.Object.DestroyImmediate(playerPrefabRoot);
            UnityEngine.Object.DestroyImmediate(weaponPrefab0);
            UnityEngine.Object.DestroyImmediate(moveSpeed);
        }

        [Test]
        public void PlayerService_NullLoadout_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new PlayerService(null));
        }

        [Test]
        public void CreateReadyPlayerAsync_WhenWeaponLoadIsDelayed_KeepsPlayerHiddenUntilFullyReady()
        {
            EntityAttribute moveSpeed = ScriptableObject.CreateInstance<EntityAttribute>();
            moveSpeed.name = "MoveSpeed";
            GameObject playerPrefabRoot = BuildPlayerPrefabWithWeaponSocket(moveSpeed, 10f);
            GameObject weaponPrefab0 = BuildWeaponPrefab("weaponPrefab0", moveSpeed, 1.5f);

            PlayerLoadoutDefinition loadout = ScriptableObject.CreateInstance<PlayerLoadoutDefinition>();
            AssetReference playerRef = new AssetReference("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa");
            AssetReference delayedWeaponRef = new AssetReference("bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb");
            SetPrivateAssetReference(loadout, "playerPrefab", playerRef);
            SetPrivateWeaponPrefabs(loadout, delayedWeaponRef);

            var delayed = new DelayedWeaponGateway(playerRef, delayedWeaponRef, playerPrefabRoot, weaponPrefab0);
            var playerService = new PlayerService(loadout);
            var factory = new PlayerFactory(playerService, delayed);

            Vector3 spawnPosition = new Vector3(12f, 0f, -7f);
            Quaternion spawnRotation = Quaternion.Euler(0f, 135f, 0f);
            Task<Player> task = factory.CreateReadyPlayerAsync(null, spawnPosition, spawnRotation);

            Assert.IsFalse(task.IsCompleted, "Player creation should wait for delayed weapon load.");
            Player pendingInstance = FindRuntimePlayerInstance();
            Assert.IsNotNull(pendingInstance, "Expected instantiated player while waiting for weapon load.");
            Assert.IsFalse(pendingInstance.gameObject.activeSelf, "Player must stay hidden while setup is incomplete.");
            Assert.That(pendingInstance.transform.position, Is.EqualTo(spawnPosition));

            delayed.CompleteWeaponLoad();
            Player player = task.GetAwaiter().GetResult();

            Assert.IsTrue(player.gameObject.activeSelf, "Player should become visible once setup finishes.");
            Assert.That(player.transform.position, Is.EqualTo(spawnPosition));
            Assert.That(player.transform.rotation.eulerAngles.y, Is.EqualTo(spawnRotation.eulerAngles.y).Within(0.01f));

            UnityEngine.Object.DestroyImmediate(player.gameObject);
            UnityEngine.Object.DestroyImmediate(playerPrefabRoot);
            UnityEngine.Object.DestroyImmediate(weaponPrefab0);
            UnityEngine.Object.DestroyImmediate(moveSpeed);
            UnityEngine.Object.DestroyImmediate(loadout);
        }

        private static GameObject BuildPlayerPrefabWithoutWeaponVisual(EntityAttribute baseAttribute, float baseValue)
        {
            GameObject root = new GameObject("playerPrefab");
            Player player = root.AddComponent<Player>();
            SetBaseAttributeEntry(player, baseAttribute, baseValue);
            return root;
        }

        private static GameObject BuildPlayerPrefabWithWeaponSocket(EntityAttribute baseAttribute, float baseValue)
        {
            GameObject root = new GameObject("playerPrefab");
            Player player = root.AddComponent<Player>();
            SetBaseAttributeEntry(player, baseAttribute, baseValue);
            WeaponVisualController visual = root.AddComponent<WeaponVisualController>();
            root.AddComponent<PlayerWeaponController>();
            GameObject socketGo = new GameObject("weaponSocket");
            socketGo.transform.SetParent(root.transform, false);
            typeof(WeaponVisualController).GetField("weaponSocket", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(visual, socketGo.transform);
            return root;
        }

        private static void SetPrivateAssetReference(object target, string fieldName, AssetReference value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            field?.SetValue(target, value);
        }

        private static void SetPrivateWeaponPrefabs(PlayerLoadoutDefinition loadout, params AssetReference[] refs)
        {
            var list = new List<AssetReference>(refs);
            typeof(PlayerLoadoutDefinition).GetField("weaponPrefabs", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(loadout, list);
        }

        private static void SetBaseAttributeEntry(Player player, EntityAttribute attribute, float baseValue)
        {
            SerializedObject dataSo = new SerializedObject(player);
            SerializedProperty list = dataSo.FindProperty("attributeEntries");
            list.arraySize = 1;
            SerializedProperty entry = list.GetArrayElementAtIndex(0);
            entry.FindPropertyRelative("attribute").objectReferenceValue = attribute;
            entry.FindPropertyRelative("baseValue").floatValue = baseValue;
            dataSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject BuildWeaponPrefab(string name, EntityAttribute attribute, float delta)
        {
            GameObject weapon = new GameObject(name);
            Weapon weaponComponent = weapon.AddComponent<Weapon>();
            var modifiers = new List<EntityAttributeModifierEntry> { new EntityAttributeModifierEntry(attribute, delta) };
            typeof(Weapon).GetField("modifiers", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(weaponComponent, modifiers);
            return weapon;
        }

        private static Player FindRuntimePlayerInstance()
        {
            Player[] allPlayers = Resources.FindObjectsOfTypeAll<Player>();
            for (int i = 0; i < allPlayers.Length; i++)
            {
                Player player = allPlayers[i];
                if (player == null || !player.gameObject.scene.IsValid())
                {
                    continue;
                }

                return player;
            }

            return null;
        }

        private sealed class FakeAddressablesGateway : IAddressablesGateway
        {
            private readonly Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>();

            public Task InitializeAsync(CancellationToken cancellationToken = default)
            {
                return Task.CompletedTask;
            }

            public Task<IAssetGroupHandle<T>> LoadAsync<T>(AssetLabelReference label, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new NotSupportedException();
            }

            public Task<IAssetHandle<T>> LoadAsync<T>(AssetReference reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (typeof(T) != typeof(GameObject))
                {
                    throw new NotSupportedException();
                }

                string key = reference.RuntimeKey.ToString();
                if (!prefabs.TryGetValue(key, out GameObject prefab))
                {
                    throw new InvalidOperationException("Missing fake prefab for key '" + key + "'.");
                }

                IAssetHandle<T> handle = (IAssetHandle<T>)(object)new ImmediateHandle<GameObject>(prefab);
                return Task.FromResult(handle);
            }

            public Task<IAssetHandle<T>> LoadAsync<T>(AssetReferenceT<T> reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                return LoadAsync<T>((AssetReference)reference, cancellationToken);
            }

            public IAssetGroupHandle<T> Load<T>(AssetLabelReference label, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new NotSupportedException();
            }

            public IAssetHandle<T> Load<T>(AssetReference reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new NotSupportedException();
            }

            public IAssetHandle<T> Load<T>(AssetReferenceT<T> reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new NotSupportedException();
            }

            public void Register(AssetReference reference, GameObject prefab)
            {
                string key = reference.RuntimeKey.ToString();
                prefabs[key] = prefab;
            }
        }

        private sealed class ImmediateHandle<T> : IAssetHandle<T> where T : UnityEngine.Object
        {
            public ImmediateHandle(T assetValue)
            {
                asset = assetValue;
            }

            private readonly T asset;
            private bool released;

            public Type AssetType => typeof(T);

            public UnityEngine.Object UntypedAsset => asset;

            public bool IsReleased => released;

            public AssetHandleState State => released ? AssetHandleState.Released : AssetHandleState.Ready;

            public bool IsReady => true;

            public Task WhenReady => Task.CompletedTask;

            public T Asset => asset;

            public void Release()
            {
                released = true;
            }
        }

        private sealed class DelayedWeaponGateway : IAddressablesGateway
        {
            private readonly AssetReference playerReference;
            private readonly AssetReference delayedWeaponReference;
            private readonly GameObject playerPrefab;
            private readonly GameObject delayedWeaponPrefab;
            private readonly TaskCompletionSource<IAssetHandle<GameObject>> delayedWeaponHandleTcs = new TaskCompletionSource<IAssetHandle<GameObject>>();

            public DelayedWeaponGateway(
                AssetReference playerReference,
                AssetReference delayedWeaponReference,
                GameObject playerPrefab,
                GameObject delayedWeaponPrefab)
            {
                this.playerReference = playerReference;
                this.delayedWeaponReference = delayedWeaponReference;
                this.playerPrefab = playerPrefab;
                this.delayedWeaponPrefab = delayedWeaponPrefab;
            }

            public Task InitializeAsync(CancellationToken cancellationToken = default)
            {
                return Task.CompletedTask;
            }

            public Task<IAssetGroupHandle<T>> LoadAsync<T>(AssetLabelReference label, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new NotSupportedException();
            }

            public Task<IAssetHandle<T>> LoadAsync<T>(AssetReference reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (typeof(T) != typeof(GameObject))
                {
                    throw new NotSupportedException();
                }

                if (Matches(reference, playerReference))
                {
                    IAssetHandle<T> immediate = (IAssetHandle<T>)(object)new ImmediateHandle<GameObject>(playerPrefab);
                    return Task.FromResult(immediate);
                }

                if (Matches(reference, delayedWeaponReference))
                {
                    return delayedWeaponHandleTcs.Task.ContinueWith(task => (IAssetHandle<T>)(object)task.Result);
                }

                throw new InvalidOperationException("Missing fake prefab for key '" + reference.RuntimeKey + "'.");
            }

            public Task<IAssetHandle<T>> LoadAsync<T>(AssetReferenceT<T> reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                return LoadAsync<T>((AssetReference)reference, cancellationToken);
            }

            public IAssetGroupHandle<T> Load<T>(AssetLabelReference label, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new NotSupportedException();
            }

            public IAssetHandle<T> Load<T>(AssetReference reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new NotSupportedException();
            }

            public IAssetHandle<T> Load<T>(AssetReferenceT<T> reference, CancellationToken cancellationToken = default) where T : UnityEngine.Object
            {
                throw new NotSupportedException();
            }

            public void CompleteWeaponLoad()
            {
                delayedWeaponHandleTcs.TrySetResult(new ImmediateHandle<GameObject>(delayedWeaponPrefab));
            }

            private static bool Matches(AssetReference left, AssetReference right)
            {
                return string.Equals(left?.RuntimeKey?.ToString(), right?.RuntimeKey?.ToString(), StringComparison.Ordinal);
            }
        }
    }
}
