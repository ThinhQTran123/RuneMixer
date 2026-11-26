using System;
using System.Collections.Generic;

namespace Game.Core.Stats
{
    /// <summary>
    /// Chỉ số có base + modifier. <see cref="Value"/> = (Base + ΣFlat) × (1 + Σ%Add) × Π(1 + %Mult), được cache và
    /// chỉ tính lại khi dirty.
    /// <para>
    /// <see cref="ValueChanged"/>: raise <b>đồng bộ ngay trong lời gọi thay đổi</b> (BaseValue, Add/Remove modifier...)
    /// và <b>chỉ khi giá trị cuối thực sự khác</b> giá trị trước đó (so sánh chính xác). Khi không có subscriber,
    /// thay đổi chỉ đánh dấu dirty (lazy, không tính lại).
    /// </para>
    /// </summary>
    public sealed class Stat
    {
        private readonly List<StatModifier> _modifiers = new List<StatModifier>(4);
        private float _baseValue;
        private float _value;
        private bool _isDirty = true;

        /// <summary>Raise khi giá trị cuối đổi (xem mô tả class).</summary>
        public event Action<Stat> ValueChanged;

        public Stat(float baseValue)
        {
            _baseValue = baseValue;
        }

        /// <summary>Giá trị gốc. Đặt lại → dirty.</summary>
        public float BaseValue
        {
            get => _baseValue;
            set
            {
                if (_baseValue.Equals(value))
                {
                    return;
                }

                float previous = BeginChange();
                _baseValue = value;
                EndChange(previous);
            }
        }

        /// <summary>Giá trị cuối sau modifier (cache).</summary>
        public float Value
        {
            get
            {
                if (_isDirty)
                {
                    _value = Calculate();
                    _isDirty = false;
                }

                return _value;
            }
        }

        /// <summary>Danh sách modifier hiện có. Duyệt bằng index (foreach trên interface gây cấp phát).</summary>
        public IReadOnlyList<StatModifier> Modifiers => _modifiers;

        /// <summary>Thêm modifier.</summary>
        public void AddModifier(in StatModifier modifier)
        {
            float previous = BeginChange();
            _modifiers.Add(modifier);
            EndChange(previous);
        }

        /// <summary>Gỡ một modifier bằng (Value, Type, Source). Trả false nếu không tìm thấy.</summary>
        public bool RemoveModifier(in StatModifier modifier)
        {
            for (int i = 0; i < _modifiers.Count; i++)
            {
                if (_modifiers[i].Equals(modifier))
                {
                    float previous = BeginChange();
                    _modifiers.RemoveAt(i);
                    EndChange(previous);
                    return true;
                }
            }

            return false;
        }

        /// <summary>Gỡ mọi modifier có Source là <paramref name="source"/> (so sánh tham chiếu). Trả số đã gỡ.</summary>
        /// <exception cref="ArgumentNullException">source null.</exception>
        public int RemoveAllFromSource(object source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            float previous = float.NaN;
            int removed = 0;
            for (int i = _modifiers.Count - 1; i >= 0; i--)
            {
                if (!ReferenceEquals(_modifiers[i].Source, source))
                {
                    continue;
                }

                if (removed == 0)
                {
                    previous = BeginChange();
                }

                _modifiers.RemoveAt(i);
                removed++;
            }

            if (removed > 0)
            {
                EndChange(previous);
            }

            return removed;
        }

        /// <summary>Gỡ toàn bộ modifier.</summary>
        public void ClearModifiers()
        {
            if (_modifiers.Count == 0)
            {
                return;
            }

            float previous = BeginChange();
            _modifiers.Clear();
            EndChange(previous);
        }

        private float BeginChange()
        {
            // Chỉ tính giá trị cũ khi có người nghe — không có subscriber thì giữ lazy.
            return ValueChanged != null ? Value : 0f;
        }

        private void EndChange(float previous)
        {
            _isDirty = true;
            Action<Stat> handler = ValueChanged;
            if (handler == null)
            {
                return;
            }

            if (Value != previous)
            {
                handler(this);
            }
        }

        private float Calculate()
        {
            float flat = 0f;
            float percentAdd = 0f;
            float percentMult = 1f;
            for (int i = 0; i < _modifiers.Count; i++)
            {
                StatModifier modifier = _modifiers[i];
                switch (modifier.Type)
                {
                    case StatModType.Flat:
                        flat += modifier.Value;
                        break;
                    case StatModType.PercentAdd:
                        percentAdd += modifier.Value;
                        break;
                    case StatModType.PercentMult:
                        percentMult *= 1f + modifier.Value;
                        break;
                }
            }

            return (_baseValue + flat) * (1f + percentAdd) * percentMult;
        }
    }
}
