using UnityEngine;

namespace UnderWorld.Gameplay.World
{
    /// <summary>
    /// Prototype animation: moves and turns this object between its initial pose and another one.
    /// Commanded by an observer.
    /// </summary>
    public sealed class TwoPoseMotion : MonoBehaviour
    {
        [SerializeField, Tooltip("Local offset of the active pose, metres.")] private Vector3 _activeOffset;
        [SerializeField, Tooltip("Local turn of the active pose, degrees.")] private Vector3 _activeTurn;
        [SerializeField, Min(0.01f), Tooltip("Seconds.")] private float _duration = 0.4f;

        private Vector3 _startPosition;
        private Quaternion _startRotation;
        private float _progress;
        private float _target;

        private void Awake()
        {
            _startPosition = transform.localPosition;
            _startRotation = transform.localRotation;
            enabled = false;
        }

        public void Activate() => MoveTo(1f);

        public void Deactivate() => MoveTo(0f);

        private void MoveTo(float target)
        {
            _target = target;
            enabled = true;
        }

        private void Update()
        {
            _progress = Mathf.MoveTowards(_progress, _target, Time.deltaTime / _duration);
            transform.localPosition = _startPosition + _activeOffset * _progress;
            transform.localRotation = _startRotation * Quaternion.Slerp(
                Quaternion.identity, Quaternion.Euler(_activeTurn), _progress);

            if (Mathf.Approximately(_progress, _target)) enabled = false;
        }
    }
}
