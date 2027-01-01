using System;
using UnderWorld.Core.Combat;

namespace UnderWorld.Core.Abilities
{
    /// <summary>Immutable timing and cost rules of an ability. Times are in seconds.</summary>
    public sealed class AbilitySpec
    {
        public string Name { get; }
        public ActivationMode Mode { get; }
        public ResourceCost Cost { get; }
        public float Cooldown { get; }
        public float Windup { get; }
        public float Active { get; }
        public float Recovery { get; }

        /// <summary>Movement speed multiplier while the ability runs: 1 keeps the speed, 0 roots.</summary>
        public float MoveSpeed { get; }

        /// <summary>Instant abilities have no phases and do not interrupt the current one.</summary>
        public bool IsInstant => Mode == ActivationMode.Press && Windup + Active + Recovery <= 0f;

        public AbilitySpec(
            string name,
            ActivationMode mode = ActivationMode.Press,
            ResourceCost cost = default,
            float cooldown = 0f,
            float windup = 0f,
            float active = 0f,
            float recovery = 0f,
            float moveSpeed = 1f)
        {
            if (cooldown < 0f) throw new ArgumentOutOfRangeException(nameof(cooldown));
            if (windup < 0f) throw new ArgumentOutOfRangeException(nameof(windup));
            if (active < 0f) throw new ArgumentOutOfRangeException(nameof(active));
            if (recovery < 0f) throw new ArgumentOutOfRangeException(nameof(recovery));

            Name = name;
            Mode = mode;
            Cost = cost;
            Cooldown = cooldown;
            Windup = windup;
            Active = active;
            Recovery = recovery;
            MoveSpeed = moveSpeed;
        }
    }
}
