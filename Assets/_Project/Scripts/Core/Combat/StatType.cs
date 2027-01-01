namespace UnderWorld.Core.Combat
{
    // Serialized as numbers in assets: append new values, never reorder.
    public enum StatType
    {
        MoveSpeed = 0,

        /// <summary>Multiplier for dealt damage, 1 by default.</summary>
        Power = 1,

        /// <summary>Flat reduction of every armored hit.</summary>
        Armor = 2,

        /// <summary>Multiplier for received damage, 1 by default. Blocking lowers it.</summary>
        DamageTaken = 3
    }
}
