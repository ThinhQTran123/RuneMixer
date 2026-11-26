using System;
using System.Collections.Generic;
using Game.Core.Stats;
using NUnit.Framework;

namespace Game.Tests.Core
{
    public sealed class StatCollectionTests
    {
        private const float Tolerance = 1e-4f;

        private enum TestStat
        {
            Health,
            Speed,
            Damage
        }

        [Test]
        public void Indexer_AfterAdd_ReturnsFinalValue()
        {
            var stats = new StatCollection<TestStat>();
            stats.Add(TestStat.Health, 100f).AddModifier(new StatModifier(0.5f, StatModType.PercentAdd));

            Assert.That(stats[TestStat.Health], Is.EqualTo(150f).Within(Tolerance));
        }

        [Test]
        public void Add_DuplicateKey_Throws()
        {
            var stats = new StatCollection<TestStat>();
            stats.Add(TestStat.Speed, 5f);

            Assert.Throws<ArgumentException>(() => stats.Add(TestStat.Speed, 6f));
        }

        [Test]
        public void Set_ExistingKey_UpdatesBaseAndKeepsModifiers()
        {
            var stats = new StatCollection<TestStat>();
            Stat speed = stats.Add(TestStat.Speed, 5f);
            speed.AddModifier(new StatModifier(1f, StatModType.Flat));

            Stat result = stats.Set(TestStat.Speed, 10f);

            Assert.That(result, Is.SameAs(speed));
            Assert.That(stats[TestStat.Speed], Is.EqualTo(11f).Within(Tolerance));
        }

        [Test]
        public void Get_MissingKey_ThrowsKeyNotFound()
        {
            var stats = new StatCollection<TestStat>();

            Assert.Throws<KeyNotFoundException>(() => stats.Get(TestStat.Damage));
            Assert.That(stats.TryGet(TestStat.Damage, out _), Is.False);
        }

        [Test]
        public void RemoveAllFromSource_ModifiersOnSeveralStats_RemovesFromAll()
        {
            var relic = new object();
            var stats = new StatCollection<TestStat>();
            stats.Add(TestStat.Health, 100f).AddModifier(new StatModifier(10f, StatModType.Flat, relic));
            stats.Add(TestStat.Damage, 10f).AddModifier(new StatModifier(0.5f, StatModType.PercentMult, relic));
            stats.Add(TestStat.Speed, 5f).AddModifier(new StatModifier(1f, StatModType.Flat, new object()));

            int removed = stats.RemoveAllFromSource(relic);

            Assert.That(removed, Is.EqualTo(2));
            Assert.That(stats[TestStat.Health], Is.EqualTo(100f).Within(Tolerance));
            Assert.That(stats[TestStat.Damage], Is.EqualTo(10f).Within(Tolerance));
            Assert.That(stats[TestStat.Speed], Is.EqualTo(6f).Within(Tolerance));
        }
    }
}
