using System;
using UnderWorld.Gameplay.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Abilities
{
    /// <summary>One activation of an ability: who uses it, from where and in which direction.</summary>
    public sealed class AbilityContext
    {
        private readonly Action<AbilityContext, CombatantBody, Vector3> _onHit;

        public AbilityDefinition Definition { get; }
        public CombatantBody Source { get; }
        public Vector3 Position { get; }
        public Vector3 MuzzlePosition { get; }

        /// <summary>Normalized direction to the aim point, parallel to the ground.</summary>
        public Vector3 Direction { get; }
        public ProjectilePool Projectiles { get; }

        public AbilityContext(
            AbilityDefinition definition,
            CombatantBody source,
            Transform muzzle,
            Vector3 aimPoint,
            ProjectilePool projectiles,
            Action<AbilityContext, CombatantBody, Vector3> onHit)
        {
            Definition = definition;
            Source = source;
            Position = source.transform.position;
            MuzzlePosition = muzzle.position;
            Projectiles = projectiles;
            _onHit = onHit;

            Vector3 direction = aimPoint - Position;
            direction.y = 0f;
            Direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : source.transform.forward;
        }

        public bool CanTarget(CombatantBody target)
        {
            if (!target.IsInitialized || target.Combatant.IsDead) return false;
            if (ReferenceEquals(target, Source)) return Allows(TargetFilter.Self);

            bool isAlly = target.Combatant.Team == Source.Combatant.Team;
            return Allows(isAlly ? TargetFilter.Allies : TargetFilter.Enemies);
        }

        public void ApplyEffects(CombatantBody target, Vector3 point)
        {
            var effects = Definition.Effects;
            for (int i = 0; i < effects.Count; i++) effects[i].Apply(this, target);
            _onHit?.Invoke(this, target, point);
        }

        private bool Allows(TargetFilter filter) => (Definition.Targets & filter) != 0;
    }
}
