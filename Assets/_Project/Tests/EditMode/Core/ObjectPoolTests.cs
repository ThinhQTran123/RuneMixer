using System;
using System.Collections.Generic;
using Game.Core.Pooling;
using NUnit.Framework;

namespace Game.Tests.Core
{
    public sealed class ObjectPoolTests
    {
        private sealed class Item
        {
        }

        private sealed class PoolableItem : IPoolable
        {
            public readonly List<string> Calls;

            public PoolableItem() : this(null)
            {
            }

            /// <param name="sharedLog">Log dùng chung với callback của pool để kiểm tra thứ tự gọi.</param>
            public PoolableItem(List<string> sharedLog)
            {
                Calls = sharedLog ?? new List<string>();
            }

            public void OnSpawn() => Calls.Add("Spawn");

            public void OnDespawn() => Calls.Add("Despawn");
        }

        [Test]
        public void Get_EmptyPool_CreatesNewAndCountsActive()
        {
            int created = 0;
            var pool = new ObjectPool<Item>(() =>
            {
                created++;
                return new Item();
            });

            Item item = pool.Get();

            Assert.That(item, Is.Not.Null);
            Assert.That(created, Is.EqualTo(1));
            Assert.That(pool.CountActive, Is.EqualTo(1));
            Assert.That(pool.CountInactive, Is.EqualTo(0));
        }

        [Test]
        public void Release_ThenGet_ReusesSameInstance()
        {
            int created = 0;
            var pool = new ObjectPool<Item>(() =>
            {
                created++;
                return new Item();
            });
            Item first = pool.Get();

            pool.Release(first);
            Item second = pool.Get();

            Assert.That(second, Is.SameAs(first));
            Assert.That(created, Is.EqualTo(1));
        }

        [Test]
        public void Release_Item_UpdatesCounts()
        {
            var pool = new ObjectPool<Item>(() => new Item());
            Item a = pool.Get();
            pool.Get();

            pool.Release(a);

            Assert.That(pool.CountActive, Is.EqualTo(1));
            Assert.That(pool.CountInactive, Is.EqualTo(1));
            Assert.That(pool.CountAll, Is.EqualTo(2));
        }

        [Test]
        public void Release_SameItemTwice_ThrowsInvalidOperation()
        {
            var pool = new ObjectPool<Item>(() => new Item());
            Item item = pool.Get();
            pool.Release(item);

            Assert.Throws<InvalidOperationException>(() => pool.Release(item));
            Assert.That(pool.CountInactive, Is.EqualTo(1));
        }

        [Test]
        public void GetAndRelease_Callbacks_InvokedInOrder()
        {
            var calls = new List<string>();
            var pool = new ObjectPool<PoolableItem>(
                () => new PoolableItem(calls),
                onGet: _ => calls.Add("onGet"),
                onRelease: _ => calls.Add("onRelease"));

            PoolableItem item = pool.Get();
            pool.Release(item);

            Assert.That(calls, Is.EqualTo(new[] { "onGet", "Spawn", "Despawn", "onRelease" }));
        }

        [Test]
        public void Get_PoolableReused_OnSpawnCalledEachTime()
        {
            var pool = new ObjectPool<PoolableItem>(() => new PoolableItem());

            PoolableItem item = pool.Get();
            pool.Release(item);
            pool.Get();

            Assert.That(item.Calls, Is.EqualTo(new[] { "Spawn", "Despawn", "Spawn" }));
        }

        [Test]
        public void Prewarm_Count_CreatesInactiveWithoutCallbacks()
        {
            var poolables = new List<PoolableItem>();
            var pool = new ObjectPool<PoolableItem>(() =>
            {
                var p = new PoolableItem();
                poolables.Add(p);
                return p;
            });

            pool.Prewarm(5);

            Assert.That(pool.CountInactive, Is.EqualTo(5));
            Assert.That(pool.CountActive, Is.EqualTo(0));
            Assert.That(poolables.TrueForAll(p => p.Calls.Count == 0), Is.True);
        }

        [Test]
        public void Prewarm_CalledTwice_TopsUpToCount()
        {
            var pool = new ObjectPool<Item>(() => new Item());
            pool.Prewarm(3);

            pool.Prewarm(5);
            pool.Prewarm(2);

            Assert.That(pool.CountInactive, Is.EqualTo(5));
        }

        [Test]
        public void Prewarm_AboveMaxSize_ClampedToMaxSize()
        {
            var pool = new ObjectPool<Item>(() => new Item(), maxSize: 4);

            pool.Prewarm(10);

            Assert.That(pool.CountInactive, Is.EqualTo(4));
        }

        [Test]
        public void Release_PoolFull_DestroysItem()
        {
            var destroyed = new List<Item>();
            var pool = new ObjectPool<Item>(() => new Item(), onDestroy: destroyed.Add, maxSize: 1);
            Item a = pool.Get();
            Item b = pool.Get();

            pool.Release(a);
            pool.Release(b);

            Assert.That(pool.CountInactive, Is.EqualTo(1));
            Assert.That(destroyed, Is.EqualTo(new[] { b }));
            Assert.That(pool.CountAll, Is.EqualTo(1));
        }

        [Test]
        public void Clear_WithInactive_DestroysInactiveOnly()
        {
            var destroyed = new List<Item>();
            var pool = new ObjectPool<Item>(() => new Item(), onDestroy: destroyed.Add);
            Item active = pool.Get();
            pool.Prewarm(2);

            pool.Clear();

            Assert.That(destroyed.Count, Is.EqualTo(2));
            Assert.That(destroyed, Has.No.Member(active));
            Assert.That(pool.CountInactive, Is.EqualTo(0));
            Assert.That(pool.CountActive, Is.EqualTo(1));
        }

        [Test]
        public void Release_Null_ThrowsArgumentNull()
        {
            var pool = new ObjectPool<Item>(() => new Item());

            Assert.Throws<ArgumentNullException>(() => pool.Release(null));
        }
    }
}
