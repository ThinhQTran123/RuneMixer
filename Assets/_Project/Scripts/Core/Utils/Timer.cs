using System;

namespace Game.Core.Utils
{
    /// <summary>
    /// Bộ đếm thời gian thuần C#, nhận deltaTime qua <see cref="Tick"/> (không đọc Time.deltaTime).
    /// Mới tạo ở trạng thái dừng — gọi <see cref="Start"/>. Loop: giữ phần thời gian dư sang chu kỳ sau.
    /// </summary>
    public sealed class Timer
    {
        private float _duration;
        private float _elapsed;
        private bool _isRunning;

        /// <exception cref="ArgumentOutOfRangeException">duration &lt; 0.</exception>
        public Timer(float duration, bool loop = false)
        {
            Duration = duration;
            IsLooping = loop;
        }

        /// <summary>Thời lượng một chu kỳ (giây, ≥ 0).</summary>
        /// <exception cref="ArgumentOutOfRangeException">Gán giá trị &lt; 0.</exception>
        public float Duration
        {
            get => _duration;
            set
            {
                if (value < 0f || float.IsNaN(value))
                {
                    throw new ArgumentOutOfRangeException(nameof(value), value, "Timer.Duration phải >= 0.");
                }

                _duration = value;
            }
        }

        /// <summary>Tự bắt đầu chu kỳ mới khi hoàn thành.</summary>
        public bool IsLooping { get; set; }

        /// <summary>Đang chạy (Tick có tác dụng).</summary>
        public bool IsRunning => _isRunning;

        /// <summary>Thời gian đã trôi trong chu kỳ hiện tại.</summary>
        public float Elapsed => _elapsed;

        /// <summary>Thời gian còn lại của chu kỳ hiện tại (≥ 0).</summary>
        public float Remaining => _duration - _elapsed > 0f ? _duration - _elapsed : 0f;

        /// <summary>Tiến độ [0, 1]. Duration = 0 → 1.</summary>
        public float Progress01
        {
            get
            {
                if (_duration <= 0f)
                {
                    return 1f;
                }

                float progress = _elapsed / _duration;
                return progress < 0f ? 0f : progress > 1f ? 1f : progress;
            }
        }

        /// <summary>Bắt đầu/tiếp tục. Nếu timer không loop đã hoàn thành thì chạy lại từ 0.</summary>
        public void Start()
        {
            if (!IsLooping && _elapsed >= _duration)
            {
                _elapsed = 0f;
            }

            _isRunning = true;
        }

        /// <summary>Tạm dừng (giữ Elapsed).</summary>
        public void Stop()
        {
            _isRunning = false;
        }

        /// <summary>Đưa Elapsed về 0, không đổi trạng thái chạy/dừng.</summary>
        public void Reset()
        {
            _elapsed = 0f;
        }

        /// <summary>Reset rồi Start.</summary>
        public void Restart()
        {
            _elapsed = 0f;
            _isRunning = true;
        }

        /// <summary>
        /// Cộng thời gian. Trả true ở lần Tick hoàn thành chu kỳ (một lần/Tick kể cả khi dt vượt nhiều chu kỳ).
        /// Không loop: dừng lại, Elapsed = Duration. Loop: Elapsed = phần dư.
        /// </summary>
        public bool Tick(float deltaTime)
        {
            if (!_isRunning || !(deltaTime > 0f))
            {
                return false;
            }

            _elapsed += deltaTime;
            if (_elapsed < _duration)
            {
                return false;
            }

            if (IsLooping)
            {
                _elapsed = _duration > 0f ? _elapsed % _duration : 0f;
            }
            else
            {
                _elapsed = _duration;
                _isRunning = false;
            }

            return true;
        }
    }
}
