using System;

namespace UnderWorld.Core.Abilities
{
    /// <summary>One ability learned by one character: its current phase and cooldown.</summary>
    public sealed class Ability
    {
        public AbilitySpec Spec { get; }
        public AbilityPhase Phase { get; internal set; }
        public float CooldownLeft { get; private set; }

        internal float PhaseTimeLeft { get; set; }
        internal bool IsReleased { get; set; }

        public Ability(AbilitySpec spec)
        {
            Spec = spec ?? throw new ArgumentNullException(nameof(spec));
        }

        internal void StartCooldown() => CooldownLeft = Spec.Cooldown;

        internal void TickCooldown(float deltaTime) => CooldownLeft = Math.Max(0f, CooldownLeft - deltaTime);
    }
}
