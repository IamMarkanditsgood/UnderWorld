using System;
using UnderWorld.Core.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Combat
{
    /// <summary>
    /// Links colliders in the scene to a <see cref="Core.Combat.Combatant"/>.
    /// A character passes its combatant through <see cref="Initialize"/> and ticks it itself;
    /// a standalone target, such as a crate, creates and ticks its own from the settings.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CombatantBody : MonoBehaviour
    {
        [SerializeField, Tooltip("Create the combatant from the settings below. Turn off for characters.")]
        private bool _isStandalone;
        [SerializeField] private CombatantSettings _standaloneSettings = new CombatantSettings();

        private Combatant _combatant;

        public Combatant Combatant => _combatant
            ?? throw new InvalidOperationException($"{name}: {nameof(CombatantBody)} is used before {nameof(Initialize)}.");

        public bool IsInitialized => _combatant != null;

        /// <summary>Null for targets that cannot be moved.</summary>
        public ICharacterMover Mover { get; private set; }

        public void Initialize(Combatant combatant)
        {
            if (_combatant != null) throw new InvalidOperationException($"{name}: combatant is already set.");
            _combatant = combatant ?? throw new ArgumentNullException(nameof(combatant));
        }

        private void Awake()
        {
            Mover = GetComponent<ICharacterMover>();
            if (_isStandalone) Initialize(_standaloneSettings.Create());
            else enabled = false;
        }

        private void Update()
        {
            _combatant.Tick(Time.deltaTime);
        }
    }
}
