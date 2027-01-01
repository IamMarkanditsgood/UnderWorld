namespace UnderWorld.Core.Abilities
{
    // Serialized as numbers in assets: append new values, never reorder.
    public enum ActivationMode
    {
        Press = 0,

        /// <summary>The active phase lasts until the ability is released.</summary>
        Hold = 1
    }
}
