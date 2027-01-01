using System;
using UnderWorld.Core.Combat;
using UnderWorld.Gameplay.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Abilities
{
    [Serializable]
    public sealed class DamageEffect : AbilityEffect
    {
        [SerializeField, Min(0f)] private float _amount = 10f;

        public override void Apply(AbilityContext context, CombatantBody target)
        {
            Combatant source = context.Source.Combatant;
            target.Combatant.TakeDamage(new Damage(_amount * source.Stats.Get(StatType.Power), source));
        }
    }
}
