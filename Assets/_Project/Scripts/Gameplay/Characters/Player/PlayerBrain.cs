using System;
using UnityEngine;

namespace UnderWorld.Gameplay.Characters.Player
{
    /// <summary>
    /// Turns player input into character commands. Another control scheme, such as
    /// click-to-move, only needs changes here.
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader))]
    public sealed class PlayerBrain : MonoBehaviour, ICharacterBrain
    {
        private PlayerInputReader _input;
        private PlayerCamera _camera;

        private void Awake() => _input = GetComponent<PlayerInputReader>();

        public void Initialize(PlayerCamera playerCamera)
        {
            if (playerCamera == null) throw new ArgumentNullException(nameof(playerCamera));
            _camera = playerCamera;
        }

        public void Think(Character character, float deltaTime)
        {
            character.Move(_camera.ToWorldDirection(_input.Move));

            // Aiming at projectile height keeps shots level and right under the cursor.
            float aimHeight = character.Sockets.ProjectileOrigin.position.y;
            if (_camera.TryGetAimPoint(_input.AimScreenPosition, aimHeight, out Vector3 aimPoint))
            {
                character.LookAt(aimPoint);
            }
        }
    }
}
