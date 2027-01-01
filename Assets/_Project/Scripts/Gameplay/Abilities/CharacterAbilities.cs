using System;
using System.Collections.Generic;
using UnderWorld.Core.Abilities;
using UnderWorld.Gameplay.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Abilities
{
    /// <summary>
    /// The only entry point to abilities, the same for the player and NPCs.
    /// Input, AI or a game event asks for an ability; visuals and UI listen to the events.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CharacterAbilities : MonoBehaviour
    {
        [SerializeField, Min(0f), Tooltip("Seconds a request waits while the character is busy.")]
        private float _requestBuffer = 0.25f;

        private readonly Dictionary<AbilityDefinition, Ability> _abilities =
            new Dictionary<AbilityDefinition, Ability>();
        private readonly Dictionary<Ability, AbilityDefinition> _definitions =
            new Dictionary<Ability, AbilityDefinition>();
        private readonly Dictionary<Ability, AbilityContext> _activeContexts =
            new Dictionary<Ability, AbilityContext>();

        private CombatantBody _body;
        private Transform _muzzle;
        private AbilitySet _set;
        private ComboTracker _combos;
        private ProjectilePool _projectiles;
        private AbilityDefinition _bufferedRequest;
        private float _bufferTimeLeft;

        public event Action<AbilityDefinition> Started;

        /// <summary>The active phase begins, right before the delivery runs.</summary>
        public event Action<AbilityContext> Activated;
        public event Action<AbilityContext> Deactivated;
        public event Action<AbilityContext, CombatantBody, Vector3> Hit;
        public event Action<AbilityDefinition> Finished;
        public event Action<AbilityDefinition> Cancelled;

        /// <summary>World point the character aims at. The brain keeps it up to date.</summary>
        public Vector3 AimPoint { get; set; }

        /// <summary>The ability that occupies the character, or null.</summary>
        public AbilityDefinition Current => _set?.Current == null ? null : _definitions[_set.Current];

        /// <param name="muzzle">Where projectiles start, e.g. the hand.</param>
        public void Initialize(CombatantBody body, Transform muzzle)
        {
            if (_set != null) throw new InvalidOperationException($"{name}: abilities are already initialized.");
            if (body == null) throw new ArgumentNullException(nameof(body));
            if (muzzle == null) throw new ArgumentNullException(nameof(muzzle));

            _body = body;
            _muzzle = muzzle;
            _projectiles = new ProjectilePool();
            _set = new AbilitySet(body.Combatant);
            _combos = new ComboTracker(_set);
            _set.Started += ability => Started?.Invoke(_definitions[ability]);
            _set.Activated += OnActivated;
            _set.Deactivated += OnDeactivated;
            _set.Finished += ability => Finished?.Invoke(_definitions[ability]);
            _set.Cancelled += ability => Cancelled?.Invoke(_definitions[ability]);
            _body.Combatant.Died += Cancel;
        }

        public void Grant(AbilityDefinition definition)
        {
            if (definition == null) throw new ArgumentNullException(nameof(definition), $"{name}: empty ability.");
            if (_abilities.ContainsKey(definition)) return;

            definition.Validate();
            var ability = new Ability(definition.CreateSpec());
            _abilities.Add(definition, ability);
            _definitions.Add(ability, definition);
            _set.Grant(ability);
        }

        /// <summary>Teaches the combo together with every ability it uses.</summary>
        public void Grant(ComboDefinition combo)
        {
            if (combo == null) throw new ArgumentNullException(nameof(combo), $"{name}: empty combo.");

            foreach (ComboDefinition.Step step in combo.Steps)
            {
                Grant(step.After);
                Grant(step.Request);
                Grant(step.Next);
                _combos.Add(new ComboStep(
                    _abilities[step.After], _abilities[step.Request], _abilities[step.Next], step.Window));
            }
        }

        public void Revoke(AbilityDefinition definition)
        {
            if (!_abilities.TryGetValue(definition, out Ability ability)) return;

            if (_bufferedRequest == definition) _bufferedRequest = null;
            _set.Revoke(ability);
            _combos.Remove(ability);
            _abilities.Remove(definition);
            _definitions.Remove(ability);
        }

        /// <summary>Takes away every ability of the combo and the transitions between them.</summary>
        public void Revoke(ComboDefinition combo)
        {
            foreach (ComboDefinition.Step step in combo.Steps)
            {
                Revoke(step.After);
                Revoke(step.Request);
                Revoke(step.Next);
            }
        }

        /// <summary>A request made while busy is remembered for a moment and repeated automatically.</summary>
        public ActivationResult TryActivate(AbilityDefinition definition, Vector3 aimPoint)
        {
            AimPoint = aimPoint;
            ActivationResult result = Activate(definition);
            if (result == ActivationResult.Busy)
            {
                _bufferedRequest = definition;
                _bufferTimeLeft = _requestBuffer;
            }
            else if (result == ActivationResult.Success)
            {
                _bufferedRequest = null;
            }

            return result;
        }

        /// <summary>Ends a held ability.</summary>
        public void Release(AbilityDefinition definition)
        {
            if (!_abilities.TryGetValue(definition, out Ability ability)) return;

            // A quick tap on an ordinary ability must stay remembered, a hold must not start after its release.
            if (_bufferedRequest == definition && ability.Spec.Mode == ActivationMode.Hold) _bufferedRequest = null;
            _set.Release(ability);
        }

        public void Cancel()
        {
            _bufferedRequest = null;
            _set.Cancel();
        }

        /// <summary>0 when ready, 1 right after use. For UI.</summary>
        public float GetCooldownProgress(AbilityDefinition definition)
        {
            if (!_abilities.TryGetValue(definition, out Ability ability) || ability.Spec.Cooldown <= 0f) return 0f;
            return ability.CooldownLeft / ability.Spec.Cooldown;
        }

        /// <summary>Called by the character every frame, after its brain and before movement.</summary>
        public void Tick(float deltaTime)
        {
            _combos.Tick(deltaTime);
            _set.Tick(deltaTime);

            if (_bufferedRequest == null) return;
            _bufferTimeLeft -= deltaTime;
            if (_bufferTimeLeft < 0f || Activate(_bufferedRequest) != ActivationResult.Busy) _bufferedRequest = null;
        }

        private ActivationResult Activate(AbilityDefinition definition)
        {
            if (definition == null) throw new ArgumentNullException(nameof(definition));
            if (!_abilities.TryGetValue(definition, out Ability ability)) return ActivationResult.NotGranted;

            return _combos.TryResolve(ability, out Ability next)
                ? _set.TryActivate(next, interruptsRecovery: true)
                : _set.TryActivate(ability);
        }

        private void OnActivated(Ability ability)
        {
            AbilityDefinition definition = _definitions[ability];
            var context = new AbilityContext(definition, _body, _muzzle, AimPoint, _projectiles, OnHit);
            _activeContexts[ability] = context;
            Activated?.Invoke(context);
            definition.Delivery.Execute(context);
        }

        private void OnDeactivated(Ability ability)
        {
            if (!_activeContexts.TryGetValue(ability, out AbilityContext context)) return;

            _activeContexts.Remove(ability);
            foreach (AbilityEffect effect in context.Definition.Effects) effect.Deactivate(context);
            Deactivated?.Invoke(context);
        }

        private void OnHit(AbilityContext context, CombatantBody target, Vector3 point)
        {
            Hit?.Invoke(context, target, point);
        }

        private void OnDestroy()
        {
            if (_set == null) return;
            _body.Combatant.Died -= Cancel;
            _projectiles.Dispose();
        }
    }
}
