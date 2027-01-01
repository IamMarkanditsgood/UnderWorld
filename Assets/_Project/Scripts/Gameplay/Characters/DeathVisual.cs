using UnityEngine;

namespace UnderWorld.Gameplay.Characters
{
    /// <summary>Prototype death: the model falls on its back.</summary>
    [RequireComponent(typeof(Character))]
    public sealed class DeathVisual : MonoBehaviour
    {
        private static readonly Quaternion Lying = Quaternion.Euler(-90f, 0f, 0f);

        [SerializeField] private Transform _model;
        [SerializeField, Min(1f), Tooltip("Degrees per second.")] private float _fallSpeed = 360f;

        private Character _character;
        private bool _isFalling;

        private void Awake()
        {
            _character = GetComponent<Character>();
            _character.Died += OnDied;
        }

        private void OnDestroy() => _character.Died -= OnDied;

        private void Update()
        {
            if (!_isFalling) return;
            _model.localRotation = Quaternion.RotateTowards(_model.localRotation, Lying, _fallSpeed * Time.deltaTime);
        }

        private void OnDied(Character character) => _isFalling = true;
    }
}
