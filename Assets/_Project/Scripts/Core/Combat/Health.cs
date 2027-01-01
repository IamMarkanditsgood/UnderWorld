using System;

namespace UnderWorld.Core.Combat
{
    public sealed class Health
    {
        public event Action<float> Changed;

        public float Max { get; }
        public float Current { get; private set; }
        public bool IsDead => Current <= 0f;

        public Health(float max)
        {
            if (!(max > 0f)) throw new ArgumentOutOfRangeException(nameof(max));
            Max = max;
            Current = max;
        }

        public void TakeDamage(float amount)
        {
            if (!(amount >= 0f)) throw new ArgumentOutOfRangeException(nameof(amount));
            if (IsDead || amount == 0f) return;

            Current = Math.Max(0f, Current - amount);
            Changed?.Invoke(Current);
        }

        public void Heal(float amount)
        {
            if (!(amount >= 0f)) throw new ArgumentOutOfRangeException(nameof(amount));
            if (IsDead || amount == 0f || Current >= Max) return;

            Current = Math.Min(Max, Current + amount);
            Changed?.Invoke(Current);
        }
    }
}
