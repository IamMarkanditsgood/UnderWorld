using System;
using System.Collections.Generic;

namespace UnderWorld.Core.Abilities
{
    /// <summary>Remembers the last ability and replaces a request with the next combo step while its window is open.</summary>
    public sealed class ComboTracker
    {
        private readonly AbilitySet _abilities;
        private readonly List<ComboStep> _steps = new List<ComboStep>();
        private Ability _last;
        private float _elapsed;

        public ComboTracker(AbilitySet abilities)
        {
            _abilities = abilities ?? throw new ArgumentNullException(nameof(abilities));
            _abilities.Started += OnStarted;
            _abilities.RecoveryStarted += OnRecoveryStarted;
            _abilities.Cancelled += OnCancelled;
        }

        public void Add(ComboStep step)
        {
            _steps.Add(step ?? throw new ArgumentNullException(nameof(step)));
        }

        public void Remove(ComboStep step) => _steps.Remove(step);

        /// <summary>Forgets every step that uses the ability.</summary>
        public void Remove(Ability ability)
        {
            _steps.RemoveAll(step => step.After == ability || step.Request == ability || step.Next == ability);
            if (_last == ability) _last = null;
        }

        public void Tick(float deltaTime) => _elapsed += deltaTime;

        /// <returns>True when a combo step should be performed instead of the requested ability.</returns>
        public bool TryResolve(Ability requested, out Ability next)
        {
            next = null;
            if (_last == null) return false;

            for (int i = 0; i < _steps.Count; i++)
            {
                ComboStep step = _steps[i];
                if (step.After != _last || step.Request != requested || _elapsed > step.Window) continue;

                next = step.Next;
                return true;
            }

            return false;
        }

        private void OnStarted(Ability ability)
        {
            // Instant abilities, such as a dash, do not break the series.
            if (!ability.Spec.IsInstant) _last = null;
        }

        private void OnRecoveryStarted(Ability ability)
        {
            _last = ability;
            _elapsed = 0f;
        }

        private void OnCancelled(Ability ability) => _last = null;
    }
}
