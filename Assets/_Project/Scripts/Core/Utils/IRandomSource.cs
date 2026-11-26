namespace Game.Core.Utils
{
    /// <summary>Nguồn random tối thiểu (để inject/mock trong test).</summary>
    public interface IRandomSource
    {
        /// <summary>Số nguyên trong [minInclusive, maxExclusive). Trả minInclusive nếu hai biên bằng nhau.</summary>
        int NextInt(int minInclusive, int maxExclusive);

        /// <summary>Số thực trong [0, 1).</summary>
        float NextFloat();
    }
}
