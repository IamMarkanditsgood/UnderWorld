using UnityEngine;

namespace UnderWorld.Gameplay.Characters
{
    /// <summary>
    /// Named points on the model where projectiles, weapons and effects attach.
    /// </summary>
    public sealed class CharacterSockets : MonoBehaviour
    {
        [SerializeField, Tooltip("Arrows and spells start here.")] private Transform _projectileOrigin;
        [SerializeField, Tooltip("The weapon is held here.")] private Transform _weapon;
        [SerializeField, Tooltip("Shields and auras are centred here.")] private Transform _center;

        public Transform ProjectileOrigin => _projectileOrigin;
        public Transform Weapon => _weapon;
        public Transform Center => _center;
    }
}
