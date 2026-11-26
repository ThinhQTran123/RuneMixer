namespace Game.Gameplay.Contracts
{
    /// <summary>Yêu cầu áp một status lên mục tiêu.</summary>
    public readonly struct StatusApplication
    {
        public readonly StatusType Type;
        public readonly int Stacks;
        public readonly float Duration;
        /// <summary>Giá trị chính của status (DPS của Burn/Bleed, % tăng sát thương của Shock...).</summary>
        public readonly float Potency;
        public readonly DamageSourceKind SourceKind;
        public readonly int SourceLaneIndex;

        public StatusApplication(StatusType type, int stacks, float duration, float potency,
            DamageSourceKind sourceKind = DamageSourceKind.Unknown, int sourceLaneIndex = -1)
        {
            Type = type;
            Stacks = stacks;
            Duration = duration;
            Potency = potency;
            SourceKind = sourceKind;
            SourceLaneIndex = sourceLaneIndex;
        }
    }
}
