using System;

namespace UnderWorld.Gameplay.Abilities
{
    /// <summary>How an ability reaches its targets. Shared by all characters, so it must not keep state.</summary>
    [Serializable]
    public abstract class AbilityDelivery
    {
        /// <summary>Finds targets, now or later, and calls <see cref="AbilityContext.ApplyEffects"/> for each.</summary>
        public abstract void Execute(AbilityContext context);
    }
}
