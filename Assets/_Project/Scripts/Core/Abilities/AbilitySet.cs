using System;
using System.Collections.Generic;
using UnderWorld.Core.Combat;

namespace UnderWorld.Core.Abilities
{
    /// <summary>Learned abilities of one combatant. Decides what may start and runs its phases.</summary>
    public sealed class AbilitySet
    {
        private readonly Combatant _owner;
        private readonly List<Ability> _abilities = new List<Ability>();

        public event Action<Ability> Started;

        /// <summary>The active phase begins: deliver the hit or the projectile now.</summary>
        public event Action<Ability> Activated;

        /// <summary>The active phase is over, including when it was cancelled.</summary>
        public event Action<Ability> Deactivated;
        public event Action<Ability> RecoveryStarted;
        public event Action<Ability> Finished;
        public event Action<Ability> Cancelled;

        /// <summary>The ability that occupies the character, or null.</summary>
        public Ability Current { get; private set; }
        public IReadOnlyList<Ability> Abilities => _abilities;

        public AbilitySet(Combatant owner)
        {
            _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        }

        public void Grant(Ability ability)
        {
            if (ability == null) throw new ArgumentNullException(nameof(ability));
            if (!_abilities.Contains(ability)) _abilities.Add(ability);
        }

        public bool Revoke(Ability ability)
        {
            if (ability != null && ability == Current) Cancel();
            return _abilities.Remove(ability);
        }

        /// <param name="interruptsRecovery">True for a combo step that may cut the recovery of the previous one.</param>
        public ActivationResult CanActivate(Ability ability, bool interruptsRecovery = false)
        {
            if (!_abilities.Contains(ability)) return ActivationResult.NotGranted;
            if (_owner.IsDead) return ActivationResult.Dead;
            if (_owner.HasTag(StatusTags.Stunned)) return ActivationResult.Stunned;
            if (ability.CooldownLeft > 0f) return ActivationResult.OnCooldown;
            if (!_owner.Resources.CanPay(ability.Spec.Cost)) return ActivationResult.NotEnoughResource;

            bool isFree = Current == null
                || ability.Spec.IsInstant
                || (interruptsRecovery && Current.Phase == AbilityPhase.Recovery);
            return isFree ? ActivationResult.Success : ActivationResult.Busy;
        }

        public ActivationResult TryActivate(Ability ability, bool interruptsRecovery = false)
        {
            ActivationResult result = CanActivate(ability, interruptsRecovery);
            if (result != ActivationResult.Success) return result;

            if (ability.Spec.IsInstant)
            {
                ActivateInstantly(ability);
                return result;
            }

            if (Current != null) Finish();

            Current = ability;
            ability.IsReleased = false;
            if (ability.Spec.MoveSpeed != 1f)
            {
                var slow = new StatModifier(StatType.MoveSpeed, ModifierKind.Multiply, ability.Spec.MoveSpeed);
                _owner.Stats.AddModifier(slow, ability);
            }

            SetPhase(AbilityPhase.Windup, ability.Spec.Windup);
            Started?.Invoke(ability);

            // Without a windup the hit must land in the same frame as the press.
            if (Current == ability) Advance(0f);
            return result;
        }

        /// <summary>Ends a held ability. Released during the windup, it ends right after activation.</summary>
        public void Release(Ability ability)
        {
            if (ability != null && ability == Current) ability.IsReleased = true;
        }

        public void Cancel()
        {
            Ability ability = Current;
            if (ability == null) return;

            bool wasActive = ability.Phase == AbilityPhase.Active;
            Clear();
            if (wasActive) Deactivated?.Invoke(ability);
            Cancelled?.Invoke(ability);
        }

        public void Tick(float deltaTime)
        {
            for (int i = 0; i < _abilities.Count; i++) _abilities[i].TickCooldown(deltaTime);

            if (Current == null) return;
            if (_owner.IsDead || _owner.HasTag(StatusTags.Stunned)) Cancel();
            else Advance(deltaTime);
        }

        private void ActivateInstantly(Ability ability)
        {
            _owner.Resources.TryPay(ability.Spec.Cost);
            ability.StartCooldown();
            Started?.Invoke(ability);
            Activated?.Invoke(ability);
            Deactivated?.Invoke(ability);
            Finished?.Invoke(ability);
        }

        private void Advance(float deltaTime)
        {
            Ability ability = Current;
            ability.PhaseTimeLeft -= deltaTime;

            // Listeners may cancel the ability at any step, so Current is checked every time.
            while (Current == ability && ability.PhaseTimeLeft <= 0f)
            {
                float overshoot = ability.PhaseTimeLeft;
                switch (ability.Phase)
                {
                    case AbilityPhase.Windup:
                        if (!_owner.Resources.TryPay(ability.Spec.Cost))
                        {
                            Cancel();
                            return;
                        }

                        ability.StartCooldown();
                        SetPhase(AbilityPhase.Active, ability.Spec.Active + overshoot);
                        Activated?.Invoke(ability);
                        break;

                    case AbilityPhase.Active:
                        if (ability.Spec.Mode == ActivationMode.Hold && !ability.IsReleased) return;

                        // A held phase has no planned end, so its time below zero is not an overshoot.
                        if (ability.Spec.Mode == ActivationMode.Hold) overshoot = 0f;
                        SetPhase(AbilityPhase.Recovery, ability.Spec.Recovery + overshoot);
                        Deactivated?.Invoke(ability);
                        if (Current == ability) RecoveryStarted?.Invoke(ability);
                        break;

                    default:
                        Finish();
                        return;
                }
            }
        }

        private void Finish()
        {
            Ability ability = Current;
            Clear();
            Finished?.Invoke(ability);
        }

        private void Clear()
        {
            _owner.Stats.RemoveModifiers(Current);
            Current.Phase = AbilityPhase.Idle;
            Current = null;
        }

        private void SetPhase(AbilityPhase phase, float duration)
        {
            Current.Phase = phase;
            Current.PhaseTimeLeft = duration;
        }
    }
}
