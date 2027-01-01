using System;
using UnderWorld.Gameplay.Abilities;
using UnityEngine;

namespace UnderWorld.Gameplay.Characters.Player
{
    /// <summary>
    /// Turns player input into character commands. Another control scheme, such as
    /// click-to-move, only needs changes here.
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader), typeof(PlayerAbilityInput))]
    public sealed class PlayerBrain : MonoBehaviour, ICharacterBrain
    {
        private PlayerInputReader _input;
        private PlayerAbilityInput _abilityInput;
        private PlayerCamera _camera;

        private void Awake()
        {
            _input = GetComponent<PlayerInputReader>();
            _abilityInput = GetComponent<PlayerAbilityInput>();
        }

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

            _abilityInput.Think(character.Abilities, character.AimPoint);
        }
    }
}
