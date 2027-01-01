using System;

namespace UnderWorld.Core.Combat
{
    /// <summary>A status that is currently active on one combatant.</summary>
    public sealed class Status
    {
        private float _tickTimer;

        public StatusSpec Spec { get; }
        public Combatant Source { get; private set; }
        public int Stacks { get; private set; }
        public float TimeLeft { get; private set; }
        public float ShieldLeft { get; private set; }

        public bool IsExpired => !Spec.IsPermanent && TimeLeft <= 0f;
        public bool IsShieldBroken => Spec.Shield > 0f && ShieldLeft <= 0f;

        internal Status(StatusSpec spec, Combatant source)
        {
            Spec = spec;
            Apply(source);
        }

        /// <returns>True when a new stack was added, false when the status was only refreshed.</returns>
        internal bool Apply(Combatant source)
        {
            Source = source;
            TimeLeft = Spec.Duration;
            ShieldLeft = Spec.Shield;

            if (Stacks >= Spec.MaxStacks) return false;
            Stacks++;
            return true;
        }

        /// <returns>How many periodic ticks happened during this time.</returns>
        internal int Advance(float deltaTime)
        {
            float activeTime = Spec.IsPermanent ? deltaTime : Math.Min(deltaTime, TimeLeft);
            if (!Spec.IsPermanent) TimeLeft -= deltaTime;
            if (Spec.TickInterval <= 0f) return 0;

            _tickTimer += activeTime;
            int ticks = 0;
            while (_tickTimer >= Spec.TickInterval)
            {
                _tickTimer -= Spec.TickInterval;
                ticks++;
            }

            return ticks;
        }

        /// <returns>Damage that got through the shield.</returns>
        internal float Absorb(float damage)
        {
            float absorbed = Math.Min(ShieldLeft, damage);
            ShieldLeft -= absorbed;
            return damage - absorbed;
        }
    }
}
