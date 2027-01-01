using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderWorld.Gameplay.Characters.Player
{
    /// <summary>
    /// Reads the "Player" action map. Knows nothing about what the values are used for.
    /// </summary>
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private const string MapName = "Player";
        private const string MoveAction = "Move";
        private const string AimAction = "Aim";

        [SerializeField] private InputActionAsset _actions;

        private InputActionMap _map;
        private InputAction _move;
        private InputAction _aim;

        public Vector2 Move => _move.ReadValue<Vector2>();

        /// <summary>Pointer position in screen pixels.</summary>
        public Vector2 AimScreenPosition => _aim.ReadValue<Vector2>();

        private void Awake()
        {
            _map = _actions.FindActionMap(MapName, throwIfNotFound: true);
            _move = _map.FindAction(MoveAction, throwIfNotFound: true);
            _aim = _map.FindAction(AimAction, throwIfNotFound: true);
        }

        private void OnEnable() => _map.Enable();

        private void OnDisable() => _map.Disable();
    }
}
