using System;
using System.Collections.Generic;

namespace Game.Core.Utils
{
    /// <summary>
    /// PRNG có seed cho mọi random ảnh hưởng run (node map, thưởng, shop). Thuật toán <b>PCG32 (XSH-RR)</b>:
    /// state 64-bit + stream 64-bit, khởi tạo từ seed qua SplitMix64. Chỉ dùng phép toán số nguyên không dấu và
    /// float chia cho 2^24 nên kết quả giống hệt trên mọi nền tảng. Không dùng System.Random / UnityEngine.Random.
    /// </summary>
    public sealed class RunRandom : IRandomSource
    {
        private const ulong PcgMultiplier = 6364136223846793005UL;
        private const ulong GoldenGamma = 0x9E3779B97F4A7C15UL;
        private const float FloatUnit = 1f / 16777216f; // 2^-24

        private readonly ulong _seed;
        private readonly ulong _increment;
        private ulong _state;

        /// <summary>Tạo PRNG từ seed 64-bit.</summary>
        public RunRandom(ulong seed)
        {
            _seed = seed;
            ulong mixer = seed;
            ulong initState = SplitMix64(ref mixer);
            ulong initSequence = SplitMix64(ref mixer);

            _increment = (initSequence << 1) | 1UL;
            _state = 0UL;
            NextUInt();
            _state += initState;
            NextUInt();
        }

        /// <summary>Tạo PRNG từ seed 32-bit (sign-extend: <c>new RunRandom(5)</c> ≡ <c>new RunRandom(5UL)</c>).</summary>
        public RunRandom(int seed) : this(unchecked((ulong)(long)seed))
        {
        }

        /// <summary>Seed ban đầu (không đổi khi sinh số).</summary>
        public ulong Seed => _seed;

        /// <summary>Số nguyên không dấu 32-bit đầy đủ.</summary>
        public uint NextUInt()
        {
            ulong oldState = _state;
            _state = unchecked(oldState * PcgMultiplier + _increment);
            uint xorShifted = (uint)(((oldState >> 18) ^ oldState) >> 27);
            int rotation = (int)(oldState >> 59);
            return (xorShifted >> rotation) | (xorShifted << ((-rotation) & 31));
        }

        /// <inheritdoc />
        /// <exception cref="ArgumentOutOfRangeException">maxExclusive &lt; minInclusive.</exception>
        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive < minInclusive)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), maxExclusive,
                    "RunRandom.NextInt: maxExclusive phải >= minInclusive.");
            }

            uint range = (uint)((long)maxExclusive - minInclusive);
            if (range == 0)
            {
                return minInclusive;
            }

            // Rejection sampling để không lệch phân bố (modulo bias).
            uint threshold = unchecked(0u - range) % range;
            uint value;
            do
            {
                value = NextUInt();
            }
            while (value < threshold);

            return (int)(minInclusive + (long)(value % range));
        }

        /// <inheritdoc />
        public float NextFloat()
        {
            return (NextUInt() >> 8) * FloatUnit;
        }

        /// <summary>Số thực trong [min, max).</summary>
        public float Range(float min, float max)
        {
            return min + (max - min) * NextFloat();
        }

        /// <summary>True với xác suất <paramref name="probability"/> (≤ 0 luôn false, ≥ 1 luôn true). Luôn tiêu thụ đúng một số.</summary>
        public bool Chance(float probability)
        {
            return NextFloat() < probability;
        }

        /// <summary>Xáo trộn tại chỗ (Fisher–Yates).</summary>
        /// <exception cref="ArgumentNullException">list null.</exception>
        public void Shuffle<T>(IList<T> list)
        {
            if (list == null)
            {
                throw new ArgumentNullException(nameof(list));
            }

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = NextInt(0, i + 1);
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }

        /// <summary>
        /// Tạo luồng con deterministic, độc lập với luồng cha. Seed con chỉ phụ thuộc <see cref="Seed"/> + <paramref name="salt"/>
        /// (không phụ thuộc trạng thái hiện tại, không tiêu thụ số của cha) → thứ tự gọi Fork / số lần dùng cha không ảnh hưởng.
        /// </summary>
        public RunRandom Fork(int salt)
        {
            ulong mixer = _seed ^ unchecked(GoldenGamma * ((ulong)(uint)salt + 1UL));
            return new RunRandom(SplitMix64(ref mixer));
        }

        private static ulong SplitMix64(ref ulong state)
        {
            unchecked
            {
                state += GoldenGamma;
                ulong z = state;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }
    }
}
