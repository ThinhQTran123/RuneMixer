namespace Game.Gameplay.Contracts
{
    /// <summary>Kết quả sau khi áp sát thương — Rune Engine dùng để raise Hit/Kill.</summary>
    public readonly struct DamageResult
    {
        public static readonly DamageResult Ignored = new DamageResult(0f, false, false);

        public readonly float DamageDealt;
        public readonly bool Killed;
        /// <summary>false nếu mục tiêu bất tử/đã chết/cùng phe → không tính là trúng.</summary>
        public readonly bool Applied;

        public DamageResult(float damageDealt, bool killed, bool applied = true)
        {
            DamageDealt = damageDealt;
            Killed = killed;
            Applied = applied;
        }
    }
}
