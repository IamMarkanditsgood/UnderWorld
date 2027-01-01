using System;
using UnderWorld.Gameplay.Combat;

namespace UnderWorld.Gameplay.Abilities
{
    /// <summary>What an ability does to a target. Shared by all characters, so it must not keep state.</summary>
    [Serializable]
    public abstract class AbilityEffect
    {
        public abstract void Apply(AbilityContext context, CombatantBody target);

        /// <summary>Called when the active phase ends, for effects that live only while it lasts.</summary>
        public virtual void Deactivate(AbilityContext context)
        {
        }
    }
}
