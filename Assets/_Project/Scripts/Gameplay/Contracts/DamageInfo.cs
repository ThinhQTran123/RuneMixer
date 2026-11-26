using UnityEngine;

namespace Game.Gameplay.Contracts
{
    /// <summary>Gói dữ liệu một lần gây sát thương. Truyền bằng <c>in</c>.</summary>
    public readonly struct DamageInfo
    {
        public readonly float Amount;
        public readonly ElementType Element;
        public readonly bool IsCrit;
        public readonly DamageSourceKind SourceKind;
        /// <summary>Chỉ số lane gây ra (-1 nếu không phải từ lane).</summary>
        public readonly int SourceLaneIndex;
        /// <summary>Độ sâu chain của cast gây ra sát thương (0 = cast gốc).</summary>
        public readonly int ChainDepth;
        public readonly Vector3 HitPoint;
        /// <summary>Hướng * lực đẩy lùi (Vector3.zero nếu không đẩy).</summary>
        public readonly Vector3 Knockback;
        public readonly Team AttackerTeam;

        public DamageInfo(
            float amount,
            ElementType element,
            DamageSourceKind sourceKind,
            Team attackerTeam,
            Vector3 hitPoint,
            bool isCrit = false,
            int sourceLaneIndex = -1,
            int chainDepth = 0,
            Vector3 knockback = default)
        {
            Amount = amount;
            Element = element;
            SourceKind = sourceKind;
            AttackerTeam = attackerTeam;
            HitPoint = hitPoint;
            IsCrit = isCrit;
            SourceLaneIndex = sourceLaneIndex;
            ChainDepth = chainDepth;
            Knockback = knockback;
        }

        public DamageInfo WithAmount(float amount) =>
            new DamageInfo(amount, Element, SourceKind, AttackerTeam, HitPoint, IsCrit, SourceLaneIndex, ChainDepth, Knockback);
    }
}
