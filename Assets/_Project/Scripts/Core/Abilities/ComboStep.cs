using System;

namespace UnderWorld.Core.Abilities
{
    /// <summary>After <see cref="After"/>, a request for <see cref="Request"/> performs <see cref="Next"/> instead.</summary>
    public sealed class ComboStep
    {
        public Ability After { get; }
        public Ability Request { get; }
        public Ability Next { get; }

        /// <summary>Seconds to make the request, counted from the recovery of <see cref="After"/>.</summary>
        public float Window { get; }

        public ComboStep(Ability after, Ability request, Ability next, float window)
        {
            After = after ?? throw new ArgumentNullException(nameof(after));
            Request = request ?? throw new ArgumentNullException(nameof(request));
            Next = next ?? throw new ArgumentNullException(nameof(next));
            if (window <= 0f) throw new ArgumentOutOfRangeException(nameof(window));
            Window = window;
        }
    }
}
