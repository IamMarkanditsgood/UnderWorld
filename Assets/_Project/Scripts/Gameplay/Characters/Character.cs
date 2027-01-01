using System;
using UnderWorld.Core.Combat;
using UnderWorld.Gameplay.Abilities;
using UnderWorld.Gameplay.Combat;
using UnderWorld.Gameplay.Interaction;
using UnderWorld.Gameplay.Weapons;
using UnityEngine;

namespace UnderWorld.Gameplay.Characters
{
    /// <summary>
    /// Connects the parts of one character and runs them in a fixed order every frame.
    /// The rules themselves live in the parts.
    /// </summary>
    [RequireComponent(typeof(CharacterMotor), typeof(CombatantBody), typeof(CharacterSockets))]
    [RequireComponent(typeof(CharacterAbilities), typeof(CharacterEquipment), typeof(Interactor))]
    public sealed class Character : MonoBehaviour
    {
        private ICharacterBrain _brain;
        private CombatantBody _body;
        private Vector3 _moveDirection;

        public event Action<Character> Died;

        public Combatant Combatant { get; private set; }
        public CharacterMotor Motor { get; private set; }
        public CharacterSockets Sockets { get; private set; }
        public CharacterAbilities Abilities { get; private set; }
        public CharacterEquipment Equipment { get; private set; }
        public Interactor Interactor { get; private set; }

        /// <summary>World point the character is aiming at.</summary>
        public Vector3 AimPoint { get; private set; }

        private bool CanMove => !Combatant.IsDead && !Combatant.HasTag(StatusTags.Stunned);

        private void Awake()
        {
            // A character without a brain is valid: it just stands there, like a training dummy.
            _brain = GetComponent<ICharacterBrain>();
            _body = GetComponent<CombatantBody>();
            Motor = GetComponent<CharacterMotor>();
            Sockets = GetComponent<CharacterSockets>();
            Abilities = GetComponent<CharacterAbilities>();
            Equipment = GetComponent<CharacterEquipment>();
            Interactor = GetComponent<Interactor>();
            AimPoint = transform.position + transform.forward;
        }

        public void Initialize(Combatant combatant)
        {
            if (combatant == null) throw new ArgumentNullException(nameof(combatant));
            if (Combatant != null) throw new InvalidOperationException($"{name} is already initialized.");

            Combatant = combatant;
            Combatant.Died += OnDied;
            _body.Initialize(combatant);
            Abilities.Initialize(_body, Sockets.ProjectileOrigin);
            Equipment.Initialize(Abilities, Sockets.Weapon);
        }

        private void OnDestroy()
        {
            if (Combatant != null) Combatant.Died -= OnDied;
        }

        private void Update()
        {
            if (Combatant == null) return;

            float deltaTime = Time.deltaTime;

            // Statuses go first, so a stun already applies in the frame it lands.
            Combatant.Tick(deltaTime);

            _moveDirection = Vector3.zero;
            if (_brain != null && !Combatant.IsDead) _brain.Think(this, deltaTime);
            if (!CanMove) _moveDirection = Vector3.zero;

            Abilities.AimPoint = AimPoint;
            Abilities.Tick(deltaTime);

            Motor.Move(_moveDirection);
            // Facing never depends on movement: a character can walk backwards or sideways.
            if (_brain != null && CanMove) Motor.Face(AimPoint - transform.position);

            // The motor always runs: a stunned or dead character still falls and gets pushed.
            Motor.Tick(deltaTime, Combatant.Stats.Get(StatType.MoveSpeed));
        }

        /// <summary>Asks the character to move this frame. Length 1 means full speed.</summary>
        public void Move(Vector3 direction) => _moveDirection = direction;

        /// <summary>Turns the character to this world point. It is also where abilities are aimed.</summary>
        public void LookAt(Vector3 aimPoint) => AimPoint = aimPoint;

        private void OnDied()
        {
            Motor.Stop();
            Died?.Invoke(this);
        }
    }
}
