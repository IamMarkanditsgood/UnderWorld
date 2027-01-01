using UnderWorld.Core.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Combat
{
    /// <summary>Prototype health bar made of a stretched cube. Always turned to the camera.</summary>
    public sealed class HealthBar : MonoBehaviour
    {
        [SerializeField] private CombatantBody _body;
        [SerializeField, Tooltip("Shrinks to the left as health drops.")] private Transform _fill;

        private Health _health;
        private Transform _camera;
        private Vector3 _fullScale;

        private void Start()
        {
            _fullScale = _fill.localScale;
            _camera = Camera.main.transform;
            _health = _body.Combatant.Health;
            _health.Changed += Show;
            Show(_health.Current);
        }

        private void OnDestroy()
        {
            if (_health != null) _health.Changed -= Show;
        }

        private void LateUpdate() => transform.rotation = _camera.rotation;

        private void Show(float current)
        {
            float share = current / _health.Max;
            _fill.localScale = new Vector3(_fullScale.x * share, _fullScale.y, _fullScale.z);
            _fill.localPosition = new Vector3(_fullScale.x * (share - 1f) * 0.5f, 0f, 0f);
            gameObject.SetActive(current > 0f);
        }
    }
}
