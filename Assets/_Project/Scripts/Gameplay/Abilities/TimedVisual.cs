using UnityEngine;

namespace UnderWorld.Gameplay.Abilities
{
    /// <summary>Simple prototype effect: turns and scales over its lifetime, then destroys itself.</summary>
    public sealed class TimedVisual : MonoBehaviour
    {
        [SerializeField, Min(0f), Tooltip("Seconds. Zero lives until Stop is called.")] private float _lifetime = 0.2f;
        [SerializeField, Tooltip("Follow the character that created it.")] private bool _isAttached;
        [SerializeField] private float _startYaw;
        [SerializeField] private float _endYaw;
        [SerializeField] private float _startScale = 1f;
        [SerializeField] private float _endScale = 1f;

        private Quaternion _baseRotation;
        private float _age;

        public bool IsAttached => _isAttached;
        public bool LivesUntilStopped => _lifetime <= 0f;

        public void Stop() => Destroy(gameObject);

        private void Start()
        {
            _baseRotation = transform.localRotation;
            Show(0f);
        }

        private void Update()
        {
            if (LivesUntilStopped) return;

            _age += Time.deltaTime;
            if (_age >= _lifetime) Destroy(gameObject);
            else Show(_age / _lifetime);
        }

        private void Show(float progress)
        {
            transform.localRotation = _baseRotation * Quaternion.Euler(0f, Mathf.Lerp(_startYaw, _endYaw, progress), 0f);
            transform.localScale = Vector3.one * Mathf.Lerp(_startScale, _endScale, progress);
        }
    }
}
