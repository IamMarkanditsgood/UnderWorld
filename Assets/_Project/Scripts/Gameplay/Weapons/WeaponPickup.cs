using System;
using UnityEngine;

namespace UnderWorld.Gameplay.Weapons
{
    /// <summary>A weapon on the ground. Needs a trigger collider, so that it does not block anyone.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class WeaponPickup : MonoBehaviour
    {
        [SerializeField] private WeaponDefinition _weapon;

        private bool _isTaken;

        public WeaponDefinition Weapon => _weapon;

        private void Awake()
        {
            if (_weapon == null) throw new InvalidOperationException($"{name}: weapon is not set.");
        }

        /// <returns>False when someone has already taken it this frame.</returns>
        public bool TryTake(out WeaponDefinition weapon)
        {
            weapon = _isTaken ? null : _weapon;
            if (_isTaken) return false;

            // Destroy works only at the end of the frame.
            _isTaken = true;
            Destroy(gameObject);
            return true;
        }
    }
}
