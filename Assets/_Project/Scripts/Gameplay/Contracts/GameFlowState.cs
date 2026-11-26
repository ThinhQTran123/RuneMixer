namespace Game.Gameplay.Contracts
{
    /// <summary>Các state của game flow. GamePlan 4: Boot → MainMenu → HeroSelect → NodeMap ⇄ Room → RunEnd (+ Pause).</summary>
    public enum GameFlowState
    {
        Boot = 0,
        MainMenu = 1,
        HeroSelect = 2,
        NodeMap = 3,
        Room = 4,
        Pause = 5,
        RunEnd = 6
    }
}
