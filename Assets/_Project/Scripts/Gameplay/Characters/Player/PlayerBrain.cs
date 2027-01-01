using System;
using UnderWorld.Gameplay.Abilities;
using UnderWorld.Gameplay.Weapons;
using UnityEngine;

namespace UnderWorld.Gameplay.Characters.Player
{
    /// <summary>
    /// Turns player input into character commands. Another control scheme, such as
    /// click-to-move, only needs changes here.
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader), typeof(PlayerAbilityInput), typeof(PlayerWeaponInput))]
    public sealed class PlayerBrain : MonoBehaviour, ICharacterBrain
    {
        private PlayerInputReader _input;
        private PlayerAbilityInput _abilityInput;
        private PlayerWeaponInput _weaponInput;
        private PlayerCamera _camera;

        private void Awake()
        {
            _input = GetComponent<PlayerInputReader>();
            _abilityInput = GetComponent<PlayerAbilityInput>();
            _weaponInput = GetComponent<PlayerWeaponInput>();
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

            _weaponInput.Think(character.Equipment, character.Abilities, character.AimPoint);
            _abilityInput.Think(character.Abilities, character.AimPoint);
        }
    }
}
