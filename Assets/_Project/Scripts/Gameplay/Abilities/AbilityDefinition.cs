using System;
using System.Collections.Generic;
using UnderWorld.Core.Abilities;
using UnderWorld.Core.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Abilities
{
    /// <summary>An ability as data: timing and cost, how it reaches targets and what it does to them.</summary>
    [CreateAssetMenu(menuName = "UnderWorld/Ability", fileName = "Ability")]
    public sealed class AbilityDefinition : ScriptableObject
    {
        [SerializeField] private AbilityCategory _category;
        [SerializeField] private ActivationMode _activation;

        [Header("Cost")]
        [SerializeField] private ResourceType _resource;
        [SerializeField, Min(0f)] private float _cost;

        [Header("Timing, seconds")]
        [SerializeField, Min(0f)] private float _cooldown;
        [SerializeField, Min(0f)] private float _windup;
        [SerializeField, Min(0f), Tooltip("Ignored by Hold: it lasts until released.")] private float _active;
        [SerializeField, Min(0f)] private float _recovery;
        [SerializeField, Range(0f, 1f), Tooltip("Walking speed while in use: 1 is full, 0 stops.")]
        private float _moveSpeed = 1f;

        [Header("Action")]
        [SerializeField] private TargetFilter _targets = TargetFilter.Enemies;
        [SerializeReference] private AbilityDelivery _delivery;
        [SerializeReference] private List<AbilityEffect> _effects = new List<AbilityEffect>();

        [Header("Visuals")]
        [SerializeField, Tooltip("Appears when the active phase begins.")] private TimedVisual _activeVisual;
        [SerializeField, Tooltip("Appears when the active phase ends.")] private TimedVisual _endVisual;

        public AbilityCategory Category => _category;
        public TargetFilter Targets => _targets;
        public AbilityDelivery Delivery => _delivery;
        public IReadOnlyList<AbilityEffect> Effects => _effects;
        public TimedVisual ActiveVisual => _activeVisual;
        public TimedVisual EndVisual => _endVisual;

        /// <summary>Checks references that the Inspector cannot enforce.</summary>
        public void Validate()
        {
            if (_delivery == null) throw new InvalidOperationException($"{name}: delivery is not set.");
            if (_effects.Contains(null)) throw new InvalidOperationException($"{name}: one of the effects is empty.");
        }

        public AbilitySpec CreateSpec()
        {
            return new AbilitySpec(
                name, _activation, new ResourceCost(_resource, _cost), _cooldown, _windup, _active, _recovery, _moveSpeed);
        }
    }
}
