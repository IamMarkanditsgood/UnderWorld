using UnityEngine;

namespace UnderWorld.Gameplay.Characters
{
    /// <summary>
    /// How movement feels. The speed itself is a stat, so buffs and debuffs can change it.
    /// </summary>
    [CreateAssetMenu(menuName = "UnderWorld/Movement Config")]
    public sealed class MovementConfig : ScriptableObject
    {
        [SerializeField, Min(0f), Tooltip("Metres per second, per second.")]
        private float _acceleration = 60f;

        [SerializeField, Min(0f), Tooltip("Degrees per second.")]
        private float _turnSpeed = 900f;

        [SerializeField, Min(0f), Tooltip("Metres per second, per second.")]
        private float _gravity = 25f;

        [SerializeField, Min(0f), Tooltip("How fast a push fades: metres per second, per second.")]
        private float _impulseDamping = 30f;

        public float Acceleration => _acceleration;
        public float TurnSpeed => _turnSpeed;
        public float Gravity => _gravity;
        public float ImpulseDamping => _impulseDamping;
    }
}
