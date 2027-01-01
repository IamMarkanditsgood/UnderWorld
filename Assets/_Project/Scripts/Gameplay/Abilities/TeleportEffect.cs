using System;
using UnderWorld.Gameplay.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Abilities
{
    /// <summary>Moves the target instantly where it is walking, or towards the aim while it stands.</summary>
    [Serializable]
    public sealed class TeleportEffect : AbilityEffect
    {
        [SerializeField, Min(0f)] private float _distance = 5f;

        public override void Apply(AbilityContext context, CombatantBody target)
        {
            if (target.Mover == null) return;

            Vector3 walking = target.Mover.MoveDirection;
            Vector3 direction = walking.sqrMagnitude > 0.0001f ? walking.normalized : context.Direction;
            target.Mover.TryTeleport(direction * _distance);
        }
    }
}
