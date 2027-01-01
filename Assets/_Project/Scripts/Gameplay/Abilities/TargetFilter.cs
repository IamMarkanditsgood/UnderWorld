using System;

namespace UnderWorld.Gameplay.Abilities
{
    [Flags]
    public enum TargetFilter
    {
        Nobody = 0,
        Self = 1 << 0,
        Allies = 1 << 1,

        /// <summary>Everyone from another team, including neutral targets such as crates.</summary>
        Enemies = 1 << 2
    }
}
