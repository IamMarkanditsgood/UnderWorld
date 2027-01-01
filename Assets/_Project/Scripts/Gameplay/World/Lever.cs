using UnderWorld.Gameplay.Interaction;
using UnityEngine;

namespace UnderWorld.Gameplay.World
{
    /// <summary>A switch with two positions. What it controls is decided by its observers.</summary>
    public sealed class Lever : Interactable
    {
        [SerializeField] private string _prompt = "Pull";

        public bool IsOn { get; private set; }

        public override string Prompt => _prompt;

        protected override void OnInteract(GameObject user)
        {
            IsOn = !IsOn;
            Raise(IsOn ? InteractionEventKind.Activated : InteractionEventKind.Deactivated, user);
        }
    }
}
