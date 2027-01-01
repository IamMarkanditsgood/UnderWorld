using System;
using UnityEngine;

namespace UnderWorld.Gameplay.Interaction
{
    /// <summary>Anything in the world a character can use: a door, a lever, a chest, an NPC to talk to.</summary>
    public interface IInteractable
    {
        /// <summary>Everything that happens to the object, whoever caused it. Animations, sounds and other objects listen here.</summary>
        event Action<InteractionEvent> Happened;

        /// <summary>What the player is offered to do right now, e.g. "Open".</summary>
        string Prompt { get; }

        /// <summary>World point where the prompt is shown.</summary>
        Vector3 PromptPoint { get; }

        /// <summary>The point of the object that is nearest to the given one.</summary>
        Vector3 GetClosestPoint(Vector3 from);

        bool CanInteract(GameObject user);

        /// <summary>The command to interact. What it means is up to the object.</summary>
        void Interact(GameObject user);
    }
}
