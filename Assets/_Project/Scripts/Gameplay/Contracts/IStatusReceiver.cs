namespace Game.Gameplay.Contracts
{
    public interface IStatusReceiver
    {
        void ApplyStatus(in StatusApplication status);
        int GetStacks(StatusType type);
        /// <summary>Xoá toàn bộ stack và trả về số stack đã xoá (dùng cho kích nổ Hex).</summary>
        int ConsumeStacks(StatusType type);
    }
}
