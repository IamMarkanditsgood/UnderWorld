using System;
using UnderWorld.Core.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Abilities
{
    /// <summary>A buff or debuff. The asset name is its id, so names must be unique.</summary>
    [CreateAssetMenu(menuName = "UnderWorld/Status", fileName = "Status")]
    public sealed class StatusDefinition : ScriptableObject
    {
        [SerializeField, Min(0f), Tooltip("Seconds. Zero lasts until it is removed.")] private float _duration = 3f;
        [SerializeField] private StatusTags _tags;
        [SerializeField, Min(1)] private int _maxStacks = 1;
        [SerializeField, Min(0f), Tooltip("Absorbs this much damage before health.")] private float _shield;
        [SerializeField, Min(0f), Tooltip("Seconds between periodic damage or healing. Zero turns it off.")]
        private float _tickInterval;
        [SerializeField, Min(0f)] private float _damagePerTick;
        [SerializeField, Min(0f)] private float _healPerTick;
        [SerializeField] private Modifier[] _modifiers = Array.Empty<Modifier>();

        [NonSerialized] private StatusSpec _spec;

        public StatusSpec Spec => _spec ??= CreateSpec();

        private StatusSpec CreateSpec()
        {
            var modifiers = new StatModifier[_modifiers.Length];
            for (int i = 0; i < modifiers.Length; i++) modifiers[i] = _modifiers[i].Create();
            return new StatusSpec(
                name, _duration, _tags, _maxStacks, _tickInterval, _damagePerTick, _healPerTick, _shield, modifiers);
        }

        // Lets new numbers work right after an edit, even in Play Mode.
        private void OnValidate() => _spec = null;

        [Serializable]
        private struct Modifier
        {
            [SerializeField] private StatType _stat;
            [SerializeField] private ModifierKind _kind;
            [SerializeField] private float _value;

            public StatModifier Create() => new StatModifier(_stat, _kind, _value);
        }
    }
}
