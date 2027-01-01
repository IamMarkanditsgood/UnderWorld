using System;
using UnderWorld.Gameplay.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Abilities
{
    [Serializable]
    public sealed class KnockbackEffect : AbilityEffect
    {
        [SerializeField, Min(0f), Tooltip("Meters per second.")] private float _speed = 8f;

        public override void Apply(AbilityContext context, CombatantBody target)
        {
            target.Mover?.AddImpulse(context.Direction * _speed);
        }
    }
}
