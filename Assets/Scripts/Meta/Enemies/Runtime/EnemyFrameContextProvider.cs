using Madbox.Entities;
using UnityEngine;

namespace Madbox.Enemies
{
    /// <summary>
    /// Supplies <see cref="EnemyInputContext"/> with a serialized player root; resolves <see cref="IPlayerData"/> once.
    /// Wire as the behavior runner's input provider.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Enemy))]
    public sealed class EnemyFrameContextProvider : MonoBehaviour, IEntityFrameInputProvider<EnemyInputContext>
    {
        [SerializeField]
        [Tooltip("Root GameObject that has a component implementing IPlayerData (typically the hero).")]
        private GameObject playerRoot;

        private IPlayerData playerData;

        private void Awake()
        {
            ResolvePlayerData();
        }

        /// <summary>
        /// Call after instantiating if <see cref="playerRoot"/> is assigned at runtime.
        /// </summary>
        public void SetPlayerRoot(GameObject root)
        {
            playerRoot = root;
            ResolvePlayerData();
        }

        public EnemyInputContext GetFrameInput()
        {
            return new EnemyInputContext(playerData);
        }

        private void ResolvePlayerData()
        {
            playerData = null;
            if (playerRoot == null)
            {
                return;
            }

            playerData = playerRoot.GetComponent<IPlayerData>();
        }
    }
}
