using System;

namespace UnderWorld.Core.Combat
{
    /// <summary>Combat state of anything that can be hit: the player, an NPC or a breakable crate.</summary>
    public sealed class Combatant
    {
        private bool _deathReported;

        /// <summary>The hit and the health it actually took.</summary>
        public event Action<Damage, float> Damaged;
        public event Action Died;

        public Team Team { get; }
        public Health Health { get; }
        public Stats Stats { get; }
        public Resources Resources { get; }
        public StatusCollection Statuses { get; }
        public bool IsDead => Health.IsDead;

        public Combatant(Team team, float maxHealth)
        {
            Team = team;
            Health = new Health(maxHealth);
            Stats = new Stats();
            Resources = new Resources();
            Statuses = new StatusCollection(Stats);
            Statuses.Ticked += OnStatusTicked;
        }

        public bool HasTag(StatusTags tag) => Statuses.HasTag(tag);

        /// <summary>Armor first, then the received damage multiplier, then shields, then health.</summary>
        /// <returns>Health actually lost.</returns>
        public float TakeDamage(Damage damage)
        {
            if (IsDead) return 0f;

            float amount = damage.Amount;
            if (!damage.IgnoresArmor) amount = Math.Max(0f, amount - Stats.Get(StatType.Armor));
            amount *= Stats.Get(StatType.DamageTaken);
            amount = Statuses.Absorb(amount);

            float before = Health.Current;
            Health.TakeDamage(amount);
            float lost = before - Health.Current;
            Damaged?.Invoke(damage, lost);

            // A Damaged listener may have already dealt the killing blow and reported the death.
            if (IsDead && !_deathReported)
            {
                _deathReported = true;
                Statuses.Clear();
                Died?.Invoke();
            }

            return lost;
        }

        public void Heal(float amount) => Health.Heal(amount);

        public void AddStatus(StatusSpec spec, Combatant source = null)
        {
            if (!IsDead) Statuses.Add(spec, source);
        }

        public bool RemoveStatus(string id) => Statuses.Remove(id);

        public void Tick(float deltaTime)
        {
            if (IsDead) return;

            Statuses.Tick(deltaTime);
            if (!IsDead) Resources.Tick(deltaTime);
        }

        private void OnStatusTicked(Status status)
        {
            StatusSpec spec = status.Spec;
            if (spec.DamagePerTick > 0f)
            {
                TakeDamage(new Damage(spec.DamagePerTick * status.Stacks, status.Source, ignoresArmor: true));
            }

            if (spec.HealPerTick > 0f) Heal(spec.HealPerTick * status.Stacks);
        }
    }
}
