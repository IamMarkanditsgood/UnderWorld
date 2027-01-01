namespace UnderWorld.Gameplay.Interaction
{
    /// <summary>
    /// Deliberately general, so that new objects do not add new kinds. A door is activated when it opens,
    /// a dialogue when it starts.
    /// </summary>
    public enum InteractionEventKind
    {
        /// <summary>A character has just interacted with the object.</summary>
        Used = 0,
        Activated = 1,
        Deactivated = 2
    }
}
