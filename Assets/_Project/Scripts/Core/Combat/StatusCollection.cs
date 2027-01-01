using System;
using System.Collections.Generic;

namespace UnderWorld.Core.Combat
{
    /// <summary>Active statuses of one combatant. Keeps its stat modifiers in sync.</summary>
    public sealed class StatusCollection
    {
        private readonly Stats _stats;
        private readonly List<Status> _items = new List<Status>();

        public event Action<Status> Added;
        public event Action<Status> Removed;

        /// <summary>A periodic tick of a status. The owner decides what it does.</summary>
        internal event Action<Status> Ticked;

        public IReadOnlyList<Status> Items => _items;

        public StatusCollection(Stats stats)
        {
            _stats = stats ?? throw new ArgumentNullException(nameof(stats));
        }

        public bool HasTag(StatusTags tag)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if ((_items[i].Spec.Tags & tag) != 0) return true;
            }

            return false;
        }

        public bool Remove(string id)
        {
            int index = IndexOf(id);
            if (index < 0) return false;

            RemoveAt(index);
            return true;
        }

        internal Status Add(StatusSpec spec, Combatant source)
        {
            if (spec == null) throw new ArgumentNullException(nameof(spec));

            int index = IndexOf(spec.Id);
            if (index >= 0)
            {
                Status existing = _items[index];
                if (existing.Apply(source)) AddModifiers(existing);
                return existing;
            }

            var status = new Status(spec, source);
            _items.Add(status);
            AddModifiers(status);
            Added?.Invoke(status);
            return status;
        }

        internal void Clear()
        {
            while (_items.Count > 0) RemoveAt(_items.Count - 1);
        }

        internal void Tick(float deltaTime)
        {
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                // A tick can kill the owner, which clears the whole list.
                if (i >= _items.Count) continue;

                Status status = _items[i];
                int ticks = status.Advance(deltaTime);
                for (int t = 0; t < ticks && _items.Contains(status); t++) Ticked?.Invoke(status);

                if (status.IsExpired) RemoveInstance(status);
            }
        }

        /// <returns>Damage left after all shields.</returns>
        internal float Absorb(float damage)
        {
            for (int i = _items.Count - 1; i >= 0 && damage > 0f; i--)
            {
                Status status = _items[i];
                if (status.ShieldLeft <= 0f) continue;

                damage = status.Absorb(damage);
                if (status.IsShieldBroken) RemoveAt(i);
            }

            return damage;
        }

        private void AddModifiers(Status status)
        {
            for (int i = 0; i < status.Spec.Modifiers.Count; i++)
            {
                _stats.AddModifier(status.Spec.Modifiers[i], status);
            }
        }

        private int IndexOf(string id)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Spec.Id == id) return i;
            }

            return -1;
        }

        private void RemoveInstance(Status status)
        {
            int index = _items.IndexOf(status);
            if (index >= 0) RemoveAt(index);
        }

        private void RemoveAt(int index)
        {
            Status status = _items[index];
            _items.RemoveAt(index);
            _stats.RemoveModifiers(status);
            Removed?.Invoke(status);
        }
    }
}
