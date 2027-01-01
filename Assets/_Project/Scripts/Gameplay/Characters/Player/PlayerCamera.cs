using UnityEngine;

namespace UnderWorld.Gameplay.Characters.Player
{
    /// <summary>
    /// Action RPG camera: looks down at the target from a fixed angle and never rotates.
    /// The only class that knows how screen input maps to the world.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class PlayerCamera : MonoBehaviour
    {
        [SerializeField, Range(20f, 89f), Tooltip("Degrees. 90 would look straight down.")]
        private float _pitch = 52f;
        [SerializeField, Range(-180f, 180f), Tooltip("Degrees around the vertical axis.")]
        private float _yaw = 45f;
        [SerializeField, Min(1f), Tooltip("Metres from the target.")]
        private float _distance = 17f;
        [SerializeField, Min(0f), Tooltip("Seconds to catch up with the target. 0 is instant.")]
        private float _smoothTime = 0.12f;
        [SerializeField, Tooltip("Point of the target to keep in the centre of the screen.")]
        private Vector3 _targetOffset = new Vector3(0f, 1f, 0f);

        private Camera _camera;
        private Transform _target;
        private Vector3 _focus;
        private Vector3 _focusVelocity;

        private void Awake() => _camera = GetComponent<Camera>();

        public void Follow(Transform target)
        {
            _target = target;
            _focus = target.position + _targetOffset;
            _focusVelocity = Vector3.zero;
            Place();
        }

        /// <summary>Converts stick or WASD input, so that "up" means up on the screen.</summary>
        public Vector3 ToWorldDirection(Vector2 input) =>
            Quaternion.Euler(0f, _yaw, 0f) * new Vector3(input.x, 0f, input.y);

        /// <summary>Finds the point under the cursor on a horizontal plane at the given height.</summary>
        public bool TryGetAimPoint(Vector2 screenPosition, float planeHeight, out Vector3 point)
        {
            Ray ray = _camera.ScreenPointToRay(screenPosition);
            var plane = new Plane(Vector3.up, new Vector3(0f, planeHeight, 0f));
            bool isHit = plane.Raycast(ray, out float distance);
            point = isHit ? ray.GetPoint(distance) : default;
            return isHit;
        }

        private void LateUpdate()
        {
            if (_target == null) return;

            _focus = Vector3.SmoothDamp(_focus, _target.position + _targetOffset, ref _focusVelocity, _smoothTime);
            Place();
        }

        private void Place()
        {
            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            transform.SetPositionAndRotation(_focus - rotation * Vector3.forward * _distance, rotation);
        }
    }
}
