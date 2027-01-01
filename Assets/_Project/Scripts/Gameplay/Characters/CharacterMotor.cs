using UnderWorld.Gameplay.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Characters
{
    /// <summary>
    /// The only class that changes a character's position: walking, falling, pushes and teleports.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class CharacterMotor : MonoBehaviour, ICharacterMover
    {
        // Keeps the controller pressed to the floor, otherwise IsGrounded flickers on slopes.
        private const float GroundStickSpeed = 2f;
        private const float MinTeleportDistance = 0.1f;
        private const float TeleportSearchStep = 0.25f;

        [SerializeField] private MovementConfig _config;
        [SerializeField, Tooltip("Stops a teleport: walls, columns, props.")]
        private LayerMask _obstacleMask;
        [SerializeField, Tooltip("A teleport passes through these but cannot end inside them.")]
        private LayerMask _characterMask;

        private readonly Collider[] _overlaps = new Collider[8];
        private CharacterController _controller;
        private Vector3 _desiredDirection;
        private Vector3 _facing;
        private Vector3 _walkVelocity;
        private Vector3 _impulse;
        private float _verticalSpeed;

        public Vector3 Velocity => _walkVelocity + _impulse + Vector3.up * _verticalSpeed;
        public Vector3 MoveDirection => _desiredDirection.normalized;
        public bool IsGrounded => _controller.isGrounded;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _facing = Flatten(transform.forward).normalized;
            if (_config == null) Debug.LogError($"{name}: {nameof(MovementConfig)} is not assigned.", this);
        }

        /// <summary>Sets the walking direction. Length 1 means full speed.</summary>
        public void Move(Vector3 direction) =>
            _desiredDirection = Vector3.ClampMagnitude(Flatten(direction), 1f);

        public void Stop()
        {
            _desiredDirection = Vector3.zero;
            _walkVelocity = Vector3.zero;
        }

        public void Face(Vector3 direction)
        {
            Vector3 flat = Flatten(direction);
            if (flat.sqrMagnitude > Mathf.Epsilon) _facing = flat.normalized;
        }

        public void AddImpulse(Vector3 velocity)
        {
            _impulse += Flatten(velocity);
            _verticalSpeed += velocity.y;
        }

        public void Tick(float deltaTime, float moveSpeed)
        {
            _walkVelocity = Vector3.MoveTowards(
                _walkVelocity, _desiredDirection * moveSpeed, _config.Acceleration * deltaTime);
            _impulse = Vector3.MoveTowards(_impulse, Vector3.zero, _config.ImpulseDamping * deltaTime);

            if (_controller.isGrounded && _verticalSpeed <= 0f) _verticalSpeed = -GroundStickSpeed;
            else _verticalSpeed -= _config.Gravity * deltaTime;

            _controller.Move(Velocity * deltaTime);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, Quaternion.LookRotation(_facing), _config.TurnSpeed * deltaTime);
        }

        /// <summary>
        /// Moves instantly along the ground, up to the offset or the last free spot before an obstacle.
        /// Returns false and stays in place when there is nowhere to go.
        /// </summary>
        public bool TryTeleport(Vector3 offset)
        {
            Vector3 flat = Flatten(offset);
            float distance = flat.magnitude;
            if (distance < MinTeleportDistance) return false;

            Vector3 direction = flat / distance;
            GetCapsule(transform.position, out Vector3 bottom, out Vector3 top);
            if (Physics.CapsuleCast(bottom, top, _controller.radius, direction, out RaycastHit hit,
                    distance, _obstacleMask, QueryTriggerInteraction.Ignore))
            {
                distance = hit.distance - _controller.skinWidth;
            }

            for (; distance >= MinTeleportDistance; distance -= TeleportSearchStep)
            {
                Vector3 target = transform.position + direction * distance;
                if (!IsFree(target)) continue;

                SetPosition(target);
                return true;
            }

            return false;
        }

        private bool IsFree(Vector3 position)
        {
            GetCapsule(position, out Vector3 bottom, out Vector3 top);
            int count = Physics.OverlapCapsuleNonAlloc(bottom, top, _controller.radius, _overlaps,
                _obstacleMask | _characterMask, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                if (_overlaps[i].transform != transform && !_overlaps[i].transform.IsChildOf(transform)) return false;
            }

            return true;
        }

        // The capsule is lifted by the step height, so the floor itself does not count as an obstacle.
        private void GetCapsule(Vector3 position, out Vector3 bottom, out Vector3 top)
        {
            float radius = _controller.radius;
            Vector3 feet = position + _controller.center + Vector3.down * (_controller.height * 0.5f);
            bottom = feet + Vector3.up * (_controller.stepOffset + radius);
            top = feet + Vector3.up * Mathf.Max(_controller.height - radius, _controller.stepOffset + radius);
        }

        private void SetPosition(Vector3 position)
        {
            // An enabled CharacterController overrides direct changes of the transform.
            _controller.enabled = false;
            transform.position = position;
            _controller.enabled = true;
        }

        private static Vector3 Flatten(Vector3 vector) => new Vector3(vector.x, 0f, vector.z);
    }
}
