using System;
using System.Collections.Generic;

namespace UnderWorld.Core.Combat
{
    /// <summary>Immutable rules of a buff or debuff. Statuses with the same id share one instance per target.</summary>
    public sealed class StatusSpec
    {
        public string Id { get; }

        /// <summary>Seconds. Zero means the status lasts until it is removed.</summary>
        public float Duration { get; }
        public StatusTags Tags { get; }
        public int MaxStacks { get; }
        public float TickInterval { get; }
        public float DamagePerTick { get; }
        public float HealPerTick { get; }

        /// <summary>Damage absorbed before health is touched.</summary>
        public float Shield { get; }
        public IReadOnlyList<StatModifier> Modifiers { get; }

        public bool IsPermanent => Duration <= 0f;

        public StatusSpec(
            string id,
            float duration = 0f,
            StatusTags tags = StatusTags.None,
            int maxStacks = 1,
            float tickInterval = 0f,
            float damagePerTick = 0f,
            float healPerTick = 0f,
            float shield = 0f,
            IReadOnlyList<StatModifier> modifiers = null)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("Status needs an id.", nameof(id));
            if (maxStacks < 1) throw new ArgumentOutOfRangeException(nameof(maxStacks));

            Id = id;
            Duration = duration;
            Tags = tags;
            MaxStacks = maxStacks;
            TickInterval = tickInterval;
            DamagePerTick = damagePerTick;
            HealPerTick = healPerTick;
            Shield = shield;
            Modifiers = modifiers ?? Array.Empty<StatModifier>();
        }
    }
}
