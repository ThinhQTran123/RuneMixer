using System;

namespace Game.Core.Stats
{
    /// <summary>
    /// Một thay đổi lên <see cref="Stat"/>. <see cref="Source"/> là nguồn (Relic, buff, Resonance...) để gỡ bằng
    /// <see cref="Stat.RemoveAllFromSource"/>. Hai modifier bằng nhau khi cùng Value, Type và cùng tham chiếu Source.
    /// </summary>
    public readonly struct StatModifier : IEquatable<StatModifier>
    {
        /// <summary>Giá trị: Flat = số cộng; PercentAdd/PercentMult = tỉ lệ (0.1 = 10%).</summary>
        public readonly float Value;
        public readonly StatModType Type;
        /// <summary>Nguồn của modifier (có thể null).</summary>
        public readonly object Source;

        public StatModifier(float value, StatModType type, object source = null)
        {
            Value = value;
            Type = type;
            Source = source;
        }

        public bool Equals(StatModifier other) =>
            Value.Equals(other.Value) && Type == other.Type && ReferenceEquals(Source, other.Source);

        public override bool Equals(object obj) => obj is StatModifier other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = Value.GetHashCode();
                hash = (hash * 397) ^ (int)Type;
                hash = (hash * 397) ^ (Source != null ? System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(Source) : 0);
                return hash;
            }
        }

        public override string ToString() => $"{Type} {Value} ({Source ?? "no source"})";
    }
}
