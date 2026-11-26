namespace Game.Core.StateMachine
{
    /// <summary>Một state của <see cref="StateMachine{TKey}"/>.</summary>
    public interface IState
    {
        /// <summary>Gọi khi vào state (sau Exit của state cũ).</summary>
        void Enter();

        /// <summary>Gọi khi rời state.</summary>
        void Exit();

        /// <summary>Gọi mỗi frame bởi <see cref="StateMachine{TKey}.Tick"/> khi đây là state hiện tại.</summary>
        void Tick(float deltaTime);
    }
}
