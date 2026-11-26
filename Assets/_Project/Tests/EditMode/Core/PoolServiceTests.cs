using System.Text.RegularExpressions;
using Game.Core.Pooling;
using Game.Tests.Support;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests.Core
{
    public sealed class PoolServiceTests
    {
        private PoolService _service;
        private GameObject _prefabObject;
        private PoolServiceTestPoolable _prefab;

        [SetUp]
        public void SetUp()
        {
            _service = new PoolService();
            _prefabObject = new GameObject("TestPrefab");
            _prefab = _prefabObject.AddComponent<PoolServiceTestPoolable>();
            var child = new GameObject("Child");
            child.transform.SetParent(_prefabObject.transform, false);
            child.AddComponent<PoolServiceTestPoolable>();
        }

        [TearDown]
        public void TearDown()
        {
            _service.ClearAll();
            Object.DestroyImmediate(_service.Root.gameObject);
            Object.DestroyImmediate(_prefabObject);
        }

        [Test]
        public void Spawn_NewPrefab_ReturnsActiveInstanceAtPosition()
        {
            var position = new Vector3(1f, 2f, 3f);

            PoolServiceTestPoolable instance = _service.Spawn(_prefab, position, Quaternion.identity);

            Assert.That(instance, Is.Not.SameAs(_prefab));
            Assert.That(instance.gameObject.activeInHierarchy, Is.True);
            Assert.That(instance.transform.position, Is.EqualTo(position));
            Assert.That(_service.CountActive, Is.EqualTo(1));
        }

        [Test]
        public void Spawn_WithParent_ParentsInstance()
        {
            var parent = new GameObject("Parent").transform;
            try
            {
                PoolServiceTestPoolable instance = _service.Spawn(_prefab, Vector3.zero, Quaternion.identity, parent);

                Assert.That(instance.transform.parent, Is.SameAs(parent));
            }
            finally
            {
                _service.ClearAll();
                Object.DestroyImmediate(parent.gameObject);
            }
        }

        [Test]
        public void Despawn_ThenSpawn_ReusesInstance()
        {
            PoolServiceTestPoolable first = _service.Spawn(_prefab, Vector3.zero, Quaternion.identity);

            _service.Despawn(first);
            PoolServiceTestPoolable second = _service.Spawn(_prefab, Vector3.one, Quaternion.identity);

            Assert.That(second, Is.SameAs(first));
            Assert.That(second.transform.position, Is.EqualTo(Vector3.one));
        }

        [Test]
        public void Despawn_Instance_DeactivatesAndMovesUnderRoot()
        {
            PoolServiceTestPoolable instance = _service.Spawn(_prefab, Vector3.zero, Quaternion.identity);

            _service.Despawn(instance);

            Assert.That(instance.gameObject.activeSelf, Is.False);
            Assert.That(instance.transform.parent, Is.SameAs(_service.Root));
            Assert.That(_service.GetInactiveCount(_prefab), Is.EqualTo(1));
            Assert.That(_service.CountActive, Is.EqualTo(0));
        }

        [Test]
        public void SpawnDespawn_PoolableComponents_CallbacksOnRootAndChildren()
        {
            PoolServiceTestPoolable instance = _service.Spawn(_prefab, Vector3.zero, Quaternion.identity);
            PoolServiceTestPoolable[] all = instance.GetComponentsInChildren<PoolServiceTestPoolable>(true);

            _service.Despawn(instance);

            Assert.That(all.Length, Is.EqualTo(2));
            foreach (PoolServiceTestPoolable poolable in all)
            {
                Assert.That(poolable.SpawnCount, Is.EqualTo(1));
                Assert.That(poolable.DespawnCount, Is.EqualTo(1));
            }
        }

        [Test]
        public void Prewarm_Count_CreatesInactiveInstancesWithoutSpawnCallback()
        {
            _service.Prewarm(_prefab, 3);

            Assert.That(_service.GetInactiveCount(_prefab), Is.EqualTo(3));
            Assert.That(_service.Root.childCount, Is.EqualTo(3));
            PoolServiceTestPoolable instance = _service.Root.GetChild(0).GetComponent<PoolServiceTestPoolable>();
            Assert.That(instance.SpawnCount, Is.EqualTo(0));
            Assert.That(instance.gameObject.activeSelf, Is.False);
        }

        [Test]
        public void Despawn_ObjectNotFromPool_DestroysWithWarning()
        {
            var foreign = new GameObject("Foreign");
            LogAssert.Expect(LogType.Warning, new Regex("không thuộc pool"));

            _service.Despawn(foreign.transform);

            Assert.That(foreign == null, Is.True);
        }

        [Test]
        public void Despawn_Twice_WarnsAndKeepsSingleInactive()
        {
            PoolServiceTestPoolable instance = _service.Spawn(_prefab, Vector3.zero, Quaternion.identity);
            _service.Despawn(instance);
            LogAssert.Expect(LogType.Warning, new Regex("đã được despawn"));

            _service.Despawn(instance);

            Assert.That(_service.GetInactiveCount(_prefab), Is.EqualTo(1));
            Assert.That(instance.DespawnCount, Is.EqualTo(1));
        }

        [Test]
        public void ClearAll_ActiveAndInactive_DestroysAll()
        {
            PoolServiceTestPoolable active = _service.Spawn(_prefab, Vector3.zero, Quaternion.identity);
            _service.Prewarm(_prefab, 2);

            _service.ClearAll();

            Assert.That(active == null, Is.True);
            Assert.That(_service.Root.childCount, Is.EqualTo(0));
            Assert.That(_service.CountActive, Is.EqualTo(0));
        }
    }
}
