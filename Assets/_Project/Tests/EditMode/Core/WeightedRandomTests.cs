using System.Collections.Generic;
using Game.Core.Utils;
using NUnit.Framework;

namespace Game.Tests.Core
{
    public sealed class WeightedRandomTests
    {
        [Test]
        public void PickIndex_ZeroAndNegativeWeights_NeverPicked()
        {
            var weights = new List<float> { 0f, 1f, -5f, 2f, 0f };
            var rng = new RunRandom(1);

            for (int i = 0; i < 5000; i++)
            {
                int index = WeightedRandom.PickIndex(weights, rng);
                Assert.That(index == 1 || index == 3, Is.True, $"picked {index}");
            }
        }

        [Test]
        public void PickIndex_AllZero_ReturnsMinusOne()
        {
            var weights = new List<float> { 0f, 0f, -1f };

            Assert.That(WeightedRandom.PickIndex(weights, new RunRandom(1)), Is.EqualTo(-1));
        }

        [Test]
        public void PickIndex_Empty_ReturnsMinusOne()
        {
            Assert.That(WeightedRandom.PickIndex(new List<float>(), new RunRandom(1)), Is.EqualTo(-1));
        }

        [Test]
        public void PickIndex_FixedSeed_RoughlyMatchesWeights()
        {
            var weights = new List<float> { 1f, 3f, 6f };
            var rng = new RunRandom(1234);
            var counts = new int[3];
            const int samples = 20000;

            for (int i = 0; i < samples; i++)
            {
                counts[WeightedRandom.PickIndex(weights, rng)]++;
            }

            Assert.That(counts[0] / (float)samples, Is.EqualTo(0.1f).Within(0.02f));
            Assert.That(counts[1] / (float)samples, Is.EqualTo(0.3f).Within(0.02f));
            Assert.That(counts[2] / (float)samples, Is.EqualTo(0.6f).Within(0.02f));
        }

        [Test]
        public void PickIndex_SameSeed_SameResults()
        {
            var weights = new List<float> { 1f, 2f, 3f, 4f };
            var a = new RunRandom(55);
            var b = new RunRandom(55);

            for (int i = 0; i < 100; i++)
            {
                Assert.That(WeightedRandom.PickIndex(weights, a), Is.EqualTo(WeightedRandom.PickIndex(weights, b)));
            }
        }

        [Test]
        public void PickDistinctIndices_ManyRuns_NoDuplicatesAndNoZeroWeight()
        {
            var weights = new List<float> { 5f, 0f, 1f, 1f, 10f, 0f, 2f };
            var rng = new RunRandom(77);
            var results = new List<int>();

            for (int run = 0; run < 1000; run++)
            {
                int picked = WeightedRandom.PickDistinctIndices(weights, 3, rng, results);

                Assert.That(picked, Is.EqualTo(3));
                Assert.That(results.Count, Is.EqualTo(3));
                Assert.That(results, Is.Unique);
                Assert.That(results, Has.No.Member(1));
                Assert.That(results, Has.No.Member(5));
            }
        }

        [Test]
        public void PickDistinctIndices_NotEnoughPositiveWeights_ReturnsAvailableCount()
        {
            var weights = new List<float> { 0f, 2f, 0f, 1f };
            var results = new List<int> { 99 };

            int picked = WeightedRandom.PickDistinctIndices(weights, 3, new RunRandom(3), results);

            Assert.That(picked, Is.EqualTo(2));
            Assert.That(results, Is.EquivalentTo(new[] { 1, 3 }));
        }

        [Test]
        public void PickDistinctIndices_FixedSeed_HeavyWeightPickedFirstMostOften()
        {
            var weights = new List<float> { 1f, 1f, 18f };
            var rng = new RunRandom(9);
            var results = new List<int>();
            int heavyFirst = 0;
            const int samples = 5000;

            for (int i = 0; i < samples; i++)
            {
                WeightedRandom.PickDistinctIndices(weights, 1, rng, results);
                if (results[0] == 2)
                {
                    heavyFirst++;
                }
            }

            Assert.That(heavyFirst / (float)samples, Is.EqualTo(0.9f).Within(0.03f));
        }
    }
}
