namespace Game.Core.Stats
{
    /// <summary>Loại modifier. Công thức: (Base + ΣFlat) × (1 + Σ%Add) × Π(1 + %Mult).</summary>
    public enum StatModType
    {
        /// <summary>Cộng thẳng vào base.</summary>
        Flat = 100,

        /// <summary>Cộng dồn phần trăm (0.1 = +10%), cộng với nhau trước khi nhân.</summary>
        PercentAdd = 200,

        /// <summary>Nhân phần trăm (0.1 = ×1.1), các modifier nhân dồn với nhau.</summary>
        PercentMult = 300
    }
}
