using System;
using System.Collections.Generic;

namespace Game.Core.Utils
{
    /// <summary>Chọn ngẫu nhiên theo trọng số. Weight ≤ 0 (hoặc NaN) không bao giờ được chọn. Không cấp phát.</summary>
    public static class WeightedRandom
    {
        /// <summary>Chọn một index theo trọng số. Trả -1 nếu tổng trọng số dương = 0.</summary>
        /// <exception cref="ArgumentNullException">weights hoặc rng null.</exception>
        public static int PickIndex(IReadOnlyList<float> weights, IRandomSource rng)
        {
            if (weights == null)
            {
                throw new ArgumentNullException(nameof(weights));
            }

            if (rng == null)
            {
                throw new ArgumentNullException(nameof(rng));
            }

            return PickExcluding(weights, rng, null);
        }

        /// <summary>
        /// Chọn tối đa <paramref name="count"/> index khác nhau theo trọng số (không hoàn lại) — dùng cho "chọn 1 trong 3".
        /// <paramref name="results"/> bị Clear trước rồi nhận các index theo thứ tự chọn. Trả số index chọn được
        /// (nhỏ hơn count nếu không đủ phần tử có weight &gt; 0).
        /// </summary>
        /// <exception cref="ArgumentNullException">weights, rng hoặc results null.</exception>
        public static int PickDistinctIndices(IReadOnlyList<float> weights, int count, IRandomSource rng, List<int> results)
        {
            if (weights == null)
            {
                throw new ArgumentNullException(nameof(weights));
            }

            if (rng == null)
            {
                throw new ArgumentNullException(nameof(rng));
            }

            if (results == null)
            {
                throw new ArgumentNullException(nameof(results));
            }

            results.Clear();
            for (int k = 0; k < count; k++)
            {
                int index = PickExcluding(weights, rng, results);
                if (index < 0)
                {
                    break;
                }

                results.Add(index);
            }

            return results.Count;
        }

        private static int PickExcluding(IReadOnlyList<float> weights, IRandomSource rng, List<int> excluded)
        {
            float total = 0f;
            int lastValid = -1;
            int count = weights.Count;
            for (int i = 0; i < count; i++)
            {
                float weight = weights[i];
                if (weight > 0f && (excluded == null || !excluded.Contains(i)))
                {
                    total += weight;
                    lastValid = i;
                }
            }

            if (lastValid < 0 || total <= 0f)
            {
                return -1;
            }

            float roll = rng.NextFloat() * total;
            float cumulative = 0f;
            for (int i = 0; i < count; i++)
            {
                float weight = weights[i];
                if (weight > 0f && (excluded == null || !excluded.Contains(i)))
                {
                    cumulative += weight;
                    if (roll < cumulative)
                    {
                        return i;
                    }
                }
            }

            // Sai số float: roll có thể chạm đúng total.
            return lastValid;
        }
    }
}
