using UnderWorld.Gameplay.Interaction;
using UnityEngine;

namespace UnderWorld.Gameplay.World
{
    /// <summary>
    /// A door or a gate. Opens by hand, or only by commands from outside, such as a lever.
    /// It only keeps the state: how the leaf moves and sounds is up to those who observe it.
    /// </summary>
    public sealed class Door : Interactable
    {
        [SerializeField, Tooltip("Off: only other objects can open it.")] private bool _opensByHand = true;
        [SerializeField] private string _openPrompt = "Open";
        [SerializeField] private string _closePrompt = "Close";

        public bool IsOpen { get; private set; }

        public override string Prompt => IsOpen ? _closePrompt : _openPrompt;

        public override bool CanInteract(GameObject user) => _opensByHand && base.CanInteract(user);

        public void Open() => SetOpen(true, null);

        public void Close() => SetOpen(false, null);

        protected override void OnInteract(GameObject user) => SetOpen(!IsOpen, user);

        private void SetOpen(bool isOpen, GameObject user)
        {
            if (IsOpen == isOpen) return;

            IsOpen = isOpen;
            Raise(isOpen ? InteractionEventKind.Activated : InteractionEventKind.Deactivated, user);
        }
    }
}
