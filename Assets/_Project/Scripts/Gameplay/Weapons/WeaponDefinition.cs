using System;
using System.Collections.Generic;
using UnderWorld.Gameplay.Abilities;
using UnityEngine;

namespace UnderWorld.Gameplay.Weapons
{
    /// <summary>A weapon as data: how it looks and which abilities it gives while it is held.</summary>
    [CreateAssetMenu(menuName = "UnderWorld/Weapon", fileName = "Weapon")]
    public sealed class WeaponDefinition : ScriptableObject
    {
        [SerializeField] private string _displayName;
        [SerializeField, Tooltip("Shown in the hand of its owner.")] private GameObject _heldPrefab;
        [SerializeField, Tooltip("Lies on the ground after the weapon is dropped.")] private WeaponPickup _pickupPrefab;
        [SerializeField, Tooltip("Used by the attack button. A combo continues from it.")]
        private AbilityDefinition _attack;
        [SerializeField, Tooltip("More abilities to give, if any. Each needs its own button.")]
        private AbilityDefinition[] _abilities = Array.Empty<AbilityDefinition>();
        [SerializeField] private ComboDefinition[] _combos = Array.Empty<ComboDefinition>();

        public string DisplayName => _displayName;
        public GameObject HeldPrefab => _heldPrefab;
        public WeaponPickup PickupPrefab => _pickupPrefab;
        public AbilityDefinition Attack => _attack;
        /// <summary>Given together with <see cref="Attack"/>.</summary>
        public IReadOnlyList<AbilityDefinition> Abilities => _abilities;
        public IReadOnlyList<ComboDefinition> Combos => _combos;

        /// <summary>Checks references that the Inspector cannot enforce.</summary>
        public void Validate()
        {
            if (_attack == null) throw new InvalidOperationException($"{name}: attack is not set.");
            if (Array.IndexOf(_abilities, null) >= 0 || Array.IndexOf(_combos, null) >= 0)
            {
                throw new InvalidOperationException($"{name}: one of the abilities or combos is empty.");
            }

            _attack.Validate();
            foreach (AbilityDefinition ability in _abilities) ability.Validate();
            foreach (ComboDefinition combo in _combos) combo.Validate();
        }
    }
}
