using System;
using UnderWorld.Gameplay.Abilities;
using UnityEngine;

namespace UnderWorld.Gameplay.Weapons
{
    /// <summary>
    /// The weapon a character holds. The weapon gives its abilities while it is held, so without it
    /// there is nothing to attack with. Works the same for the player and NPCs.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CharacterEquipment : MonoBehaviour
    {
        private const int MaxPickups = 16;
        private static readonly Collider[] Buffer = new Collider[MaxPickups];

        [SerializeField, Min(0.1f), Tooltip("Metres.")] private float _pickUpRadius = 2f;
        [SerializeField] private LayerMask _pickupLayers = ~0;

        private CharacterAbilities _abilities;
        private Transform _hand;
        private GameObject _heldModel;

        /// <summary>The new weapon, or null after a drop.</summary>
        public event Action<WeaponDefinition> WeaponChanged;

        /// <summary>Null when the hands are empty.</summary>
        public WeaponDefinition Weapon { get; private set; }

        public void Initialize(CharacterAbilities abilities, Transform hand)
        {
            if (_abilities != null) throw new InvalidOperationException($"{name}: equipment is already initialized.");
            if (abilities == null) throw new ArgumentNullException(nameof(abilities));
            if (hand == null) throw new ArgumentNullException(nameof(hand));

            _abilities = abilities;
            _hand = hand;
        }

        /// <summary>Takes the nearest weapon on the ground. The one in the hand is dropped in its place.</summary>
        public bool TryPickUp()
        {
            WeaponPickup pickup = FindNearestPickup();
            if (pickup == null || !pickup.TryTake(out WeaponDefinition weapon)) return false;

            Drop();
            Equip(weapon);
            return true;
        }

        /// <summary>Replaces the held weapon without leaving it on the ground.</summary>
        public void Equip(WeaponDefinition weapon)
        {
            if (weapon == null) throw new ArgumentNullException(nameof(weapon));
            // A broken weapon must fail here, before only a part of its abilities is given.
            weapon.Validate();

            Unequip();
            Weapon = weapon;
            _abilities.Grant(weapon.Attack);
            foreach (AbilityDefinition ability in weapon.Abilities) _abilities.Grant(ability);
            foreach (ComboDefinition combo in weapon.Combos) _abilities.Grant(combo);
            if (weapon.HeldPrefab != null) _heldModel = Instantiate(weapon.HeldPrefab, _hand);
            WeaponChanged?.Invoke(weapon);
        }

        /// <summary>Puts the weapon on the ground, where anyone can pick it up again.</summary>
        public bool Drop()
        {
            if (Weapon == null) return false;

            WeaponPickup prefab = Weapon.PickupPrefab;
            Unequip();
            if (prefab != null) Instantiate(prefab, transform.position, transform.rotation);
            WeaponChanged?.Invoke(null);
            return true;
        }

        private void Unequip()
        {
            if (Weapon == null) return;

            foreach (ComboDefinition combo in Weapon.Combos) _abilities.Revoke(combo);
            foreach (AbilityDefinition ability in Weapon.Abilities) _abilities.Revoke(ability);
            _abilities.Revoke(Weapon.Attack);
            if (_heldModel != null) Destroy(_heldModel);
            _heldModel = null;
            Weapon = null;
        }

        private WeaponPickup FindNearestPickup()
        {
            int count = Physics.OverlapSphereNonAlloc(
                transform.position, _pickUpRadius, Buffer, _pickupLayers, QueryTriggerInteraction.Collide);

            WeaponPickup nearest = null;
            float nearestDistance = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                if (!Buffer[i].TryGetComponent(out WeaponPickup pickup)) continue;

                float distance = (pickup.transform.position - transform.position).sqrMagnitude;
                if (distance >= nearestDistance) continue;
                nearestDistance = distance;
                nearest = pickup;
            }

            return nearest;
        }
    }
}
