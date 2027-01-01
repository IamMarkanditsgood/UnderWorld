using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderWorld.Gameplay.Weapons
{
    /// <summary>
    /// Picks weapons up and drops them by buttons. The player's brain calls it every frame.
    /// The action map itself is switched on and off by the player's input reader.
    /// </summary>
    public sealed class PlayerWeaponInput : MonoBehaviour
    {
        private const string PickUpAction = "Player/PickUp";
        private const string DropAction = "Player/DropWeapon";

        [SerializeField] private InputActionAsset _actions;

        private InputAction _pickUp;
        private InputAction _drop;

        private void Awake()
        {
            if (_actions == null) throw new InvalidOperationException($"{name}: input actions are not set.");
            _pickUp = _actions.FindAction(PickUpAction, throwIfNotFound: true);
            _drop = _actions.FindAction(DropAction, throwIfNotFound: true);
        }

        public void Think(CharacterEquipment equipment)
        {
            if (_pickUp.WasPressedThisFrame()) equipment.TryPickUp();
            else if (_drop.WasPressedThisFrame()) equipment.Drop();
        }
    }
}
