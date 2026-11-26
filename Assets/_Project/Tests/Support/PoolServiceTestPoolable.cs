using Game.Core.Pooling;
using UnityEngine;

namespace Game.Tests.Support
{
    /// <summary>Component test cho PoolServiceTests — đếm số lần OnSpawn/OnDespawn. Nằm ở assembly runtime vì Unity không cho AddComponent script thuộc assembly Editor-only.</summary>
    [AddComponentMenu("")]
    public sealed class PoolServiceTestPoolable : MonoBehaviour, IPoolable
    {
        public int SpawnCount { get; private set; }

        public int DespawnCount { get; private set; }

        public void OnSpawn() => SpawnCount++;

        public void OnDespawn() => DespawnCount++;
    }
}
