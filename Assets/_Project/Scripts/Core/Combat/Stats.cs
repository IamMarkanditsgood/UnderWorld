using System;
using System.Collections.Generic;

namespace UnderWorld.Core.Combat
{
    /// <summary>Base values plus temporary modifiers: (base + additions) * multipliers, never below zero.</summary>
    public sealed class Stats
    {
        private static readonly int StatCount = Enum.GetValues(typeof(StatType)).Length;

        private readonly float[] _baseValues = new float[StatCount];
        private readonly List<Entry> _modifiers = new List<Entry>();

        public Stats()
        {
            SetBase(StatType.Power, 1f);
            SetBase(StatType.DamageTaken, 1f);
        }

        public void SetBase(StatType stat, float value)
        {
            _baseValues[(int)stat] = value;
        }

        public float Get(StatType stat)
        {
            float sum = _baseValues[(int)stat];
            float product = 1f;

            for (int i = 0; i < _modifiers.Count; i++)
            {
                StatModifier modifier = _modifiers[i].Modifier;
                if (modifier.Stat != stat) continue;

                if (modifier.Kind == ModifierKind.Add) sum += modifier.Value;
                else product *= modifier.Value;
            }

            return Math.Max(0f, sum * product);
        }

        /// <param name="source">Owner of the modifier, used to remove it later.</param>
        public void AddModifier(StatModifier modifier, object source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            _modifiers.Add(new Entry(modifier, source));
        }

        public void RemoveModifiers(object source)
        {
            for (int i = _modifiers.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(_modifiers[i].Source, source)) _modifiers.RemoveAt(i);
            }
        }

        private readonly struct Entry
        {
            public readonly StatModifier Modifier;
            public readonly object Source;

            public Entry(StatModifier modifier, object source)
            {
                Modifier = modifier;
                Source = source;
            }
        }
    }
}
