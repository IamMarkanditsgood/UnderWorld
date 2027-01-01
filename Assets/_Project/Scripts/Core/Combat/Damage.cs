using System;

namespace UnderWorld.Core.Combat
{
    public readonly struct Damage
    {
        public float Amount { get; }

        /// <summary>Who dealt it. Null for the environment.</summary>
        public Combatant Source { get; }
        public bool IgnoresArmor { get; }

        public Damage(float amount, Combatant source = null, bool ignoresArmor = false)
        {
            if (!(amount >= 0f)) throw new ArgumentOutOfRangeException(nameof(amount));
            Amount = amount;
            Source = source;
            IgnoresArmor = ignoresArmor;
        }
    }
}
