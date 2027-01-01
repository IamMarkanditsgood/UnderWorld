using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderWorld.Gameplay.Interaction
{
    /// <summary>
    /// Interacts with the focused object by a button. The player's brain calls it every frame.
    /// The action map itself is switched on and off by the player's input reader.
    /// </summary>
    [RequireComponent(typeof(InteractionFocus))]
    public sealed class PlayerInteractionInput : MonoBehaviour
    {
        private const string InteractAction = "Player/Interact";

        [SerializeField] private InputActionAsset _actions;

        private InteractionFocus _focus;
        private InputAction _interact;

        private void Awake()
        {
            if (_actions == null) throw new InvalidOperationException($"{name}: input actions are not set.");
            _focus = GetComponent<InteractionFocus>();
            _interact = _actions.FindAction(InteractAction, throwIfNotFound: true);
        }

        /// <returns>True when the button was spent on an interaction.</returns>
        public bool Think(Interactor interactor, Vector3 aimPoint)
        {
            _focus.Refresh(aimPoint);
            return _interact.WasPressedThisFrame() && interactor.TryInteract(_focus.Current);
        }
    }
}
