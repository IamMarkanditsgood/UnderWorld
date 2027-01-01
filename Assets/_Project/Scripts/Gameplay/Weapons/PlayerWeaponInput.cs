using System;
using UnderWorld.Gameplay.Abilities;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderWorld.Gameplay.Weapons
{
    /// <summary>
    /// Attacks with whatever weapon is held, picks weapons up and drops them by buttons.
    /// The player's brain calls it every frame.
    /// The action map itself is switched on and off by the player's input reader.
    /// </summary>
    public sealed class PlayerWeaponInput : MonoBehaviour
    {
        private const string AttackAction = "Player/AbilityPrimary";
        private const string PickUpAction = "Player/PickUp";
        private const string DropAction = "Player/DropWeapon";

        [SerializeField] private InputActionAsset _actions;

        private InputAction _attack;
        private InputAction _pickUp;
        private InputAction _drop;

        private void Awake()
        {
            if (_actions == null) throw new InvalidOperationException($"{name}: input actions are not set.");
            _attack = _actions.FindAction(AttackAction, throwIfNotFound: true);
            _pickUp = _actions.FindAction(PickUpAction, throwIfNotFound: true);
            _drop = _actions.FindAction(DropAction, throwIfNotFound: true);
        }

        public void Think(
            CharacterEquipment equipment, CharacterAbilities abilities, Vector3 aimPoint, bool canPickUp)
        {
            if (canPickUp && _pickUp.WasPressedThisFrame()) equipment.TryPickUp();
            else if (_drop.WasPressedThisFrame()) equipment.Drop();

            if (equipment.Weapon == null) return;
            // Keeps attacking while the button is down.
            if (_attack.IsPressed()) abilities.TryActivate(equipment.Weapon.Attack, aimPoint);
            if (_attack.WasReleasedThisFrame()) abilities.Release(equipment.Weapon.Attack);
        }
    }
}
