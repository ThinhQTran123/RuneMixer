using System;
using System.Collections.Generic;
using Game.Core.Utils;
using NUnit.Framework;

namespace Game.Tests.Core
{
    public sealed class RunRandomTests
    {
        private const int SampleCount = 64;

        private static uint[] Sequence(RunRandom rng, int count)
        {
            var values = new uint[count];
            for (int i = 0; i < count; i++)
            {
                values[i] = rng.NextUInt();
            }

            return values;
        }

        [Test]
        public void NextUInt_SameSeed_ProducesSameSequence()
        {
            Assert.That(Sequence(new RunRandom(12345UL), SampleCount), Is.EqualTo(Sequence(new RunRandom(12345UL), SampleCount)));
        }

        [Test]
        public void NextUInt_DifferentSeeds_ProduceDifferentSequences()
        {
            Assert.That(Sequence(new RunRandom(1), SampleCount), Is.Not.EqualTo(Sequence(new RunRandom(2), SampleCount)));
        }

        [Test]
        public void Ctor_IntAndUlongSameValue_SameSequence()
        {
            Assert.That(Sequence(new RunRandom(77), SampleCount), Is.EqualTo(Sequence(new RunRandom(77UL), SampleCount)));
        }

        [Test]
        public void Seed_AfterGenerating_Unchanged()
        {
            var rng = new RunRandom(99UL);
            Sequence(rng, 10);

            Assert.That(rng.Seed, Is.EqualTo(99UL));
        }

        [Test]
        public void Fork_SameSaltTwice_ProducesSameSequence()
        {
            var parent = new RunRandom(2024);

            uint[] a = Sequence(parent.Fork(7), SampleCount);
            uint[] b = Sequence(parent.Fork(7), SampleCount);

            Assert.That(a, Is.EqualTo(b));
        }

        [Test]
        public void Fork_IndependentOfParentConsumption_SameSequence()
        {
            var fresh = new RunRandom(2024);
            var used = new RunRandom(2024);
            Sequence(used, 100);

            Assert.That(Sequence(used.Fork(3), SampleCount), Is.EqualTo(Sequence(fresh.Fork(3), SampleCount)));
        }

        [Test]
        public void Fork_DoesNotAdvanceParent()
        {
            var a = new RunRandom(5);
            var b = new RunRandom(5);
            a.Fork(1);

            Assert.That(Sequence(a, SampleCount), Is.EqualTo(Sequence(b, SampleCount)));
        }

        [Test]
        public void Fork_DiffersFromParentAndOtherSalts()
        {
            var parent = new RunRandom(2024);

            uint[] parentSeq = Sequence(new RunRandom(2024), SampleCount);
            uint[] fork1 = Sequence(parent.Fork(1), SampleCount);
            uint[] fork2 = Sequence(parent.Fork(2), SampleCount);

            Assert.That(fork1, Is.Not.EqualTo(parentSeq));
            Assert.That(fork2, Is.Not.EqualTo(parentSeq));
            Assert.That(fork1, Is.Not.EqualTo(fork2));
        }

        [Test]
        public void NextInt_ManySamples_StaysWithinBoundsAndHitsBoth()
        {
            var rng = new RunRandom(42);
            bool sawMin = false;
            bool sawMax = false;

            for (int i = 0; i < 10000; i++)
            {
                int value = rng.NextInt(-3, 4);
                Assert.That(value, Is.InRange(-3, 3));
                sawMin |= value == -3;
                sawMax |= value == 3;
            }

            Assert.That(sawMin && sawMax, Is.True);
        }

        [Test]
        public void NextInt_EqualBounds_ReturnsMin()
        {
            Assert.That(new RunRandom(1).NextInt(5, 5), Is.EqualTo(5));
        }

        [Test]
        public void NextInt_ExtremeBounds_DoesNotOverflow()
        {
            var rng = new RunRandom(8);
            for (int i = 0; i < 1000; i++)
            {
                int value = rng.NextInt(int.MinValue, int.MaxValue);
                Assert.That(value, Is.LessThan(int.MaxValue));
            }
        }

        [Test]
        public void NextInt_MaxBelowMin_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new RunRandom(1).NextInt(5, 4));
        }

        [Test]
        public void NextFloat_ManySamples_InZeroOneHalfOpen()
        {
            var rng = new RunRandom(3);
            for (int i = 0; i < 10000; i++)
            {
                float value = rng.NextFloat();
                Assert.That(value, Is.GreaterThanOrEqualTo(0f).And.LessThan(1f));
            }
        }

        [Test]
        public void Range_ManySamples_InRange()
        {
            var rng = new RunRandom(4);
            for (int i = 0; i < 1000; i++)
            {
                float value = rng.Range(-2f, 5f);
                Assert.That(value, Is.GreaterThanOrEqualTo(-2f).And.LessThan(5f));
            }
        }

        [Test]
        public void Chance_ZeroAndOne_AlwaysFalseAndTrue()
        {
            var rng = new RunRandom(6);
            for (int i = 0; i < 1000; i++)
            {
                Assert.That(rng.Chance(0f), Is.False);
                Assert.That(rng.Chance(1f), Is.True);
            }
        }

        [Test]
        public void Shuffle_List_KeepsSameElements()
        {
            var list = new List<int>();
            for (int i = 0; i < 20; i++)
            {
                list.Add(i);
            }

            new RunRandom(10).Shuffle(list);

            var sorted = new List<int>(list);
            sorted.Sort();
            Assert.That(sorted, Is.EqualTo(Range(20)));
            Assert.That(list, Is.Not.EqualTo(Range(20)));
        }

        [Test]
        public void Shuffle_SameSeed_SameOrder()
        {
            var a = new List<int>(Range(20));
            var b = new List<int>(Range(20));

            new RunRandom(11).Shuffle(a);
            new RunRandom(11).Shuffle(b);

            Assert.That(a, Is.EqualTo(b));
        }

        private static int[] Range(int count)
        {
            var values = new int[count];
            for (int i = 0; i < count; i++)
            {
                values[i] = i;
            }

            return values;
        }
    }
}
