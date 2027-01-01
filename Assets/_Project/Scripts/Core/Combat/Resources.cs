using System;

namespace UnderWorld.Core.Combat
{
    /// <summary>Spendable pools such as mana. A pool that was not configured is empty.</summary>
    public sealed class Resources
    {
        private static readonly int ResourceCount = Enum.GetValues(typeof(ResourceType)).Length;

        private readonly float[] _current = new float[ResourceCount];
        private readonly float[] _max = new float[ResourceCount];
        private readonly float[] _regeneration = new float[ResourceCount];

        public event Action<ResourceType> Changed;

        public void Configure(ResourceType type, float max, float regenerationPerSecond)
        {
            if (!(max >= 0f)) throw new ArgumentOutOfRangeException(nameof(max));
            if (!(regenerationPerSecond >= 0f)) throw new ArgumentOutOfRangeException(nameof(regenerationPerSecond));

            _max[(int)type] = max;
            _current[(int)type] = max;
            _regeneration[(int)type] = regenerationPerSecond;
            Changed?.Invoke(type);
        }

        public float GetCurrent(ResourceType type) => _current[(int)type];

        public float GetMax(ResourceType type) => _max[(int)type];

        public bool CanPay(ResourceCost cost) => _current[(int)cost.Type] >= cost.Amount;

        public bool TryPay(ResourceCost cost)
        {
            if (!CanPay(cost)) return false;
            if (cost.Amount > 0f) Set(cost.Type, _current[(int)cost.Type] - cost.Amount);
            return true;
        }

        public void Restore(ResourceType type, float amount)
        {
            if (!(amount >= 0f)) throw new ArgumentOutOfRangeException(nameof(amount));
            Set(type, _current[(int)type] + amount);
        }

        public void Tick(float deltaTime)
        {
            for (int i = 0; i < ResourceCount; i++)
            {
                if (_regeneration[i] > 0f) Set((ResourceType)i, _current[i] + _regeneration[i] * deltaTime);
            }
        }

        private void Set(ResourceType type, float value)
        {
            float clamped = Math.Max(0f, Math.Min(_max[(int)type], value));
            if (clamped == _current[(int)type]) return;

            _current[(int)type] = clamped;
            Changed?.Invoke(type);
        }
    }
}
