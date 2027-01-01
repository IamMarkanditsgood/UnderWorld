using UnityEngine;

namespace UnderWorld.Gameplay.Interaction
{
    /// <summary>What happened, to which object and who did it.</summary>
    public readonly struct InteractionEvent
    {
        public InteractionEvent(InteractionEventKind kind, IInteractable source, GameObject user)
        {
            Kind = kind;
            Source = source;
            User = user;
        }

        public InteractionEventKind Kind { get; }
        public IInteractable Source { get; }

        /// <summary>Null when no character is behind it, e.g. a gate opened by a lever.</summary>
        public GameObject User { get; }
    }
}
