using System;

namespace UnderWorld.Core.Combat
{
    [Flags]
    public enum StatusTags
    {
        None = 0,

        /// <summary>Cannot act: cancels the current ability and forbids new ones.</summary>
        Stunned = 1 << 0,
        Burning = 1 << 1,
        Blocking = 1 << 2
    }
}
