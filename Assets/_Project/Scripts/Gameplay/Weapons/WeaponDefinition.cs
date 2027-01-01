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
        [SerializeField] private AbilityDefinition[] _abilities = Array.Empty<AbilityDefinition>();
        [SerializeField] private ComboDefinition[] _combos = Array.Empty<ComboDefinition>();

        public string DisplayName => _displayName;
        public GameObject HeldPrefab => _heldPrefab;
        public WeaponPickup PickupPrefab => _pickupPrefab;
        public IReadOnlyList<AbilityDefinition> Abilities => _abilities;
        public IReadOnlyList<ComboDefinition> Combos => _combos;
    }
}
