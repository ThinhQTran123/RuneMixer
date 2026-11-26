using System;
using System.Collections.Generic;

namespace Game.Core.StateMachine
{
    /// <summary>
    /// State machine khoá theo enum. Chuyển state: Exit(cũ) → Enter(mới) → <see cref="StateChanged"/>(previous, next).
    /// Gọi <see cref="ChangeState"/> từ bên trong Enter/Exit sẽ throw (chuyển lồng nhau); gọi từ Tick hoặc handler
    /// của <see cref="StateChanged"/> thì hợp lệ.
    /// </summary>
    public sealed class StateMachine<TKey> where TKey : struct, Enum
    {
        private static readonly EqualityComparer<TKey> _comparer = EqualityComparer<TKey>.Default;

        private readonly Dictionary<TKey, IState> _states = new Dictionary<TKey, IState>(_comparer);
        private IState _currentState;
        private TKey _currentKey;
        private TKey _previousKey;
        private bool _hasCurrentState;
        private bool _hasPreviousState;
        private bool _isTransitioning;

        /// <summary>(previous, next). Raise sau Exit cũ và Enter mới. Lần chuyển đầu tiên previous = default(TKey).</summary>
        public event Action<TKey, TKey> StateChanged;

        /// <summary>Key của state hiện tại (default nếu chưa có state nào).</summary>
        public TKey CurrentKey => _currentKey;

        /// <summary>Key của state trước đó (default nếu chưa từng chuyển từ state nào).</summary>
        public TKey PreviousKey => _previousKey;

        /// <summary>State hiện tại (null trước lần ChangeState đầu).</summary>
        public IState CurrentState => _currentState;

        /// <summary>Đã vào state nào chưa.</summary>
        public bool HasCurrentState => _hasCurrentState;

        /// <summary>Đã từng có state trước đó chưa (PreviousKey có nghĩa).</summary>
        public bool HasPreviousState => _hasPreviousState;

        /// <summary>Đăng ký state cho key.</summary>
        /// <exception cref="ArgumentNullException">state null.</exception>
        /// <exception cref="ArgumentException">key đã đăng ký.</exception>
        public void Register(TKey key, IState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (_states.ContainsKey(key))
            {
                throw new ArgumentException($"StateMachine<{typeof(TKey).Name}>: state '{key}' đã được đăng ký.", nameof(key));
            }

            _states.Add(key, state);
        }

        /// <summary>Key đã có state đăng ký chưa.</summary>
        public bool HasState(TKey key) => _states.ContainsKey(key);

        /// <summary>
        /// Chuyển sang state <paramref name="key"/>. Trả false (không Exit/Enter, không raise) nếu đó là state hiện tại.
        /// </summary>
        /// <exception cref="InvalidOperationException">key chưa đăng ký, hoặc gọi lồng trong Enter/Exit.</exception>
        public bool ChangeState(TKey key)
        {
            if (_isTransitioning)
            {
                throw new InvalidOperationException(
                    $"StateMachine<{typeof(TKey).Name}>: không được ChangeState({key}) trong lúc Enter/Exit.");
            }

            if (!_states.TryGetValue(key, out IState next))
            {
                throw new InvalidOperationException($"StateMachine<{typeof(TKey).Name}>: state '{key}' chưa được đăng ký.");
            }

            if (_hasCurrentState && _comparer.Equals(_currentKey, key))
            {
                return false;
            }

            TKey previousKey = _currentKey;
            _isTransitioning = true;
            try
            {
                if (_hasCurrentState)
                {
                    _currentState.Exit();
                    _previousKey = previousKey;
                    _hasPreviousState = true;
                }

                _currentKey = key;
                _currentState = next;
                _hasCurrentState = true;
                next.Enter();
            }
            finally
            {
                _isTransitioning = false;
            }

            StateChanged?.Invoke(previousKey, key);
            return true;
        }

        /// <summary>Tick state hiện tại (không làm gì nếu chưa có state).</summary>
        public void Tick(float deltaTime)
        {
            _currentState?.Tick(deltaTime);
        }
    }
}
